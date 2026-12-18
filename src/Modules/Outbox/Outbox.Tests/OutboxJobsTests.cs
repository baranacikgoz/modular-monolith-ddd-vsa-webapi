using System.Diagnostics.Metrics;
using Common.Application.Persistence.Outbox;
using Common.Domain.StronglyTypedIds;
using Common.IntegrationEvents;
using Common.Tests;
using Common.Tests.Helpers;
using Common.Tests.Scenarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Outbox.Persistence;
using Outbox.Telemetry;
using Xunit;

#pragma warning disable CA1707

namespace Outbox.Tests;

[Collection("OutboxJobsCollection")]
public sealed class OutboxJobsTests(OutboxJobsTestFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task OutboxCleanup_PublishedAndFailedMessagesBeyondRetention_AreDeleted_RecentAndUnpublishedOnesAreKept()
    {
        var expired = HostNow.AddDays(-8);
        var recent = HostNow.AddDays(-6);
        await SeedMessageAsync(expired, m => m.MarkAsProcessed(expired));
        await SeedMessageAsync(expired, m => m.MarkAsProcessed(expired));
        await SeedMessageAsync(expired, m => m.MarkAsFailed(expired));
        var recentlyPublished = await SeedMessageAsync(recent, m => m.MarkAsProcessed(recent));
        var recentlyFailed = await SeedMessageAsync(recent, m => m.MarkAsFailed(recent));
        var unpublished = await SeedMessageAsync(HostNow.AddDays(-30));

        using (Act())
        {
            await ScenarioActs.SweepAsync<OutboxCleanupJob>(Factory.Services, job => job.ExecuteAsync(CancellationToken.None));
        }

        var remaining = await Scope.ServiceProvider.GetRequiredService<OutboxDbContext>()
            .OutboxMessages.AsNoTracking().Select(m => m.Id).ToListAsync();
        Assert.Equal(new[] { recentlyPublished, recentlyFailed, unpublished }.Order(), remaining.Order());
    }

    [Fact]
    public async Task InboxCleanup_ProcessedMessagesOlderThanTheIdempotencyWindow_AreDeleted_FreshOnesAreKept()
    {
        var expired = TestIds.Next();
        var fresh = TestIds.Next();
        await SeedInboxRowAsync(expired, HostNow.AddDays(-2));
        await SeedInboxRowAsync(fresh, HostNow.AddHours(-1));

        using (Act())
        {
            await ScenarioActs.SweepAsync<InboxCleanupJob>(Factory.Services, job => job.ExecuteAsync(CancellationToken.None));
        }

        Assert.Equal([fresh], await InboxMessageIdsAsync());
    }

    [Fact]
    public async Task Metrics_LateAndFailedMessages_AreCountedInTheLagAndStuckGauges_FreshAndPublishedOnesAreNot()
    {
        await SeedMessageAsync(HostNow.AddMinutes(-10));
        await SeedMessageAsync(HostNow.AddMinutes(-20));
        await SeedMessageAsync(HostNow);
        await SeedMessageAsync(HostNow.AddMinutes(-10), m => m.MarkAsFailed(HostNow));
        await SeedMessageAsync(HostNow.AddMinutes(-10), m => m.MarkAsProcessed(HostNow));

        using (Act())
        {
            await ScenarioActs.SweepAsync<OutboxMetricsJob>(Factory.Services, job => job.ExecuteAsync(CancellationToken.None));
        }

        var gauges = ReadGauges();
        Assert.Equal(2, gauges["outbox.lag.count"]);
        Assert.Equal(1, gauges["outbox.stuck.count"]);
    }

    private static Dictionary<string, long> ReadGauges()
    {
        var values = new Dictionary<string, long>(StringComparer.Ordinal);
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, subscriber) =>
        {
            if (instrument.Meter.Name == OutboxTelemetry.MeterName)
            {
                subscriber.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<long>((instrument, value, _, _) =>
        {
            if (instrument.IsObservable)
            {
                values[instrument.Name] = value;
            }
        });

        // The gauges are created with the class, so it is loaded before the listener asks what there is.
        _ = OutboxTelemetry.OutboxLagCount;
        listener.Start();
        listener.RecordObservableInstruments();
        return values;
    }

    private async Task<long> SeedMessageAsync(DateTimeOffset createdOn, Action<OutboxMessage>? configure = null)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
        var message = OutboxMessage.Create(createdOn, new StoreCreatedIntegrationEvent(TestIds.Next(), new ApplicationUserId(TestIds.Next())));
        configure?.Invoke(message);
        db.OutboxMessages.Add(message);
        await db.SaveChangesAsync();
        return message.Id;
    }

    private async Task SeedInboxRowAsync(DefaultIdType messageId, DateTimeOffset processedOn)
    {
        await using var connection = new NpgsqlConnection(Factory.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(
            """
            INSERT INTO "Notifications"."ProcessedMessages" ("ConsumerName", "MessageId", "ProcessedOn", "CreatedOn")
            VALUES ('OutboxJobsTests', @messageId, @processedOn, @processedOn);
            """, connection);
        command.Parameters.AddWithValue("@messageId", messageId);
        command.Parameters.AddWithValue("@processedOn", processedOn.ToUniversalTime());
        await command.ExecuteNonQueryAsync();
    }

    private async Task<List<DefaultIdType>> InboxMessageIdsAsync()
    {
        await using var connection = new NpgsqlConnection(Factory.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("""SELECT "MessageId" FROM "Notifications"."ProcessedMessages";""", connection);
        await using var reader = await command.ExecuteReaderAsync();

        var ids = new List<DefaultIdType>();
        while (await reader.ReadAsync())
        {
            ids.Add(reader.GetGuid(0));
        }

        return ids;
    }
}
