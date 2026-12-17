using System.Collections.Concurrent;
using System.Text.Json;
using Npgsql;

namespace Common.Tests.Scenarios;

/// <summary>What an open act has seen so far.</summary>
internal sealed class ActState(string project, string test)
{
    public string Project { get; } = project;
    public string Test { get; } = test;

    /// <summary>How many requests or marked calls reached an entry point inside the act. One is what an act is.</summary>
    public int EntryPoints { get; set; }

    public string? Entry { get; set; }
    public int? Status { get; set; }
    public string? ErrorKey { get; set; }

    /// <summary>Held while a save adds to the lists, so two contexts saving at once do not corrupt them.</summary>
    public Lock Gate { get; } = new();

    public List<string> Rows { get; } = [];
    public List<string> DomainEvents { get; } = [];

    /// <summary>The listed calls that left the system, <c>Interface.Method</c> each, one entry per call.</summary>
    public List<string> OutboundCalls { get; } = [];
}

/// <summary>
///     The acts of one test host. A test marks the call it is about (<c>BaseIntegrationTest.Act</c>); everything the host
///     does until the mark is released belongs to that scenario, and the steps that arrange the test do not. A scenario
///     that does not fit the committed one, or an act that is not one request or one delivery, fails the test that made
///     it, like <see cref="OpenApi.OpenApiConformanceLog" />.
/// </summary>
/// <param name="connectionString">
///     The database the integration events are read from, null where no outbox is read (unit tests).
/// </param>
/// <param name="store">The committed scenarios.</param>
internal sealed class ScenarioLog(string? connectionString, ScenarioStore store)
{
    private readonly ConcurrentQueue<string> _violations = new();
    private readonly Lock _recordedGate = new();
    private readonly HashSet<(string Project, string Entry, string Test)> _recorded = [];
    private ActState? _current;

    /// <summary>The open act, null while a test arranges or asserts.</summary>
    public ActState? Current => Volatile.Read(ref _current);

    public IDisposable Begin(string project, string test)
    {
        var act = new ActState(project, test);
        if (Interlocked.CompareExchange(ref _current, act, null) is not null)
        {
            _violations.Enqueue($"'{test}' opened an act inside another act.");
            return NoAct.Instance;
        }

        return new Scope(this, act, OutboxMark());
    }

    /// <summary>A request reached an endpoint.</summary>
    public void NoteRequest(string entry, int status, string? errorKey)
    {
        if (Current is not { } act)
        {
            return;
        }

        if (act.EntryPoints++ == 0)
        {
            act.Entry = entry;
            act.Status = status;
            act.ErrorKey = errorKey;
        }
    }

    /// <summary>
    ///     An entry point that no pipeline announces was reached: a message delivered to a consumer, a request handler
    ///     called, a sweep run or a hub method called. <see cref="ScenarioActs" /> names each one.
    /// </summary>
    public void NoteEntry(string entry)
    {
        if (Current is not { } act)
        {
            return;
        }

        if (act.EntryPoints++ == 0)
        {
            act.Entry = entry;
        }
    }

    /// <summary>A call went through a listed interface (<see cref="OutboundRecording" />).</summary>
    public void NoteOutbound(string call)
    {
        if (Current is not { } act)
        {
            return;
        }

        lock (act.Gate)
        {
            act.OutboundCalls.Add(call);
        }
    }

    /// <summary>The problems found since the last call.</summary>
    public IReadOnlyList<string> Drain()
    {
        var drained = new List<string>();
        while (_violations.TryDequeue(out var violation))
        {
            drained.Add(violation);
        }

        return drained;
    }

    private void End(ActState act, long? outboxMark)
    {
        Volatile.Write(ref _current, null);

        if (act.EntryPoints == 0)
        {
            _violations.Enqueue(
                $"'{act.Test}' has an act that reached no entry point: no request hit an endpoint, and no consumer, request handler, sweep or hub method was marked inside it (ScenarioActs).");
            return;
        }

        if (act.EntryPoints > 1)
        {
            _violations.Enqueue(
                $"'{act.Test}' has an act that reached {act.EntryPoints} entry points. An act is one request, one delivery, one request handler call, one sweep run or one hub call.");
            return;
        }

        var entry = act.Entry!;
        lock (_recordedGate)
        {
            if (!_recorded.Add((act.Project, entry, act.Test)))
            {
                _violations.Enqueue($"'{act.Test}' acts on '{entry}' twice. A scenario is one test: split it.");
                return;
            }
        }

        var record = new ScenarioRecord(
            act.Test,
            act.Status,
            act.ErrorKey,
            [.. act.Rows.Order(StringComparer.Ordinal)],
            [.. act.DomainEvents],
            ReadOutbox(outboxMark),
            [.. act.OutboundCalls.Order(StringComparer.Ordinal)]);

        var problem = store.Record(act.Project, entry, record);
        if (problem is not null)
        {
            _violations.Enqueue(problem);
        }
    }

    private long? OutboxMark()
    {
        if (connectionString is null)
        {
            return null;
        }

        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        using (var exists = new NpgsqlCommand("""SELECT to_regclass('"Outbox"."OutboxMessages"') IS NOT NULL""", connection))
        {
            if (!(bool)exists.ExecuteScalar()!)
            {
                return null;
            }
        }

        using var command = new NpgsqlCommand("""SELECT COALESCE(MAX("Id"), 0) FROM "Outbox"."OutboxMessages" """, connection);
        return (long)command.ExecuteScalar()!;
    }

    /// <summary>The integration events written to the outbox since the mark, by type name.</summary>
    private List<string> ReadOutbox(long? mark)
    {
        var events = new List<string>();
        if (connectionString is null || mark is null)
        {
            return events;
        }

        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        using var command = new NpgsqlCommand(
            """SELECT "Event"::text FROM "Outbox"."OutboxMessages" WHERE "Id" > @mark ORDER BY "Id" """, connection);
        command.Parameters.AddWithValue("mark", mark.Value);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            events.Add(TypeNameOf(reader.GetString(0)));
        }

        return events;
    }

    private static string TypeNameOf(string json)
    {
        using var document = JsonDocument.Parse(json);
        var name = document.RootElement.TryGetProperty("eventTypeFullName", out var full) ? full.GetString() : null;
        return name?[(name.LastIndexOf('.') + 1)..] ?? "(unnamed event)";
    }

    private sealed class Scope(ScenarioLog log, ActState act, long? outboxMark) : IDisposable
    {
        public void Dispose()
        {
            log.End(act, outboxMark);
        }
    }

    private sealed class NoAct : IDisposable
    {
        public static readonly NoAct Instance = new();

        public void Dispose()
        {
            // The act that is open belongs to the test that opened it first.
        }
    }
}
