using Common.Infrastructure.Persistence.Outbox;
using Common.IntegrationEvents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Tests.Helpers;

/// <summary>What waits in the outbox for the bus: in the tests of a module the outbox processor is off.</summary>
public static class OutboxQueue
{
    /// <summary>The unprocessed outbox rows that carry a <typeparamref name="TEvent" />.</summary>
    public static async Task<List<TEvent>> QueuedEventsAsync<TEvent>(IServiceProvider root)
        where TEvent : IntegrationEvent
    {
        await using var scope = root.CreateAsyncScope();
        var outboxDb = scope.ServiceProvider.GetRequiredService<IOutboxDbContext>();
        var messages = await outboxDb.OutboxMessages.AsNoTracking().Where(m => !m.IsProcessed).ToListAsync();
        return messages.Select(m => m.Event).OfType<TEvent>().ToList();
    }
}
