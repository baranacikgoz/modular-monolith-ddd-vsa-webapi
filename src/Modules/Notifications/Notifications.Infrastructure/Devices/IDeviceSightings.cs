using System.Security.Claims;

namespace Notifications.Infrastructure.Devices;

/// <summary>Notes that the device behind a session is in use now.</summary>
internal interface IDeviceSightings
{
    /// <summary>
    ///     Never throws, because the connection it is noted for matters more than the note. A caller whose token names no
    ///     session, or a session no device holds, leaves nothing.
    /// </summary>
    Task RecordAsync(ClaimsPrincipal? user);
}
