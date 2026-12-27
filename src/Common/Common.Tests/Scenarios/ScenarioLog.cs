using System.Collections.Concurrent;

namespace Common.Tests.Scenarios;

/// <summary>What an open act has seen so far.</summary>
internal sealed class ActState(string project, string test)
{
    public string Project { get; } = project;
    public string Test { get; } = test;

    /// <summary>How many entry points the act reached. One is what an act is.</summary>
    public int EntryPoints { get; set; }

    public string? Entry { get; set; }
    public int? Status { get; set; }
    public string? ErrorKey { get; set; }

    /// <summary>The method that answered a request, null for the other kinds of entry point.</summary>
    public string? Handler { get; set; }

    /// <summary>Held while a save adds to the lists, so two contexts saving at once do not corrupt them.</summary>
    public Lock Gate { get; } = new();

    public List<string> Rows { get; } = [];
    public List<string> DomainEvents { get; } = [];

    /// <summary>The listed calls that left the system, <c>Interface.Method</c> each, one entry per call.</summary>
    public List<string> OutboundCalls { get; } = [];

    /// <summary>The requests to other modules that the entry point sent through the request client, by request type.</summary>
    public List<string> Requests { get; } = [];

    /// <summary>The integration events that the entry point put into the outbox, by event type, in the order of the queue.</summary>
    public List<string> QueuedEvents { get; } = [];

    /// <summary>The integration events that the entry point put straight on the bus, by event type.</summary>
    public List<string> PublishedEvents { get; } = [];

    /// <summary>The keys of the failed results made while the act was open, and of the errors it stored as data.</summary>
    public SortedSet<string> Refusals { get; } = new(StringComparer.Ordinal);

    /// <summary>The queries the entry point ran without a tag, each once.</summary>
    public SortedSet<string> UntaggedQueries { get; } = new(StringComparer.Ordinal);

    /// <summary>Adds what the database now holds.</summary>
    public void Keep(Written written)
    {
        lock (Gate)
        {
            Rows.AddRange(written.Rows);
            DomainEvents.AddRange(written.DomainEvents);
            Refusals.UnionWith(written.Refusals);
        }
    }

    /// <summary>Adds what the outbox now holds.</summary>
    public void Queue(IReadOnlyList<string> events)
    {
        lock (Gate)
        {
            QueuedEvents.AddRange(events);
        }
    }

    private int _running;

    /// <summary>
    ///     Whether an entry point is under way: a request, a call the recorder runs itself, or an entry point whose end the
    ///     recorder does not see (a consumer delivery the harness makes after the name is noted), which stays under way to the
    ///     end of the act.
    /// </summary>
    public bool Running => Volatile.Read(ref _running) > 0;

    /// <summary>An entry point was reached: the first of an act gives it its name, any more make the act fail.</summary>
    public void Reach(string entry)
    {
        if (EntryPoints++ == 0)
        {
            Entry = entry;
        }
    }

    public void Enter()
    {
        Interlocked.Increment(ref _running);
    }

    public void Leave()
    {
        Interlocked.Decrement(ref _running);
    }
}

/// <summary>
///     The acts of one test host. A test marks the call it is about (<c>BaseIntegrationTest.Act</c>); everything the host
///     does until the mark is released belongs to that scenario, and the steps that arrange the test do not. A scenario
///     that does not fit the committed one, or an act that is not one entry point, fails the test that made
///     it, like <see cref="OpenApi.OpenApiConformanceLog" />.
/// </summary>
/// <param name="store">The committed scenarios.</param>
internal sealed class ScenarioLog(ScenarioStore store)
{
    private readonly ConcurrentQueue<string> _violations = new();
    private readonly Lock _recordedGate = new();
    private readonly HashSet<(string Project, string Entry, string Test)> _recorded = [];
    private ActState? _current;

    private readonly AsyncLocal<bool> _aside = new();

    /// <summary>The open act, null while a test arranges or asserts, and for what runs aside from it.</summary>
    public ActState? Current => _aside.Value ? null : Volatile.Read(ref _current);

    /// <summary>Until the returned scope ends, what runs on this flow of execution is no part of the act.</summary>
    public IDisposable Aside()
    {
        var before = _aside.Value;
        _aside.Value = true;
        return new SteppedAside(_aside, before);
    }

    public IDisposable Begin(string project, string test)
    {
        var act = new ActState(project, test);
        if (Interlocked.CompareExchange(ref _current, act, null) is not null)
        {
            _violations.Enqueue($"'{test}' opened an act inside another act.");
            return NoAct.Instance;
        }

        return new Scope(this, act, ScenarioRefusals.Follow(this));
    }

    /// <summary>A request reached an endpoint.</summary>
    public void NoteRequest(string entry, int status, string? errorKey, string? handler = null)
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
            act.Handler = handler;
        }
    }

    /// <summary>
    ///     An entry point that no pipeline announces was reached and the caller runs it after this call, so the recorder does
    ///     not see where it ends. <see cref="ScenarioActs" /> names it.
    /// </summary>
    public void NoteEntry(string entry)
    {
        if (Current is not { } act)
        {
            return;
        }

        act.Reach(entry);
        act.Enter();
    }

    /// <summary>
    ///     An entry point that the caller runs between this call and the end of the returned scope, so a request it sends
    ///     meanwhile belongs to it.
    /// </summary>
    public IDisposable EnterEntry(string entry)
    {
        if (Current is not { } act)
        {
            return NoAct.Instance;
        }

        act.Reach(entry);
        return new Running(act, ScenarioRefusals.Follow(this));
    }

    /// <summary>A request is being answered by an endpoint: a request the code sends until it ends belongs to the endpoint.</summary>
    public IDisposable EnterRequest()
    {
        return Current is { } act ? new Running(act, ScenarioRefusals.Follow(this)) : NoAct.Instance;
    }

    /// <summary>
    ///     A request is sent through the request client. Inside an entry point it is one of the things that entry point does
    ///     and is written into its record. Outside every entry point the test itself sends it, and the handler it reaches is
    ///     the entry point of the act: <paramref name="handlerEntry" /> names it, null when no handler answers (a stand-in
    ///     for a module that is not active), which leaves the act without an entry point. The returned scope ends when the
    ///     answer is back.
    /// </summary>
    public IDisposable NoteSent(string request, Func<string?> handlerEntry)
    {
        if (Current is not { } act)
        {
            return NoAct.Instance;
        }

        lock (act.Gate)
        {
            if (act.Running)
            {
                act.Requests.Add(request);
                return NoAct.Instance;
            }

            if (handlerEntry() is { } entry)
            {
                act.Reach(entry);
                return new Running(act, null);
            }
        }

        return NoAct.Instance;
    }

    /// <summary>An integration event went straight onto the bus (<see cref="OutboundRecording" />).</summary>
    public void NotePublished(string eventType)
    {
        if (Current is not { } act)
        {
            return;
        }

        lock (act.Gate)
        {
            act.PublishedEvents.Add(eventType);
        }
    }

    /// <summary>A failed result was made (<see cref="ScenarioRefusals" />).</summary>
    public void NoteRefusal(string errorKey)
    {
        if (Current is not { } act)
        {
            return;
        }

        lock (act.Gate)
        {
            act.Refusals.Add(errorKey);
        }
    }

    /// <summary>A query ran that does not say who sent it (<see cref="ScenarioQueryTagInterceptor" />).</summary>
    public void NoteUntagged(string query)
    {
        if (Current is not { } act)
        {
            return;
        }

        lock (act.Gate)
        {
            act.UntaggedQueries.Add(query);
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

    private void End(ActState act)
    {
        Volatile.Write(ref _current, null);

        foreach (var query in act.UntaggedQueries)
        {
            _violations.Enqueue($"'{act.Test}' ran a query without a tag, which needs TagWithCallSite(): {query}");
        }

        if (act.EntryPoints == 0)
        {
            _violations.Enqueue(
                $"'{act.Test}' has an act that reached no entry point: no request hit an endpoint and no entry point was named inside it (ScenarioActs).");
            return;
        }

        if (act.EntryPoints > 1)
        {
            _violations.Enqueue(
                $"'{act.Test}' has an act that reached {act.EntryPoints} entry points. An act is one entry point.");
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
            [.. act.QueuedEvents, .. act.PublishedEvents.Order(StringComparer.Ordinal)],
            [.. act.OutboundCalls.Order(StringComparer.Ordinal)],
            act.Requests.Count == 0 ? null : [.. act.Requests.Order(StringComparer.Ordinal)],
            RefusalsBeside(act));

        var problem = store.Record(act.Project, entry, record, act.Handler);
        if (problem is not null)
        {
            _violations.Enqueue(problem);
        }
    }

    // The answer of a refused request says its key already.
    private static List<string>? RefusalsBeside(ActState act)
    {
        var refusals = act.Refusals.Where(key => key != act.ErrorKey).ToList();
        return refusals.Count == 0 ? null : refusals;
    }

    private sealed class Scope(ScenarioLog log, ActState act, IDisposable refusals) : IDisposable
    {
        public void Dispose()
        {
            refusals.Dispose();
            log.End(act);
        }
    }

    /// <summary>The time an entry point the recorder sees the end of is running.</summary>
    private sealed class Running : IDisposable
    {
        private readonly ActState _act;
        private readonly IDisposable? _refusals;
        private int _left;

        public Running(ActState act, IDisposable? refusals)
        {
            _act = act;
            _refusals = refusals;
            act.Enter();
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _left, 1) == 0)
            {
                _refusals?.Dispose();
                _act.Leave();
            }
        }
    }

    private sealed class SteppedAside(AsyncLocal<bool> aside, bool before) : IDisposable
    {
        public void Dispose()
        {
            aside.Value = before;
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
