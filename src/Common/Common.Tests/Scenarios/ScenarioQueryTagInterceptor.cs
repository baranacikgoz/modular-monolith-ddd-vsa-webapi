using System.Data.Common;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Common.Tests.Scenarios;

/// <summary>
///     Tells the open act which queries its entry point ran without a tag. The database shows a running query by its text
///     only, so one without <c>TagWithCallSite()</c>, or raw SQL without a comment in front, cannot be traced to the code
///     that sent it.
/// </summary>
/// <remarks>
///     Three kinds cannot carry a tag and are left out: what a save writes, <c>FindAsync</c>, and <c>ExecuteUpdate</c>,
///     whose tag EF Core drops on the way to the statement.
/// </remarks>
internal sealed partial class ScenarioQueryTagInterceptor(ScenarioLog log) : DbCommandInterceptor
{
    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
    {
        Check(command, eventData);
        return base.ReaderExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        Check(command, eventData);
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }

    public override InterceptionResult<int> NonQueryExecuting(
        DbCommand command, CommandEventData eventData, InterceptionResult<int> result)
    {
        Check(command, eventData);
        return base.NonQueryExecuting(command, eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Check(command, eventData);
        return base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
    }

    private void Check(DbCommand command, CommandEventData eventData)
    {
        var takesATag = eventData.CommandSource is CommandSource.LinqQuery or CommandSource.FromSqlQuery
            or CommandSource.ExecuteSqlRaw or CommandSource.ExecuteDelete;

        if (takesATag
            && !command.CommandText.StartsWith("--", StringComparison.Ordinal)
            && !IsFind(command.CommandText, eventData.Context?.Model))
        {
            log.NoteUntagged(command.CommandText);
        }
    }

    // The first row by the whole key and nothing else: no other lookup by a key may be written this way.
    private static bool IsFind(string query, IModel? model)
    {
        var lookup = FirstByColumns().Match(query);
        if (!lookup.Success || model is null)
        {
            return false;
        }

        var columns = lookup.Groups["column"].Captures.Select(c => c.Value).Order(StringComparer.Ordinal).ToList();
        return model.GetEntityTypes().Any(entity =>
            entity.GetTableName() == lookup.Groups["table"].Value
            && entity.FindPrimaryKey() is { } key
            && key.Properties.Select(p => p.GetColumnName()).Order(StringComparer.Ordinal).SequenceEqual(columns));
    }

    [GeneratedRegex(
        """
        FROM (?:"[^"]+"\.)?"(?<table>[^"]+)" AS (?<alias>\w+)\s+WHERE (?:(?: AND )?\k<alias>\."(?<column>[^"]+)" = @\w+)+\s+LIMIT 1\b
        """, RegexOptions.None, 1000)]
    private static partial Regex FirstByColumns();
}
