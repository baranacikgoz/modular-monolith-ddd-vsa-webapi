using Common.Application.Options;
using Common.Domain.ResultMonad;
using Common.InterModuleRequests.Notifications;
using Common.Tests.Scenarios;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Notifications.Application.Email;
using Notifications.Application.Otp;
using Notifications.Infrastructure.InterModuleRequestHandlers;
using Notifications.Tests.Support;
using NSubstitute;
using Xunit;

namespace Notifications.Tests.InterModuleRequestHandlers;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     Sending an OTP by e-mail against the host: the code the host is configured to issue (<c>OtpOptions.DummyCode</c>), the
///     templates and quotas of its configuration. Each test uses an address of its own, because the cache is not emptied
///     between tests.
/// </summary>
[Collection("IntegrationTestCollection")]
public sealed class SendEmailOtpRequestHandlerTests(NotificationsTestFactory factory) : NotificationsTest(factory)
{
    private const string Purpose = "email_verification";
    private const string IssuedCode = "123456";

    private OtpOptions Otp => Root.GetRequiredService<IOptions<OtpOptions>>().Value;

    private Task<SendEmailOtpResponse> SendAsync(SendEmailOtpRequest request) =>
        ScenarioActs.RequestHandlerAsync<SendEmailOtpRequestHandler, SendEmailOtpRequest, SendEmailOtpResponse>(Root, request);

    /// <summary>The template of the language the host falls back to.</summary>
    private EmailTemplate DefaultTemplate()
    {
        var language = Root.GetRequiredService<IOptions<ResxLocalizationOptions>>().Value.DefaultCulture;
        return Root.GetRequiredService<IOptions<EmailOptions>>().Value.Templates.Otp[language];
    }

    private async Task<OtpVerificationOutcome> VerifyAsync(string email, string code, string? contextId = null) =>
        await Root.GetRequiredService<IOtpService>().VerifyThenRemoveAsync(email, code, Purpose, contextId, CancellationToken.None);

    [Fact]
    public async Task HandleAsync_FirstSend_StoresTheCodeAndSendsTheTemplateOfTheDefaultCulture()
    {
        const string email = "first-send@example.com";
        var template = DefaultTemplate();

        SendEmailOtpResponse response;
        using (Act())
        {
            response = await SendAsync(new SendEmailOtpRequest(email, Purpose));
        }

        Assert.Equal(EmailOtpDispatchOutcome.Sent, response.Outcome);
        await EmailGateway.Received(1).SendAsync(
            Arg.Is<EmailMessage>(m =>
                m.To == email
                && m.Subject == template.Subject.Replace("{0}", IssuedCode, StringComparison.Ordinal)
                && m.HtmlBody == template.HtmlBody.Replace("{0}", IssuedCode, StringComparison.Ordinal)),
            Arg.Any<CancellationToken>());
        Assert.Equal(OtpVerificationOutcome.Success, await VerifyAsync(email, IssuedCode));
    }

    [Fact]
    public async Task HandleAsync_TemplateWithBracesAndNoTextBody_FillsTheCodeWithoutFormattingAndSendsNullTextBody()
    {
        const string email = "braces@example.com";

        SendEmailOtpResponse response;
        using (Act())
        {
            response = await SendAsync(new SendEmailOtpRequest(email, Purpose, Language: "de"));
        }

        Assert.Equal(EmailOtpDispatchOutcome.Sent, response.Outcome);
        await EmailGateway.Received(1).SendAsync(
            Arg.Is<EmailMessage>(m =>
                m.Subject == "Dein Code: 123456"
                && m.HtmlBody == "<style>p{font-weight:bold}</style><p>123456</p>"
                && m.TextBody == null),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_LanguageWithoutATemplate_FallsBackToTheTemplateOfTheDefaultCulture()
    {
        const string email = "fallback@example.com";
        var template = DefaultTemplate();

        SendEmailOtpResponse response;
        using (Act())
        {
            response = await SendAsync(new SendEmailOtpRequest(email, Purpose, Language: "fr"));
        }

        Assert.Equal(EmailOtpDispatchOutcome.Sent, response.Outcome);
        await EmailGateway.Received(1).SendAsync(
            Arg.Is<EmailMessage>(m => m.Subject == template.Subject.Replace("{0}", IssuedCode, StringComparison.Ordinal)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HandleAsync_SecondCallWithinResendInterval_ReturnsThrottledWithoutCallingGateway()
    {
        const string email = "resend@example.com";
        var request = new SendEmailOtpRequest(email, Purpose);
        await SendAsync(request);
        EmailGateway.ClearReceivedCalls();

        SendEmailOtpResponse second;
        using (Act())
        {
            second = await SendAsync(request);
        }

        Assert.Equal(EmailOtpDispatchOutcome.Throttled, second.Outcome);
        await EmailGateway.DidNotReceiveWithAnyArgs().SendAsync(default!, default);
    }

    [Fact]
    public async Task HandleAsync_EmailQuotaExceeded_ThrottlesEvenWithAFreshContextIdEachTime()
    {
        const string email = "quota@example.com";
        for (var i = 0; i < Otp.MaxSendsPerEmailPerWindow; i++)
        {
            var allowed = await SendAsync(new SendEmailOtpRequest(email, Purpose, ContextId: $"ctx-{i}"));
            Assert.Equal(EmailOtpDispatchOutcome.Sent, allowed.Outcome);
        }

        EmailGateway.ClearReceivedCalls();

        SendEmailOtpResponse overCap;
        using (Act())
        {
            overCap = await SendAsync(new SendEmailOtpRequest(email, Purpose, ContextId: "ctx-over-cap"));
        }

        Assert.Equal(EmailOtpDispatchOutcome.Throttled, overCap.Outcome);
        await EmailGateway.DidNotReceiveWithAnyArgs().SendAsync(default!, default);
    }

    [Fact]
    public async Task HandleAsync_GatewayRejectsTheMessage_ReturnsProviderUnavailable()
    {
        const string email = "rejected@example.com";
        EmailGateway.SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>()).Returns(EmailErrors.Rejected);

        SendEmailOtpResponse response;
        using (Act())
        {
            response = await SendAsync(new SendEmailOtpRequest(email, Purpose));
        }

        Assert.Equal(EmailOtpDispatchOutcome.ProviderUnavailable, response.Outcome);
    }

    [Fact]
    public async Task HandleAsync_GatewayUnavailable_ReturnsProviderUnavailable()
    {
        const string email = "unavailable@example.com";
        EmailGateway.SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>()).Returns(EmailErrors.ProviderUnavailable);

        SendEmailOtpResponse response;
        using (Act())
        {
            response = await SendAsync(new SendEmailOtpRequest(email, Purpose));
        }

        Assert.Equal(EmailOtpDispatchOutcome.ProviderUnavailable, response.Outcome);
    }

    /// <summary>The code may still arrive, and the user can ask for another at once.</summary>
    [Fact]
    public async Task HandleAsync_GatewayDoesNotAnswerInTime_ReturnsProviderUnavailable()
    {
        const string email = "unknown@example.com";
        EmailGateway.SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>()).Returns(EmailErrors.OutcomeUnknown);

        SendEmailOtpResponse response;
        using (Act())
        {
            response = await SendAsync(new SendEmailOtpRequest(email, Purpose));
        }

        Assert.Equal(EmailOtpDispatchOutcome.ProviderUnavailable, response.Outcome);
    }

    /// <summary>A failed send must not lock the user out of a retry and must not count against the address's quota.</summary>
    [Fact]
    public async Task HandleAsync_GatewayFailedBefore_LeavesNeitherTheResendGuardNorTheQuotaUsed()
    {
        const string email = "retry@example.com";
        var request = new SendEmailOtpRequest(email, Purpose);
        EmailGateway.SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>()).Returns(EmailErrors.ProviderUnavailable);
        for (var i = 0; i < Otp.MaxSendsPerEmailPerWindow + 1; i++)
        {
            Assert.Equal(EmailOtpDispatchOutcome.ProviderUnavailable, (await SendAsync(request)).Outcome);
        }

        EmailGateway.SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>()).Returns(Result.Success);

        SendEmailOtpResponse retry;
        using (Act())
        {
            retry = await SendAsync(request);
        }

        Assert.Equal(EmailOtpDispatchOutcome.Sent, retry.Outcome);
    }

    [Fact]
    public async Task HandleAsync_GatewayThrottled_ReturnsThrottled()
    {
        const string email = "gateway-throttled@example.com";
        EmailGateway.SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>()).Returns(EmailErrors.Throttled);

        SendEmailOtpResponse response;
        using (Act())
        {
            response = await SendAsync(new SendEmailOtpRequest(email, Purpose));
        }

        Assert.Equal(EmailOtpDispatchOutcome.Throttled, response.Outcome);
    }

    /// <summary>
    ///     Not an act: a host cannot be started without a template for its default culture, so the handler is given a
    ///     default culture the templates do not cover.
    /// </summary>
    [Fact]
    public async Task HandleAsync_NoLanguageAndNoTemplateForTheDefaultCulture_Throws()
    {
        var handler = ActivatorUtilities.CreateInstance<SendEmailOtpRequestHandler>(
            Root, Options.Create(new ResxLocalizationOptions { DefaultCulture = "fr" }));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.HandleAsync(new SendEmailOtpRequest("no-template@example.com", Purpose), CancellationToken.None));
    }

    /// <summary>Holds every message a moment, so requests that start together are really in flight together.</summary>
    private void SlowGateway() =>
        EmailGateway.SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>()).Returns(async _ =>
        {
            await Task.Delay(TimeSpan.FromMilliseconds(50));
            return Result.Success;
        });

    /// <summary>Not an act: an act is one entry point, and here several run at once.</summary>
    [Fact]
    public async Task HandleAsync_ManyRequestsAtOnce_NeverPassTheEmailQuota()
    {
        SlowGateway();
        const string email = "many-at-once@example.com";
        var limit = Root.GetRequiredService<IOptions<OtpOptions>>().Value.MaxSendsPerEmailPerWindow;

        var responses = await Task.WhenAll(Enumerable.Range(0, limit + 5)
            .Select(i => SendAsync(new SendEmailOtpRequest(email, Purpose, ContextId: $"ctx-{i}"))));

        Assert.Equal(limit, responses.Count(r => r.Outcome == EmailOtpDispatchOutcome.Sent));
        await EmailGateway.Received(limit).SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    ///     Not an act: nothing in the host makes its code store fail, so the handler is given one that does. Nothing was
    ///     sent, so the next try is neither too soon nor over the quota.
    /// </summary>
    [Fact]
    public async Task HandleAsync_TheCodeCouldNotBeStored_LeavesNeitherTheResendGuardNorTheQuotaUsed()
    {
        var request = new SendEmailOtpRequest("store-down@example.com", Purpose);
        var broken = Substitute.For<IOtpService>();
        broken.Generate().Returns("123456");
        broken.StoreAsync(default!, default!, default!, default, default, default)
            .ReturnsForAnyArgs(Task.FromException(new TimeoutException()));
        var handler = ActivatorUtilities.CreateInstance<SendEmailOtpRequestHandler>(Root, broken);
        for (var i = 0; i < Otp.MaxSendsPerEmailPerWindow + 1; i++)
        {
            await Assert.ThrowsAsync<TimeoutException>(() => handler.HandleAsync(request, CancellationToken.None));
        }

        Assert.Equal(EmailOtpDispatchOutcome.Sent, (await SendAsync(request)).Outcome);
    }
}

#pragma warning restore CA1707
