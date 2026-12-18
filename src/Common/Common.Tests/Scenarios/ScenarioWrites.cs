using System.Data.Common;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;

namespace Common.Tests.Scenarios;

/// <summary>
///     Holds what was written inside a transaction back from the record until the transaction is committed: a record says
///     what the database holds.
/// </summary>
internal sealed class ScenarioPending
{
    private readonly ConditionalWeakTable<DbTransaction, List<Action>> _held = [];

    public void Write(DbContext context, Action keep)
    {
        if (context.Database.CurrentTransaction is not { } transaction)
        {
            keep();
            return;
        }

        var held = _held.GetValue(transaction.GetDbTransaction(), _ => []);
        lock (held)
        {
            held.Add(keep);
        }
    }

    public void Commit(DbTransaction transaction)
    {
        if (!_held.TryGetValue(transaction, out var held))
        {
            return;
        }

        _held.Remove(transaction);
        lock (held)
        {
            held.ForEach(keep => keep());
        }
    }

    public void Drop(DbTransaction transaction)
    {
        _held.Remove(transaction);
    }
}

/// <summary>Reads each save while an act is open and records it once the save has succeeded.</summary>
internal sealed class ScenarioSaveInterceptor(ScenarioLog log, ScenarioPending pending) : SaveChangesInterceptor
{
    private readonly ConditionalWeakTable<DbContext, Func<Action>> _saving = [];

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Read(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Read(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        Keep(eventData.Context);
        return base.SavedChanges(eventData, result);
    }

    public override ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        Keep(eventData.Context);
        return base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    public override void SaveChangesFailed(DbContextErrorEventData eventData)
    {
        Forget(eventData.Context);
        base.SaveChangesFailed(eventData);
    }

    public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken cancellationToken = default)
    {
        Forget(eventData.Context);
        return base.SaveChangesFailedAsync(eventData, cancellationToken);
    }

    // The tracker tells what changes only before the save.
    private void Read(DbContext? context)
    {
        if (context is null || log.Current is not { } act)
        {
            return;
        }

        var written = ScenarioRows.Read(context.ChangeTracker);
        var cascades = ScenarioCascades.OfSave(context);
        _saving.AddOrUpdate(context, () =>
        {
            // Asked once the statements have run, and kept only when the transaction commits.
            var all = written with { Rows = [.. written.Rows, .. ScenarioCascades.Gone(context, cascades).Except(written.Rows)] };
            return () => act.Keep(all);
        });
    }

    private void Keep(DbContext? context)
    {
        if (context is not null && _saving.TryGetValue(context, out var saved))
        {
            _saving.Remove(context);
            pending.Write(context, saved());
        }
    }

    private void Forget(DbContext? context)
    {
        if (context is not null)
        {
            _saving.Remove(context);
        }
    }
}

/// <summary>Tells <see cref="ScenarioPending" /> how each transaction ended.</summary>
internal sealed class ScenarioTransactionInterceptor(ScenarioPending pending) : DbTransactionInterceptor
{
    // The driver hands the same object out again, so a new transaction must not inherit what an abandoned one held.
    public override DbTransaction TransactionStarted(DbConnection connection, TransactionEndEventData eventData, DbTransaction result)
    {
        pending.Drop(result);
        return base.TransactionStarted(connection, eventData, result);
    }

    public override ValueTask<DbTransaction> TransactionStartedAsync(
        DbConnection connection, TransactionEndEventData eventData, DbTransaction result, CancellationToken cancellationToken = default)
    {
        pending.Drop(result);
        return base.TransactionStartedAsync(connection, eventData, result, cancellationToken);
    }

    public override void TransactionCommitted(DbTransaction transaction, TransactionEndEventData eventData)
    {
        pending.Commit(transaction);
        base.TransactionCommitted(transaction, eventData);
    }

    public override Task TransactionCommittedAsync(
        DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        pending.Commit(transaction);
        return base.TransactionCommittedAsync(transaction, eventData, cancellationToken);
    }

    public override void TransactionRolledBack(DbTransaction transaction, TransactionEndEventData eventData)
    {
        pending.Drop(transaction);
        base.TransactionRolledBack(transaction, eventData);
    }

    public override Task TransactionRolledBackAsync(
        DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        pending.Drop(transaction);
        return base.TransactionRolledBackAsync(transaction, eventData, cancellationToken);
    }
}
