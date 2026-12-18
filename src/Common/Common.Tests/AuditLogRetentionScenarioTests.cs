using Common.Infrastructure.Persistence.AuditLog;
using Common.Tests.Helpers;
using Common.Tests.Scenarios;
using Npgsql;
using Xunit;

namespace Common.Tests;

#pragma warning disable CA1707 // Remove the underscores from member name
/// <summary>The retention purge as the recurring job runs it: the service and its options come from the host.</summary>
public class AuditLogRetentionScenarioTests(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
{
    private const string Schema = "Products";

    [Fact]
    public async Task PurgeExpiredEntries_RowsOlderThanTheRetention_AreDeleted_RecentOnesAreKept()
    {
        var cutoff = HostNow.AddDays(-90);
        await SeedRowAsync(cutoff.AddDays(-1));
        await SeedRowAsync(cutoff.AddDays(1));

        using (Act())
        {
            await ScenarioActs.SweepAsync<AuditLogRetentionService>(
                Factory.Services, service => service.PurgeExpiredEntriesAsync(CancellationToken.None));
        }

        await using var connection = new NpgsqlConnection(Factory.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand($"""SELECT "CreatedOn" FROM "{Schema}"."AuditLog";""", connection);
        await using var reader = await command.ExecuteReaderAsync();

        Assert.True(await reader.ReadAsync());
        Assert.True(await reader.GetFieldValueAsync<DateTimeOffset>(0) > cutoff);
        Assert.False(await reader.ReadAsync());
    }

    private async Task SeedRowAsync(DateTimeOffset createdOn)
    {
        await using var connection = new NpgsqlConnection(Factory.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(
            $$"""
              INSERT INTO "{{Schema}}"."AuditLog" ("AggregateId", "AggregateType", "Version", "EventType", "Event", "CreatedOn")
              VALUES (@aggregateId, 'TestAggregate', 1, 'TestEvent', '{}'::jsonb, @createdOn);
              """, connection);
        command.Parameters.AddWithValue("@aggregateId", TestIds.Next());
        command.Parameters.AddWithValue("@createdOn", createdOn.ToUniversalTime());
        await command.ExecuteNonQueryAsync();
    }
}
#pragma warning restore CA1707
