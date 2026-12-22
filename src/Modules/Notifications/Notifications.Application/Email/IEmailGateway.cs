using Common.Domain.Outbound;
using Common.Domain.ResultMonad;

namespace Notifications.Application.Email;

public sealed record EmailMessage(string To, string Subject, string HtmlBody, string? TextBody = null)
{
    /// <summary>The sender's name the recipient sees. Null for the one in EmailOptions. The sender's address is always the deployment's.</summary>
    public string? SenderName { get; init; }

    public IReadOnlyList<EmailAttachment> Attachments { get; init; } = [];
}

/// <summary>A file sent with a message.</summary>
/// <param name="FileName">The name the recipient sees. Its extension tells the provider the type of the file, and the provider refuses a type it does not know.</param>
public sealed record EmailAttachment(string FileName, ReadOnlyMemory<byte> Content);

[Outbound(OutboundKind.Sends)]
public interface IEmailGateway
{
    Task<Result> SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
