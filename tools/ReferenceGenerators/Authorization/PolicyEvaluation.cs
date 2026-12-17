namespace ReferenceGenerators.Authorization;

/// <summary>Who passes a policy: realm roles (every role whose holder is let in), whether a key can, and named clients.</summary>
internal sealed record Holders(IReadOnlySet<string> RealmRoles, bool ApiKey, IReadOnlySet<string> Clients)
{
    public static readonly Holders Nobody = new(new HashSet<string>(StringComparer.Ordinal), false, new HashSet<string>(StringComparer.Ordinal));

    /// <summary>An API key: a client role of the resource server stands for the scope.</summary>
    public static readonly Holders Key = Nobody with { ApiKey = true };

    public static Holders OfRealmRoles(IEnumerable<string> roles) => Nobody with { RealmRoles = roles.ToHashSet(StringComparer.Ordinal) };

    public static Holders OfClients(IEnumerable<string> clients) => Nobody with { Clients = clients.ToHashSet(StringComparer.Ordinal) };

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
///     Works out who passes a policy of the realm. The types of policy and the decision strategies it understands are the
///     classes composed here; anything else (a time policy, a negated one, a consensus vote) is reported and counted as
///     letting nobody in, so a matrix never claims a right the generator could not read.
/// </summary>
internal sealed class PolicyEvaluation
{
    private const string Positive = "POSITIVE";

    private readonly Dictionary<string, RealmPolicy> _policies;
    private readonly Dictionary<string, IPolicyKind> _kinds;
    private readonly Dictionary<string, IDecisionStrategy> _strategies;
    private readonly List<string> _problems = [];

    public PolicyEvaluation(RealmAuthorization realm)
    {
        Roles = new RoleGraph(realm.Roles);
        _policies = realm.Policies.ToDictionary(p => p.Name, StringComparer.Ordinal);
        _kinds = new IPolicyKind[] { new RolePolicyKind(Roles), new ClientPolicyKind(), new AggregatePolicyKind() }
            .ToDictionary(kind => kind.Type, StringComparer.Ordinal);
        _strategies = new IDecisionStrategy[] { new AffirmativeStrategy(), new UnanimousStrategy() }
            .ToDictionary(strategy => strategy.Name, StringComparer.Ordinal);
    }

    public RoleGraph Roles { get; }

    public IReadOnlyList<string> Problems => _problems;

    public void Report(string problem) => _problems.Add(problem);

    /// <summary>Who passes the policies a permission applies, combined as its decision strategy says.</summary>
    public Holders Passing(string owner, string decisionStrategy, IEnumerable<string> policyNames)
    {
        var results = policyNames.Select(name => Passing(owner, name)).ToList();
        if (results.Count == 0)
        {
            return Holders.Nobody;
        }

        if (!_strategies.TryGetValue(decisionStrategy, out var strategy))
        {
            Report($"{owner}: the decision strategy {decisionStrategy} is not understood, nobody is counted as let in.");
            return Holders.Nobody;
        }

        return strategy.Combine(results);
    }

    private Holders Passing(string owner, string policyName)
    {
        if (!_policies.TryGetValue(policyName, out var policy))
        {
            Report($"{owner}: applies the policy {policyName}, which the realm does not hold.");
            return Holders.Nobody;
        }

        if (policy.Logic != Positive)
        {
            Report($"{policy.Name}: the logic {policy.Logic} is not understood, nobody is counted as let in.");
            return Holders.Nobody;
        }

        if (!_kinds.TryGetValue(policy.Type, out var kind))
        {
            Report($"{policy.Name}: the policy type {policy.Type} is not understood, nobody is counted as let in.");
            return Holders.Nobody;
        }

        return kind.Passing(policy, this);
    }
}
