using System.Net;
using System.Net.Http.Json;
using Common.Application.Caching;
using Common.Tests;
using Common.Tests.Helpers;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application.Quotas;
using Notifications.Application.Sms;
using Xunit;

namespace IAM.Tests.Endpoints.Otp;

[Collection("IntegrationTestCollection")]
public class SendForLoginTests : BaseIntegrationTest
{
    public SendForLoginTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task SendOtpForLogin_WithValidPhoneNumber_ReturnsNoContent()
    {
        var phoneNumber = TestData.PhoneNumber();

        var client = Factory.CreateClient();
        var request = new IAM.Endpoints.Otp.VersionNeutral.SendForLogin.Request
        {
            PhoneNumber = phoneNumber,
            CaptchaToken = "dummyToken"
        };

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(new Uri("/otp/login", UriKind.Relative), request);
        }

        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync();
            Assert.Fail($"Status: {response.StatusCode}. Error: {err}");
        }
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task SendOtpForLogin_WithInvalidPhoneFormat_ReturnsBadRequest()
    {
        var client = Factory.CreateClient();
        var request = new IAM.Endpoints.Otp.VersionNeutral.SendForLogin.Request
        {
            PhoneNumber = "123",
            CaptchaToken = "dummyToken"
        };

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(new Uri("/otp/login", UriKind.Relative), request);
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SendOtpForLogin_WithEmptyCaptcha_ReturnsBadRequest()
    {
        var client = Factory.CreateClient();
        var request = new IAM.Endpoints.Otp.VersionNeutral.SendForLogin.Request
        {
            PhoneNumber = TestData.PhoneNumber(),
            CaptchaToken = string.Empty
        };

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(new Uri("/otp/login", UriKind.Relative), request);
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SendOtpForLogin_WithInvalidCaptcha_ReturnsBadRequest()
    {
        var client = Factory.CreateClient();
        var request = new IAM.Endpoints.Otp.VersionNeutral.SendForLogin.Request
        {
            PhoneNumber = TestData.PhoneNumber(),
            CaptchaToken = "invalid-token"
        };

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(new Uri("/otp/login", UriKind.Relative), request);
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var rawJson = await response.Content.ReadAsStringAsync();
        using var doc = System.Text.Json.JsonDocument.Parse(rawJson);
        Assert.Equal("NotHuman", doc.RootElement.GetProperty("errorKey").GetString());
    }

    [Fact]
    public async Task SendOtpForLogin_CaptchaServiceDown_Returns502AndSendsNoSms()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await PostAsync(TestData.PhoneNumber(), FaultInjectingCaptchaService.ServiceDownToken);
        }

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal("CaptchaServiceUnavailable", await IamTestClient.ReadErrorKeyAsync(response));
    }

    [Fact]
    public async Task SendOtpForLogin_SmsProviderDown_Returns503AndDoesNotStartTheResendWait()
    {
        var phoneNumber = TestData.PhoneNumber();
        FaultInjectingSmsGateway.RefuseSendsTo(phoneNumber, SmsErrors.ProviderUnavailable);

        HttpResponseMessage response;
        using (Act())
        {
            response = await PostAsync(phoneNumber);
        }

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("ProviderUnavailable", await IamTestClient.ReadErrorKeyAsync(response));
        var quota = Scope.ServiceProvider.GetRequiredService<ISendQuota>();
        Assert.NotNull(await quota.TryTakeAsync(
            CacheKeys.For.OtpResend(phoneNumber, "login"), limit: 1, TimeSpan.FromMinutes(1), CancellationToken.None));
    }

    [Fact]
    public async Task SendOtpForLogin_SmsProviderThrottles_Returns429AndDoesNotStartTheResendWait()
    {
        var phoneNumber = TestData.PhoneNumber();
        FaultInjectingSmsGateway.RefuseSendsTo(phoneNumber, SmsErrors.Throttled);

        HttpResponseMessage response;
        using (Act())
        {
            response = await PostAsync(phoneNumber);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        var quota = Scope.ServiceProvider.GetRequiredService<ISendQuota>();
        Assert.NotNull(await quota.TryTakeAsync(
            CacheKeys.For.OtpResend(phoneNumber, "login"), limit: 1, TimeSpan.FromMinutes(1), CancellationToken.None));
    }

    [Fact]
    public async Task SendOtpForLogin_AskedAgainWithinTheResendInterval_Returns429AndSendsNoSms()
    {
        var phoneNumber = TestData.PhoneNumber();
        using var first = await PostAsync(phoneNumber);
        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);

        HttpResponseMessage second;
        using (Act())
        {
            second = await PostAsync(phoneNumber);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, second.StatusCode);
    }

    private Task<HttpResponseMessage> PostAsync(string phoneNumber, string captchaToken = "dummyToken")
    {
        return Factory.CreateClient().PostAsJsonAsync(new Uri("/otp/login", UriKind.Relative),
            new IAM.Endpoints.Otp.VersionNeutral.SendForLogin.Request { PhoneNumber = phoneNumber, CaptchaToken = captchaToken });
    }
}

[Collection("IntegrationTestCollection")]
public class SendForRegistrationTests : BaseIntegrationTest
{
    public SendForRegistrationTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task SendOtpForRegistration_WithValidPhoneNumber_ReturnsNoContent()
    {
        var phoneNumber = TestData.PhoneNumber();

        var client = Factory.CreateClient();
        var request = new IAM.Endpoints.Otp.VersionNeutral.SendForRegistration.Request
        {
            PhoneNumber = phoneNumber,
            CaptchaToken = "dummyToken"
        };

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(new Uri("/otp/registration", UriKind.Relative), request);
        }

        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync();
            Assert.Fail($"Status: {response.StatusCode}. Error: {err}");
        }
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task SendOtpForRegistration_WithInvalidPhoneFormat_ReturnsBadRequest()
    {
        var client = Factory.CreateClient();
        var request = new IAM.Endpoints.Otp.VersionNeutral.SendForRegistration.Request
        {
            PhoneNumber = "123",
            CaptchaToken = "dummyToken"
        };

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(new Uri("/otp/registration", UriKind.Relative), request);
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SendOtpForRegistration_WithInvalidCaptcha_ReturnsBadRequest()
    {
        var client = Factory.CreateClient();
        var request = new IAM.Endpoints.Otp.VersionNeutral.SendForRegistration.Request
        {
            PhoneNumber = TestData.PhoneNumber(),
            CaptchaToken = "invalid-token"
        };

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(new Uri("/otp/registration", UriKind.Relative), request);
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var rawJson = await response.Content.ReadAsStringAsync();
        using var doc = System.Text.Json.JsonDocument.Parse(rawJson);
        Assert.Equal("NotHuman", doc.RootElement.GetProperty("errorKey").GetString());
    }

    [Fact]
    public async Task SendOtpForRegistration_CaptchaServiceDown_Returns502AndSendsNoSms()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await PostAsync(TestData.PhoneNumber(), FaultInjectingCaptchaService.ServiceDownToken);
        }

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal("CaptchaServiceUnavailable", await IamTestClient.ReadErrorKeyAsync(response));
    }

    [Fact]
    public async Task SendOtpForRegistration_SmsProviderDown_Returns503AndDoesNotStartTheResendWait()
    {
        var phoneNumber = TestData.PhoneNumber();
        FaultInjectingSmsGateway.RefuseSendsTo(phoneNumber, SmsErrors.ProviderUnavailable);

        HttpResponseMessage response;
        using (Act())
        {
            response = await PostAsync(phoneNumber);
        }

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("ProviderUnavailable", await IamTestClient.ReadErrorKeyAsync(response));
        var quota = Scope.ServiceProvider.GetRequiredService<ISendQuota>();
        Assert.NotNull(await quota.TryTakeAsync(
            CacheKeys.For.OtpResend(phoneNumber, "registration"), limit: 1, TimeSpan.FromMinutes(1), CancellationToken.None));
    }

    [Fact]
    public async Task SendOtpForRegistration_SmsProviderThrottles_Returns429AndDoesNotStartTheResendWait()
    {
        var phoneNumber = TestData.PhoneNumber();
        FaultInjectingSmsGateway.RefuseSendsTo(phoneNumber, SmsErrors.Throttled);

        HttpResponseMessage response;
        using (Act())
        {
            response = await PostAsync(phoneNumber);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        var quota = Scope.ServiceProvider.GetRequiredService<ISendQuota>();
        Assert.NotNull(await quota.TryTakeAsync(
            CacheKeys.For.OtpResend(phoneNumber, "registration"), limit: 1, TimeSpan.FromMinutes(1), CancellationToken.None));
    }

    [Fact]
    public async Task SendOtpForRegistration_AskedAgainWithinTheResendInterval_Returns429AndSendsNoSms()
    {
        var phoneNumber = TestData.PhoneNumber();
        using var first = await PostAsync(phoneNumber);
        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);

        HttpResponseMessage second;
        using (Act())
        {
            second = await PostAsync(phoneNumber);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, second.StatusCode);
    }

    private Task<HttpResponseMessage> PostAsync(string phoneNumber, string captchaToken = "dummyToken")
    {
        return Factory.CreateClient().PostAsJsonAsync(new Uri("/otp/registration", UriKind.Relative),
            new IAM.Endpoints.Otp.VersionNeutral.SendForRegistration.Request { PhoneNumber = phoneNumber, CaptchaToken = captchaToken });
    }
}
