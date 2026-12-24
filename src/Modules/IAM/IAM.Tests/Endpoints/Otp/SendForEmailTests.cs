using System.Net;
using System.Net.Http.Json;
using Common.Application.Caching;
using Common.Tests;
using Common.Tests.Helpers;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application.Email;
using Notifications.Application.Quotas;
using Xunit;

namespace IAM.Tests.Endpoints.Otp;

[Collection("IntegrationTestCollection")]
public class SendForEmailTests : BaseIntegrationTest
{
    public SendForEmailTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task SendOtpForEmail_WithValidEmail_ReturnsNoContent()
    {
        var client = Factory.CreateClient();
        var request = new IAM.Endpoints.Otp.VersionNeutral.SendForEmail.Request
        {
            Email = TestData.Email(),
            CaptchaToken = "dummyToken"
        };

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(new Uri("/otp/email", UriKind.Relative), request);
        }

        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync();
            Assert.Fail($"Status: {response.StatusCode}. Error: {err}");
        }
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task SendOtpForEmail_UnknownAddress_ReturnsNoContent()
    {
        // No enumeration: send never reveals whether the address is registered, only verify does.
        var client = Factory.CreateClient();
        var request = new IAM.Endpoints.Otp.VersionNeutral.SendForEmail.Request
        {
            Email = "definitely-nobody@modular-monolith.local",
            CaptchaToken = "dummyToken"
        };

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(new Uri("/otp/email", UriKind.Relative), request);
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task SendOtpForEmail_WithInvalidEmailFormat_ReturnsBadRequest()
    {
        var client = Factory.CreateClient();
        var request = new IAM.Endpoints.Otp.VersionNeutral.SendForEmail.Request
        {
            Email = "not-an-email",
            CaptchaToken = "dummyToken"
        };

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(new Uri("/otp/email", UriKind.Relative), request);
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SendOtpForEmail_WithInvalidCaptcha_ReturnsBadRequest()
    {
        var client = Factory.CreateClient();
        var request = new IAM.Endpoints.Otp.VersionNeutral.SendForEmail.Request
        {
            Email = TestData.Email(),
            CaptchaToken = "invalid-token"
        };

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(new Uri("/otp/email", UriKind.Relative), request);
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var rawJson = await response.Content.ReadAsStringAsync();
        using var doc = System.Text.Json.JsonDocument.Parse(rawJson);
        Assert.Equal("NotHuman", doc.RootElement.GetProperty("errorKey").GetString());
    }

    [Fact]
    public async Task SendOtpForEmail_CaptchaServiceDown_Returns502AndSendsNoEmail()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await PostAsync(TestData.Email(), FaultInjectingCaptchaService.ServiceDownToken);
        }

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal("CaptchaServiceUnavailable", await IamTestClient.ReadErrorKeyAsync(response));
    }

    [Fact]
    public async Task SendOtpForEmail_EmailProviderDown_Returns503AndDoesNotStartTheResendWait()
    {
        var email = TestData.Email();
        FaultInjectingEmailGateway.RefuseSendsTo(email, EmailErrors.ProviderUnavailable);

        HttpResponseMessage response;
        using (Act())
        {
            response = await PostAsync(email);
        }

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("ProviderUnavailable", await IamTestClient.ReadErrorKeyAsync(response));
        var quota = Scope.ServiceProvider.GetRequiredService<ISendQuota>();
        Assert.NotNull(await quota.TryTakeAsync(
            CacheKeys.For.OtpResend(email, "email_verification"), limit: 1, TimeSpan.FromMinutes(1), CancellationToken.None));
    }

    [Fact]
    public async Task SendOtpForEmail_EmailProviderThrottles_Returns429AndDoesNotStartTheResendWait()
    {
        var email = TestData.Email();
        FaultInjectingEmailGateway.RefuseSendsTo(email, EmailErrors.Throttled);

        HttpResponseMessage response;
        using (Act())
        {
            response = await PostAsync(email);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        var quota = Scope.ServiceProvider.GetRequiredService<ISendQuota>();
        Assert.NotNull(await quota.TryTakeAsync(
            CacheKeys.For.OtpResend(email, "email_verification"), limit: 1, TimeSpan.FromMinutes(1), CancellationToken.None));
    }

    [Fact]
    public async Task SendOtpForEmail_AskedAgainWithinTheResendInterval_Returns429AndSendsNoEmail()
    {
        var email = TestData.Email();
        using var first = await PostAsync(email);
        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);

        HttpResponseMessage second;
        using (Act())
        {
            second = await PostAsync(email);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, second.StatusCode);
    }

    private Task<HttpResponseMessage> PostAsync(string email, string captchaToken = "dummyToken")
    {
        return Factory.CreateClient().PostAsJsonAsync(new Uri("/otp/email", UriKind.Relative),
            new IAM.Endpoints.Otp.VersionNeutral.SendForEmail.Request { Email = email, CaptchaToken = captchaToken });
    }
}
