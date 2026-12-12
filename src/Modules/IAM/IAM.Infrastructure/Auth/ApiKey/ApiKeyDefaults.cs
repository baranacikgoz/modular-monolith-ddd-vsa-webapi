using System.Security.Claims;

namespace IAM.Infrastructure.Auth.ApiKey;

internal static class ApiKeyDefaults
{
    public const string Scheme = "ApiKey";
    public const string HeaderName = "X-Api-Key";

    /// <summary>Default scheme: forwards a request to <see cref="Scheme" /> or to JwtBearer, by its credential.</summary>
    public const string SelectorScheme = "BearerOrApiKey";

    /// <summary>Claim type carrying each scope the key may use. Only the ApiKey scheme issues it.</summary>
    public const string ScopeClaimType = "api_key_scope";

    /// <summary>
    ///     True for a principal the ApiKey scheme issued. Decided by the identity's authentication type, which a
    ///     JWT cannot choose, never by a claim a token could carry.
    /// </summary>
    public static bool IsApiKeyPrincipal(ClaimsPrincipal user)
    {
        return user.Identities.Any(identity =>
            identity.IsAuthenticated && string.Equals(identity.AuthenticationType, Scheme, StringComparison.Ordinal));
    }
}
