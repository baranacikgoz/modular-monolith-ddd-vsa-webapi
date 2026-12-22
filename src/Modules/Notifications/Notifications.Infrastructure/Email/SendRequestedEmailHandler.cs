using Common.Application.EventBus;
using Common.Application.Options;
using Common.Application.Persistence.Inbox;
using Common.Application.Storage;
using Common.IntegrationEvents;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Notifications.Application.Email;
using Notifications.Application.Persistence;
using ZiggyCreatures.Caching.Fusion;

namespace Notifications.Infrastructure.Email;

/// <summary>
///     Sends the e-mail another module asked for and answers what became of it. A refused send is an answer and not a failed
///     delivery: when it is asked again is the requester's to decide. The inbox row is saved before the send, so a delivery
///     that is repeated sends nothing. What fails after that row leaves the request without an answer, and the requester
///     asks again in its own time. A file that cannot be read fails before it, and the delivery is repeated.
/// </summary>
public sealed class SendRequestedEmailHandler(
    IEmailGateway emailGateway,
    IPrivateObjectStore objectStore,
    INotificationsDbContext dbContext,
    IIntegrationEventOutbox outbox,
    IFusionCache cache,
    IOptions<CachingOptions> cachingOptions,
    IInboxStore<INotificationsDbContext> inbox,
    ILogger<SendRequestedEmailHandler> logger
) : IntegrationEventHandlerBase<EmailRequestedIntegrationEvent>(cache, cachingOptions, inbox, logger)
{
    protected override async Task ProcessAsync(EmailRequestedIntegrationEvent @event, CancellationToken cancellationToken)
    {
        var attachments = new List<EmailAttachment>();
        foreach (var stored in @event.Attachments)
        {
            attachments.Add(new EmailAttachment(stored.FileName, await ReadAsync(stored.ObjectKey, cancellationToken)));
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        var sent = await emailGateway.SendAsync(
            new EmailMessage(@event.To, @event.Subject, @event.HtmlBody, @event.TextBody)
            {
                SenderName = @event.SenderName,
                Attachments = attachments
            },
            cancellationToken);

        if (sent.Error?.Key == EmailErrors.OutcomeUnknown.Key)
        {
            // Neither answer would be true. The requester hears nothing and asks again in its own time.
            return;
        }

        if (sent.Error is { } error)
        {
            outbox.Collect(new EmailNotSentIntegrationEvent(@event.RequestId, error.Key));
        }
        else
        {
            outbox.Collect(new EmailSentIntegrationEvent(@event.RequestId));
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<byte[]> ReadAsync(string objectKey, CancellationToken cancellationToken)
    {
        await using var content = await objectStore.DownloadAsync(objectKey, cancellationToken);
        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken);
        return buffer.ToArray();
    }
}
