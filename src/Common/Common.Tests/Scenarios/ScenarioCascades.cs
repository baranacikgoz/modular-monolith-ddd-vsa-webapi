using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage;

namespace Common.Tests.Scenarios;

/// <summary>
///     The rows the database deletes along with the rows a delete names. The change tracker never holds them, and once the
///     statement has run they are gone, so the database is asked before it runs: for every dependent whose relationship
///     cascades, whether a row points at one of the deleted rows, and then the same one level further down. A
///     relationship of more than one column is not followed.
/// </summary>
internal static class ScenarioCascades
{
    /// <summary>The rows that go with the tracked rows a save deletes, named like the rows of a record.</summary>
    public static IReadOnlyList<string> OfSave(DbContext context)
    {
        var lines = new SortedSet<string>(StringComparer.Ordinal);
        var deleted = context.ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Deleted && !e.Metadata.IsOwned())
            .GroupBy(e => e.Metadata);

        foreach (var group in deleted)
        {
            var entries = group.ToList();
            lines.UnionWith(Of(context, group.Key, key => KeysOf(key, entries), null));
        }

        return [.. lines];
    }

    /// <summary>The rows that go with the rows of one set-based delete, which names them by its own text.</summary>
    public static IReadOnlyList<string> OfStatement(DbContext context, DbCommand command, IEntityType principal, string target, string rest)
    {
        var alias = Alias(target);
        return Of(
            context, principal,
            key => $"SELECT {alias}.{Delimit(context, ColumnOf(key, principal))} FROM {target} {rest}",
            command);
    }

    private static List<string> Of(DbContext context, IEntityType principal, Func<IProperty, string?> keysOf, DbCommand? parametersFrom)
    {
        var names = new SortedSet<string>(StringComparer.Ordinal);
        context.Database.OpenConnection();
        try
        {
            Follow(context, principal, keysOf, parametersFrom, names, [principal]);
        }
        finally
        {
            context.Database.CloseConnection();
        }

        return [.. names.Select(n => ScenarioRows.Line(n, EntityState.Deleted, []))];
    }

    private static void Follow(
        DbContext context,
        IEntityType principal,
        Func<IProperty, string?> keysOf,
        DbCommand? parametersFrom,
        SortedSet<string> names,
        HashSet<IEntityType> seen)
    {
        var cascading = principal.GetReferencingForeignKeys()
            .Where(f => f.DeleteBehavior == DeleteBehavior.Cascade && f.Properties.Count == 1 && !f.DeclaringEntityType.IsOwned());

        foreach (var foreignKey in cascading)
        {
            var dependent = foreignKey.DeclaringEntityType;
            if (dependent.GetTableName() is not { } table
                || keysOf(foreignKey.PrincipalKey.Properties[0]) is not { } keys
                || !seen.Add(dependent))
            {
                continue;
            }

            var from = Delimit(context, table, dependent.GetSchema());
            var column = Delimit(context, ColumnOf(foreignKey.Properties[0], dependent));
            var holders = $"{from} AS d WHERE d.{column} IN ({keys})";
            if (!Exists(context, $"SELECT 1 FROM {holders} LIMIT 1", parametersFrom))
            {
                continue;
            }

            names.Add(dependent.ClrType.Name);
            Follow(
                context, dependent, key => $"SELECT d.{Delimit(context, ColumnOf(key, dependent))} FROM {holders}",
                parametersFrom, names, seen);
        }
    }

    private static bool Exists(DbContext context, string sql, DbCommand? parametersFrom)
    {
        using var command = context.Database.GetDbConnection().CreateCommand();
#pragma warning disable CA2100 // The text is built from the names of the model and from the keys of the rows a test deletes, never from input.
        command.CommandText = sql;
#pragma warning restore CA2100
        command.Transaction = context.Database.CurrentTransaction?.GetDbTransaction() ?? parametersFrom?.Transaction;
        foreach (var parameter in parametersFrom?.Parameters.Cast<DbParameter>() ?? [])
        {
            var copy = command.CreateParameter();
            copy.ParameterName = parameter.ParameterName;
            copy.Value = parameter.Value;
            copy.DbType = parameter.DbType;
            command.Parameters.Add(copy);
        }

        return command.ExecuteScalar() is not null;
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
