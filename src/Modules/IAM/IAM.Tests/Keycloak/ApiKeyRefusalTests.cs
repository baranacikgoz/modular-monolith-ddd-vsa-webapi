using System.Net;
using System.Text;
using Common.Application.Options;
using Common.Domain.StronglyTypedIds;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using IAM.Infrastructure.Auth.ApiKeys;
using IAM.Infrastructure.Keycloak;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;
using ZiggyCreatures.Caching.Fusion;

namespace IAM.Tests.Keycloak;

/// <summary>An answer of Keycloak that ends the creation of an API key is not an outage: asking again later changes nothing.</summary>
public sealed class ApiKeyRefusalTests : IDisposable
{
    private readonly FusionCache _cache = new(new FusionCacheOptions());
    private readonly AnsweringKeycloak _keycloak = new();
    private readonly HttpClient _http;

    public ApiKeyRefusalTests()
    {
        _http = new HttpClient(_keycloak) { BaseAddress = new Uri("https://keycloak.test/") };
    }

    public void Dispose()
    {
        _http.Dispose();
        _keycloak.Dispose();
        _cache.Dispose();
    }

    [Fact]
    public async Task Create_TheRealmHasNoResourceClient_IsAFaultOfTheSetup()
    {
        _keycloak.KnowsTheResourceClient = false;

        var failure = await Assert.ThrowsAsync<InvalidOperationException>(CreateKeyAsync);

        Assert.Contains("backend-api", failure.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.NotFound)]
    public async Task Create_TheServiceAccountsNameIsRefused_KeepsTheStatusAndDeletesTheHalfMadeKey(HttpStatusCode refusal)
    {
        _keycloak.AnswerToTheName = refusal;

        var failure = await Assert.ThrowsAsync<HttpRequestException>(CreateKeyAsync);

        Assert.Equal(refusal, failure.StatusCode);
        Assert.True(_keycloak.KeyIsDeleted);
    }

    private Task<CreatedKeycloakApiKey> CreateKeyAsync()
    {
        var client = new KeycloakAdminClient(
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

        return new OutageReportingKeycloakApiKeyStore(client).CreateAsync(
            new NewKeycloakApiKey("Accounting", [], ActsForUserId: null, ExpiresAt: null, new ApplicationUserId(TestIds.Next())),
            TestContext.Current.CancellationToken);
    }

    private sealed class FixedTokenProvider : IServiceAccountTokenProvider
    {
        public Task<string> GetAccessTokenAsync(bool forceRefresh, CancellationToken cancellationToken) => Task.FromResult("token");
    }

    /// <summary>The few answers of the Admin REST API that the creation of a key without scopes reads.</summary>
    private sealed class AnsweringKeycloak : HttpMessageHandler
    {
        private const string ServiceAccount = "0199a5b2-0000-7000-8000-000000000001";

        public bool KnowsTheResourceClient { get; set; } = true;

        public HttpStatusCode AnswerToTheName { get; set; } = HttpStatusCode.NoContent;

        public bool KeyIsDeleted { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(Answer(request.Method, request.RequestUri!));

        private HttpResponseMessage Answer(HttpMethod method, Uri uri)
        {
            var path = uri.AbsolutePath;
            if (method == HttpMethod.Get && path.EndsWith("/clients", StringComparison.Ordinal))
            {
                if (!uri.Query.EndsWith("=backend-api", StringComparison.Ordinal))
                {
                    return Json("""[{"id":"key","clientId":"any","enabled":true}]""");
                }

                return Json(KnowsTheResourceClient ? """[{"id":"resource","clientId":"backend-api","enabled":true}]""" : "[]");
            }

            if (method == HttpMethod.Post && path.EndsWith("/clients", StringComparison.Ordinal))
            {
                return new HttpResponseMessage(HttpStatusCode.Created);
            }

            if (method == HttpMethod.Delete && path.EndsWith("/clients/key", StringComparison.Ordinal))
            {
                KeyIsDeleted = true;
                return new HttpResponseMessage(HttpStatusCode.NoContent);
            }

            if (path.EndsWith("/clients/resource/roles", StringComparison.Ordinal))
            {
                return Json("[]");
            }

            if (path.EndsWith("/service-account-user", StringComparison.Ordinal))
            {
                return Json($$"""{"id":"{{ServiceAccount}}"}""");
            }

            if (path.EndsWith($"/users/{ServiceAccount}", StringComparison.Ordinal))
            {
                return method == HttpMethod.Get
                    ? Json($$"""{"id":"{{ServiceAccount}}","username":"service-account-key"}""")
                    : new HttpResponseMessage(AnswerToTheName);
            }

            throw new InvalidOperationException($"The stand-in has no answer to {method} {uri}.");
        }

        private static HttpResponseMessage Json(string body) =>
            new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
    }
}
