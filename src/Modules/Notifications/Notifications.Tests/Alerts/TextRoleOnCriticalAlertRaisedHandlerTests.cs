using Common.Application.Auth;
using Common.Domain.ResultMonad;
using Common.Domain.StronglyTypedIds;
using Common.IntegrationEvents;
using Common.Tests.Helpers;
using Common.Tests.Scenarios;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Notifications.Application.Persistence;
using Notifications.Application.Sms;
using Notifications.Domain.Alerts;
using Notifications.Infrastructure.Alerts;
using Notifications.Tests.Support;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace Notifications.Tests.Alerts;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>A critical alert addressed to a role is texted to the phone numbers of the projected recipients, once.</summary>
[Collection("IntegrationTestCollection")]
public sealed class TextRoleOnCriticalAlertRaisedHandlerTests(NotificationsTestFactory factory) : NotificationsTest(factory)
{
    private const string FirstPhone = "905550000001";
    private const string SecondPhone = "905550000002";

    private static CriticalAlertRaisedIntegrationEvent Alert(string roleName = KeycloakRoles.Staff) =>
        new(roleName, "Disk almost full", "The data disk is 98% full.");

    private async Task SeedRecipientsAsync(params AlertContact?[] contacts)
    {
        var db = Scope.ServiceProvider.GetRequiredService<INotificationsDbContext>();
        foreach (var contact in contacts)
        {
            db.AlertRecipients.Add(AlertRecipient.Create(new ApplicationUserId(TestIds.Next()), contact!, HostNow));
        }

        await db.SaveChangesAsync();
    }

    private Task SeedPhonesAsync(params string[] phoneNumbers) =>
        SeedRecipientsAsync([.. phoneNumbers.Select(phoneNumber => AlertContact.Of(null, phoneNumber))]);

    private Task DeliverAsync(CriticalAlertRaisedIntegrationEvent @event) =>
        ConsumerHarness.DeliverAsync<TextRoleOnCriticalAlertRaisedHandler, CriticalAlertRaisedIntegrationEvent>(Root, @event);

    private async Task ReceivedAsync(int times, string phoneNumber) =>
        await SmsGateway.Received(times).SendAsync(Arg.Is<SmsMessage>(m => m.PhoneNumber == phoneNumber), Arg.Any<CancellationToken>());

    [Fact]
    public void Handler_IsRegisteredAsAConsumerInTheContainer()
    {
        Assert.NotNull(Scope.ServiceProvider.GetService<TextRoleOnCriticalAlertRaisedHandler>());
    }

    [Fact]
    public async Task Consume_AlertForTheRoleWithAList_TextsEveryPhoneNumberInTheDefaultCulture()
    {
        await SeedRecipientsAsync(
            AlertContact.Of("one@example.com", FirstPhone), AlertContact.Of(null, SecondPhone), AlertContact.Of("mail-only@example.com", null));

        using (Act())
        {
            await DeliverAsync(Alert());
        }

        await SmsGateway.Received(2).SendAsync(Arg.Any<SmsMessage>(), Arg.Any<CancellationToken>());
        await SmsGateway.Received(1).SendAsync(
            new SmsMessage(FirstPhone, "Kritik uyarı: Disk almost full. The data disk is 98% full.", SmsCategory.Transactional),
            Arg.Any<CancellationToken>());
        await ReceivedAsync(1, SecondPhone);
    }

    /// <summary>The realm keeps an email address unique but not a phone number, so one person can hold the role with two accounts.</summary>
    [Fact]
    public async Task Consume_TwoRecipientsWithOnePhoneNumber_TextsItOnce()
    {
        await SeedPhonesAsync(FirstPhone, FirstPhone);

        using (Act())
        {
            await DeliverAsync(Alert());
        }

        await ReceivedAsync(1, FirstPhone);
    }

    [Fact]
    public async Task Consume_LineBreaksAndPlaceholdersInTheAlert_AreFlattenedAndNotFilledAgain()
    {
        await SeedPhonesAsync(FirstPhone);

        using (Act())
        {
            await DeliverAsync(new CriticalAlertRaisedIntegrationEvent(KeycloakRoles.Staff, "Queue {1}\r\nstuck", "Retry\nnow"));
        }

        await SmsGateway.Received(1).SendAsync(
            Arg.Is<SmsMessage>(m => m.Text == "Kritik uyarı: Queue {1} stuck. Retry now"), Arg.Any<CancellationToken>());
    }

    /// <summary>A refused SMS must not throw, which would text the others again, and must not stop the numbers after it.</summary>
    [Theory]
    [InlineData(nameof(SmsErrors.ProviderUnavailable))]
    [InlineData(nameof(SmsErrors.Rejected))]
    [InlineData(nameof(SmsErrors.Throttled))]
    public async Task Consume_OneSmsIsRefused_StillTextsTheOtherNumberAndDoesNotThrow(string refusal)
    {
        await SeedPhonesAsync(FirstPhone, SecondPhone);
        Error[] refusals = [SmsErrors.ProviderUnavailable, SmsErrors.Rejected, SmsErrors.Throttled];
        SmsGateway.SendAsync(Arg.Is<SmsMessage>(m => m.PhoneNumber == FirstPhone), Arg.Any<CancellationToken>())
            .Returns(refusals.Single(known => known.Key == refusal));

        using (Act())
        {
            await DeliverAsync(Alert());
        }

        await ReceivedAsync(1, FirstPhone);
        await ReceivedAsync(1, SecondPhone);
    }

    [Fact]
    public async Task Consume_OneSmsThrows_StillTextsTheOtherNumberAndDoesNotThrow()
    {
        await SeedPhonesAsync(FirstPhone, SecondPhone);
        SmsGateway.SendAsync(Arg.Is<SmsMessage>(m => m.PhoneNumber == FirstPhone), Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("provider down"));

        using (Act())
        {
            await DeliverAsync(Alert());
        }

        await ReceivedAsync(1, SecondPhone);
    }

    [Fact]
    public async Task Consume_NobodyHasAPhoneNumber_TextsNobody()
    {
        await SeedRecipientsAsync(AlertContact.Of("mail-only@example.com", null));

        using (Act())
        {
            await DeliverAsync(Alert());
        }

        await SmsGateway.DidNotReceiveWithAnyArgs().SendAsync(default!, default);
    }

    /// <summary>The projected list belongs to one role: an alert for another role texts nobody.</summary>
    [Fact]
    public async Task Consume_AlertForAnotherRole_TextsNobody()
    {
        await SeedPhonesAsync(FirstPhone);

        using (Act())
        {
            await DeliverAsync(Alert(KeycloakRoles.StoreOwner));
        }

        await SmsGateway.DidNotReceiveWithAnyArgs().SendAsync(default!, default);
    }

    [Fact]
    public async Task Consume_SameEventTwice_TextsOnce()
    {
        await SeedPhonesAsync(FirstPhone);
        var @event = Alert();
        await DeliverAsync(@event);

        using (Act())
        {
            await DeliverAsync(@event);
        }

        await ReceivedAsync(1, FirstPhone);
    }

    [Fact]
    public async Task Consume_OneRefusedAndOneThrowing_LogsAWarningForEachWithoutThePhoneNumber()
    {
        await SeedPhonesAsync(FirstPhone, SecondPhone);
        SmsGateway.SendAsync(Arg.Is<SmsMessage>(m => m.PhoneNumber == FirstPhone), Arg.Any<CancellationToken>())
            .Returns(SmsErrors.Throttled);
        SmsGateway.SendAsync(Arg.Is<SmsMessage>(m => m.PhoneNumber == SecondPhone), Arg.Any<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("provider down"));
        using var log = new LogCapture();
        using var loggers = LoggerFactory.Create(builder => builder.AddProvider(log));
        await using var scope = Root.CreateAsyncScope();
        var handler = ActivatorUtilities.CreateInstance<TextRoleOnCriticalAlertRaisedHandler>(
            scope.ServiceProvider, loggers.CreateLogger<TextRoleOnCriticalAlertRaisedHandler>());
        var context = Substitute.For<ConsumeContext<CriticalAlertRaisedIntegrationEvent>>();
        context.Message.Returns(Alert());
        context.CancellationToken.Returns(CancellationToken.None);

        using (Act())
        {
            ScenarioActs.Consumer(Root, typeof(TextRoleOnCriticalAlertRaisedHandler));
            await handler.Consume(context);
        }

        Assert.Equal(2, log.Warnings.Count);
        Assert.Contains(log.Warnings, w => w.Contains($"SMS was not sent: {SmsErrors.Throttled.Key}", StringComparison.Ordinal));
        Assert.Contains(log.Warnings, w => w.EndsWith("SMS threw.", StringComparison.Ordinal));
        Assert.DoesNotContain(log.Warnings, w => w.Contains("90555", StringComparison.Ordinal));
    }
}

#pragma warning restore CA1707
