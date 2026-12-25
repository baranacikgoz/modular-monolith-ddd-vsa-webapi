using System.Net;
using System.Text;
using System.Text.Json;
using Common.Domain.StronglyTypedIds;
using Common.Infrastructure.Resiliency;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using IAM.Infrastructure.Keycloak;
using Xunit;

namespace IAM.Tests.Keycloak;

/// <summary>
///     A creation of an API key that fails half way: no key stays behind, and an answer of Keycloak that ends it is not an
///     outage, because asking again later changes nothing.
/// </summary>
public sealed class ApiKeyCreationTests : IDisposable
{
    private readonly CancellationTokenSource _caller = new();
    private readonly AnsweringKeycloak _keycloak = new();
    private readonly StandInAdminClient _admin;

    public ApiKeyCreationTests()
    {
        _admin = new StandInAdminClient(_keycloak);
    }

    public void Dispose()
    {
        _admin.Dispose();
        _keycloak.Dispose();
        _caller.Dispose();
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

    // A creation that is cut off can still be finished by Keycloak after the delete found nothing.
    [Fact]
    public async Task Create_TheCallerLeavesDuringTheCreation_FinishesItAndDeletesTheKey()
    {
        _keycloak.OnCreation = _caller.Cancel;

        await Assert.ThrowsAnyAsync<OperationCanceledException>(CreateKeyAsync);

        Assert.True(_keycloak.HasStoredAKey);
        Assert.Empty(_keycloak.Keys);
    }

    private Task<CreatedKeycloakApiKey> CreateKeyAsync() =>
        new OutageReportingKeycloakApiKeyStore(_admin.Client).CreateAsync(
            new NewKeycloakApiKey("Accounting", [], ActsForUserId: null, ExpiresAt: null, new ApplicationUserId(TestIds.Next())),
            _caller.Token);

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

        public Action? OnCreation { get; set; }

        public HashSet<string> Keys { get; } = new(StringComparer.Ordinal);

        public bool HasStoredAKey => _answersSinceTheCreation >= 0;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            if (request.Method == HttpMethod.Post)
            {
                OnCreation?.Invoke();
            }

            cancellationToken.ThrowIfCancellationRequested();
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
