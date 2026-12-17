namespace BehaviorTracer.Analysis;

/// <summary>The values known inside one method body during a walk: its parameters, the locals read so far, and the concrete class being walked.</summary>
internal sealed class Frame(string? thisType)
{
    /// <summary>The class a virtual call on <c>this</c> is resolved against. Null when the walk does not know it.</summary>
    public string? ThisType { get; } = thisType;

    public Dictionary<string, Value> Variables { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, Value> Locals { get; } = new(StringComparer.Ordinal);
}
