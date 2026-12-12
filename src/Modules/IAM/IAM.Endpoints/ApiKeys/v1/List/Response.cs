using Common.Application.DTOs;
using IAM.Domain.ApiKeys;

namespace IAM.Endpoints.ApiKeys.v1.List;

public sealed record Response : AuditableEntityResponse<ApiKeyId>
{
    public required string Name { get; init; }
    public required string Hint { get; init; }
    public required IReadOnlyList<string> Scopes { get; init; }
    public required DateTimeOffset? ExpiresAt { get; init; }
    public required DateTimeOffset? RevokedAt { get; init; }
    public string? CreatedByName { get; init; }
}
