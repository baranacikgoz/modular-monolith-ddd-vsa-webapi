using Common.Application.Auth;
using Common.Domain.ResultMonad;
using Common.Domain.StronglyTypedIds;
using Common.IntegrationEvents;
using Common.Tests.Helpers;
using Common.Tests.Scenarios;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Notifications.Application.Email;
using Notifications.Application.Hubs;
using Notifications.Application.Persistence;
using Notifications.Domain.Alerts;
using Notifications.Infrastructure.Alerts;
using Notifications.Infrastructure.Hubs;
using Notifications.Tests.Support;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace Notifications.Tests.Alerts;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>A critical alert addressed to a role is pushed to the role's connected users and emailed to the projected recipients, once.</summary>
[Collection("IntegrationTestCollection")]
public sealed class NotifyRoleOnCriticalAlertRaisedHandlerTests(NotificationsTestFactory factory) : NotificationsTest(factory)
{
    private static CriticalAlertRaisedIntegrationEvent Alert(string roleName = KeycloakRoles.Staff) =>
        new(roleName, "Disk almost full", "The data disk is 98% full.");

    private async Task SeedRecipientsAsync(params string[] emails)
    {
        var db = Scope.ServiceProvider.GetRequiredService<INotificationsDbContext>();
        foreach (var email in emails)
        {
            db.AlertRecipients.Add(AlertRecipient.Create(new ApplicationUserId(TestIds.Next()), AlertContact.Of(email, null)!, HostNow));
        }

        await db.SaveChangesAsync();
    }

    private Task DeliverAsync(CriticalAlertRaisedIntegrationEvent @event) =>
        ConsumerHarness.DeliverAsync<NotifyRoleOnCriticalAlertRaisedHandler, CriticalAlertRaisedIntegrationEvent>(Root, @event);

    [Fact]
    public void Handler_IsRegisteredAsAConsumerInTheContainer()
    {
        var handler = Scope.ServiceProvider.GetService<NotifyRoleOnCriticalAlertRaisedHandler>();

        Assert.NotNull(handler);
    }

    [Fact]
    public async Task Consume_AlertForTheRoleWithAnEmailList_PushesToTheRoleGroupAndEmailsEveryRecipient()
    {
        await SeedRecipientsAsync("one@example.com", "two@example.com");
        var @event = Alert();

        using (Act())
        {
            await DeliverAsync(@event);
        }

        await Dispatcher.Received(1).SendToGroupAsync(
            NotificationGroupName.ForRole(KeycloakRoles.Staff),
            Arg.Is<NotificationPayload>(p => p.Type == NotifyRoleOnCriticalAlertRaisedHandler.PayloadType
                                             && p.ResourceId == @event.Id.ToString()
                                             && p.Title == @event.Title
                                             && p.Message == @event.Message),
            Arg.Any<CancellationToken>());
        await EmailGateway.Received(1).SendAsync(
            Arg.Is<EmailMessage>(m => m.To == "one@example.com"
                                      && m.Subject == "[Critical alert] Disk almost full"
                                      && m.HtmlBody == "<h3>Disk almost full</h3><p>The data disk is 98% full.</p>"
                                      && m.TextBody == "Disk almost full\n\nThe data disk is 98% full."),
            Arg.Any<CancellationToken>());
        await EmailGateway.Received(1).SendAsync(Arg.Is<EmailMessage>(m => m.To == "two@example.com"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Consume_TitleAndMessageWithMarkup_AreEncodedInTheHtmlBodyAndFlattenedInTheSubject()
    {
        await SeedRecipientsAsync("one@example.com");
        var @event = new CriticalAlertRaisedIntegrationEvent(KeycloakRoles.Staff, "Queue {1}\r\n<b>stuck</b>", "Retry <script>x</script>");

        using (Act())
        {
            await DeliverAsync(@event);
        }

        await EmailGateway.Received(1).SendAsync(
            Arg.Is<EmailMessage>(m => m.Subject == "[Critical alert] Queue {1} <b>stuck</b>"
                                      && m.HtmlBody == "<h3>Queue {1}\r\n&lt;b&gt;stuck&lt;/b&gt;</h3><p>Retry &lt;script&gt;x&lt;/script&gt;</p>"
                                      && m.TextBody == "Queue {1}\r\n<b>stuck</b>\n\nRetry <script>x</script>"),
            Arg.Any<CancellationToken>());
    }

    /// <summary>A failing push must not throw: a retry of the consumer would mail the recipients twice.</summary>
    [Fact]
    public async Task Consume_PushThrows_StillEmailsEveryRecipientAndDoesNotThrow()
    {
        await SeedRecipientsAsync("one@example.com", "two@example.com");
        Dispatcher.SendToGroupAsync(Arg.Any<string>(), Arg.Any<NotificationPayload>(), Arg.Any<CancellationToken>())
            .Throws(new InvalidOperationException("hub down"));

        using (Act())
        {
            await DeliverAsync(Alert());
        }

        await EmailGateway.Received(2).SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>());
    }

    /// <summary>A refused email must not throw and must not stop the addresses after it.</summary>
    [Fact]
    public async Task Consume_OneEmailIsRefused_StillSendsToTheOtherRecipientAndDoesNotThrow()
    {
        await SeedRecipientsAsync("bad@example.com", "good@example.com");
        EmailGateway.SendAsync(Arg.Is<EmailMessage>(m => m.To == "bad@example.com"), Arg.Any<CancellationToken>()).Returns(EmailErrors.Throttled);
        EmailGateway.SendAsync(Arg.Is<EmailMessage>(m => m.To == "good@example.com"), Arg.Any<CancellationToken>()).Returns(Result.Success);

        using (Act())
        {
            await DeliverAsync(Alert());
        }

        await EmailGateway.Received(1).SendAsync(Arg.Is<EmailMessage>(m => m.To == "good@example.com"), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(nameof(EmailErrors.ProviderUnavailable))]
    [InlineData(nameof(EmailErrors.Rejected))]
    [InlineData(nameof(EmailErrors.OutcomeUnknown))]
    public async Task Consume_TheProviderFailsOneEmail_StillSendsToTheOtherRecipientAndDoesNotThrow(string failure)
    {
        await SeedRecipientsAsync("bad@example.com", "good@example.com");
        Error[] failures = [EmailErrors.ProviderUnavailable, EmailErrors.Rejected, EmailErrors.OutcomeUnknown];
        var error = failures.Single(known => known.Key == failure);
        EmailGateway.SendAsync(Arg.Is<EmailMessage>(m => m.To == "bad@example.com"), Arg.Any<CancellationToken>()).Returns(error);

        using (Act())
        {
            await DeliverAsync(Alert());
        }

        await EmailGateway.Received(1).SendAsync(Arg.Is<EmailMessage>(m => m.To == "good@example.com"), Arg.Any<CancellationToken>());
    }

    /// <summary>A gateway that throws must not throw out of the consumer either.</summary>
    [Fact]
    public async Task Consume_OneEmailThrows_StillSendsToTheOtherRecipientAndDoesNotThrow()
    {
        await SeedRecipientsAsync("bad@example.com", "good@example.com");
        EmailGateway.SendAsync(Arg.Is<EmailMessage>(m => m.To == "bad@example.com"), Arg.Any<CancellationToken>())
            .Throws(new InvalidOperationException("provider down"));

        using (Act())
        {
            await DeliverAsync(Alert());
        }

        await EmailGateway.Received(1).SendAsync(Arg.Is<EmailMessage>(m => m.To == "good@example.com"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Consume_RecipientWithOnlyAPhoneNumber_IsNotEmailed()
    {
        await SeedRecipientsAsync("one@example.com");
        var db = Scope.ServiceProvider.GetRequiredService<INotificationsDbContext>();
        db.AlertRecipients.Add(AlertRecipient.Create(new ApplicationUserId(TestIds.Next()), AlertContact.Of(null, "905550000001")!, HostNow));
        await db.SaveChangesAsync();

        using (Act())
        {
            await DeliverAsync(Alert());
        }

        await EmailGateway.Received(1).SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>());
        await EmailGateway.Received(1).SendAsync(Arg.Is<EmailMessage>(m => m.To == "one@example.com"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Consume_NoRecipients_StillPushesAndSendsNoEmail()
    {
        using (Act())
        {
            await DeliverAsync(Alert());
        }

        await Dispatcher.Received(1).SendToGroupAsync(Arg.Any<string>(), Arg.Any<NotificationPayload>(), Arg.Any<CancellationToken>());
        await EmailGateway.DidNotReceiveWithAnyArgs().SendAsync(default!, default);
    }

    /// <summary>The projected list belongs to one role: an alert for another role is pushed to that role's group and mails nobody.</summary>
    [Fact]
    public async Task Consume_AlertForAnotherRole_PushesToThatRoleOnlyAndSendsNoEmail()
    {
        await SeedRecipientsAsync("one@example.com");

        using (Act())
        {
            await DeliverAsync(Alert(KeycloakRoles.StoreOwner));
        }

        await Dispatcher.Received(1).SendToGroupAsync(
            NotificationGroupName.ForRole(KeycloakRoles.StoreOwner), Arg.Any<NotificationPayload>(), Arg.Any<CancellationToken>());
        await EmailGateway.DidNotReceiveWithAnyArgs().SendAsync(default!, default);
    }

    [Fact]
    public async Task Consume_SameEventTwice_AlertsOnce()
    {
        await SeedRecipientsAsync("one@example.com");
        var @event = Alert();
        await DeliverAsync(@event);

        using (Act())
        {
            await DeliverAsync(@event);
        }

        await EmailGateway.Received(1).SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Consume_EveryChannelFails_LogsAWarningForEachAndDoesNotThrow()
    {
        await SeedRecipientsAsync("refused@example.com", "throwing@example.com");
        Dispatcher.SendToGroupAsync(Arg.Any<string>(), Arg.Any<NotificationPayload>(), Arg.Any<CancellationToken>())
            .Throws(new InvalidOperationException("hub down"));
        EmailGateway.SendAsync(Arg.Is<EmailMessage>(m => m.To == "refused@example.com"), Arg.Any<CancellationToken>())
            .Returns(EmailErrors.Throttled);
        EmailGateway.SendAsync(Arg.Is<EmailMessage>(m => m.To == "throwing@example.com"), Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("provider down"));
        using var log = new LogCapture();
        using var loggers = LoggerFactory.Create(builder => builder.AddProvider(log));
        await using var scope = Root.CreateAsyncScope();
        var handler = ActivatorUtilities.CreateInstance<NotifyRoleOnCriticalAlertRaisedHandler>(
            scope.ServiceProvider, loggers.CreateLogger<NotifyRoleOnCriticalAlertRaisedHandler>());
        var context = Substitute.For<ConsumeContext<CriticalAlertRaisedIntegrationEvent>>();
        context.Message.Returns(Alert());
        context.CancellationToken.Returns(CancellationToken.None);

        using (Act())
        {
            ScenarioActs.Consumer(Root, typeof(NotifyRoleOnCriticalAlertRaisedHandler));
            await handler.Consume(context);
        }

        Assert.Equal(3, log.Warnings.Count);
        Assert.Contains(log.Warnings, w => w.StartsWith("Pushing the critical alert", StringComparison.Ordinal));
        Assert.Contains(log.Warnings, w => w.Contains($"email was not sent: {EmailErrors.Throttled.Key}", StringComparison.Ordinal));
        Assert.Contains(log.Warnings, w => w.EndsWith("email threw.", StringComparison.Ordinal));
    }
}

#pragma warning restore CA1707
