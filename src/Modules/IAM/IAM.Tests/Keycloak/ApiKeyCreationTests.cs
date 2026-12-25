using System.Net;
using System.Text;
using System.Text.Json;
using Common.Application.Options;
using Common.Domain.StronglyTypedIds;
using Common.Infrastructure.Resiliency;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using IAM.Infrastructure.Auth.ApiKeys;
using IAM.Infrastructure.Keycloak;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;
using ZiggyCreatures.Caching.Fusion;

namespace IAM.Tests.Keycloak;

/// <summary>
///     A creation of an API key that fails half way: no key stays behind, and an answer of Keycloak that ends it is not an
///     outage, because asking again later changes nothing.
/// </summary>
public sealed class ApiKeyCreationTests : IDisposable
{
    private readonly FusionCache _cache = new(new FusionCacheOptions());
    private readonly AnsweringKeycloak _keycloak = new();
    private readonly HttpClient _http;

    public ApiKeyCreationTests()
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
        Assert.Empty(_keycloak.Keys);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public async Task Create_NoAnswerFromTheCreationOn_LeavesNoKeyBehind(int answersAfterTheCreation)
    {
        _keycloak.SilentAfter = answersAfterTheCreation;

        await Assert.ThrowsAsync<DependencyOutageException>(CreateKeyAsync);

        Assert.True(_keycloak.HasStoredAKey);
        Assert.Empty(_keycloak.Keys);
    }

    [Fact]
    public async Task Create_TheHalfMadeKeyCannotBeDeleted_LetsTheFirstFailureOut()
    {
        _keycloak.AnswerToTheName = HttpStatusCode.BadRequest;
        _keycloak.AnswerToTheDelete = HttpStatusCode.ServiceUnavailable;

        var failure = await Assert.ThrowsAsync<HttpRequestException>(CreateKeyAsync);

        Assert.Equal(HttpStatusCode.BadRequest, failure.StatusCode);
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

    /// <summary>
    ///     The few answers of the Admin REST API that the creation of a key without scopes reads. Like Keycloak it takes the id
    ///     that a new client brings, and gives one to a client that brings none.
    /// </summary>
    private sealed class AnsweringKeycloak : HttpMessageHandler
    {
        private const string ServiceAccount = "0199a5b2-0000-7000-8000-000000000001";
        private int _answersSinceTheCreation = -1;

        public bool KnowsTheResourceClient { get; set; } = true;

        public HttpStatusCode AnswerToTheName { get; set; } = HttpStatusCode.NoContent;

        public HttpStatusCode AnswerToTheDelete { get; set; } = HttpStatusCode.NoContent;

        /// <summary>One answer is lost: that of the creation itself (0) or that of a later call.</summary>
        public int? SilentAfter { get; set; }

        public HashSet<string> Keys { get; } = new(StringComparer.Ordinal);

        public bool HasStoredAKey => _answersSinceTheCreation >= 0;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            var answer = Answer(request.Method, request.RequestUri!, body);
            if (HasStoredAKey && _answersSinceTheCreation++ == SilentAfter)
            {
                answer.Dispose();
                throw PipelineRejections.Named(nameof(Polly.Timeout.TimeoutRejectedException));
            }

            return answer;
        }

        private HttpResponseMessage Answer(HttpMethod method, Uri uri, string? body)
        {
            var path = uri.AbsolutePath;
            var lastSegment = uri.Segments[^1];
            if (method == HttpMethod.Get && lastSegment == "clients")
            {
                if (!uri.Query.EndsWith("=backend-api", StringComparison.Ordinal))
                {
                    return Json("[" + string.Join(",", Keys.Select(id => $$"""{"id":"{{id}}","clientId":"any","enabled":true}""")) + "]");
                }

                return Json(KnowsTheResourceClient ? """[{"id":"resource","clientId":"backend-api","enabled":true}]""" : "[]");
            }

            if (method == HttpMethod.Post && lastSegment == "clients")
            {
                using var client = JsonDocument.Parse(body!);
                Keys.Add(client.RootElement.GetProperty("id").GetString() ?? "given-by-keycloak");
                _answersSinceTheCreation = 0;
                return new HttpResponseMessage(HttpStatusCode.Created);
            }

            if (method == HttpMethod.Delete && path.Contains("/clients/", StringComparison.Ordinal))
            {
                if (AnswerToTheDelete == HttpStatusCode.NoContent && !Keys.Remove(lastSegment))
                {
                    return new HttpResponseMessage(HttpStatusCode.NotFound);
                }

                return new HttpResponseMessage(AnswerToTheDelete);
            }

            if (path.EndsWith("/clients/resource/roles", StringComparison.Ordinal))
            {
                return Json("[]");
            }

            if (lastSegment == "service-account-user")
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
