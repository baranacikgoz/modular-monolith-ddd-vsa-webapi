using Microsoft.CodeAnalysis;

namespace BehaviorTracer.Analysis;

/// <summary>
///     What a walked body works on. <see cref="Row" /> is the row type of the object, for a body that the row type itself or
///     a base of it declares. <see cref="IsNew" /> says the object was created on the way here, so it holds nothing from
///     before. <see cref="Holder" /> is the entity member the object is the value of, where it was reached through one.
///     <see cref="Types" /> says what the type parameters in sight stand for, <see cref="NewArguments" /> which parameters
///     were handed an object created on the way here.
/// </summary>
internal readonly record struct Subject(
    ITypeSymbol? Row,
    bool IsNew,
    Holder? Holder = null,
    IReadOnlyDictionary<string, ITypeSymbol>? Types = null,
    IReadOnlySet<string>? NewArguments = null)
{
    public ITypeSymbol Bound(ITypeSymbol type) =>
        type is ITypeParameterSymbol parameter && Types?.GetValueOrDefault(parameter.Name) is { } bound ? bound : type;
}

/// <summary>
///     The values known inside one method body during a walk: its parameters, the locals read so far, the concrete class
///     being walked and the object the body works on.
/// </summary>
internal sealed class Frame(string? thisType, Subject subject = default)
{
    public Subject Subject { get; } = subject;

    /// <summary>The class a virtual call on <c>this</c> is resolved against. Null when the walk does not know it.</summary>
    public string? ThisType { get; } = thisType;

    public Dictionary<string, Value> Variables { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, Value> Locals { get; } = new(StringComparer.Ordinal);
}
