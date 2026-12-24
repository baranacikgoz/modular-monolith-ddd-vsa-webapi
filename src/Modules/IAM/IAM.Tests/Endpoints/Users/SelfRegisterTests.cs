using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using Common.Application.Auth;
using Common.Tests;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using IAM.Domain.Errors;
using IAM.Endpoints.Users.VersionNeutral.SelfRegister;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace IAM.Tests.Endpoints.Users;

[Collection("IntegrationTestCollection")]
public class SelfRegisterTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    internal static async Task<HttpResponseMessage> RegisterRawAsync(IntegrationTestFactory factory, string phone,
        string firstName = "Ayşe", string lastName = "Yılmaz", string birthDate = "20-06-2001",
        string otp = IamTestClient.DummyOtp, string clientId = "mobile-app-1")
    {
        await IamTestClient.SeedOtpAsync(factory, phone, "registration");
        return await PostRegisterAsync(factory, phone, firstName, lastName, birthDate, otp, clientId);
    }

    /// <summary>The registration request alone, for a test that has arranged the stored code itself.</summary>
    private static async Task<HttpResponseMessage> PostRegisterAsync(IntegrationTestFactory factory, string phone,
        string firstName = "Ayşe", string lastName = "Yılmaz", string birthDate = "20-06-2001",
        string otp = IamTestClient.DummyOtp, string clientId = "mobile-app-1", string captchaToken = "dummyToken",
        Guid? deviceId = null)
    {
        var client = factory.CreateClient();
        return await client.PostAsJsonAsync(new Uri("/users/register/self", UriKind.Relative), new Request
        {
            PhoneNumber = phone,
            Otp = otp,
            FirstName = firstName,
            LastName = lastName,
            BirthDate = birthDate,
            CaptchaToken = captchaToken,
            DeviceId = deviceId ?? TestIds.Next(),
            ClientId = clientId,
            DeviceName = "Test device"
        });
    }

    [Fact]
    public async Task Register_ValidRequest_CreatesKeycloakUserWithBasicRoleAndSignsIn()
    {
        var phone = IamTestClient.NewPhoneNumber();

        HttpResponseMessage response;
        using (Act())
        {
            response = await RegisterRawAsync(Factory, phone, firstName: "Mehmet", lastName: "Kaya");
        }
        var tokens = await IamTestClient.ReadTokensAsync(response);

        var adminClient = Scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>();
        var user = await adminClient.FindUserByUsernameAsync(phone, CancellationToken.None);
        Assert.NotNull(user);
        Assert.Equal("Mehmet", user.FirstName);
        Assert.Equal("Kaya", user.LastName);
        Assert.Equal(phone, user.PhoneNumber);
        Assert.Equal(new DateOnly(2001, 6, 20), user.BirthDate);
        Assert.Equal(user.Id.Value.ToString(), tokens.Subject);

        var me = await IamTestClient.Authorized(Factory, tokens)
            .GetFromJsonAsync<MeGetTests.MeResponse>(new Uri("/users/me", UriKind.Relative));
        Assert.NotNull(me);
        Assert.Contains(KeycloakRoles.Basic, me.Roles);
        Assert.Contains(KeycloakScopes.Stores.CreateOwn, me.Permissions);
    }

    [Fact]
    public async Task Register_RoleAssignmentFails_RollsBackTheCreatedUser()
    {
        var phone = IamTestClient.NewPhoneNumber();
        FaultInjectingKeycloakAdminClient.FailNextRoleAssignmentFor(phone);

        HttpResponseMessage response;
        using (Act())
        {
            response = await RegisterRawAsync(Factory, phone);
        }

        Assert.False(response.IsSuccessStatusCode);

        var adminClient = Scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>();
        var user = await adminClient.FindUserByUsernameAsync(phone, CancellationToken.None);
        Assert.Null(user);
    }

    [Fact]
    public async Task RegisterByEmail_PhoneNumberScheme_RouteIsNotMapped()
    {
        using var response = await IamTestClient.RegisterByEmailRawAsync(Factory, IamTestClient.NewEmail());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Register_PhoneAlreadyRegistered_Returns409()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await RegisterRawAsync(Factory, SeedUsers.BasicPhone);
        }

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Register_WrongOtp_Returns400()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await RegisterRawAsync(Factory, IamTestClient.NewPhoneNumber(), otp: "999999");
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("", "Yılmaz", "20-06-2001")]
    [InlineData("Ayşe", "", "20-06-2001")]
    [InlineData("Ayşe", "Yılmaz", "2001-06-20")]
    [InlineData("Ay5e", "Yılmaz", "20-06-2001")]
    public async Task Register_InvalidNamesOrBirthDate_Returns400(string firstName, string lastName, string birthDate)
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await RegisterRawAsync(Factory, IamTestClient.NewPhoneNumber(), firstName, lastName, birthDate);
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_YoungerThanTheMinimumAge_Returns400()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await RegisterRawAsync(
                Factory, IamTestClient.NewPhoneNumber(), birthDate: BornYearsAgo(18, plusDays: 1));
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_ExactlyTheMinimumAge_Succeeds()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await RegisterRawAsync(
                Factory, IamTestClient.NewPhoneNumber(), birthDate: BornYearsAgo(18, plusDays: 0));
        }

        Assert.True(response.IsSuccessStatusCode, $"Refused with {(int)response.StatusCode}.");
    }

    [Theory]
    [InlineData("not-a-captcha-token", "NotHuman", HttpStatusCode.BadRequest)]
    [InlineData(FaultInjectingCaptchaService.ServiceDownToken, "CaptchaServiceUnavailable", HttpStatusCode.BadGateway)]
    public async Task Register_CaptchaNotPassed_IsRefusedAndCreatesNoUser(string captchaToken, string errorKey, HttpStatusCode status)
    {
        var phone = IamTestClient.NewPhoneNumber();
        await IamTestClient.SeedOtpAsync(Factory, phone, "registration");

        HttpResponseMessage response;
        using (Act())
        {
            response = await PostRegisterAsync(Factory, phone, captchaToken: captchaToken);
        }

        Assert.Equal(status, response.StatusCode);
        Assert.Equal(errorKey, await IamTestClient.ReadErrorKeyAsync(response));
        Assert.Null(await FindUserAsync(phone));
    }

    [Fact]
    public async Task Register_ThirdWrongOtp_IsRefusedAsTooManyAttemptsAndCreatesNoUser()
    {
        var phone = IamTestClient.NewPhoneNumber();
        await IamTestClient.SeedOtpAsync(Factory, phone, "registration", failedAttempts: 2);

        HttpResponseMessage response;
        using (Act())
        {
            response = await PostRegisterAsync(Factory, phone, otp: "999999");
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("TooManyFailedAttempts", await IamTestClient.ReadErrorKeyAsync(response));
        Assert.Null(await FindUserAsync(phone));
    }

    [Fact]
    public async Task Register_IdentityProviderRejectsTheUser_Returns400AndCreatesNoUser()
    {
        var phone = IamTestClient.NewPhoneNumber();
        FaultInjectingKeycloakAdminClient.RefuseNextCreationOf(
            phone, IdentityErrors.IdentityProviderRejectedUserField("firstName", "error-invalid-length"));

        HttpResponseMessage response;
        using (Act())
        {
            response = await RegisterRawAsync(Factory, phone);
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("IdentityProviderRejectedUser", await IamTestClient.ReadErrorKeyAsync(response));
        Assert.Null(await FindUserAsync(phone));
    }

    [Fact]
    public async Task Register_NewUserCannotBeSignedIn_Returns401AndKeepsTheUser()
    {
        var phone = IamTestClient.NewPhoneNumber();
        FaultInjectingKeycloakTokenClient.RefuseNext(phone, IdentityErrors.InvalidCredentials);

        HttpResponseMessage response;
        using (Act())
        {
            response = await RegisterRawAsync(Factory, phone);
        }

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("InvalidCredentials", await IamTestClient.ReadErrorKeyAsync(response));
        Assert.NotNull(await FindUserAsync(phone));
    }

    [Fact]
    public async Task Register_ConcurrentSignInTakesTheDeviceFirst_RevokesThatSessionAndKeepsTheRegistrationOne()
    {
        var phone = IamTestClient.NewPhoneNumber();
        var deviceId = TestIds.Next();
        var concurrentSessionId = string.Empty;
        FaultInjectingKeycloakTokenClient.RunBeforeNextTrustedLogin(phone, async tokenClient =>
            concurrentSessionId = await ConcurrentSignIn.OnDeviceAsync(Factory, tokenClient, phone, deviceId));
        await IamTestClient.SeedOtpAsync(Factory, phone, "registration");

        HttpResponseMessage response;
        using (Act())
        {
            response = await PostRegisterAsync(Factory, phone, deviceId: deviceId);
        }

        var tokens = await IamTestClient.ReadTokensAsync(response);
        var sessions = await Scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>()
            .GetUserSessionsAsync((await FindUserAsync(phone))!.Id, CancellationToken.None);
        Assert.NotEmpty(concurrentSessionId);
        Assert.Equal([tokens.SessionId], sessions.Select(s => s.Id));
    }

    private Task<KeycloakUser?> FindUserAsync(string phone)
    {
        return Scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>()
            .FindUserByUsernameAsync(phone, CancellationToken.None);
    }

    private string BornYearsAgo(int years, int plusDays)
    {
        return DateOnly.FromDateTime(TestClock.HostNow(Factory.Services).UtcDateTime).AddYears(-years).AddDays(plusDays)
            .ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
    }
}
