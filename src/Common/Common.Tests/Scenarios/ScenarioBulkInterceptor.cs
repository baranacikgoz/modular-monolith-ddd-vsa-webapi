using System.Data.Common;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Common.Tests.Scenarios;

/// <summary>
///     Records the set-based statements (<c>ExecuteDelete</c>, <c>ExecuteUpdate</c>), which pass by the change tracker, as
///     a row of the entity they target once they changed at least one row, with the keys of the errors they store. The
///     statement itself says the table and the columns, and the model says what those are.
/// </summary>
internal sealed partial class ScenarioBulkInterceptor(ScenarioLog log, ScenarioPending pending) : DbCommandInterceptor
{
    // What the database will delete along with the rows of a delete, asked before the statement runs.
    private readonly ConditionalWeakTable<DbCommand, IReadOnlyList<ScenarioCandidates>> _cascades = [];

    public override InterceptionResult<int> NonQueryExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<int> result)
    {
        AskCascades(command, eventData);
        return base.NonQueryExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        AskCascades(command, eventData);
        return base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
    }

    public override int NonQueryExecuted(DbCommand command, CommandExecutedEventData eventData, int result)
    {
        Record(command, eventData, result);
        return base.NonQueryExecuted(command, eventData, result);
    }

    public override ValueTask<int> NonQueryExecutedAsync(
        DbCommand command, CommandExecutedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        Record(command, eventData, result);
        return base.NonQueryExecutedAsync(command, eventData, result, cancellationToken);
    }

    private void AskCascades(DbCommand command, CommandEventData eventData)
    {
        if (eventData.CommandSource != CommandSource.ExecuteDelete || eventData.Context is not { } context || log.Current is null)
        {
            return;
        }

        var statement = DeleteStatement().Match(command.CommandText);
        if (statement.Success && EntityOf(context.Model, command.CommandText) is { } entity)
        {
            _cascades.AddOrUpdate(
                command, ScenarioCascades.OfStatement(context, command, entity, statement.Groups["target"].Value, statement.Groups["rest"].Value));
        }
    }

    private void Record(DbCommand command, CommandExecutedEventData eventData, int affected)
    {
        if (affected <= 0
            || eventData.CommandSource is not (CommandSource.ExecuteDelete or CommandSource.ExecuteUpdate)
            || eventData.Context is not { } context
            || log.Current is not { } act)
        {
            return;
        }

        if (WrittenBy(command, context.Model, eventData.CommandSource) is { } written)
        {
            var cascaded = _cascades.TryGetValue(command, out var candidates) ? ScenarioCascades.Gone(context, candidates) : [];
            var all = written with { Rows = [.. written.Rows, .. cascaded.Except(written.Rows)] };
            pending.Write(context, () => act.Keep(all));
        }
    }

    private static Written? WrittenBy(DbCommand command, IModel model, CommandSource source)
    {
        if (EntityOf(model, command.CommandText) is not { } entity)
        {
            return null;
        }

        var table = entity.GetTableName()!;
        var schema = entity.GetSchema();

        if (source == CommandSource.ExecuteDelete)
        {
            return new Written([ScenarioRows.Line(entity.ClrType.Name, EntityState.Deleted, [])], [], []);
        }

        var refusals = new HashSet<string>(StringComparer.Ordinal);
        var properties = new SortedSet<string>(StringComparer.Ordinal);
        var store = StoreObjectIdentifier.Table(table, schema);
        foreach (Match assignment in Assignment().Matches(SetClause().Match(command.CommandText).Value))
        {
            var column = assignment.Groups["column"].Value;
            if (Property(command, entity, store, column, assignment.Groups["value"].Value) is { } property)
            {
                properties.Add(property);
            }

            var type = entity.GetProperties().FirstOrDefault(p => p.GetColumnName(store) == column)?.ClrType;
            refusals.UnionWith(Operand().Matches(assignment.Groups["value"].Value)
                .SelectMany(operand => ScenarioErrorKeys.In(type, Stored(command, operand.Value))));
        }

        return properties.Count == 0
            ? null
            : new Written([ScenarioRows.Line(entity.ClrType.Name, EntityState.Modified, properties)], [], refusals);
    }

    // The entity whose table a statement targets.
    private static IEntityType? EntityOf(IModel model, string statement)
    {
        var target = TargetTable().Match(statement);
        if (!target.Success)
        {
            return null;
        }

        var table = target.Groups["table"].Value;
        var schema = target.Groups["schema"].Success ? target.Groups["schema"].Value : null;
        return model.GetEntityTypes()
            .Where(t => !t.IsOwned() && t.GetTableName() == table && t.GetSchema() == schema)
            .OrderBy(t => t.BaseType is null ? 0 : 1)
            .FirstOrDefault();
    }

    // The member of the entity that a column belongs to, with the value where one shows. Null for an audit column.
    private static string? Property(DbCommand command, IEntityType entity, StoreObjectIdentifier store, string column, string value)
    {
        if (entity.GetProperties().FirstOrDefault(p => p.GetColumnName(store) == column) is { } property)
        {
            if (ScenarioRows.IsAudit(property.Name))
            {
                return null;
            }

            return ScenarioRows.ShowsValue(property.ClrType) && ValueOf(command, property, value) is { } shown
                ? $"{property.Name}={shown}"
                : property.Name;
        }

        var complex = entity.GetComplexProperties().FirstOrDefault(c => Holds(c.ComplexType, store, column));
        var owned = entity.GetNavigations()
            .FirstOrDefault(n => n.ForeignKey.IsOwnership && n.TargetEntityType.GetProperties().Any(p => p.GetColumnName(store) == column));
        return complex?.Name ?? owned?.Name ?? column;
    }

    private static bool Holds(IComplexType type, StoreObjectIdentifier store, string column) =>
        type.GetProperties().Any(p => p.GetColumnName(store) == column)
        || type.GetComplexProperties().Any(c => Holds(c.ComplexType, store, column));

    // What a literal or a parameter of the statement stands for. An expression computed by the database stands for nothing.
    private static object? Stored(DbCommand command, string text)
    {
        if (text.StartsWith('@'))
        {
            return command.Parameters.Cast<DbParameter>()
                .FirstOrDefault(p => p.ParameterName.TrimStart('@') == text.TrimStart('@'))?.Value;
        }

        if (text is ['\'', .., '\''])
        {
            return text[1..^1].Replace("''", "'", StringComparison.Ordinal);
        }

        if (long.TryParse(text, CultureInfo.InvariantCulture, out var number))
        {
            return number;
        }

        return bool.TryParse(text, out var flag) ? flag : null;
    }

    private static object? ValueOf(DbCommand command, IProperty property, string text)
    {
        var stored = Stored(command, text);
        var type = Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType;
        return stored switch
        {
            null or DBNull => null,
            string name when type.IsEnum => name,
            _ when type.IsEnum => Enum.ToObject(type, stored),
            _ => stored
        };
    }

    /// <summary>The parameters and the text literals of an assigned value.</summary>
    [GeneratedRegex(@"@\w+|'(?:[^']|'')*'", RegexOptions.None, 1000)]
    private static partial Regex Operand();

    /// <summary>What a set-based delete deletes from, and the rest of the statement after that line. A tag comes before it.</summary>
    [GeneratedRegex(@"^DELETE FROM (?<target>[^\r\n]+)\r?\n(?<rest>.*)\z", RegexOptions.Singleline | RegexOptions.Multiline, 1000)]
    private static partial Regex DeleteStatement();

    [GeneratedRegex("""^(?:DELETE FROM|UPDATE) (?:"?(?<schema>\w+)"?\.)?"?(?<table>\w+)"?""", RegexOptions.Multiline, 1000)]
    private static partial Regex TargetTable();

    [GeneratedRegex(@"^SET .*?(?=^(?:FROM|WHERE) |\z)", RegexOptions.Multiline | RegexOptions.Singleline, 1000)]
    private static partial Regex SetClause();

    [GeneratedRegex("""(?:\ASET |,\r?\n\s+)"?(?<column>\w+)"? = (?<value>[^\r\n]*?)(?=,\r?\n|\r?\n|\z)""", RegexOptions.None, 1000)]
    private static partial Regex Assignment();
}
