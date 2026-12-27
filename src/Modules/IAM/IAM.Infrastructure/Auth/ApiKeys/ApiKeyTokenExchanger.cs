using Common.Application.Auth;
using Common.Application.Options;
using Common.Domain.ResultMonad;
using Common.Domain.StronglyTypedIds;
using IAM.Application.Keycloak;
using IAM.Domain.Errors;
using IAM.Infrastructure.Keycloak;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;

namespace IAM.Infrastructure.Auth.ApiKeys;

public enum ApiKeyExchangeStatus
{
    Exchanged,
    Rejected,
    Throttled,
    Unavailable,

    /// <summary>Keycloak refused what this API asked of it: the realm or a setting is wrong, not the key.</summary>
    Faulted
}

public readonly record struct ApiKeyExchange(ApiKeyExchangeStatus Status, string? AccessToken = null);

/// <summary>
///     Turns an API key into the access token of the key's Keycloak client. The token is kept in this process only, for
///     <see cref="KeycloakOptions.ApiKeyTokenCacheSeconds" /> at most, so a revoked or changed key is re-read within that
///     window; the instance that handled the change forgets it at once (<see cref="ApiKeyTokenCache.Forget" />). Failed
///     attempts are limited per IP address before Keycloak is asked, because authentication runs ahead of the rate limiter.
/// </summary>
public sealed partial class ApiKeyTokenExchanger : IDisposable
{
    private readonly ApiKeyTokenCache _tokens;
    private readonly PartitionedRateLimiter<string> _failures;
    private readonly IOptions<KeycloakOptions> _keycloakOptions;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<ApiKeyTokenExchanger> _logger;

    public ApiKeyTokenExchanger(ApiKeyTokenCache tokens, IOptions<KeycloakOptions> keycloakOptions,
        TimeProvider timeProvider, ILogger<ApiKeyTokenExchanger> logger)
    {
        _tokens = tokens;
        _keycloakOptions = keycloakOptions;
        _timeProvider = timeProvider;
        _logger = logger;
        _failures = PartitionedRateLimiter.Create<string, string>(address => RateLimitPartition.GetFixedWindowLimiter(
            address,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = keycloakOptions.Value.ApiKeyFailedAttemptsPerMinute,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
    }

    /// <summary>
    ///     A failure of Keycloak comes back as a status and never as an exception: this runs inside the authentication
    ///     handler, which answers every exception as if the key were wrong.
    /// </summary>
    public async Task<ApiKeyExchange> ExchangeAsync(
        string key, string clientAddress, IServiceProvider requestServices, CancellationToken cancellationToken)
    {
        try
        {
            return await AskKeycloakAsync(key, clientAddress, requestServices, cancellationToken);
        }
        catch (Exception ex) when (KeycloakFailure.IsOutage(ex, cancellationToken))
        {
            LogKeycloakDidNotAnswer(_logger, ex);
            return new ApiKeyExchange(ApiKeyExchangeStatus.Unavailable);
        }
        catch (Exception ex) when (KeycloakFailure.IsFailedCall(ex, cancellationToken))
        {
            LogKeycloakRefused(_logger, ex);
            return new ApiKeyExchange(ApiKeyExchangeStatus.Faulted);
        }
    }

    private async Task<ApiKeyExchange> AskKeycloakAsync(
        string key, string clientAddress, IServiceProvider requestServices, CancellationToken cancellationToken)
    {
        var options = _keycloakOptions.Value;
        if (!ApiKeyFormat.TryParse(key, options.ApiKeyPrefix, out var keyId, out var secret))
        {
            return Reject(clientAddress);
        }

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(key));
        var now = _timeProvider.GetUtcNow();
        if (_tokens.TryGet(keyId, out var cached) && cached.Until > now
            && CryptographicOperations.FixedTimeEquals(cached.KeyHash, hash))
        {
            return new ApiKeyExchange(ApiKeyExchangeStatus.Exchanged, cached.AccessToken);
        }

        if (_failures.GetStatistics(clientAddress) is { CurrentAvailablePermits: 0 })
        {
            return new ApiKeyExchange(ApiKeyExchangeStatus.Throttled);
        }

        var tokenClient = requestServices.GetRequiredService<IKeycloakTokenClient>();
        var granted = await tokenClient.ClientCredentialsAsync(
            ApiKeyClients.ClientIdPrefix + keyId, secret, cancellationToken);
        return await granted.Match(
            onSuccess: accessToken => AcceptAsync(keyId, hash, accessToken, now, requestServices, cancellationToken),
            onFailure: error => Task.FromResult(error.Key == IdentityErrors.InvalidCredentials.Key
                ? Reject(clientAddress)
                : new ApiKeyExchange(ApiKeyExchangeStatus.Unavailable)));
    }

    /// <summary>Keycloak knows the key. It is still refused once it ran out or the account it acts for may not be used.</summary>
    private async Task<ApiKeyExchange> AcceptAsync(
        string keyId, byte[] keyHash, string accessToken, DateTimeOffset now, IServiceProvider requestServices,
        CancellationToken cancellationToken)
    {
        var options = _keycloakOptions.Value;
        var token = new JsonWebToken(accessToken);

        var until = Earliest(now.AddSeconds(options.ApiKeyTokenCacheSeconds), new DateTimeOffset(token.ValidTo, TimeSpan.Zero));
        if (token.TryGetClaim(JwtClaimNames.ApiKeyExpiresAt, out var expiryClaim)
            && long.TryParse(expiryClaim.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var expiresAtUnix))
        {
            var expiresAt = DateTimeOffset.FromUnixTimeSeconds(expiresAtUnix);
            if (expiresAt <= now)
            {
                return new ApiKeyExchange(ApiKeyExchangeStatus.Rejected);
            }

            until = Earliest(until, expiresAt);
        }

        if (token.TryGetClaim(JwtClaimNames.ApiKeyActsFor, out var actsFor)
            && !await IsUsableUserAsync(actsFor.Value, requestServices, cancellationToken))
        {
            return new ApiKeyExchange(ApiKeyExchangeStatus.Rejected);
        }

        _tokens.Set(keyId, new CachedApiKeyToken(keyHash, accessToken, until));
        return new ApiKeyExchange(ApiKeyExchangeStatus.Exchanged, accessToken);
    }

    public void Dispose() => _failures.Dispose();

    private ApiKeyExchange Reject(string clientAddress)
    {
        using var lease = _failures.AttemptAcquire(clientAddress);
        LogRejected(_logger, clientAddress);
        return new ApiKeyExchange(ApiKeyExchangeStatus.Rejected);
    }

    /// <summary>A key must not outlive the account it acts for.</summary>
    private static async Task<bool> IsUsableUserAsync(
        string userId, IServiceProvider requestServices, CancellationToken cancellationToken)
    {
        if (!ApplicationUserId.TryParse(userId, out var id))
        {
            return false;
        }

        var user = await requestServices.GetRequiredService<IKeycloakAdminClient>().GetUserAsync(id, cancellationToken);
        return user.Match(onSuccess: account => account.Enabled, onFailure: _ => false);
    }

    private static DateTimeOffset Earliest(DateTimeOffset first, DateTimeOffset second) => first < second ? first : second;

    [LoggerMessage(Level = LogLevel.Warning, Message = "Rejected an API key from {ClientAddress}.")]
    private static partial void LogRejected(ILogger logger, string clientAddress);

    [LoggerMessage(Level = LogLevel.Error, Message = "Keycloak did not answer while an API key was checked.")]
    private static partial void LogKeycloakDidNotAnswer(ILogger logger, Exception exception);

    [LoggerMessage(Level = LogLevel.Error,
        Message = "Keycloak refused a call this API made to check an API key; the realm or a setting is wrong, not the key.")]
    private static partial void LogKeycloakRefused(ILogger logger, Exception exception);
}
