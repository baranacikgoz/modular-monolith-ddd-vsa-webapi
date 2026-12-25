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
using MassTransit;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;
using CreateByEmail = IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail.Endpoint;

namespace IAM.Tests.Keycloak;

/// <summary>A session that has to end is ended, also when the caller of the request leaves meanwhile.</summary>
public sealed class SessionRevocationTests : IDisposable
{
    private readonly CancellationTokenSource _caller = new();
    private readonly IKeycloakAdminClient _adminClient = Substitute.For<IKeycloakAdminClient>();
    private readonly List<string> _revoked = [];

    public SessionRevocationTests()
    {
        // The caller leaves while the revocation is on its way: Keycloak ends the session unless the call is cancelled.
        _adminClient.DeleteSessionAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(async call =>
        {
            await _caller.CancelAsync();
            call.Arg<CancellationToken>().ThrowIfCancellationRequested();
            _revoked.Add(call.Arg<string>());
        });
    }

    [Fact]
    public async Task Refresh_AReplayedTokenWhoseCallerLeaves_RevokesTheSessionAndWarnsTheUser()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        var done = new List<string>();
        var devices = Substitute.For<IInterModuleRequestClient<DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse>>();
        devices.SendAsync(Arg.Any<DeactivateDeviceSessionsRequest>(), Arg.Any<CancellationToken>()).Returns(call =>
        {
            call.Arg<CancellationToken>().ThrowIfCancellationRequested();
            done.Add("device");
            return new DeactivateDeviceSessionsResponse();
        });
        var alerts = Substitute.For<IInterModuleRequestClient<SendSecurityAlertRequest, SendSecurityAlertResponse>>();
        alerts.SendAsync(Arg.Any<SendSecurityAlertRequest>(), Arg.Any<CancellationToken>()).Returns(call =>
        {
            call.Arg<CancellationToken>().ThrowIfCancellationRequested();
            done.Add("alert");
            return new SendSecurityAlertResponse();
        });
        using var keycloak = new ReplayRefusingKeycloak();
        using var http = new HttpClient(keycloak, disposeHandler: false) { BaseAddress = new Uri("https://keycloak.test/") };
        var client = new KeycloakTokenClient(
            http, _adminClient, devices, alerts, Options.Create(KeycloakSettings()), new TestClock(),
            NullLogger<KeycloakTokenClient>.Instance);

        var result = await client.RefreshAsync(RefreshToken(userId, "sid-1"), _caller.Token);

        Assert.Equal(TokenErrors.InvalidRefreshToken, result.Error);
        Assert.Equal(["sid-1"], _revoked);
        Assert.Equal(["device", "alert"], done);
    }

    [Fact]
    public async Task BindDevice_TheCallerLeaves_StillRevokesTheSupersededSession()
    {
        var tokens = Tokens("sid-new");
        var devices = Substitute.For<IInterModuleRequestClient<BindDeviceSessionRequest, BindDeviceSessionResponse>>();
        devices.SendAsync(Arg.Any<BindDeviceSessionRequest>(), Arg.Any<CancellationToken>())
            .Returns(new BindDeviceSessionResponse("sid-old"));

        var result = await LoginCompletion.BindDeviceAsync(
            tokens, TestIds.Next(), "mobile-app-1", deviceName: null, pushToken: null,
            devices, _adminClient, NullLogger.Instance, _caller.Token);

        Assert.Same(tokens, result.Value);
        Assert.Equal(["sid-old"], _revoked);
    }

    [Fact]
    public async Task VerifyEmailToken_RefusedAndTheCallerLeaves_StillRevokesTheSessionJustOpened()
    {
        var otp = Substitute.For<IInterModuleRequestClient<VerifyEmailOtpRequest, VerifyEmailOtpResponse>>();
        otp.SendAsync(Arg.Any<VerifyEmailOtpRequest>(), Arg.Any<CancellationToken>())
            .Returns(new VerifyEmailOtpResponse(OtpVerificationFailureReason.InvalidOtp));

        var result = await CreateByEmail.VerifyEmailVerificationTokenAsync(
            Tokens("sid-1"), "staff@example.com", "wrong", otp, _adminClient, NullLogger.Instance, _caller.Token);

        Assert.True(result.IsFailure);
        Assert.Equal(["sid-1"], _revoked);
    }

    [Fact]
    public async Task VerifyEmailToken_TheCheckGetsNoAnswer_RevokesTheSessionJustOpenedAndLetsTheFailureOut()
    {
        var failure = new RequestTimeoutException("verify-email-otp");
        var otp = Substitute.For<IInterModuleRequestClient<VerifyEmailOtpRequest, VerifyEmailOtpResponse>>();
        otp.SendAsync(Arg.Any<VerifyEmailOtpRequest>(), Arg.Any<CancellationToken>()).ThrowsAsync(failure);

        var left = await Assert.ThrowsAsync<RequestTimeoutException>(() => CreateByEmail.VerifyEmailVerificationTokenAsync(
            Tokens("sid-1"), "staff@example.com", "token", otp, _adminClient, NullLogger.Instance, _caller.Token));

        Assert.Same(failure, left);
        Assert.Equal(["sid-1"], _revoked);
    }

    public void Dispose() => _caller.Dispose();

    private static KeycloakTokens Tokens(string sessionId) => new(
        "access", TestClock.Start.AddMinutes(5), "refresh", TestClock.Start.AddDays(1),
        new ApplicationUserId(TestIds.Next()), sessionId);

    private static string RefreshToken(ApplicationUserId userId, string sessionId) => new JsonWebTokenHandler().CreateToken(
        new SecurityTokenDescriptor
        {
            Claims = new Dictionary<string, object>
            {
                [JwtClaimNames.AuthorizedParty] = "backend-api",
                [JwtClaimNames.SessionId] = sessionId,
                ["sub"] = userId.ToString()
            }
        });

    private static KeycloakOptions KeycloakSettings() => new()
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
    };

    /// <summary>Keycloak refusing a refresh token that was already rotated away.</summary>
    private sealed class ReplayRefusingKeycloak : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent(
                    """{ "error": "invalid_grant", "error_description": "Stale token" }""", Encoding.UTF8, "application/json")
            });
    }
}
