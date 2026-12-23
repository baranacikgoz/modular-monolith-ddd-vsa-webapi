using Common.Application.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Notifications.Application.Persistence;

namespace Notifications.Infrastructure.Alerts;

/// <summary>
///     Who a critical alert is sent to outside the application. One role has a list (<see cref="AlertRecipientsOptions.RoleName" />),
///     and every channel asks here, so they all agree on which alerts leave the application.
/// </summary>
public sealed class AlertRecipientDirectory(INotificationsDbContext dbContext, IOptions<AlertRecipientsOptions> optionsProvider)
{
    public bool KeepsListOf(string roleName) =>
        string.Equals(roleName, optionsProvider.Value.RoleName, StringComparison.Ordinal);

    public Task<List<string>> EmailsAsync(CancellationToken cancellationToken) =>
        dbContext.AlertRecipients
            .AsNoTracking()
            .TagWith(nameof(EmailsAsync))
            .Where(r => r.Email != null)
            .Select(r => r.Email!)
            .ToListAsync(cancellationToken);

    public Task<List<string>> PhoneNumbersAsync(CancellationToken cancellationToken) =>
        dbContext.AlertRecipients
            .AsNoTracking()
            .TagWith(nameof(PhoneNumbersAsync))
            .Where(r => r.PhoneNumber != null)
            .Select(r => r.PhoneNumber!)
            .ToListAsync(cancellationToken);
}
