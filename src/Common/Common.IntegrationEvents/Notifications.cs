using Common.Domain;
using Common.Domain.StronglyTypedIds;

namespace Common.IntegrationEvents;

/// <summary>
///     A condition that needs a human right now. Addressed by realm role name: Notifications pushes it to every
///     connected user holding <paramref name="RoleName" /> and emails the projected recipients of that role.
/// </summary>
[BusinessTerm("Hemen bir insanın ilgilenmesi gereken kritik uyarı verildi")]
public sealed record CriticalAlertRaisedIntegrationEvent(string RoleName, string Title, string Message) : IntegrationEvent;

/// <summary>
///     A module wants an e-mail sent. Notifications answers with <see cref="EmailSentIntegrationEvent" /> or
///     <see cref="EmailNotSentIntegrationEvent" />. No answer comes when the provider did not say in time whether it took
///     the e-mail, and an answer can be lost with its message, so a module that must get the e-mail out
///     keeps its own time and asks again with a new event. The recipient can then get the e-mail twice.
/// </summary>
/// <param name="RequestId">The number the answer carries back. It is the requester's own, so it can be the same for every try.</param>
/// <param name="SenderName">The sender's name the recipient sees. Null for the one of the deployment.</param>
[BusinessTerm("Bir e-postanın gönderilmesi istendi")]
public sealed record EmailRequestedIntegrationEvent(
    DefaultIdType RequestId,
    string To,
    string? SenderName,
    string Subject,
    string HtmlBody,
    string? TextBody,
    IReadOnlyList<StoredEmailAttachment> Attachments
) : IntegrationEvent;

/// <summary>A file for an e-mail, named by its place in the private object store, so that no message carries the file itself.</summary>
/// <param name="FileName">The name the recipient sees. Its extension tells the provider the type of the file.</param>
public sealed record StoredEmailAttachment(string FileName, string ObjectKey);

/// <summary>The provider took the e-mail. It does not say that the e-mail reached its mailbox.</summary>
[BusinessTerm("İstenen e-postayı sağlayıcı kabul etti")]
public sealed record EmailSentIntegrationEvent(DefaultIdType RequestId) : IntegrationEvent;

/// <param name="Reason">The key of the error. It never holds the address.</param>
[BusinessTerm("İstenen e-posta gönderilemedi")]
public sealed record EmailNotSentIntegrationEvent(DefaultIdType RequestId, string Reason) : IntegrationEvent;

/// <summary>
///     A sign-in bound a freshly issued session to the (device, client app) pair that signed in. Raised on every
///     sign-in, the first on a device and every later one. The push token is deliberately not part of it. A consumer
///     compares <c>CreatedOn</c> with its own timestamps to tell whether a sign-in happened before or after a fact.
/// </summary>
[BusinessTerm("Kullanıcı bir cihazdan giriş yaptı")]
public sealed record UserSignedInIntegrationEvent(
    ApplicationUserId UserId,
    string SessionId,
    Guid DeviceId,
    string ClientId
) : IntegrationEvent;
