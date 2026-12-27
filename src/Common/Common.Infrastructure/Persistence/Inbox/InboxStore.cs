using Common.Application.Persistence;
using Common.Application.Persistence.Inbox;
using Microsoft.EntityFrameworkCore;

namespace Common.Infrastructure.Persistence.Inbox;

/// <summary>
///     Scoped: shares the module DbContext instance of the consumer's scope, so the row it tracks commits
///     inside the handler's own SaveChangesAsync. A handler that clears the change tracker, or whose transaction rolls
///     back, loses the row with everything else, so every save puts it back until one that lasts has written it.
/// </summary>
public sealed class InboxStore<TDbContext>(
    TDbContext db,
    CommittedTransactions committed,
    TimeProvider timeProvider,
    string moduleName
) : IInboxStore<TDbContext>, IInboxCleanupTarget
    where TDbContext : IDbContext
{
    private ProcessedMessage? _pending;
    private bool _isWritten;
    private DefaultIdType? _writtenIn;

    public string ModuleName => moduleName;

    /// <summary>Written outside a transaction, in the one that is still open, or in one that committed.</summary>
    private bool IsSaved => _isWritten
                            && (_writtenIn is not { } transaction
                                || db.Database.CurrentTransaction?.TransactionId == transaction
                                || committed.Contains(transaction));

    public void Mark(string consumerName, DefaultIdType messageId)
    {
        if (_pending is null)
        {
            db.SavingChanges += (_, _) => TrackPending();
            db.SavedChanges += (_, _) => NoteWritten();
        }

        _pending = ProcessedMessage.Create(consumerName, messageId, timeProvider.GetUtcNow());
        _isWritten = false;
        TrackPending();
    }

    public async Task SaveIfPendingAsync(CancellationToken cancellationToken)
    {
        if (_pending is null || IsSaved)
        {
            return;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private void TrackPending()
    {
        if (_pending is null || IsSaved)
        {
            return;
        }

        // Unchanged is the row of a transaction that rolled back, still tracked as if it were there.
        var entry = db.Entry(_pending);
        if (entry.State is EntityState.Detached or EntityState.Unchanged)
        {
            entry.State = EntityState.Added;
        }
    }

    private void NoteWritten()
    {
        if (_pending is null || IsSaved || db.Entry(_pending).State != EntityState.Unchanged)
        {
            return;
        }

        _isWritten = true;
        _writtenIn = db.Database.CurrentTransaction?.TransactionId;
    }

    public Task<int> CleanupAsync(DateTimeOffset olderThan, int batchSize, CancellationToken cancellationToken)
        => db.Set<ProcessedMessage>()
            .Where(m => m.ProcessedOn < olderThan)
            .Take(batchSize)
            .TagWithCallSite()
            .ExecuteDeleteAsync(cancellationToken);
}
