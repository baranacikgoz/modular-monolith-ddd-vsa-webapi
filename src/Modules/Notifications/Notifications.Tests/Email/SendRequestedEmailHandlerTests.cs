using Common.Domain.ResultMonad;
using Common.IntegrationEvents;
using Common.Tests.Helpers;
using Notifications.Application.Email;
using Notifications.Infrastructure.Email;
using Notifications.Tests.Support;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace Notifications.Tests.Email;

/// <summary>An e-mail another module asked for is sent with its files, and the module hears what became of it.</summary>
[Collection("IntegrationTestCollection")]
public sealed class SendRequestedEmailHandlerTests(NotificationsTestFactory factory) : NotificationsTest(factory)
{
    private const string Address = "one@example.com";

    private static EmailRequestedIntegrationEvent Request(params StoredEmailAttachment[] attachments) =>
        new(TestIds.Named("SendRequestedEmailHandlerTests.request"), Address, "Reports", "Your report", "<p>Attached</p>", "Attached", attachments);

    private async Task DeliverAsync(EmailRequestedIntegrationEvent @event)
    {
        using (Act())
        {
            await ConsumerHarness.DeliverAsync<SendRequestedEmailHandler, EmailRequestedIntegrationEvent>(Root, @event);
        }
    }

    private void Stored(string objectKey, byte[] content) =>
        PrivateStore.DownloadAsync(objectKey, Arg.Any<CancellationToken>()).Returns(_ => new MemoryStream(content));

    [Fact]
    public async Task Consume_RequestWithFiles_SendsThemAndSaysItWasSent()
    {
        var report = "%PDF-1.7 report"u8.ToArray();
        Stored("reports/1.pdf", report);
        EmailMessage? sent = null;
        await EmailGateway.SendAsync(Arg.Do<EmailMessage>(message => sent = message), Arg.Any<CancellationToken>());
        var request = Request(new StoredEmailAttachment("report.pdf", "reports/1.pdf"));

        await DeliverAsync(request);

        Assert.NotNull(sent);
        Assert.Equal(
            (Address, "Reports", "Your report", "<p>Attached</p>", "Attached"),
            (sent.To, sent.SenderName, sent.Subject, sent.HtmlBody, sent.TextBody));
        var file = Assert.Single(sent.Attachments);
        Assert.Equal("report.pdf", file.FileName);
        Assert.Equal(report, file.Content.ToArray());
        Assert.Equal(request.RequestId, Assert.Single(await OutboxQueue.QueuedEventsAsync<EmailSentIntegrationEvent>(Root)).RequestId);
        Assert.Empty(await OutboxQueue.QueuedEventsAsync<EmailNotSentIntegrationEvent>(Root));
    }

    [Theory]
    [InlineData(nameof(EmailErrors.Rejected))]
    [InlineData(nameof(EmailErrors.Throttled))]
    [InlineData(nameof(EmailErrors.ProviderUnavailable))]
    public async Task Consume_GatewayRefuses_SaysWhyAndDoesNotTryAgain(string reason)
    {
        Error[] refusals = [EmailErrors.Rejected, EmailErrors.Throttled, EmailErrors.ProviderUnavailable];
        EmailGateway.SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>()).Returns(refusals.Single(error => error.Key == reason));
        var request = Request();

        await DeliverAsync(request);

        var answer = Assert.Single(await OutboxQueue.QueuedEventsAsync<EmailNotSentIntegrationEvent>(Root));
        Assert.Equal((request.RequestId, reason), (answer.RequestId, answer.Reason));
        Assert.Empty(await OutboxQueue.QueuedEventsAsync<EmailSentIntegrationEvent>(Root));
        await EmailGateway.Received(1).SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>());
    }

    /// <summary>The provider may have taken the e-mail, so "sent" and "not sent" would both be a guess.</summary>
    [Fact]
    public async Task Consume_GatewayDoesNotAnswerInTime_SaysNothingAndDoesNotTryAgain()
    {
        EmailGateway.SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>()).Returns(EmailErrors.OutcomeUnknown);

        await DeliverAsync(Request());

        Assert.Empty(await OutboxQueue.QueuedEventsAsync<EmailSentIntegrationEvent>(Root));
        Assert.Empty(await OutboxQueue.QueuedEventsAsync<EmailNotSentIntegrationEvent>(Root));
        await EmailGateway.Received(1).SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>());
    }

    /// <summary>Nothing was sent yet, so the delivery may fail and be repeated.</summary>
    [Fact]
    public async Task Consume_FileCannotBeRead_SendsNothingAndFailsTheDelivery()
    {
        PrivateStore.DownloadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).ThrowsAsync(new IOException("store down"));

        await Assert.ThrowsAsync<IOException>(() => DeliverAsync(Request(new StoredEmailAttachment("report.pdf", "reports/1.pdf"))));

        await EmailGateway.DidNotReceive().SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>());
        Assert.Empty(await OutboxQueue.QueuedEventsAsync<EmailNotSentIntegrationEvent>(Root));
    }

    [Fact]
    public async Task Consume_SameRequestDeliveredTwice_SendsOneEmail()
    {
        var request = Request();
        await DeliverAsync(request);
        await ConsumerHarness.ForgetAsync<SendRequestedEmailHandler>(Root, request);

        await ConsumerHarness.DeliverAsync<SendRequestedEmailHandler, EmailRequestedIntegrationEvent>(Root, request);

        await EmailGateway.Received(1).SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>());
        Assert.Single(await OutboxQueue.QueuedEventsAsync<EmailSentIntegrationEvent>(Root));
    }
}
