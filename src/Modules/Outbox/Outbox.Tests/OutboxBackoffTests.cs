using Common.Application.Persistence.Outbox;
using Common.Domain.StronglyTypedIds;
using Common.IntegrationEvents;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Outbox.Persistence;
using Xunit;

#pragma warning disable CA1707

namespace Outbox.Tests;

public sealed class OutboxBackoffTests : IClassFixture<OutboxTestWebAppFactory>
{
    private readonly OutboxTestWebAppFactory _factory;

    /// <summary>The time of the host: the processor and the database compare it with the times the test seeds.</summary>
    private DateTimeOffset HostNow => TestClock.HostNow(_factory.Services);

    public OutboxBackoffTests(OutboxTestWebAppFactory factory)
    {
        _factory = factory;
        _ = factory.CreateClient(); // eager: IClassFixture rule
    }

    [Fact]
    public async Task Message_WithFutureNextRetryAt_IsSkippedByProcessor()
    {
        long messageId;
        var now = HostNow;

        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
            var message = OutboxMessage.Create(now, new StoreCreatedIntegrationEvent(TestIds.Next(), new ApplicationUserId(TestIds.Next())));
            message.IncrementRetryCount(now, TimeSpan.FromMinutes(10)); // NextRetryAt far in future
            db.OutboxMessages.Add(message);
            await db.SaveChangesAsync();
            messageId = message.Id;
        }

        // 7 poll cycles at 100ms: processor must not touch message in backoff window
        await Task.Delay(700);

        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
            var message = await db.OutboxMessages.AsNoTracking().SingleAsync(m => m.Id == messageId);

            Assert.False(message.IsProcessed);
            Assert.Equal(1, message.RetryCount); // processor did not increment further
            Assert.True(message.NextRetryAt > HostNow);
        }
    }

    [Fact]
    public async Task Message_WithNullNextRetryAt_IsPublishedToTheBrokerAndMarkedProcessed()
    {
        long messageId;
        var now = HostNow;

        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
            var message = OutboxMessage.Create(now, new StoreCreatedIntegrationEvent(TestIds.Next(), new ApplicationUserId(TestIds.Next())));
            // NextRetryAt is null: processor must pick it up on the next poll
            db.OutboxMessages.Add(message);
            await db.SaveChangesAsync();
            messageId = message.Id;
        }

        // Processed only when the broker took the message: a refused or unreachable broker leaves it for a retry.
        var processed = false;
        for (var attempt = 0; attempt < 150 && !processed; attempt++)
        {
            await Task.Delay(100);

            await using var scope = _factory.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
            processed = await db.OutboxMessages.AsNoTracking().AnyAsync(m => m.Id == messageId && m.IsProcessed);
        }

        Assert.True(processed);
    }
}
