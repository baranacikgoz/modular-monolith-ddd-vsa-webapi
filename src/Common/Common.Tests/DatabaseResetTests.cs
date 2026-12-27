using Npgsql;
using Xunit;

#pragma warning disable CA1707
#pragma warning disable CA2100 // Every name in the SQL below is a literal of this file.

namespace Common.Tests;

[Collection("IntegrationTestCollection")]
public sealed class DatabaseResetTests(IntegrationTestFactory factory) : IAsyncLifetime
{
    private const string Schema = "reset_tests";

    public async ValueTask InitializeAsync()
    {
        await ExecuteAsync(
            $"""
             DROP SCHEMA IF EXISTS {Schema} CASCADE;
             CREATE SCHEMA {Schema};
             CREATE TABLE {Schema}.parents (id int PRIMARY KEY);
             CREATE TABLE {Schema}."Children" (id int PRIMARY KEY, parent_id int NOT NULL REFERENCES {Schema}.parents (id));
             CREATE TABLE {Schema}."__EFMigrationsHistory" (id int PRIMARY KEY);
             INSERT INTO {Schema}.parents VALUES (1);
             INSERT INTO {Schema}."Children" VALUES (1, 1);
             INSERT INTO {Schema}."__EFMigrationsHistory" VALUES (1);
             """);
    }

    public async ValueTask DisposeAsync()
    {
        await ExecuteAsync($"DROP SCHEMA IF EXISTS {Schema} CASCADE");
    }

    [Fact]
    public async Task Run_OnTablesThatReferenceEachOther_EmptiesThemAndKeepsTheMigrationHistory()
    {
        await ResetAsync();

        Assert.Equal(0, await CountAsync("parents"));
        Assert.Equal(0, await CountAsync("\"Children\""));
        Assert.Equal(1, await CountAsync("\"__EFMigrationsHistory\""));
    }

    [Fact]
    public async Task Run_WhileAnotherTransactionStillWrites_EmptiesItsRowsToo()
    {
        await using var writer = await OpenAsync();
        await using var transaction = await writer.BeginTransactionAsync();
        await using (var insert = new NpgsqlCommand($"INSERT INTO {Schema}.parents VALUES (2)", writer, transaction))
        {
            await insert.ExecuteNonQueryAsync();
        }

        var reset = ResetAsync();
        await WaitUntilALockIsAwaitedAsync();
        await transaction.CommitAsync();
        await reset;

        Assert.Equal(0, await CountAsync("parents"));
    }

    [Fact]
    public async Task Create_ForASchemaWithoutTables_IsRefused()
    {
        await using var connection = await OpenAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(() => DatabaseReset.CreateAsync(connection, "no_such_schema"));
    }

    private async Task ResetAsync()
    {
        await using var connection = await OpenAsync();
        var reset = await DatabaseReset.CreateAsync(connection, Schema);
        await reset.RunAsync(connection);
    }

    private async Task WaitUntilALockIsAwaitedAsync()
    {
        await using var connection = await OpenAsync();
        await using var waiting = new NpgsqlCommand(
            $"SELECT count(*) FROM pg_locks WHERE NOT granted AND relation = '{Schema}.parents'::regclass", connection);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        while ((long)(await waiting.ExecuteScalarAsync(timeout.Token))! == 0)
        {
            await Task.Delay(20, timeout.Token);
        }
    }

    private async Task<long> CountAsync(string table)
    {
        await using var connection = await OpenAsync();
        await using var command = new NpgsqlCommand($"SELECT count(*) FROM {Schema}.{table}", connection);
        return (long)(await command.ExecuteScalarAsync())!;
    }

    private async Task ExecuteAsync(string sql)
    {
        await using var connection = await OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private async Task<NpgsqlConnection> OpenAsync()
    {
        var connection = new NpgsqlConnection(factory.ConnectionString);
        await connection.OpenAsync();
        return connection;
    }
}
