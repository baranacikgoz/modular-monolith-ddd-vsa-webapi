namespace IAM.Endpoints.ApiKeys.v1.ListGrantableScopes;

public sealed record Response
{
    public required IReadOnlyList<string> Scopes { get; init; }
}
