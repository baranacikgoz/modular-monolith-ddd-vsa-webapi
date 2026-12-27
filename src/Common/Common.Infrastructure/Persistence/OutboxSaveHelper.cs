using System.Diagnostics;
using System.Text.Json;
using Common.Application.Auth;
using Common.Domain.Aggregates;
using Common.Domain.Entities;
using Common.Domain.Events;
using Common.Domain.StronglyTypedIds;
using Common.Infrastructure.EventBus;
using Common.Infrastructure.Persistence.ValueConverters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;
using NpgsqlTypes;

namespace Common.Infrastructure.Persistence;

public static partial class OutboxSaveHelper
{
    /// <summary>
    ///     How many times in one save a handler's change may raise further events. A longer chain is a cycle between
    ///     handlers.
    /// </summary>
    private const int MaxEventRounds = 10;

    public static async Task<int> SaveWithOutboxAsync(
        Microsoft.EntityFrameworkCore.DbContext context,
        TimeProvider timeProvider,
        ICurrentUser currentUser,
        ILogger logger,
        EventDispatcher eventDispatcher,
        IntegrationEventOutbox integrationEventOutbox,
        Func<CancellationToken, Task<int>> baseSaveAsync,
        CancellationToken cancellationToken)
    {
        var aggregates = new HashSet<IAggregateRoot>(ReferenceEqualityComparer.Instance);
        // By reference: domain events are records, so two events with the same data are equal and still both count.
        var collected = new HashSet<DomainEvent>(ReferenceEqualityComparer.Instance);
        var pending = CollectNewEvents(context, aggregates, collected);

        // Integration events collected straight onto the outbox (a job or sweep with no aggregate of its own)
        // still need the transactional write below, even when no tracked aggregate carries a domain event.
        if (pending.Count == 0 && !integrationEventOutbox.HasPending)
        {
            LogNoDomainEvents(logger);
            return await baseSaveAsync(cancellationToken);
        }

        var utcNow = timeProvider.GetUtcNow();
        ApplicationUserId? userId = currentUser.Id.IsEmpty ? null : currentUser.Id;

        var auditLogEntries = new List<AuditLogEntry>(pending.Count);

        // Capture trace context BEFORE dispatch (Activity.Current reflects the request span here)
        var traceId = Activity.Current?.TraceId.ToHexString();
        var parentSpanId = Activity.Current?.SpanId.ToHexString();

        // The save transaction opens BEFORE the domain events are dispatched, so a handler that writes with SQL of its
        // own (a counter upsert, a dirty mark) commits or rolls back with the change that raised the event. If the
        // caller already opened a transaction (e.g. an endpoint composing multiple Identity/DbContext operations into
        // one atomic unit), participate in it instead of nesting: only the owner commits/rolls back.
        var ownsTransaction = context.Database.CurrentTransaction is null;
        await using var transaction = ownsTransaction
            ? await context.Database.BeginTransactionAsync(cancellationToken)
            : null;
        try
        {
            // Handlers collect integration events into integrationEventOutbox (in-memory).
            // If dispatch throws, nothing is saved: the transaction rolls back below, with the handlers' own writes.
            // A handler may change an aggregate that raises events of its own: those are audited and dispatched too,
            // one round after the events that caused them.
            var round = 0;
            while (pending.Count > 0)
            {
                if (round++ > MaxEventRounds)
                {
                    var names = string.Join(", ", pending.Select(p => p.Event.GetType().Name).Distinct());
                    throw new InvalidOperationException(
                        $"Domain event handlers kept raising events after {MaxEventRounds} rounds: {names}.");
                }

                // One tracker Add per audit row, at most one per raised event of the batch: fine at today's batch sizes.
                // If a profile ever shows this loop, write the rows in one UNNEST insert the way the outbox rows below
                // are written.
                foreach (var (aggregateRoot, domainEvent) in pending)
                {
                    domainEvent.CreatedOn = utcNow;
                    var auditLogEntry = AuditLogEntry.Create(
                        aggregateRoot.GetType().Name,
                        aggregateRoot.Id.Value,
                        domainEvent.Version,
                        domainEvent);
                    auditLogEntry.CreatedOn = utcNow;
                    auditLogEntry.CreatedBy = userId;
                    auditLogEntries.Add(auditLogEntry);
                    context.Set<AuditLogEntry>().Add(auditLogEntry);
                }

                LogFoundDomainEvents(logger, pending.Count);

                foreach (var (_, domainEvent) in pending)
                {
                    await eventDispatcher.DispatchAsync(domainEvent, cancellationToken);
                }

                pending = CollectNewEvents(context, aggregates, collected);
            }

            var integrationEvents = integrationEventOutbox.Drain();

            var result = await baseSaveAsync(cancellationToken);

            if (integrationEvents.Count > 0)
            {
                var createdOns = new DateTimeOffset[integrationEvents.Count];
                var events = new string[integrationEvents.Count];
                var traceIds = new string?[integrationEvents.Count];
                var parentSpanIds = new string?[integrationEvents.Count];

                for (var i = 0; i < integrationEvents.Count; i++)
                {
                    createdOns[i] = utcNow;
                    events[i] = JsonSerializer.Serialize(integrationEvents[i], IntegrationEventConverter.WriteOptions);
                    traceIds[i] = traceId;
                    parentSpanIds[i] = parentSpanId;
                }

                const string InsertOutboxMessagesSql =
                    """
                    -- OutboxSaveHelper.SaveWithOutboxAsync
                    INSERT INTO "Outbox"."OutboxMessages" ("CreatedOn", "Event", "IsProcessed", "TraceId", "ParentSpanId")
                    SELECT c, e, false, ti, psi
                    FROM UNNEST({0}::timestamptz[], {1}::text[], {2}::text[], {3}::text[]) AS t(c, e, ti, psi)
                    """;
#pragma warning disable S3265 // NpgsqlDbType intentionally uses bitwise-OR for array types despite missing [Flags]
                await context.Database.ExecuteSqlRawAsync(
                    InsertOutboxMessagesSql,
                    [
                        new NpgsqlParameter
                        {
                            NpgsqlDbType = NpgsqlDbType.Array | NpgsqlDbType.TimestampTz, Value = createdOns
                        },
                        new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Array | NpgsqlDbType.Text, Value = events },
                        new NpgsqlParameter { NpgsqlDbType = NpgsqlDbType.Array | NpgsqlDbType.Text, Value = traceIds },
                        new NpgsqlParameter
                        {
                            NpgsqlDbType = NpgsqlDbType.Array | NpgsqlDbType.Text, Value = parentSpanIds
                        }
                    ],
                    cancellationToken);
#pragma warning restore S3265
            }

            if (ownsTransaction)
            {
#pragma warning disable S8969 // Sonar's non-null inference is wrong: transaction stays nullable across the ownsTransaction check.
                await transaction!.CommitAsync(cancellationToken);
#pragma warning restore S8969
            }

            // Clear events once this save is durably committed. When we own the transaction,
            // that's after our own CommitAsync. When an outer caller owns the transaction, our
            // part of the work (base save + outbox insert) has still succeeded without error:
            // if the outer transaction later rolls back, the DB rows disappear along with this
            // request scope's aggregate instances, so clearing in-memory events here is safe.
            foreach (var aggregate in aggregates)
            {
                aggregate.ClearEvents();
            }

            return result;
        }
        catch (Exception ex)
        {
            if (ownsTransaction)
            {
                // Use CancellationToken.None: cancelled request must still rollback.
                // Wrap so a broken/already-aborted transaction doesn't mask the original error.
                try
                {
#pragma warning disable S8969 // Sonar's non-null inference is wrong: transaction stays nullable across the ownsTransaction check.
                    await transaction!.RollbackAsync(CancellationToken.None);
#pragma warning restore S8969
                }
                catch (Exception rollbackEx)
                {
                    LogRollbackError(logger, rollbackEx);
                }
            }
            // When we don't own the transaction, the outer owner is responsible for rolling back:
            // we just propagate the exception below.

            // Undo this attempt's bookkeeping so a retry of SaveChangesAsync on the same scope
            // rebuilds audit + outbox from the (still-present) aggregate events instead of
            // silently saving entities without them. The integration events this attempt collected are
            // intentionally discarded, whether or not they were drained yet: re-dispatch on retry regenerates
            // them via DispatchAsync, and a half-dispatched set must not leak into the next save of the scope.
            foreach (var auditEntry in auditLogEntries)
            {
                context.Entry(auditEntry).State = EntityState.Detached;
            }

            _ = integrationEventOutbox.Drain();

            LogSavingError(logger, ex);
            throw;
        }
    }

    /// <summary>The events on tracked aggregates that this save has not taken yet, in the order they were raised.</summary>
    private static List<(IAggregateRoot Aggregate, DomainEvent Event)> CollectNewEvents(
        Microsoft.EntityFrameworkCore.DbContext context,
        HashSet<IAggregateRoot> aggregates,
        HashSet<DomainEvent> collected)
    {
        var found = new List<(IAggregateRoot, DomainEvent)>();

        foreach (var entry in context.ChangeTracker.Entries<IAggregateRoot>())
        {
            foreach (var domainEvent in entry.Entity.Events)
            {
                if (collected.Add(domainEvent))
                {
                    aggregates.Add(entry.Entity);
                    found.Add((entry.Entity, domainEvent));
                }
            }
        }

        return found;
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "No domain events found. Calling base SaveChangesAsync.")]
    private static partial void LogNoDomainEvents(ILogger logger);

    [LoggerMessage(Level = LogLevel.Debug,
        Message = "Found {EventCount} domain events. Executing atomic save with Outbox and AuditLog.")]
    private static partial void LogFoundDomainEvents(ILogger logger, int eventCount);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Error rolling back transaction after save failure.")]
    private static partial void LogRollbackError(ILogger logger, Exception ex);

    [LoggerMessage(Level = LogLevel.Error, Message = "Error saving changes to the database.")]
    private static partial void LogSavingError(ILogger logger, Exception ex);
}
