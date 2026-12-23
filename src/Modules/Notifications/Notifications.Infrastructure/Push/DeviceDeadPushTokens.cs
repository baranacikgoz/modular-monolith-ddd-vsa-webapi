using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Notifications.Application.Persistence;

namespace Notifications.Infrastructure.Push;

/// <summary>
///     Takes the tokens off the devices that hold them, so no later message is sent to them. The device keeps its session,
///     and the app registers its next token itself. Its own scope: the push gateway outlives every request.
/// </summary>
internal sealed partial class DeviceDeadPushTokens(
    IServiceScopeFactory scopes, TimeProvider timeProvider, ILogger<DeviceDeadPushTokens> logger) : IDeadPushTokens
{
    public async Task ForgetAsync(IReadOnlyCollection<string> tokens)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var now = timeProvider.GetUtcNow();
            await scope.ServiceProvider.GetRequiredService<INotificationsDbContext>()
                .DeviceRegistrations
                .TagWith(nameof(ForgetAsync))
                .Where(r => r.PushToken != null && tokens.Contains(r.PushToken))
                .ExecuteUpdateAsync(
                    s => s.SetProperty(r => r.PushToken, (string?)null).SetProperty(r => r.PushTokenUpdatedOn, now),
                    CancellationToken.None);
        }
        catch (Exception ex)
        {
            // The next send meets the same tokens again.
            LogNotForgotten(logger, tokens.Count, ex);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "{Count} dead push tokens could not be taken off their devices.")]
    private static partial void LogNotForgotten(ILogger logger, int count, Exception exception);
}
