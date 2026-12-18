using Common.Application.Options;
using Common.Domain.ResultMonad;
using Microsoft.Extensions.Logging;
using Notifications.Application.Push;

namespace Notifications.Infrastructure.Push;

/// <summary>
///     For a deployment that offers no push (<see cref="PushProvider.None" />). Refuses every message, so that nothing
///     passes for sent.
/// </summary>
internal sealed partial class NoPushGateway(ILogger<NoPushGateway> logger) : IPushGateway
{
    public Task<Result> SendAsync(PushMessage message, CancellationToken cancellationToken)
    {
        LogPushRefused(logger);
        return Task.FromResult(Result.Failure(PushErrors.ProviderUnavailable));
    }

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "A message was refused: PushOptions:Provider is None, so this deployment sends no push.")]
    private static partial void LogPushRefused(ILogger logger);
}
