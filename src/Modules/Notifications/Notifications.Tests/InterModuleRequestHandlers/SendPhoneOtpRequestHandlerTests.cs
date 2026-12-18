using System.Globalization;
using Common.Application.Options;
using Common.Domain.ResultMonad;
using Common.InterModuleRequests.Notifications;
using Common.Tests.Scenarios;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Notifications.Application.Otp;
using Notifications.Application.Sms;
using Notifications.Infrastructure.InterModuleRequestHandlers;
using Notifications.Tests.Support;
using NSubstitute;
using Xunit;

namespace Notifications.Tests.InterModuleRequestHandlers;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     Sending an OTP by SMS against the host: the code the host is configured to issue (<c>OtpOptions.DummyCode</c>), the
///     templates and quotas of its configuration. Each test uses a number of its own, because the cache is not emptied
///     between tests.
/// </summary>
[Collection("IntegrationTestCollection")]
public sealed class SendPhoneOtpRequestHandlerTests(NotificationsTestFactory factory) : NotificationsTest(factory)
{
    private const string Purpose = "login";
    private const string IssuedCode = "123456";

    private OtpOptions Otp => Root.GetRequiredService<IOptions<OtpOptions>>().Value;

    private Task<SendPhoneOtpResponse> SendAsync(SendPhoneOtpRequest request) =>
        ScenarioActs.RequestHandlerAsync<SendPhoneOtpRequestHandler, SendPhoneOtpRequest, SendPhoneOtpResponse>(Root, request);

    private string Template(string language) =>
        Root.GetRequiredService<IOptions<SmsOptions>>().Value.Templates.Otp[language];

    private string Message(string language) => string.Format(CultureInfo.InvariantCulture, Template(language), IssuedCode);

    private string DefaultLanguage =>
        new CultureInfo(Root.GetRequiredService<IOptions<ResxLocalizationOptions>>().Value.DefaultCulture).TwoLetterISOLanguageName;

    private async Task<OtpVerificationOutcome> VerifyAsync(string phone, string code) =>
        await Root.GetRequiredService<IOtpService>().VerifyThenRemoveAsync(phone, code, Purpose, null, CancellationToken.None);

    [Fact]
    public async Task HandleAsync_FirstSend_StoresTheCodeAndSendsTheTemplateOfTheDefaultCulture()
    {
        const string phone = "905550000001";

        SendPhoneOtpResponse response;
        using (Act())
        {
            response = await SendAsync(new SendPhoneOtpRequest(phone, Purpose));
        }

        Assert.Equal(SmsOtpDispatchOutcome.Sent, response.Outcome);
        await SmsGateway.Received(1).SendAsync(
            Arg.Is<SmsMessage>(m => m.PhoneNumber == phone && m.Text == Message(DefaultLanguage)),
            Arg.Any<CancellationToken>());
        Assert.Equal(OtpVerificationOutcome.Success, await VerifyAsync(phone, IssuedCode));
    }

    [Fact]
    public async Task HandleAsync_LanguageWithATemplate_SendsThatTemplate()
    {
        const string phone = "905550000002";
        var language = DefaultLanguage == "en" ? "tr" : "en";

        SendPhoneOtpResponse response;
        using (Act())
        {
            response = await SendAsync(new SendPhoneOtpRequest(phone, Purpose, Language: language));
        }

        Assert.Equal(SmsOtpDispatchOutcome.Sent, response.Outcome);
        await SmsGateway.Received(1).SendAsync(
            Arg.Is<SmsMessage>(m => m.Text == Message(language)), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_LanguageWithoutATemplate_FallsBackToTheTemplateOfTheDefaultCulture()
    {
        const string phone = "905550000003";

        SendPhoneOtpResponse response;
        using (Act())
        {
            response = await SendAsync(new SendPhoneOtpRequest(phone, Purpose, Language: "fr"));
        }

        Assert.Equal(SmsOtpDispatchOutcome.Sent, response.Outcome);
        await SmsGateway.Received(1).SendAsync(
            Arg.Is<SmsMessage>(m => m.Text == Message(DefaultLanguage)), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_SecondCallWithinResendInterval_ReturnsThrottledWithoutCallingGateway()
    {
        const string phone = "905550000004";
        var request = new SendPhoneOtpRequest(phone, Purpose);
        await SendAsync(request);
        SmsGateway.ClearReceivedCalls();

        SendPhoneOtpResponse second;
        using (Act())
        {
            second = await SendAsync(request);
        }

        Assert.Equal(SmsOtpDispatchOutcome.Throttled, second.Outcome);
        await SmsGateway.DidNotReceiveWithAnyArgs().SendAsync(default!, default);
    }

    /// <summary>The per-context resend guard does not block these (each context is new): the phone-only quota is the cap that still applies.</summary>
    [Fact]
    public async Task HandleAsync_PhoneQuotaExceeded_ThrottlesEvenWithAFreshContextIdEachTime()
    {
        const string phone = "905550000005";
        for (var i = 0; i < Otp.MaxSendsPerPhonePerWindow; i++)
        {
            var allowed = await SendAsync(new SendPhoneOtpRequest(phone, Purpose, ContextId: $"ctx-{i}"));
            Assert.Equal(SmsOtpDispatchOutcome.Sent, allowed.Outcome);
        }

        SmsGateway.ClearReceivedCalls();

        SendPhoneOtpResponse overCap;
        using (Act())
        {
            overCap = await SendAsync(new SendPhoneOtpRequest(phone, Purpose, ContextId: "ctx-over-cap"));
        }

        Assert.Equal(SmsOtpDispatchOutcome.Throttled, overCap.Outcome);
        await SmsGateway.DidNotReceiveWithAnyArgs().SendAsync(default!, default);
    }

    [Fact]
    public async Task HandleAsync_GatewayRejectsTheMessage_ReturnsProviderUnavailable()
    {
        const string phone = "905550000010";
        SmsGateway.SendAsync(Arg.Any<SmsMessage>(), Arg.Any<CancellationToken>()).Returns(SmsErrors.Rejected);

        SendPhoneOtpResponse response;
        using (Act())
        {
            response = await SendAsync(new SendPhoneOtpRequest(phone, Purpose));
        }

        Assert.Equal(SmsOtpDispatchOutcome.ProviderUnavailable, response.Outcome);
    }

    [Fact]
    public async Task HandleAsync_GatewayUnavailable_ReturnsProviderUnavailable()
    {
        const string phone = "905550000006";
        SmsGateway.SendAsync(Arg.Any<SmsMessage>(), Arg.Any<CancellationToken>()).Returns(SmsErrors.ProviderUnavailable);

        SendPhoneOtpResponse response;
        using (Act())
        {
            response = await SendAsync(new SendPhoneOtpRequest(phone, Purpose));
        }

        Assert.Equal(SmsOtpDispatchOutcome.ProviderUnavailable, response.Outcome);
    }

    /// <summary>A failed send must not lock the user out of a retry and must not count against the phone quota.</summary>
    [Fact]
    public async Task HandleAsync_GatewayFailedBefore_LeavesNeitherTheResendGuardNorTheQuotaUsed()
    {
        const string phone = "905550000007";
        var request = new SendPhoneOtpRequest(phone, Purpose);
        SmsGateway.SendAsync(Arg.Any<SmsMessage>(), Arg.Any<CancellationToken>()).Returns(SmsErrors.ProviderUnavailable);
        for (var i = 0; i < Otp.MaxSendsPerPhonePerWindow + 1; i++)
        {
            Assert.Equal(SmsOtpDispatchOutcome.ProviderUnavailable, (await SendAsync(request)).Outcome);
        }

        SmsGateway.SendAsync(Arg.Any<SmsMessage>(), Arg.Any<CancellationToken>()).Returns(Result.Success);

        SendPhoneOtpResponse retry;
        using (Act())
        {
            retry = await SendAsync(request);
        }

        Assert.Equal(SmsOtpDispatchOutcome.Sent, retry.Outcome);
    }

    [Fact]
    public async Task HandleAsync_GatewayThrottled_ReturnsThrottled()
    {
        const string phone = "905550000008";
        SmsGateway.SendAsync(Arg.Any<SmsMessage>(), Arg.Any<CancellationToken>()).Returns(SmsErrors.Throttled);

        SendPhoneOtpResponse response;
        using (Act())
        {
            response = await SendAsync(new SendPhoneOtpRequest(phone, Purpose));
        }

        Assert.Equal(SmsOtpDispatchOutcome.Throttled, response.Outcome);
    }

    /// <summary>
    ///     Not an act: a host cannot be started without a template for its default culture, so the handler is given a
    ///     default culture the templates do not cover.
    /// </summary>
    [Fact]
    public async Task HandleAsync_NoLanguageAndNoTemplateForTheDefaultCulture_Throws()
    {
        var handler = ActivatorUtilities.CreateInstance<SendPhoneOtpRequestHandler>(
            Root, Options.Create(new ResxLocalizationOptions { DefaultCulture = "fr" }));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.HandleAsync(new SendPhoneOtpRequest("905550000009", Purpose), CancellationToken.None));
    }
}

#pragma warning restore CA1707
