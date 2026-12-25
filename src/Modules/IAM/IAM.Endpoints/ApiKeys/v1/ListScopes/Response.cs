using IAM.Domain.ApiKeys;

namespace IAM.Endpoints.ApiKeys.v1.ListScopes;

public sealed record Response
{
    public required string Name { get; init; }
    public required string Resource { get; init; }
    public required ApiKeyMode Mode { get; init; }
    public required string Description { get; init; }
    public required IReadOnlyList<ScopeEndpoint> Endpoints { get; init; }
}

public sealed record ScopeEndpoint
{
    public required string Method { get; init; }
    public required string Route { get; init; }
    public string? Description { get; init; }

    /// <summary>
    ///     What the endpoint asks for besides the scope: a key needs one of each. Only scopes that a key of the same mode may
    ///     hold are named. Empty when the scope is enough.
    /// </summary>
    public required IReadOnlyList<ScopeChoice> AlsoNeeds { get; init; }
}

public sealed record ScopeChoice
{
    public required IReadOnlyList<string> AnyOf { get; init; }
}
