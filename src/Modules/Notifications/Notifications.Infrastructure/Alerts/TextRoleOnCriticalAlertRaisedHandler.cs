using System.Globalization;
using Common.Application.EventBus;
using Common.Application.Options;
using Common.Application.Persistence.Inbox;
using Common.IntegrationEvents;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Notifications.Application.Persistence;
using Notifications.Application.Sms;
using ZiggyCreatures.Caching.Fusion;

namespace Notifications.Infrastructure.Alerts;

/// <summary>
///     Texts a critical alert to the phone numbers of the role that has a recipient list. A consumer of its own, beside
///     <see cref="NotifyRoleOnCriticalAlertRaisedHandler" />, so a slow or failing SMS provider holds back neither the push nor
///     the email. Best effort per number: a failure is logged and never thrown, because a retry of this consumer would text the
///     numbers that already got the alert again.
/// </summary>
public sealed partial class TextRoleOnCriticalAlertRaisedHandler(
    ISmsGateway smsGateway,
    AlertRecipientDirectory directory,
    IOptions<SmsOptions> smsOptions,
    IOptions<ResxLocalizationOptions> localizationOptions,
    IFusionCache cache,
    IOptions<CachingOptions> cachingOptions,
    IInboxStore<INotificationsDbContext> inbox,
    ILogger<TextRoleOnCriticalAlertRaisedHandler> logger
) : IntegrationEventHandlerBase<CriticalAlertRaisedIntegrationEvent>(cache, cachingOptions, inbox, logger)
{
    protected override async Task ProcessAsync(CriticalAlertRaisedIntegrationEvent @event, CancellationToken cancellationToken)
    {
        if (!directory.KeepsListOf(@event.RoleName))
        {
            LogNoPhoneListForRole(logger, @event.Id, @event.RoleName);
            return;
        }

        var phoneNumbers = await directory.PhoneNumbersAsync(cancellationToken);
        if (phoneNumbers.Count == 0)
        {
            LogNoRecipients(logger, @event.Id, @event.RoleName);
            return;
        }

        var text = AlertTemplate.Fill(Template(), @event.Title.ReplaceLineEndings(" "), @event.Message.ReplaceLineEndings(" "));
        foreach (var phoneNumber in phoneNumbers)
        {
            await SendAsync(@event, new SmsMessage(phoneNumber, text, SmsCategory.Transactional), cancellationToken);
        }
    }

    // The startup check of Sms/Setup.cs refuses a configuration without a text in the default culture.
    private string Template()
    {
        var language = new CultureInfo(localizationOptions.Value.DefaultCulture).TwoLetterISOLanguageName;
        return smsOptions.Value.Templates.CriticalAlert[language];
    }

    private async Task SendAsync(CriticalAlertRaisedIntegrationEvent @event, SmsMessage message, CancellationToken cancellationToken)
    {
        try
        {
            var sent = await smsGateway.SendAsync(message, cancellationToken);
            if (sent.Error is { } error)
            {
                LogSmsFailed(logger, @event.Id, error.Key);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LogSmsThrew(logger, @event.Id, ex);
        }
    }

    [LoggerMessage(Level = LogLevel.Information,
        Message = "Critical alert {AlertId} is addressed to role {RoleName}, which has no phone list; nobody was texted.")]
    private static partial void LogNoPhoneListForRole(ILogger logger, Guid alertId, string roleName);

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "Critical alert {AlertId} for role {RoleName} has no SMS recipient (no row of the alert recipients projection has a phone number).")]
    private static partial void LogNoRecipients(ILogger logger, Guid alertId, string roleName);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Critical alert {AlertId} SMS was not sent: {ErrorKey}.")]
    private static partial void LogSmsFailed(ILogger logger, Guid alertId, string errorKey);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Sending the critical alert {AlertId} SMS threw.")]
    private static partial void LogSmsThrew(ILogger logger, Guid alertId, Exception exception);
}
