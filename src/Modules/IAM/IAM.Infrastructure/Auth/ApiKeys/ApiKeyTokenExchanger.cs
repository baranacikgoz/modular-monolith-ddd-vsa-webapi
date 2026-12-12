using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.RateLimiting;
using Common.Application.Auth;
using Common.Application.Options;
using Common.Domain.StronglyTypedIds;
using IAM.Application.Keycloak;
using IAM.Domain.Errors;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace IAM.Infrastructure.Auth.ApiKeys;

public enum ApiKeyExchangeStatus
{
    Exchanged,
    Rejected,
    Throttled,
    Unavailable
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

    public async Task<ApiKeyExchange> ExchangeAsync(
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
        if (granted.IsFailure)
        {
            return granted.Error!.Key == IdentityErrors.InvalidCredentials.Key
                ? Reject(clientAddress)
                : new ApiKeyExchange(ApiKeyExchangeStatus.Unavailable);
        }

        var accessToken = granted.Value!;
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

        if (token.TryGetClaim(JwtClaimNames.ApiKeyActsFor, out var actsFor))
        {
            var usable = await IsUsableUserAsync(actsFor.Value, requestServices, cancellationToken);
            if (usable is null)
            {
                return new ApiKeyExchange(ApiKeyExchangeStatus.Unavailable);
            }

            if (!usable.Value)
            {
                return new ApiKeyExchange(ApiKeyExchangeStatus.Rejected);
            }
        }

        _tokens.Set(keyId, new CachedApiKeyToken(hash, accessToken, until));
        return new ApiKeyExchange(ApiKeyExchangeStatus.Exchanged, accessToken);
    }

    public void Dispose() => _failures.Dispose();

    private ApiKeyExchange Reject(string clientAddress)
    {
        using var lease = _failures.AttemptAcquire(clientAddress);
        LogRejected(_logger, clientAddress);
        return new ApiKeyExchange(ApiKeyExchangeStatus.Rejected);
    }

    /// <summary>A key must not outlive the account it acts for. Null when the identity provider cannot say.</summary>
    private async Task<bool?> IsUsableUserAsync(
        string userId, IServiceProvider requestServices, CancellationToken cancellationToken)
    {
        if (!ApplicationUserId.TryParse(userId, out var id))
        {
            return false;
        }

        try
        {
            var user = await requestServices.GetRequiredService<IKeycloakAdminClient>().GetUserAsync(id, cancellationToken);
            return !user.IsFailure && user.Value!.Enabled;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException
                                       or BrokenCircuitException or TimeoutRejectedException)
        {
            LogUserCheckFailed(_logger, ex);
            return null;
        }
    }

    private static DateTimeOffset Earliest(DateTimeOffset first, DateTimeOffset second) => first < second ? first : second;

    [LoggerMessage(Level = LogLevel.Warning, Message = "Rejected an API key from {ClientAddress}.")]
    private static partial void LogRejected(ILogger logger, string clientAddress);

    [LoggerMessage(Level = LogLevel.Error, Message = "Could not check the user an API key acts for.")]
    private static partial void LogUserCheckFailed(ILogger logger, Exception exception);
}
