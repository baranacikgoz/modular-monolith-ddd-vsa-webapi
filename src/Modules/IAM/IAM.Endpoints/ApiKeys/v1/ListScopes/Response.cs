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
}
