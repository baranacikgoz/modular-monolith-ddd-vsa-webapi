using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Products.Tests.Support;

/// <summary>
///     Plays the other request that commits between a read and its save, inside whatever code the host runs: a write armed
///     here runs once, right before the next Products save that carries a row of the given entity, or before the next
///     query with the given tag. It writes with <c>ProductsIntegrationTest.WriteAsAnotherProcessAsync</c>, so nothing of it
///     lands in the scenario of the act.
/// </summary>
public sealed class ConcurrentWriter : SaveChangesInterceptor, IDbCommandInterceptor
{
    private Armed? _beforeSave;
    private TaggedQuery? _beforeQuery;

    public void BeforeSaveOf<TEntity>(Func<Task> write) where TEntity : class => _beforeSave = new Armed(typeof(TEntity), write);

    /// <summary>Runs <paramref name="write" /> once, right before the next Products query whose <c>TagWith</c> text carries
    /// <paramref name="tag" />.</summary>
    public void BeforeQueryTagged(string tag, Func<Task> write) => _beforeQuery = new TaggedQuery(tag, write);

    public void Reset()
    {
        _beforeSave = null;
        _beforeQuery = null;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (_beforeSave is { } armed
            && eventData.Context!.ChangeTracker.Entries().Any(e => e.Metadata.ClrType == armed.Entity && e.State != EntityState.Unchanged)
            && Interlocked.CompareExchange(ref _beforeSave, null, armed) == armed)
        {
            await armed.Write();
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        if (_beforeQuery is { } armed
            && command.CommandText.Contains(armed.Tag, StringComparison.Ordinal)
            && Interlocked.CompareExchange(ref _beforeQuery, null, armed) == armed)
        {
            await armed.Write();
        }

        return result;
    }

    private sealed record Armed(Type Entity, Func<Task> Write);

    private sealed record TaggedQuery(string Tag, Func<Task> Write);
}
