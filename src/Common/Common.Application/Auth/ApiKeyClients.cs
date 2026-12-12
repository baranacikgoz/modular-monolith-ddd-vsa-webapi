using System.Security.Claims;

namespace Common.Application.Auth;

/// <summary>
///     An API key is a Keycloak client of its own whose id starts with <see cref="ClientIdPrefix" />. The API exchanges the
///     key for that client's token, so everything behind authentication sees an ordinary access token. What tells the two
///     apart is the token's <c>azp</c>, which Keycloak sets and a caller cannot choose.
/// </summary>
public static class ApiKeyClients
{
    public const string ClientIdPrefix = "apikey-";

    /// <summary>The key id of a principal that signed in with an API key, otherwise null.</summary>
    public static string? ApiKeyId(this ClaimsPrincipal user)
    {
        var clientId = user.FindFirstValue(JwtClaimNames.AuthorizedParty);
        return clientId?.StartsWith(ClientIdPrefix, StringComparison.Ordinal) == true
            ? clientId[ClientIdPrefix.Length..]
            : null;
    }

    /// <summary>
    ///     The user an API key acts for, otherwise null. Read only from a key's own token: the same claim on any other token
    ///     is ignored.
    /// </summary>
    public static string? ApiKeyActsFor(this ClaimsPrincipal user) =>
        user.ApiKeyId() is null ? null : user.FindFirstValue(JwtClaimNames.ApiKeyActsFor);
}
