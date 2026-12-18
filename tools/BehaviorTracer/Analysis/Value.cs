using System.Globalization;
using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;

namespace BehaviorTracer.Analysis;

/// <summary>
///     What the tracer knows about an expression at one call site. A value is either decided (a constant, an object
///     built right there, or one of several such objects) or <see cref="Unknown" />. A decision is never guessed:
///     anything the tracer cannot follow stays unknown, so it can only ever keep a branch open, never close one.
/// </summary>
internal abstract record Value
{
    public static readonly Value Unknown = new UnknownValue();

    public static readonly Value Null = new ConstantValue(null, "null");

    public static Value Of(bool content) => new ConstantValue(content, "bool");

    public virtual bool? AsBool() => null;
}

internal sealed record UnknownValue : Value;

/// <summary>A literal, an enum member (type name is the enum) or null.</summary>
internal sealed record ConstantValue(object? Content, string TypeName) : Value
{
    public override bool? AsBool() => Content as bool?;

    public override string ToString()
    {
        if (Content is null)
        {
            return "null";
        }

        var shortName = TypeName.Split('.')[^1];
        return string.Create(CultureInfo.InvariantCulture, $"{shortName}.{Content}");
    }
}

/// <summary>An object built at the call site: a record or class created with its constructor arguments and initializer.</summary>
internal sealed record ObjectValue(ITypeSymbol Type, IReadOnlyDictionary<string, Value> Properties, bool MaybeNull) : Value;

/// <summary>An object of one of several types, each with the condition that picks it.</summary>
internal sealed record ChoiceValue(IReadOnlyList<Choice> Choices) : Value;

internal sealed record Choice(ObjectValue Object, IReadOnlyList<Condition> When);
