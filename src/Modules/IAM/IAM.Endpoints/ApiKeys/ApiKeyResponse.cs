using Common.Domain.StronglyTypedIds;
using IAM.Application.Keycloak;
using IAM.Domain.ApiKeys;

namespace IAM.Endpoints.ApiKeys;

public sealed record ApiKeyResponse
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required ApiKeyMode Mode { get; init; }
    public ApplicationUserId? ActsForUserId { get; init; }
    public required IReadOnlyList<string> Scopes { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required ApplicationUserId CreatedBy { get; init; }
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>Null when the key was not used within the identity provider's event retention.</summary>
    public DateTimeOffset? LastUsedAt { get; init; }

    public required bool Revoked { get; init; }

    internal static ApiKeyResponse From(KeycloakApiKey key) =>
        new()
        {
            Id = key.Id,
            Name = key.Name,
            Mode = ModeOf(key),
            ActsForUserId = key.ActsForUserId,
            Scopes = key.Scopes,
            CreatedAt = key.CreatedAt,
            CreatedBy = key.CreatedBy,
            ExpiresAt = key.ExpiresAt,
            LastUsedAt = key.LastUsedAt,
            Revoked = key.Revoked
        };

    internal static ApiKeyMode ModeOf(KeycloakApiKey key) =>
        key.ActsForUserId is null ? ApiKeyMode.Platform : ApiKeyMode.User;
}
