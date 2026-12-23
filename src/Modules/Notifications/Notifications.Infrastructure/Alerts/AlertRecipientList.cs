using Microsoft.EntityFrameworkCore;
using Notifications.Application.Persistence;

namespace Notifications.Infrastructure.Alerts;

/// <summary>The recipients of the role that has a list, per channel. Only <see cref="AlertRecipientDirectory" /> hands it out.</summary>
public sealed class AlertRecipientList
{
    private readonly INotificationsDbContext _dbContext;

    internal AlertRecipientList(INotificationsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<string>> EmailsAsync(CancellationToken cancellationToken) =>
        _dbContext.AlertRecipients
            .AsNoTracking()
            .TagWith(nameof(EmailsAsync))
            .Where(r => r.Email != null)
            .Select(r => r.Email!)
            .ToListAsync(cancellationToken);

    /// <summary>Each number once: the realm keeps an email address unique but not a phone number, so two accounts can share one.</summary>
    public Task<List<string>> PhoneNumbersAsync(CancellationToken cancellationToken) =>
        _dbContext.AlertRecipients
            .AsNoTracking()
            .TagWith(nameof(PhoneNumbersAsync))
            .Where(r => r.PhoneNumber != null)
            .Select(r => r.PhoneNumber!)
            .Distinct()
            .ToListAsync(cancellationToken);
}
