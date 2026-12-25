using Common.Domain.Outbound;
using Common.Domain.ResultMonad;

namespace IAM.Application.Keycloak;

/// <summary>
///     Keycloak token endpoint. What a caller can act on comes back as a <see cref="Result" /> error: wrong credentials,
///     and an outage as <c>IdentityProviderUnavailable</c>. A request that Keycloak refuses for another reason means that
///     the realm or a setting is wrong, and throws an <see cref="HttpRequestException" />.
/// </summary>
[Outbound(OutboundKind.Calls)]
public interface IKeycloakTokenClient
{
    /// <summary>
    ///     Issues tokens for <paramref name="username" /> through the trusted-login client, whose direct grant flow has no
    ///     credential step. Call only after this API verified a one-time code for that user.
    /// </summary>
    Task<Result<KeycloakTokens>> TrustedLoginAsync(string username, CancellationToken cancellationToken);

    /// <summary>Email (or username) + password direct grant on the resource client.</summary>
    Task<Result<KeycloakTokens>> PasswordLoginAsync(string username, string password, CancellationToken cancellationToken);

    /// <summary>Rotates a refresh token. The issuing client is derived from the token's <c>azp</c> claim.</summary>
    Task<Result<KeycloakTokens>> RefreshAsync(string refreshToken, CancellationToken cancellationToken);

    /// <summary>
    ///     The access token of a client's own service account, which is how an API key signs in. A wrong secret or a
    ///     disabled client is <c>InvalidCredentials</c>.
    /// </summary>
    Task<Result<string>> ClientCredentialsAsync(string clientId, string clientSecret, CancellationToken cancellationToken);
}
