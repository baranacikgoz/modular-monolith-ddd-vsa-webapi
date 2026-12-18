using System.Net;
using System.Net.Http.Json;
using Common.Tests;
using Common.Tests.Helpers;
using IAM.Domain.Errors;
using IAM.Endpoints.Tokens.VersionNeutral.Create;
using Xunit;

namespace IAM.Tests.Endpoints.Tokens;

[Collection("IntegrationTestCollection")]
public class CreateTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task CreateTokens_WithValidOtp_ReturnsKeycloakTokensBoundToSession()
    {
        TokenPair tokens;
        using (Act())
        {
            tokens = await IamTestClient.LoginByPhoneAsync(Factory, SeedUsers.BasicPhone);
        }

        Assert.False(string.IsNullOrWhiteSpace(tokens.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(tokens.RefreshToken));
        Assert.False(string.IsNullOrWhiteSpace(tokens.SessionId));
        Assert.True(tokens.AccessTokenExpiresAt > TestClock.HostNow(Factory.Services));
        Assert.True(tokens.RefreshTokenExpiresAt > tokens.AccessTokenExpiresAt);
    }

    [Fact]
    public async Task CreateTokens_WithWrongOtp_Returns400()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.LoginByPhoneRawAsync(Factory, SeedUsers.BasicPhone, otp: "000000");
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTokens_UnknownPhoneWithValidOtp_Returns401()
    {
        // OTP delivery does not reveal registration state, so an unregistered number can still hold a valid
        // code; Keycloak then rejects the trusted login as invalid credentials.
        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.LoginByPhoneRawAsync(Factory, IamTestClient.NewPhoneNumber());
        }

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateTokens_UnknownClientId_Returns400()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.LoginByPhoneRawAsync(Factory, SeedUsers.BasicPhone, clientId: "not-allowed");
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTokens_WithoutOtp_Returns400()
    {
        var client = Factory.CreateClient();

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(new Uri("/tokens", UriKind.Relative), new Request
            {
                PhoneNumber = SeedUsers.BasicPhone, Otp = string.Empty, DeviceId = TestIds.Next(), ClientId = "mobile-app-1"
            });
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateTokens_ThirdWrongOtp_IsRefusedAsTooManyAttemptsAndBurnsTheCode()
    {
        await IamTestClient.SeedOtpAsync(Factory, SeedUsers.BasicPhone, "login", failedAttempts: 2);

        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.PostLoginAsync(Factory, SeedUsers.BasicPhone, otp: "000000");
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("TooManyFailedAttempts", await IamTestClient.ReadErrorKeyAsync(response));
        using var rightCode = await IamTestClient.PostLoginAsync(Factory, SeedUsers.BasicPhone);
        Assert.Equal(HttpStatusCode.BadRequest, rightCode.StatusCode);
    }

    [Fact]
    public async Task CreateTokens_IdentityProviderDown_Returns502()
    {
        FaultInjectingKeycloakTokenClient.RefuseNext(SeedUsers.BasicPhone, IdentityErrors.IdentityProviderUnavailable);

        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.LoginByPhoneRawAsync(Factory, SeedUsers.BasicPhone);
        }

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal("IdentityProviderUnavailable", await IamTestClient.ReadErrorKeyAsync(response));
    }
}
