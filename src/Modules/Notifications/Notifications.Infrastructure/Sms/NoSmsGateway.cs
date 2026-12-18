using Common.Application.Options;
using Common.Domain.ResultMonad;
using Microsoft.Extensions.Logging;
using Notifications.Application.Sms;

namespace Notifications.Infrastructure.Sms;

/// <summary>
///     For a deployment that offers no SMS (<see cref="SmsProvider.None" />). Refuses every message, so that nothing
///     passes for sent.
/// </summary>
internal sealed partial class NoSmsGateway(ILogger<NoSmsGateway> logger) : ISmsGateway
{
    public Task<Result> SendAsync(SmsMessage message, CancellationToken cancellationToken)
    {
        LogSmsRefused(logger);
        return Task.FromResult(Result.Failure(SmsErrors.ProviderUnavailable));
    }

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "A message was refused: SmsOptions:Provider is None, so this deployment sends no SMS.")]
    private static partial void LogSmsRefused(ILogger logger);
}
