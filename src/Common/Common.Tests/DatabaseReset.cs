using Npgsql;

namespace Common.Tests;

/// <summary>
///     Empties the tables of the given schemas between two tests, all but the migration history. The rows are deleted and the
///     tables are not truncated: a truncate writes new files for every table and index, also for the empty ones, and that costs
///     more than most tests do.
/// </summary>
public sealed class DatabaseReset
{
    private readonly string _sql;

    private DatabaseReset(string sql)
    {
        _sql = sql;
    }

    public static async Task<DatabaseReset> CreateAsync(NpgsqlConnection connection, params string[] schemas)
    {
        await using var command = new NpgsqlCommand(
            """
            SELECT format('%I.%I', schemaname, tablename)
            FROM pg_tables
            WHERE schemaname = ANY (@schemas) AND tablename <> '__EFMigrationsHistory'
            ORDER BY 1
            """, connection);
        command.Parameters.AddWithValue("schemas", schemas);

        var tables = new List<string>();
        await using (var reader = await command.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                tables.Add(reader.GetString(0));
            }
        }

        if (tables.Count == 0)
        {
            throw new InvalidOperationException($"No table to empty in the schemas {string.Join(", ", schemas)}.");
        }

        // The lock waits for a transaction that the last test left open, whose rows a delete would not see. The replica role
        // skips the foreign keys, so the order of the tables does not matter.
        return new DatabaseReset(
            $"""
             LOCK TABLE {string.Join(", ", tables)} IN ACCESS EXCLUSIVE MODE;
             SET LOCAL session_replication_role = replica;
             {string.Join("\n", tables.Select(table => $"DELETE FROM {table};"))}
             """);
    }

    public async Task RunAsync(NpgsqlConnection connection)
    {
        await using var transaction = await connection.BeginTransactionAsync();
#pragma warning disable CA2100 // Every name in the text comes from the catalog of the test database, quoted by it.
        await using var command = new NpgsqlCommand(_sql, connection, transaction);
#pragma warning restore CA2100
        await command.ExecuteNonQueryAsync();
        await transaction.CommitAsync();
    }
}
