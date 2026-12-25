using Common.Application.Options;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using IAM.Infrastructure.Auth.ApiKeys;
using IAM.Infrastructure.Keycloak;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using ZiggyCreatures.Caching.Fusion;

namespace IAM.Tests.Keycloak;

/// <summary>The real client of the Admin REST API, talking to a stand-in for Keycloak instead of a container.</summary>
internal sealed class StandInAdminClient : IDisposable
{
    private readonly FusionCache _cache = new(new FusionCacheOptions());
    private readonly HttpClient _http;

    public StandInAdminClient(HttpMessageHandler keycloak)
    {
        _http = new HttpClient(keycloak, disposeHandler: false) { BaseAddress = new Uri("https://keycloak.test/") };
        Client = new KeycloakAdminClient(
            _http,
            new FixedTokenProvider(),
            Options.Create(new KeycloakOptions
            {
                BaseUrl = "https://keycloak.test",
                Realm = "modular-monolith",
                ResourceClientId = "backend-api",
                ResourceClientSecret = "secret",
                TrustedLoginClientId = "backend-trusted-login",
                TrustedLoginClientSecret = "secret",
                RequireHttpsMetadata = false,
                DecisionCacheMaxDurationSeconds = 300,
                ServiceAccountTokenRefreshSkewSeconds = 30,
                AttemptTimeoutSeconds = 5,
                TotalRequestTimeoutSeconds = 15,
                UserLookupConcurrency = 8,
                UserDisplayCacheDurationSeconds = 300,
                UserDisplayCacheDistributedDurationSeconds = 86400,
                UserDisplayNegativeCacheDurationSeconds = 300,
                RoleGraphCacheSeconds = 60,
                ApiKeyPrefix = "ak",
                ApiKeyTokenCacheSeconds = 60,
                ApiKeyFailedAttemptsPerMinute = 10
            }),
            Options.Create(new IdentitySchemeOptions { Scheme = IdentityScheme.PhoneNumber }),
            _cache,
            new ApiKeyTokenCache(),
            new TestClock(),
            NullLogger<KeycloakAdminClient>.Instance);
    }

    public KeycloakAdminClient Client { get; }

    public void Dispose()
    {
        _http.Dispose();
        _cache.Dispose();
    }

    private sealed class FixedTokenProvider : IServiceAccountTokenProvider
    {
        public Task<string> GetAccessTokenAsync(bool forceRefresh, CancellationToken cancellationToken) => Task.FromResult("token");
    }
}
