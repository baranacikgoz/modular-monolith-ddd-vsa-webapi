using System.Text.Json;

namespace ReferenceGenerators.Authorization;

/// <summary>One type of policy the realm file can hold, and who passes it. A type the matrix has no class for is reported, not guessed.</summary>
internal interface IPolicyKind
{
    /// <summary>The type name the realm file writes.</summary>
    string Type { get; }

    Holders Passing(RealmPolicy policy, PolicyEvaluation evaluation);
}

/// <summary>Holders of the listed realm roles, or an API key when the policy names a client role of the resource server.</summary>
internal sealed class RolePolicyKind(RoleGraph roles) : IPolicyKind
{
    private static readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

    public string Type => "role";

    public Holders Passing(RealmPolicy policy, PolicyEvaluation evaluation)
    {
        var entries = JsonSerializer.Deserialize<RoleEntryJson[]>(policy.Config.GetValueOrDefault("roles", "[]"), _json) ?? [];
        if (entries.Length > 1 && entries.Any(e => e.Required))
        {
            evaluation.Report($"{policy.Name}: a role policy with more than one role and a required one is not understood, nobody is counted as let in.");
            return Holders.Nobody;
        }

        var holders = Holders.Nobody;
        foreach (var entry in entries)
        {
            holders = holders.Or(IsClientRole(entry.Id) ? Holders.Key : Holders.OfRealmRoles(roles.RolesThatPass(entry.Id)));
        }

        return holders;
    }

    private static bool IsClientRole(string id) => id.StartsWith(RealmAuthorization.ResourceServerClientId + "/", StringComparison.Ordinal);

    private sealed record RoleEntryJson(string Id, bool Required);
}

/// <summary>The machine clients the policy names.</summary>
internal sealed class ClientPolicyKind : IPolicyKind
{
    public string Type => "client";

    public Holders Passing(RealmPolicy policy, PolicyEvaluation evaluation) => Holders.OfClients(policy.List("clients"));
}

/// <summary>Several policies, combined by the aggregate's own decision strategy.</summary>
internal sealed class AggregatePolicyKind : IPolicyKind
{
    public string Type => "aggregate";

    public Holders Passing(RealmPolicy policy, PolicyEvaluation evaluation) =>
        evaluation.Passing(policy.Name, policy.DecisionStrategy, policy.List("applyPolicies"));
}
