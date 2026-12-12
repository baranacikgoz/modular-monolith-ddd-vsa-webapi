using IAM.Domain.ApiKeys;

namespace IAM.Endpoints.ApiKeys.v1.Create;

public sealed record Response
{
    public required ApiKeyId Id { get; init; }

    /// <summary>The raw key. This response is the only place it ever appears.</summary>
    public required string Key { get; init; }
}
