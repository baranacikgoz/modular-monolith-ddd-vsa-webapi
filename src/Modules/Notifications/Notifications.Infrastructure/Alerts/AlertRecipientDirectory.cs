using Common.Application.Options;
using Microsoft.Extensions.Options;
using Notifications.Application.Persistence;

namespace Notifications.Infrastructure.Alerts;

/// <summary>
///     Who a critical alert is sent to outside the application. One role has a list (<see cref="AlertRecipientsOptions.RoleName" />),
///     and a channel gets to it only by naming the role of its alert, so no channel can send an alert of another role to it.
/// </summary>
public sealed class AlertRecipientDirectory(INotificationsDbContext dbContext, IOptions<AlertRecipientsOptions> optionsProvider)
{
    /// <summary>Null when the role has no list: its alerts stay in the application.</summary>
    public AlertRecipientList? ListOf(string roleName) =>
        string.Equals(roleName, optionsProvider.Value.RoleName, StringComparison.Ordinal)
            ? new AlertRecipientList(dbContext)
            : null;
}
