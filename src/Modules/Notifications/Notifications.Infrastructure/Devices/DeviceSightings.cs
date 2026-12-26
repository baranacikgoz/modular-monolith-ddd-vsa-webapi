using System.Security.Claims;
using Common.Application.Auth;
using Common.Domain.StronglyTypedIds;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Notifications.Application.Persistence;

namespace Notifications.Infrastructure.Devices;

internal sealed partial class DeviceSightings(
    INotificationsDbContext dbContext, TimeProvider timeProvider, ILogger<DeviceSightings> logger) : IDeviceSightings
{
    public async Task RecordAsync(ClaimsPrincipal? user)
    {
        var sessionId = user?.FindFirstValue(JwtClaimNames.SessionId);
        var subject = user?.FindFirstValue(JwtClaimNames.Subject);
        if (string.IsNullOrEmpty(sessionId) || subject is null || !ApplicationUserId.TryParse(subject, out var userId))
        {
            return;
        }

        try
        {
            var now = timeProvider.GetUtcNow();
            // One statement, so it cannot collide with a sign-in or a push token of the same device. Not cancelled with the
            // connection: a disconnect is one of the two moments it notes.
            await dbContext.DeviceRegistrations
                .TagWithCallSite()
                .Where(r => r.UserId == userId && r.SessionId == sessionId && r.LastSeenOn < now)
                .ExecuteUpdateAsync(s => s.SetProperty(r => r.LastSeenOn, now), CancellationToken.None);
        }
        catch (Exception ex)
        {
            LogNotRecorded(logger, sessionId, ex);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The device of session {SessionId} could not be noted as seen.")]
    private static partial void LogNotRecorded(ILogger logger, string sessionId, Exception exception);
}
