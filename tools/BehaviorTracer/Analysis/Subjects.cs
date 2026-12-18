using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace BehaviorTracer.Analysis;

/// <summary>
///     Which object a piece of code works on: its row type, whether it is new, the member a value lives under and what
///     the type parameters stand for.
/// </summary>
internal sealed class Subjects(ProgramIndex index, Newness newness)
{
    // The expression behind x! and (x).
    private static ExpressionSyntax? Unwrapped(ExpressionSyntax? expression) => expression switch
    {
        PostfixUnaryExpressionSyntax suppressed => Unwrapped(suppressed.Operand),
        ParenthesizedExpressionSyntax parenthesized => Unwrapped(parenthesized.Expression),
        _ => expression
    };

    // The entity member under which the value that an expression stands for lives, as far as the code on the way says.
    public Holder? HolderOf(TraceScope scope, ExpressionSyntax? receiver, ITypeSymbol value)
    {
        receiver = Unwrapped(receiver);
        if (receiver is null or ThisExpressionSyntax or BaseExpressionSyntax)
        {
            return scope.Frame.Subject.Holder ?? index.Persistence.OnlyHolderOf(value);
        }

        if (scope.Body.Model.GetSymbolInfo(receiver).Symbol is not IPropertySymbol property)
        {
            return index.Persistence.OnlyHolderOf(value);
        }

        return index.Persistence.IsValue(property.ContainingType)
            ? HolderOf(scope, MethodResolver.ReceiverOf(receiver), property.ContainingType)
            : new Holder(property.ContainingType.Name, property.Name);
    }

    // The type of the object whose member is written: the receiver, the object an initializer fills, or this.
    public static ITypeSymbol? WrittenObject(TraceScope scope, ExpressionSyntax target) =>
        target.Parent is AssignmentExpressionSyntax { Parent: InitializerExpressionSyntax { Parent: BaseObjectCreationExpressionSyntax creation } }
            ? scope.Body.Model.GetTypeInfo(creation).Type
            : ObjectOf(scope, MethodResolver.ReceiverOf(target));

    public static ITypeSymbol? ObjectOf(TraceScope scope, ExpressionSyntax? receiver) =>
        receiver is null or ThisExpressionSyntax or BaseExpressionSyntax
            ? scope.Frame.Subject.Row
            : scope.Body.Model.GetTypeInfo(receiver).Type;

    // The row type that code declared by this type works on, when the object is a row of it.
    public ITypeSymbol? RowOn(ITypeSymbol? on, INamedTypeSymbol declaring)
    {
        if (!index.Persistence.IsRow(on))
        {
            return null;
        }

        for (var type = on; type is not null; type = type.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, declaring.OriginalDefinition))
            {
                return on;
            }
        }

        return null;
    }

    public bool IsNewObject(TraceScope scope, ExpressionSyntax? receiver) =>
        newness.IsNew(receiver, scope.Body.Model, scope.Frame);

    // The parameters of a call that are handed an object created on the way here.
    public HashSet<string>? NewArguments(TraceScope scope, InvocationExpressionSyntax call)
    {
        if (scope.Body.Model.GetOperation(call) is not IInvocationOperation operation)
        {
            return null;
        }

        var names = operation.Arguments
            .Where(a => a.Value.Syntax is ExpressionSyntax value && IsNewObject(scope, value))
            .Select(a => a.Parameter?.Name)
            .OfType<string>()
            .ToHashSet(StringComparer.Ordinal);
        return names.Count == 0 ? null : names;
    }

    public Subject SubjectOf(TraceScope scope, ExpressionSyntax? receiver, IMethodSymbol method)
    {
        var types = TypesAt(scope, receiver, method);
        if (method.IsStatic)
        {
            return new Subject(null, false, Types: types);
        }

        var holder = index.Persistence.IsValue(method.ContainingType) ? HolderOf(scope, receiver, method.ContainingType) : null;
        return new Subject(RowOn(ObjectOf(scope, receiver), method.ContainingType), IsNewObject(scope, receiver), holder, types);
    }

    // What the type parameters stand for inside a method called here: what they stand for at the call, for a call on the
    // same object, the type arguments of the receiver and of its base classes, and those of the method itself.
    public static Dictionary<string, ITypeSymbol> TypesAt(TraceScope scope, ExpressionSyntax? receiver, IMethodSymbol method)
    {
        var types = receiver is null or ThisExpressionSyntax or BaseExpressionSyntax && scope.Frame.Subject.Types is { } own
            ? new Dictionary<string, ITypeSymbol>(own, StringComparer.Ordinal)
            : new Dictionary<string, ITypeSymbol>(StringComparer.Ordinal);

        var on = receiver is null ? null : scope.Body.Model.GetTypeInfo(receiver).Type;
        for (var type = on as INamedTypeSymbol; type is not null; type = type.BaseType)
        {
            for (var i = 0; i < type.TypeArguments.Length; i++)
            {
                types.TryAdd(type.OriginalDefinition.TypeParameters[i].Name, scope.Frame.Subject.Bound(type.TypeArguments[i]));
            }
        }

        var parameters = (method.ReducedFrom ?? method).OriginalDefinition.TypeParameters;
        for (var i = 0; i < parameters.Length && i < method.TypeArguments.Length; i++)
        {
            types[parameters[i].Name] = scope.Frame.Subject.Bound(method.TypeArguments[i]);
        }

        return types;
    }

    public IReadOnlyDictionary<string, ITypeSymbol>? Merged(IReadOnlyDictionary<string, ITypeSymbol>? types, string? thisType)
    {
        if (thisType is null || index.TypeArgumentsOf(thisType) is not { } own)
        {
            return types;
        }

        var merged = new Dictionary<string, ITypeSymbol>(own, StringComparer.Ordinal);
        foreach (var (name, type) in types ?? new Dictionary<string, ITypeSymbol>())
        {
            merged.TryAdd(name, type);
        }

        return merged;
    }
}
