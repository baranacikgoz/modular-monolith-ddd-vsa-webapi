using BehaviorTracer.Model;

namespace BehaviorTracer.Analysis;

/// <summary>What the walk of one entry point has collected, and where it is.</summary>
internal sealed class TraceRun
{
    public List<Effect> Effects { get; } = [];

    public List<SuppressedEffect> Suppressed { get; } = [];

    public HashSet<string> Stack { get; } = new(StringComparer.Ordinal);

    /// <summary>The hops into a request handler whose response cannot carry a refusal back to the sender.</summary>
    public HashSet<string> Absorbing { get; } = new(StringComparer.Ordinal);

    public int Visits { get; set; }
}

/// <summary>One method body on the way, with what is known inside it and the hops and conditions that lead there.</summary>
internal sealed record TraceScope(
    TraceRun Run,
    string Key,
    MethodBody Body,
    Frame Frame,
    IReadOnlyList<string> Via,
    IReadOnlyList<Condition> Inherited)
{
    public static string ShortName(string methodKey) => string.Join('.', EntryDiscovery.MethodName(methodKey).Split('.').TakeLast(3));
}

/// <summary>A body that is left to walk, as the code that found it describes it.</summary>
internal sealed record TraceStep(
    string Key,
    Value[] Arguments,
    string? ThisType,
    Subject Subject,
    IReadOnlyList<string> Via,
    IReadOnlyList<Condition> When);
