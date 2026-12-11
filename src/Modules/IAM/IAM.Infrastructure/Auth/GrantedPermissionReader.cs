using System.Globalization;
using System.Security.Claims;
using Common.Application.Auth;
using Common.Application.Caching;
using Common.Application.Options;
using Common.Domain.StronglyTypedIds;
using IAM.Application.Keycloak;
using Microsoft.Extensions.Options;
using ZiggyCreatures.Caching.Fusion;

namespace IAM.Infrastructure.Auth;

/// <summary>
///     The one source of what an access token may do: every <c>resource#scope</c> permission Keycloak grants it
///     (<c>response_mode=permissions</c>, one round trip instead of one per protected endpoint), fetched once per token
///     jti and cached for at most the token's remaining lifetime. The authorization handler decides from it and
///     <c>GET users/me</c> reports it, so a caller is never told something the API would answer differently. Entries are
///     tagged with the session and the user so <see cref="IKeycloakAdminClient" /> can purge them when either is revoked.
///     A transport failure propagates, so an unreachable Keycloak fails closed instead of serving a stale set.
/// </summary>
public sealed class GrantedPermissionReader(
    IKeycloakPermissionClient permissionClient,
    IFusionCache cache,
    IOptions<KeycloakOptions> keycloakOptionsProvider,
    TimeProvider timeProvider)
{
    /// <summary>
    ///     The token's cached set, or <c>null</c> when the token has no key to cache under (no <c>jti</c>) or has no
    ///     lifetime left.
    /// </summary>
    public async Task<GrantedPermissionSet?> ReadCachedAsync(ClaimsPrincipal user, string accessToken,
        CancellationToken cancellationToken)
    {
        var duration = RemainingCacheDuration(user);
        var jti = user.FindFirstValue(JwtClaimNames.Jti);

        if (jti is null || duration <= TimeSpan.Zero)
        {
            return null;
        }

        var fromCache = true;
        var policyNames = await cache.GetOrSetAsync(
            CacheKeys.For.AuthorizationPermissions(jti),
            async ct =>
            {
                fromCache = false;
                return await FetchAsync(accessToken, ct);
            },
            // IsFailSafeEnabled = false: a Keycloak outage must surface as an error, not as a stale decision
            // served for up to FailSafeMaxDuration.
            new FusionCacheEntryOptions { Duration = duration, IsFailSafeEnabled = false },
            RevocationTags(user),
            cancellationToken);

        return new GrantedPermissionSet(policyNames, fromCache);
    }

    /// <summary>The token's cached set, or a fresh one for a token that cannot be cached.</summary>
    public async Task<IReadOnlyList<string>> ListAsync(ClaimsPrincipal user, string accessToken, CancellationToken cancellationToken)
    {
        var cached = await ReadCachedAsync(user, accessToken, cancellationToken);

        return cached?.PolicyNames ?? await FetchAsync(accessToken, cancellationToken);
    }

    /// <summary>
    ///     Flattens Keycloak's granted (resource, scopes) pairs to the policy-name shape
    ///     (<c>{resource}#{scope}</c>) so the set is compared with the same string the endpoint requires.
    ///     A sorted array, not a set: it round-trips through the distributed cache serializer unchanged.
    /// </summary>
    private async Task<string[]> FetchAsync(string accessToken, CancellationToken cancellationToken)
    {
        var permissions = await permissionClient.ListPermissionsAsync(accessToken, cancellationToken);

        return permissions
            .SelectMany(p => p.Scopes.Select(scope => KeycloakPermission.PolicyName(p.Resource, scope)))
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray();
    }

    /// <summary>Session tag is absent for service accounts (no <c>sid</c>); they are only purged per user.</summary>
    private static List<string> RevocationTags(ClaimsPrincipal user)
    {
        var tags = new List<string>(2);

        if (DefaultIdType.TryParse(user.FindFirstValue(JwtClaimNames.Subject), out var subject))
        {
            tags.Add(CacheKeys.For.AuthorizationDecisionUserTag(new ApplicationUserId(subject)));
        }

        if (user.FindFirstValue(JwtClaimNames.SessionId) is { Length: > 0 } sessionId)
        {
            tags.Add(CacheKeys.For.AuthorizationDecisionSessionTag(sessionId));
        }

        return tags;
    }

    private TimeSpan RemainingCacheDuration(ClaimsPrincipal user)
    {
        var maxDuration = TimeSpan.FromSeconds(keycloakOptionsProvider.Value.DecisionCacheMaxDurationSeconds);

        var expiration = user.FindFirstValue(JwtClaimNames.Expiration);
        if (!long.TryParse(expiration, NumberStyles.Integer, CultureInfo.InvariantCulture, out var expiresAtUnix))
        {
            return TimeSpan.Zero;
        }

        var remaining = DateTimeOffset.FromUnixTimeSeconds(expiresAtUnix) - timeProvider.GetUtcNow();
        return remaining < maxDuration ? remaining : maxDuration;
    }
}

public sealed record GrantedPermissionSet(IReadOnlyList<string> PolicyNames, bool FromCache);
