using Common.Domain.Outbound;
using Common.Domain.ResultMonad;
using Common.Domain.StronglyTypedIds;
using IAM.Domain.ApiKeys;

namespace IAM.Application.Keycloak;

/// <summary>
///     API keys as Keycloak holds them: one client per key, its scopes the client roles of the resource client assigned to
///     the key's service account. Nothing about a key is stored anywhere else.
/// </summary>
[Outbound(OutboundKind.Calls)]
public interface IKeycloakApiKeyStore
{
    /// <summary>The scopes a key may hold: the client roles of the resource client that name a mode.</summary>
    Task<IReadOnlyList<ApiKeyScope>> ListScopesAsync(CancellationToken cancellationToken);

    /// <summary>One page of the keys, newest first, revoked ones included.</summary>
    Task<KeycloakApiKeyPage> ListAsync(int skip, int take, CancellationToken cancellationToken);

    Task<Result<KeycloakApiKey>> GetAsync(string keyId, CancellationToken cancellationToken);

    Task<CreatedKeycloakApiKey> CreateAsync(NewKeycloakApiKey key, CancellationToken cancellationToken);

    /// <summary>Replaces the name, the scopes and the expiry. A revoked key is refused.</summary>
    Task<Result> UpdateAsync(string keyId, UpdateKeycloakApiKey update, CancellationToken cancellationToken);

    /// <summary>Issues a new secret and returns the new key text. The old one stops working. A revoked key is refused.</summary>
    Task<Result<string>> RotateSecretAsync(string keyId, CancellationToken cancellationToken);

    /// <summary>Disables the key. It stays listed, so what it wrote still shows its name. Repeating it changes nothing.</summary>
    Task<Result> RevokeAsync(string keyId, CancellationToken cancellationToken);
}

public sealed record ApiKeyScope(string Name, ApiKeyMode Mode, string Description);

public sealed record NewKeycloakApiKey(
    string Name,
    IReadOnlyCollection<string> Scopes,
    ApplicationUserId? ActsForUserId,
    DateTimeOffset? ExpiresAt,
    ApplicationUserId CreatedBy);

public sealed record UpdateKeycloakApiKey(string Name, IReadOnlyCollection<string> Scopes, DateTimeOffset? ExpiresAt);

/// <summary><paramref name="Key" /> is the whole key text. It cannot be read again through this API.</summary>
public sealed record CreatedKeycloakApiKey(string Id, string Key);

/// <summary>
///     <paramref name="LastUsedAt" /> is the key's latest token exchange Keycloak still remembers, so it is null for a key
///     that was never used or not within the realm's event retention.
/// </summary>
public sealed record KeycloakApiKey(
    string Id,
    string Name,
    bool Revoked,
    ApplicationUserId? ActsForUserId,
    DateTimeOffset? ExpiresAt,
    DateTimeOffset CreatedAt,
    ApplicationUserId CreatedBy,
    IReadOnlyList<string> Scopes,
    DateTimeOffset? LastUsedAt);

public sealed record KeycloakApiKeyPage(IReadOnlyList<KeycloakApiKey> Keys, int TotalCount);
