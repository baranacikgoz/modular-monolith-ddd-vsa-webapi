using System.Net;
using System.Text;
using Common.Application.Auth;
using Common.Application.Options;
using Common.Domain.StronglyTypedIds;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.Notifications;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using IAM.Domain.Errors;
using IAM.Endpoints.Tokens;
using IAM.Infrastructure.Keycloak;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace IAM.Tests.Keycloak;

/// <summary>What a call answers when Keycloak cannot be asked: an error result, and never less than what already succeeded.</summary>
public sealed class KeycloakOutageTests
{
    private readonly IKeycloakAdminClient _adminClient = Substitute.For<IKeycloakAdminClient>();

    [Theory]
    [MemberData(nameof(PipelineRejections.Names), MemberType = typeof(PipelineRejections))]
    public async Task TrustedLogin_ThePipelineGivesUp_ReturnsIdentityProviderUnavailable(string thrown)
    {
        using var keycloak = new StubKeycloak(() => throw PipelineRejections.Named(thrown));

        var result = await TokenClient(keycloak).TrustedLoginAsync("+905000000000", TestContext.Current.CancellationToken);

        Assert.Equal(IdentityErrors.IdentityProviderUnavailable, result.Error);
    }

    [Theory]
    [InlineData(HttpStatusCode.RequestTimeout)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task TokenEndpoint_CannotAnswerNow_ReturnsIdentityProviderUnavailable(HttpStatusCode status)
    {
        using var keycloak = new StubKeycloak(() => new HttpResponseMessage(status));
        var client = TokenClient(keycloak);

        var login = await client.TrustedLoginAsync("+905000000000", TestContext.Current.CancellationToken);
        var key = await client.ClientCredentialsAsync("client", "secret", TestContext.Current.CancellationToken);

        Assert.Equal(IdentityErrors.IdentityProviderUnavailable, login.Error);
        Assert.Equal(IdentityErrors.IdentityProviderUnavailable, key.Error);
    }

    [Fact]
    public async Task TokenEndpoint_AnswersWithSomethingUnreadable_ReturnsIdentityProviderUnavailable()
    {
        using var keycloak = new StubKeycloak(() => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("<html>", Encoding.UTF8, "application/json")
        });
        var client = TokenClient(keycloak);

        var login = await client.TrustedLoginAsync("+905000000000", TestContext.Current.CancellationToken);
        var key = await client.ClientCredentialsAsync("client", "secret", TestContext.Current.CancellationToken);

        Assert.Equal(IdentityErrors.IdentityProviderUnavailable, login.Error);
        Assert.Equal(IdentityErrors.IdentityProviderUnavailable, key.Error);
    }

    // The realm or the settings are wrong: nobody is told to try again later.
    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.NotFound)]
    public async Task TokenEndpoint_RefusesTheCallItself_IsNotReportedAsAnOutage(HttpStatusCode status)
    {
        using var keycloak = new StubKeycloak(() => new HttpResponseMessage(status)
        {
            Content = new StringContent("""{ "error": "invalid_request" }""", Encoding.UTF8, "application/json")
        });
        var client = TokenClient(keycloak);

        var login = await Assert.ThrowsAsync<HttpRequestException>(() =>
            client.TrustedLoginAsync("+905000000000", TestContext.Current.CancellationToken));
        var key = await Assert.ThrowsAsync<HttpRequestException>(() =>
            client.ClientCredentialsAsync("client", "secret", TestContext.Current.CancellationToken));

        Assert.Equal(status, login.StatusCode);
        Assert.Equal(status, key.StatusCode);
    }

    [Fact]
    public async Task TrustedLogin_TheCallerCancels_IsNotReportedAsAnOutage()
    {
        using var caller = new CancellationTokenSource();
        await caller.CancelAsync();
        using var keycloak = new StubKeycloak(() => new HttpResponseMessage(HttpStatusCode.OK));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            TokenClient(keycloak).TrustedLoginAsync("+905000000000", caller.Token));
    }

    [Fact]
    public async Task AssignBasicRoleOrRollback_TheCallerHasLeft_StillDeletesTheUser()
    {
        using var caller = new CancellationTokenSource();
        await caller.CancelAsync();
        var userId = new ApplicationUserId(TestIds.Next());
        var deleted = DeletionOf(userId);
        _adminClient.AssignRealmRoleAsync(userId, KeycloakRoles.Basic, Arg.Any<CancellationToken>())
            .Returns(IdentityErrors.IdentityProviderUnavailable);

        var result = await RegistrationCompletion.AssignBasicRoleOrRollbackAsync(
            userId, _adminClient, NullLogger.Instance, caller.Token);

        Assert.Equal(IdentityErrors.IdentityProviderUnavailable, result.Error);
        Assert.True(deleted());
    }

    [Fact]
    public async Task AssignBasicRoleOrRollback_TheCallerLeavesDuringTheRoleCall_DeletesTheUser()
    {
        using var caller = new CancellationTokenSource();
        await caller.CancelAsync();
        var userId = new ApplicationUserId(TestIds.Next());
        var deleted = DeletionOf(userId);
        _adminClient.AssignRealmRoleAsync(userId, KeycloakRoles.Basic, Arg.Any<CancellationToken>())
            .ThrowsAsync(new TaskCanceledException("cancelled"));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => RegistrationCompletion.AssignBasicRoleOrRollbackAsync(
            userId, _adminClient, NullLogger.Instance, caller.Token));

        Assert.True(deleted());
    }

    [Theory]
    [MemberData(nameof(PipelineRejections.Names), MemberType = typeof(PipelineRejections))]
    public async Task AssignBasicRoleOrRollback_TheRoleCallThrows_DeletesTheUserAndLetsTheFailureOut(string thrown)
    {
        var failure = PipelineRejections.Named(thrown);
        var userId = new ApplicationUserId(TestIds.Next());
        var deleted = DeletionOf(userId);
        _adminClient.AssignRealmRoleAsync(userId, KeycloakRoles.Basic, Arg.Any<CancellationToken>()).ThrowsAsync(failure);

        var left = await Assert.ThrowsAnyAsync<Exception>(() => RegistrationCompletion.AssignBasicRoleOrRollbackAsync(
            userId, _adminClient, NullLogger.Instance, TestContext.Current.CancellationToken));

        Assert.Same(failure, left);
        Assert.True(deleted());
    }

    [Fact]
    public async Task AssignBasicRoleOrRollback_TheRoleCallThrowsAndTheRollbackCannotBeSent_LetsTheFirstFailureOut()
    {
        var failure = new HttpRequestException("connection reset");
        var userId = new ApplicationUserId(TestIds.Next());
        _adminClient.AssignRealmRoleAsync(userId, KeycloakRoles.Basic, Arg.Any<CancellationToken>()).ThrowsAsync(failure);
        _adminClient.DeleteUserAsync(userId, Arg.Any<CancellationToken>()).ThrowsAsync(new HttpRequestException("still down"));

        var left = await Assert.ThrowsAsync<HttpRequestException>(() => RegistrationCompletion.AssignBasicRoleOrRollbackAsync(
            userId, _adminClient, NullLogger.Instance, TestContext.Current.CancellationToken));

        Assert.Same(failure, left);
        await _adminClient.Received(1).DeleteUserAsync(userId, Arg.Any<CancellationToken>());
    }

    [Theory]
    [MemberData(nameof(PipelineRejections.Names), MemberType = typeof(PipelineRejections))]
    public async Task ClientCredentials_ThePipelineGivesUp_ReturnsIdentityProviderUnavailable(string thrown)
    {
        using var keycloak = new StubKeycloak(() => throw PipelineRejections.Named(thrown));

        var result = await TokenClient(keycloak).ClientCredentialsAsync("client", "secret", TestContext.Current.CancellationToken);

        Assert.Equal(IdentityErrors.IdentityProviderUnavailable, result.Error);
    }

    [Theory]
    [MemberData(nameof(PipelineRejections.Names), MemberType = typeof(PipelineRejections))]
    public async Task Refresh_AReplayedTokenWhoseSessionCannotBeRevoked_IsStillRefusedAsInvalid(string thrown)
    {
        _adminClient.DeleteSessionAsync("sid-1", Arg.Any<CancellationToken>()).ThrowsAsync(PipelineRejections.Named(thrown));
        using var keycloak = new StubKeycloak(() => new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent(
                """{ "error": "invalid_grant", "error_description": "Stale token" }""", Encoding.UTF8, "application/json")
        });

        var result = await TokenClient(keycloak).RefreshAsync(RefreshToken("sid-1"), TestContext.Current.CancellationToken);

        Assert.Equal(TokenErrors.InvalidRefreshToken, result.Error);
        await _adminClient.Received(1).DeleteSessionAsync("sid-1", Arg.Any<CancellationToken>());
    }

    [Theory]
    [MemberData(nameof(PipelineRejections.Names), MemberType = typeof(PipelineRejections))]
    public async Task AssignBasicRoleOrRollback_TheRollbackCannotBeSent_ReturnsWhyTheRoleWasNotAssigned(string thrown)
    {
        var userId = new ApplicationUserId(TestIds.Next());
        _adminClient.AssignRealmRoleAsync(userId, KeycloakRoles.Basic, Arg.Any<CancellationToken>())
            .Returns(IdentityErrors.IdentityProviderUnavailable);
        _adminClient.DeleteUserAsync(userId, Arg.Any<CancellationToken>()).ThrowsAsync(PipelineRejections.Named(thrown));

        var result = await RegistrationCompletion.AssignBasicRoleOrRollbackAsync(
            userId, _adminClient, NullLogger.Instance, TestContext.Current.CancellationToken);

        Assert.Equal(IdentityErrors.IdentityProviderUnavailable, result.Error);
    }

    // Neither step may end the request, so a refusal is logged like an outage.
    [Fact]
    public async Task AssignBasicRoleOrRollback_TheRollbackIsRefused_ReturnsWhyTheRoleWasNotAssigned()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        _adminClient.AssignRealmRoleAsync(userId, KeycloakRoles.Basic, Arg.Any<CancellationToken>())
            .Returns(IdentityErrors.IdentityProviderUnavailable);
        _adminClient.DeleteUserAsync(userId, Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("refused", inner: null, HttpStatusCode.Forbidden));

        var result = await RegistrationCompletion.AssignBasicRoleOrRollbackAsync(
            userId, _adminClient, NullLogger.Instance, TestContext.Current.CancellationToken);

        Assert.Equal(IdentityErrors.IdentityProviderUnavailable, result.Error);
    }

    [Fact]
    public async Task RevokeSession_KeycloakRefuses_DoesNotThrow()
    {
        _adminClient.DeleteSessionAsync("sid-1", Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("refused", inner: null, HttpStatusCode.Forbidden));

        await SessionRevocation.TryRevokeAsync(_adminClient, "sid-1", "test", NullLogger.Instance);

        await _adminClient.Received(1).DeleteSessionAsync("sid-1", Arg.Any<CancellationToken>());
    }

    [Theory]
    [MemberData(nameof(PipelineRejections.Names), MemberType = typeof(PipelineRejections))]
    public async Task BindDevice_TheSupersededSessionCannotBeRevoked_ReturnsTheTokens(string thrown)
    {
        var now = TestClock.Start;
        var tokens = new KeycloakTokens(
            "access", now.AddMinutes(5), "refresh", now.AddDays(1), new ApplicationUserId(TestIds.Next()), "sid-new");
        var deviceClient = Substitute.For<IInterModuleRequestClient<BindDeviceSessionRequest, BindDeviceSessionResponse>>();
        deviceClient.SendAsync(Arg.Any<BindDeviceSessionRequest>(), Arg.Any<CancellationToken>())
            .Returns(new BindDeviceSessionResponse("sid-old"));
        _adminClient.DeleteSessionAsync("sid-old", Arg.Any<CancellationToken>()).ThrowsAsync(PipelineRejections.Named(thrown));

        var result = await LoginCompletion.BindDeviceAsync(
            tokens, TestIds.Next(), "mobile-app-1", deviceName: null, pushToken: null,
            deviceClient, _adminClient, NullLogger.Instance, TestContext.Current.CancellationToken);

        Assert.Same(tokens, result.Value);
    }

    /// <summary>Keycloak deletes the user unless the call is cancelled. The answer tells whether it did.</summary>
    private Func<bool> DeletionOf(ApplicationUserId userId)
    {
        var deleted = false;
        _adminClient.DeleteUserAsync(userId, Arg.Any<CancellationToken>()).Returns(call =>
        {
            call.Arg<CancellationToken>().ThrowIfCancellationRequested();
            deleted = true;
            return Task.CompletedTask;
        });
        return () => deleted;
    }

    private KeycloakTokenClient TokenClient(StubKeycloak keycloak) => new(
        keycloak.Client,
        _adminClient,
        Substitute.For<IInterModuleRequestClient<DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse>>(),
        Substitute.For<IInterModuleRequestClient<SendSecurityAlertRequest, SendSecurityAlertResponse>>(),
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
            ApiKeyFailedAttemptsPerMinute = 2
        }),
        new TestClock(),
        NullLogger<KeycloakTokenClient>.Instance);

    private static string RefreshToken(string sessionId) => new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
    {
        Claims = new Dictionary<string, object>
        {
            [JwtClaimNames.AuthorizedParty] = "backend-api",
            [JwtClaimNames.SessionId] = sessionId
        }
    });

    private sealed class StubKeycloak : HttpMessageHandler
    {
        private readonly Func<HttpResponseMessage> _answer;

        public StubKeycloak(Func<HttpResponseMessage> answer)
        {
            _answer = answer;
            Client = new HttpClient(this, disposeHandler: false) { BaseAddress = new Uri("https://keycloak.test/") };
        }

        public HttpClient Client { get; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(_answer());

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Client.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
