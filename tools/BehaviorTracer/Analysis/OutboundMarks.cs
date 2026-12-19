using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;

namespace BehaviorTracer.Analysis;

/// <summary>
///     The ways out of the system as the code declares them: a type marked <c>[Outbound]</c> or named by an
///     <c>[assembly: OutboundLibraryType]</c>, and the factories marked <c>[OutboundFactory]</c>. Every method of such a
///     type is an effect of its kind unless it is marked <c>[StaysInProcess]</c>. A call on any other type is walked as
///     ordinary code and shows no effect of its own.
/// </summary>
internal sealed class OutboundMarks
{
    private readonly Dictionary<string, EffectKind> _library = new(StringComparer.Ordinal);

    private OutboundMarks()
    {
    }

    public static OutboundMarks Read(IEnumerable<ProjectCompilation> projects)
    {
        var marks = new OutboundMarks();
        foreach (var attribute in projects.SelectMany(p => p.Compilation.Assembly.GetAttributes()))
        {
            if (attribute.AttributeClass?.Name == Conventions.LibraryMarkAttribute
                && attribute.ConstructorArguments is [{ Value: INamedTypeSymbol type }, var kind])
            {
                marks._library[ProgramIndex.Key(type)] = KindOf(kind);
            }
        }

        return marks;
    }

    /// <summary>What a call of the method does outside, false when it is no way out.</summary>
    public bool TryGet(IMethodSymbol method, out EffectKind kind)
    {
        kind = default;
        return !Has(method.OriginalDefinition, Conventions.StaysInProcessAttribute)
               && method.DeclaredAccessibility == Accessibility.Public
               && TryGet(method.ContainingType, out kind);
    }

    /// <summary>What the type does outside, false when it is not marked and not declared.</summary>
    public bool TryGet(INamedTypeSymbol type, out EffectKind kind)
    {
        var definition = type.OriginalDefinition;
        if (Mark(definition, Conventions.MarkAttribute) is { ConstructorArguments: [var argument] })
        {
            kind = KindOf(argument);
            return true;
        }

        return _library.TryGetValue(ProgramIndex.Key(definition), out kind);
    }

    public bool IsMarked(INamedTypeSymbol type) => TryGet(type, out _);

    /// <summary>Whether what the type's methods return is a way out.</summary>
    public static bool IsFactory(INamedTypeSymbol type) => Has(type.OriginalDefinition, Conventions.FactoryMarkAttribute);

    private static bool Has(ISymbol symbol, string attribute) => Mark(symbol, attribute) is not null;

    private static AttributeData? Mark(ISymbol symbol, string attribute) =>
        symbol.GetAttributes().FirstOrDefault(a => a.AttributeClass?.Name == attribute);

    // The kinds of a mark carry the names of the tracer's effect kinds.
    private static EffectKind KindOf(TypedConstant kind)
    {
        var name = kind.Type!.GetMembers().OfType<IFieldSymbol>().First(f => f.HasConstantValue && Equals(f.ConstantValue, kind.Value)).Name;
        return Enum.Parse<EffectKind>(name);
    }
}
