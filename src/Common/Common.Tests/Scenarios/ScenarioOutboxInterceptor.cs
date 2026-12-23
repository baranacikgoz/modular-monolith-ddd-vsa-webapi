using System.Data.Common;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Common.Tests.Scenarios;

/// <summary>
///     Records the integration events that a save puts into the outbox (<c>OutboxSaveHelper</c>), which writes them with a
///     statement of its own, past the change tracker. They are read from the statement and not from the table afterwards,
///     because only the statement tells who wrote them: the act, or another process beside it.
/// </summary>
internal sealed partial class ScenarioOutboxInterceptor(ScenarioLog log, ScenarioPending pending) : DbCommandInterceptor
{
    private const string EventColumn = "\"Event\"";

    public override int NonQueryExecuted(DbCommand command, CommandExecutedEventData eventData, int result)
    {
        Record(command, eventData);
        return base.NonQueryExecuted(command, eventData, result);
    }

    public override ValueTask<int> NonQueryExecutedAsync(
        DbCommand command, CommandExecutedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        Record(command, eventData);
        return base.NonQueryExecutedAsync(command, eventData, result, cancellationToken);
    }

    private void Record(DbCommand command, CommandExecutedEventData eventData)
    {
        if (eventData.Context is not { } context || log.Current is not { } act)
        {
            return;
        }

        var insert = OutboxInsert().Match(command.CommandText);
        if (insert.Success)
        {
            var queued = EventsOf(command, insert.Groups["columns"].Value);
            pending.Write(context, () => act.Queue(queued));
        }
    }

    // One array parameter per column, in the order of the columns.
    private static List<string> EventsOf(DbCommand command, string columns)
    {
        var place = Array.IndexOf(columns.Split(',', StringSplitOptions.TrimEntries), EventColumn);
        return place >= 0 && place < command.Parameters.Count && command.Parameters[place].Value is string[] events
            ? [.. events.Select(TypeNameOf)]
            : throw new InvalidOperationException(
                $"The outbox was written in a way the scenario recorder cannot read, so {nameof(ScenarioOutboxInterceptor)} has to follow it: {command.CommandText}");
    }

    private static string TypeNameOf(string json)
    {
        using var document = JsonDocument.Parse(json);
        var name = document.RootElement.TryGetProperty("eventTypeFullName", out var full) ? full.GetString() : null;
        return name?[(name.LastIndexOf('.') + 1)..] ?? "(unnamed event)";
    }

    [GeneratedRegex("""INSERT INTO "Outbox"\."OutboxMessages" \((?<columns>[^)]*)\)""", RegexOptions.None, 1000)]
    private static partial Regex OutboxInsert();
}
