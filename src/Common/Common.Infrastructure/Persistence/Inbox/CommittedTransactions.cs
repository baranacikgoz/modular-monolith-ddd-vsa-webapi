using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Common.Infrastructure.Persistence.Inbox;

/// <summary>
///     The transactions of one scope that committed. A save inside a transaction says nothing about that: the rows are gone
///     when the transaction rolls back, and a transaction that is only disposed reports no rollback.
/// </summary>
public sealed class CommittedTransactions : DbTransactionInterceptor
{
    private readonly HashSet<DefaultIdType> _ids = [];

    public bool Contains(DefaultIdType transactionId) => _ids.Contains(transactionId);

    public override void TransactionCommitted(DbTransaction transaction, TransactionEndEventData eventData) =>
        _ids.Add(eventData.TransactionId);

    public override Task TransactionCommittedAsync(
        DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        _ids.Add(eventData.TransactionId);
        return Task.CompletedTask;
    }
}
