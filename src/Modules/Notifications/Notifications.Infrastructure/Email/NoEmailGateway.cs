using Common.Application.Options;
using Common.Domain.ResultMonad;
using Microsoft.Extensions.Logging;
using Notifications.Application.Email;

namespace Notifications.Infrastructure.Email;

/// <summary>
///     For a deployment that offers no e-mail (<see cref="EmailProvider.None" />). Refuses every message, so that nothing
///     passes for sent.
/// </summary>
internal sealed partial class NoEmailGateway(ILogger<NoEmailGateway> logger) : IEmailGateway
{
    public Task<Result> SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        LogEmailRefused(logger);
        return Task.FromResult(Result.Failure(EmailErrors.ProviderUnavailable));
    }

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "A message was refused: EmailOptions:Provider is None, so this deployment sends no e-mail.")]
    private static partial void LogEmailRefused(ILogger logger);
}
