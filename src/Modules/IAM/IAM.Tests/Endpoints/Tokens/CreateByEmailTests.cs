using System.Net;
using System.Net.Http.Json;
using Common.Application.Auth;
using Common.Application.Caching;
using Common.Tests;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using IAM.Domain.Errors;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Polly.RateLimiting;
using Xunit;
using ZiggyCreatures.Caching.Fusion;
using CreateByEmailRequest = IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail.Request;

namespace IAM.Tests.Endpoints.Tokens;

[Collection("IntegrationTestCollection")]
public class CreateByEmailTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    /// <summary>
    ///     A fresh user to fail logins against: the realm locks an account for a minute when two logins fail within a second,
    ///     so failing against the shared seed staff user would lock out every later test that signs in as staff.
    /// </summary>
    private async Task<string> CreateThrowawayUserAsync(string password)
    {
        var adminClient = Scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>();
        var phone = IamTestClient.NewPhoneNumber();
        var email = IamTestClient.NewEmail();

        var created = await adminClient.CreateUserAsync(
            new CreateKeycloakUser(phone, "Ayşe", "Yılmaz", phone, Email: email, Password: password, EmailVerified: true),
            CancellationToken.None);

        Assert.False(created.IsFailure);
        return email;
    }

    [Fact]
    public async Task CreateTokensByEmail_ValidPassword_ReturnsTokensWithStaffRole()
    {
        TokenPair tokens;
        using (Act())
        {
            tokens = await IamTestClient.LoginByEmailAsync(Factory, SeedUsers.StaffEmail, SeedUsers.StaffPassword);
        }

        var jwt = new JsonWebToken(tokens.AccessToken);
        Assert.Contains(KeycloakRoles.Staff, jwt.Claims.Where(c => c.Type == JwtClaimNames.Roles).Select(c => c.Value));
        Assert.False(string.IsNullOrWhiteSpace(tokens.SessionId));
    }

    [Fact]
    public async Task CreateTokensByEmail_WrongPassword_Returns401()
    {
        var email = await CreateThrowawayUserAsync(IamTestClient.ValidPassword);

        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.LoginByEmailRawAsync(Factory, email, "definitely-wrong");
        }

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateTokensByEmail_UnknownEmail_Returns401()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.LoginByEmailRawAsync(Factory, "nobody@modular-monolith.local", "whatever");
        }

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateTokensByEmail_MalformedEmail_Returns400()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.LoginByEmailRawAsync(Factory, "not-an-email", "whatever");
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTokensByEmail_EmptyEmailVerificationToken_Returns400()
    {
        var client = Factory.CreateClient();
        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(new Uri("/tokens/email", UriKind.Relative), new CreateByEmailRequest
            {
                Email = SeedUsers.StaffEmail,
                Password = SeedUsers.StaffPassword,
                EmailVerificationToken = string.Empty,
                DeviceId = TestIds.Next(),
                ClientId = "web-app-1"
            });
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>Security property the whole design rests on: purpose binding, not the token's content, stops replay.</summary>
    [Fact]
    public async Task CreateTokensByEmail_RegisterPurposeTokenReplayed_Returns400()
    {
        var token = await IamTestClient.SeedEmailVerificationTokenAsync(Factory, SeedUsers.StaffEmail, "email_verified_register");

        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.LoginByEmailRawAsync(
                Factory, SeedUsers.StaffEmail, SeedUsers.StaffPassword, emailVerificationToken: token);
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    ///     The password grant runs before the token check, so Keycloak has already opened a session by the time a
    ///     bad token is rejected. That session must be revoked in the same request, or every wrong-token attempt
    ///     would leave a live refresh-token-bearing session behind.
    /// </summary>
    [Fact]
    public async Task CreateTokensByEmail_WrongToken_Returns400AndLeavesNoKeycloakSessionBehind()
    {
        var adminClient = Scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>();
        var staff = await adminClient.FindUserByEmailAsync(SeedUsers.StaffEmail, CancellationToken.None);
        Assert.NotNull(staff);
        var sessionsBefore = (await adminClient.GetUserSessionsAsync(staff.Id, CancellationToken.None)).Count;

        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.LoginByEmailRawAsync(
                Factory, SeedUsers.StaffEmail, SeedUsers.StaffPassword, emailVerificationToken: "definitely-not-a-token");
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var sessionsAfter = (await adminClient.GetUserSessionsAsync(staff.Id, CancellationToken.None)).Count;
        Assert.Equal(sessionsBefore, sessionsAfter);
    }

    [Fact]
    public async Task CreateTokensByEmail_WrongTokenAndTheSessionCannotBeRevoked_StillReturns400()
    {
        const string password = "A-Valid-Password-1";
        var email = await CreateThrowawayUserAsync(password);
        FaultInjectingKeycloakTokenClient.FailRevocationOfNextSessionOf(email, new RateLimiterRejectedException("too many at once"));

        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.LoginByEmailRawAsync(
                Factory, email, password, emailVerificationToken: "definitely-not-a-token");
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    ///     Proves the CreateByEmail pipeline checks the password before consuming the single-use token
    ///     (IAM.Endpoints/Tokens/VersionNeutral/CreateByEmail/Endpoint.cs): a wrong-password retry must not
    ///     burn the token, or the caller would be forced back to a fresh /otp/email round trip.
    /// </summary>
    [Fact]
    public async Task CreateTokensByEmail_WrongPasswordThenCorrectPassword_SameTokenStillWorks()
    {
        var email = await CreateThrowawayUserAsync(IamTestClient.ValidPassword);
        var token = await IamTestClient.SeedEmailVerificationTokenAsync(Factory, email);

        using var wrongPassword = await IamTestClient.LoginByEmailRawAsync(
            Factory, email, "definitely-wrong", emailVerificationToken: token);
        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        var user = await Scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>()
            .FindUserByEmailAsync(email, CancellationToken.None);
        Assert.NotNull(user);
        using var realm = await KeycloakRealmAdmin.ConnectAsync("modular-monolith");
        await realm.WaitForRecordedLoginFailureAsync(user.Id);

        HttpResponseMessage correctPassword;
        using (Act())
        {
            correctPassword = await IamTestClient.LoginByEmailRawAsync(
                Factory, email, IamTestClient.ValidPassword, emailVerificationToken: token);
        }
        Assert.Equal(HttpStatusCode.OK, correctPassword.StatusCode);
    }

    [Fact]
    public async Task CreateTokensByEmail_ThirdWrongToken_IsRefusedAsTooManyAttemptsAndLeavesNoKeycloakSessionBehind()
    {
        var email = await CreateThrowawayUserAsync(IamTestClient.ValidPassword);
        await IamTestClient.SeedEmailVerificationTokenAsync(Factory, email, failedAttempts: 2);

        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.LoginByEmailRawAsync(
                Factory, email, IamTestClient.ValidPassword, emailVerificationToken: "definitely-not-a-token");
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("TooManyFailedAttempts", await IamTestClient.ReadErrorKeyAsync(response));
        var adminClient = Scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>();
        var user = await adminClient.FindUserByEmailAsync(email, CancellationToken.None);
        Assert.Empty(await adminClient.GetUserSessionsAsync(user!.Id, CancellationToken.None));
    }

    [Fact]
    public async Task CreateTokensByEmail_IdentityProviderDown_Returns502AndKeepsTheVerificationToken()
    {
        var email = IamTestClient.NewEmail();
        var token = await IamTestClient.SeedEmailVerificationTokenAsync(Factory, email);
        FaultInjectingKeycloakTokenClient.RefuseNext(email, IdentityErrors.IdentityProviderUnavailable);

        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.LoginByEmailRawAsync(
                Factory, email, IamTestClient.ValidPassword, emailVerificationToken: token);
        }

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal("IdentityProviderUnavailable", await IamTestClient.ReadErrorKeyAsync(response));
        var cache = Scope.ServiceProvider.GetRequiredService<IFusionCache>();
        var stored = await cache.GetOrDefaultAsync<OtpCacheEntry>(CacheKeys.For.Otp(email, "email_verified_login"));
        Assert.Equal(token, stored?.Otp);
    }
}
