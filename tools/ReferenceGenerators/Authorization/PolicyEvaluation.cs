using System.Text.Json;

namespace ReferenceGenerators.Authorization;

/// <summary>Who passes a policy: realm roles (every role whose holder is let in), whether a key can, and named clients.</summary>
internal sealed record Holders(IReadOnlySet<string> RealmRoles, bool ApiKey, IReadOnlySet<string> Clients)
{
    public static readonly Holders Nobody = new(new HashSet<string>(StringComparer.Ordinal), false, new HashSet<string>(StringComparer.Ordinal));

    public Holders Or(Holders other)
    {
        return new Holders(
            RealmRoles.Union(other.RealmRoles, StringComparer.Ordinal).ToHashSet(StringComparer.Ordinal),
            ApiKey || other.ApiKey,
            Clients.Union(other.Clients, StringComparer.Ordinal).ToHashSet(StringComparer.Ordinal));
    }

    public Holders And(Holders other)
    {
        return new Holders(
            RealmRoles.Intersect(other.RealmRoles, StringComparer.Ordinal).ToHashSet(StringComparer.Ordinal),
            ApiKey && other.ApiKey,
            Clients.Intersect(other.Clients, StringComparer.Ordinal).ToHashSet(StringComparer.Ordinal));
    }
}

/// <summary>
///     Works out who passes a policy of the realm. Only what Keycloak's role, client and aggregate policies and the scope
///     permissions say is understood; anything else (a time policy, a negated one, a consensus vote) is reported and counted
///     as letting nobody in, so a matrix never claims a right the generator could not read.
/// </summary>
internal sealed class PolicyEvaluation
{
    private const string Affirmative = "AFFIRMATIVE";
    private const string Unanimous = "UNANIMOUS";
    private const string Positive = "POSITIVE";

    private static readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

    private readonly Dictionary<string, RealmPolicy> _policies;
    private readonly Dictionary<string, RealmRole> _roles;
    private readonly List<string> _problems = [];

    public PolicyEvaluation(RealmAuthorization realm)
    {
        _policies = realm.Policies.ToDictionary(p => p.Name, StringComparer.Ordinal);
        _roles = realm.Roles.ToDictionary(r => r.Name, StringComparer.Ordinal);
    }

    public IReadOnlyList<string> Problems => _problems;

    /// <summary>The roles a holder of <paramref name="role" /> holds too, through composites, all the way down.</summary>
    public IReadOnlyList<string> Included(string role)
    {
        var found = new SortedSet<string>(StringComparer.Ordinal);
        var pending = new Stack<string>([role]);
        while (pending.TryPop(out var current))
        {
            if (!_roles.TryGetValue(current, out var known))
            {
                continue;
            }

            foreach (var composite in known.Composites.Where(found.Add))
            {
                pending.Push(composite);
            }
        }

        return [.. found];
    }

    /// <summary>Who passes the policies a permission applies, combined as its decision strategy says.</summary>
    public Holders Passing(string owner, string decisionStrategy, IEnumerable<string> policyNames)
    {
        var results = policyNames.Select(name => Passing(owner, name)).ToList();
        if (results.Count == 0)
        {
            return Holders.Nobody;
        }

        switch (decisionStrategy)
        {
            case Affirmative:
                return results.Aggregate((left, right) => left.Or(right));
            case Unanimous:
                return results.Aggregate((left, right) => left.And(right));
            default:
                _problems.Add($"{owner}: the decision strategy {decisionStrategy} is not understood, nobody is counted as let in.");
                return Holders.Nobody;
        }
    }

    private Holders Passing(string owner, string policyName)
    {
        if (!_policies.TryGetValue(policyName, out var policy))
        {
            _problems.Add($"{owner}: applies the policy {policyName}, which the realm does not hold.");
            return Holders.Nobody;
        }

        if (policy.Logic != Positive)
        {
            _problems.Add($"{policy.Name}: the logic {policy.Logic} is not understood, nobody is counted as let in.");
            return Holders.Nobody;
        }

        switch (policy.Type)
        {
            case "role":
                return RolePolicy(policy);
            case "client":
                return new Holders(new HashSet<string>(StringComparer.Ordinal), false, policy.List("clients").ToHashSet(StringComparer.Ordinal));
            case "aggregate":
                return Passing(policy.Name, policy.DecisionStrategy, policy.List("applyPolicies"));
            default:
                _problems.Add($"{policy.Name}: the policy type {policy.Type} is not understood, nobody is counted as let in.");
                return Holders.Nobody;
        }
    }

    private Holders RolePolicy(RealmPolicy policy)
    {
        var entries = JsonSerializer.Deserialize<RoleEntryJson[]>(policy.Config.GetValueOrDefault("roles", "[]"), _json) ?? [];
        if (entries.Length > 1 && entries.Any(e => e.Required))
        {
            _problems.Add($"{policy.Name}: a role policy with more than one role and a required one is not understood, nobody is counted as let in.");
            return Holders.Nobody;
        }

        var holders = Holders.Nobody;
        foreach (var entry in entries)
        {
            holders = entry.Id.StartsWith(RealmAuthorization.ResourceServerClientId + "/", StringComparison.Ordinal)
                ? holders.Or(new Holders(new HashSet<string>(StringComparer.Ordinal), true, new HashSet<string>(StringComparer.Ordinal)))
                : holders.Or(new Holders(RolesThatPass(entry.Id), false, new HashSet<string>(StringComparer.Ordinal)));
        }

        return holders;
    }

    // A user passes a role policy through the role itself or through any role that includes it.
    private HashSet<string> RolesThatPass(string role)
    {
        var passing = new HashSet<string>(StringComparer.Ordinal) { role };
        passing.UnionWith(_roles.Keys.Where(candidate => Included(candidate).Contains(role, StringComparer.Ordinal)));
        return passing;
    }

    private sealed record RoleEntryJson(string Id, bool Required);
}
