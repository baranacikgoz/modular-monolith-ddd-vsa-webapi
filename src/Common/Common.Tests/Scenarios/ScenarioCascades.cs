using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage;

namespace Common.Tests.Scenarios;

/// <summary>The rows of one dependent that point at a row about to be deleted, by their keys written as text.</summary>
internal sealed record ScenarioCandidates(string Entity, string From, string Key, string[] Keys);

/// <summary>
///     The rows the database deletes along with the rows a delete names. The change tracker never holds them, so the
///     database is asked twice: before the delete runs, which rows point at the deleted ones, level by level, and after
///     it, which of those are gone. A row that the same save pointed somewhere else is still there and is not listed.
///     A relationship of more than one column is not followed.
/// </summary>
internal static class ScenarioCascades
{
    /// <summary>What may go with the tracked rows a save deletes.</summary>
    public static IReadOnlyList<ScenarioCandidates> OfSave(DbContext context)
    {
        var found = new List<ScenarioCandidates>();
        var deleted = context.ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Deleted && !e.Metadata.IsOwned())
            .GroupBy(e => e.Metadata);

        foreach (var group in deleted)
        {
            var entries = group.ToList();
            Follow(context, group.Key, key => KeysOf(key, entries), null, found, [group.Key]);
        }

        return found;
    }

    /// <summary>What may go with the rows of one set-based delete, which names them by its own text.</summary>
    public static IReadOnlyList<ScenarioCandidates> OfStatement(
        DbContext context, DbCommand command, IEntityType principal, string target, string rest)
    {
        var found = new List<ScenarioCandidates>();
        var alias = Alias(target);
        Follow(
            context, principal, key => $"SELECT {alias}.{Delimit(context, ColumnOf(key, principal))} FROM {target} {rest}",
            command, found, [principal]);
        return found;
    }

    /// <summary>After the delete has run: a record line for every dependent that lost a row.</summary>
    public static IReadOnlyList<string> Gone(DbContext context, IReadOnlyList<ScenarioCandidates> candidates)
    {
        var names = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var candidate in candidates)
        {
            var left = Query(
                context, $"SELECT {candidate.Key} FROM {candidate.From} AS d WHERE {candidate.Key} = ANY (@keys)",
                null, candidate.Keys);
            if (left.Count < candidate.Keys.Length)
            {
                names.Add(candidate.Entity);
            }
        }

        return [.. names.Select(n => ScenarioRows.Line(n, EntityState.Deleted, []))];
    }

    private static void Follow(
        DbContext context,
        IEntityType principal,
        Func<IProperty, string?> keysOf,
        DbCommand? parametersFrom,
        List<ScenarioCandidates> found,
        HashSet<IEntityType> seen)
    {
        var cascading = principal.GetReferencingForeignKeys()
            .Where(f => f.DeleteBehavior == DeleteBehavior.Cascade && f.Properties.Count == 1 && !f.DeclaringEntityType.IsOwned());

        foreach (var foreignKey in cascading)
        {
            var dependent = foreignKey.DeclaringEntityType;
            if (dependent.GetTableName() is not { } table
                || dependent.FindPrimaryKey() is not { } primaryKey
                || keysOf(foreignKey.PrincipalKey.Properties[0]) is not { } keys
                || !seen.Add(dependent))
            {
                continue;
            }

            var from = Delimit(context, table, dependent.GetSchema());
            var column = Delimit(context, ColumnOf(foreignKey.Properties[0], dependent));
            var holders = $"{from} AS d WHERE d.{column} IN ({keys})";
            var parts = primaryKey.Properties.Select(p => "d." + Delimit(context, ColumnOf(p, dependent)));
            var key = $"CONCAT_WS('|', {string.Join(", ", parts)})";
            var rows = Query(context, $"SELECT {key} FROM {holders}", parametersFrom, null);
            if (rows.Count == 0)
            {
                continue;
            }

            found.Add(new ScenarioCandidates(dependent.ClrType.Name, from, key, [.. rows]));
            Follow(
                context, dependent, p => $"SELECT d.{Delimit(context, ColumnOf(p, dependent))} FROM {holders}",
                parametersFrom, found, seen);
        }
    }

    // One column of text, on the connection and in the transaction of the context.
    private static List<string> Query(DbContext context, string sql, DbCommand? parametersFrom, string[]? keys)
    {
        context.Database.OpenConnection();
        try
        {
            using var command = context.Database.GetDbConnection().CreateCommand();
#pragma warning disable CA2100 // The text is built from the names of the model and from the keys of the rows a test deletes, never from input.
            command.CommandText = sql;
#pragma warning restore CA2100
            command.Transaction = context.Database.CurrentTransaction?.GetDbTransaction();
            // A copy of the driver's own parameter keeps its type, which a list of ids would otherwise lose.
            foreach (var parameter in parametersFrom?.Parameters.OfType<ICloneable>() ?? [])
            {
                command.Parameters.Add(parameter.Clone());
            }

            if (keys is not null)
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = "keys";
                parameter.Value = keys;
                command.Parameters.Add(parameter);
            }

            using var reader = command.ExecuteReader();
            var values = new List<string>();
            while (reader.Read())
            {
                values.Add(reader.GetString(0));
            }

            return values;
        }
        finally
        {
            context.Database.CloseConnection();
        }
    }

    // The values of one key column of the deleted rows, as a query that selects them.
    private static string? KeysOf(IProperty key, List<EntityEntry> entries)
    {
        var mapping = (RelationalTypeMapping)key.GetTypeMapping();
        var values = entries
            .Select(e => e.Property(key.Name).CurrentValue)
            .Where(v => v is not null)
            .Select(v => $"(CAST({mapping.GenerateSqlLiteral(v)} AS {key.GetColumnType()}))")
            .ToList();
        return values.Count == 0 ? null : $"SELECT v FROM (VALUES {string.Join(", ", values)}) AS k(v)";
    }

    private static string ColumnOf(IProperty property, IEntityType entity) =>
        property.GetColumnName(StoreObjectIdentifier.Table(entity.GetTableName()!, entity.GetSchema()))!;

    private static string Delimit(DbContext context, string name, string? schema = null) =>
        context.GetService<ISqlGenerationHelper>().DelimitIdentifier(name, schema);

    // The name a statement gives its table: the one after AS, or the table itself.
    private static string Alias(string target)
    {
        var parts = target.Split(" AS ", 2, StringSplitOptions.TrimEntries);
        return parts.Length == 2 ? parts[1] : parts[0];
    }
}
