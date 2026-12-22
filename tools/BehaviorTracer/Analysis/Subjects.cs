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
            : new Holder(
                StateOwner(ObjectOf(scope, MethodResolver.ReceiverOf(receiver)), property.ContainingType) ?? property.ContainingType.Name,
                property.Name);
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
        return on is not null && index.Persistence.IsRow(on) && PersistenceModel.IsOrDerivesFrom(on, declaring) ? on : null;
    }

    /// <summary>
    ///     What the card calls the type whose state a write changes. A row goes by the type of the object the write works on,
    ///     because a table can hold rows derived from the one that declares the member. A domain type that is no row goes by
    ///     its own name, any other base class by the name of the row. Null when the write changes no such state.
    /// </summary>
    public string? StateOwner(ITypeSymbol? on, INamedTypeSymbol declaring)
    {
        var row = RowOn(on, declaring);
        if (index.Persistence.IsRow(declaring))
        {
            return (row ?? declaring).Name;
        }

        return declaring.ContainingNamespace?.ToString()?.Contains(Conventions.DomainNamespacePart, StringComparison.Ordinal) == true
            ? declaring.Name
            : row?.Name;
    }

    /// <summary>
    ///     The types of the rows a call or an assignment hands over, as exactly as the code says them: an argument of a type
    ///     derived from the declared one is a row of its own type. The declared type where no expression says more.
    /// </summary>
    public static IReadOnlyList<ITypeSymbol> RowsGiven(TraceScope scope, ITypeSymbol declared, IEnumerable<ExpressionSyntax> given)
    {
        var row = scope.Frame.Subject.Bound(declared);
        var types = given
            .Select(expression => scope.Body.Model.GetTypeInfo(expression).Type)
            .OfType<ITypeSymbol>()
            .Select(type => scope.Frame.Subject.Bound(PersistenceModel.Held(type)))
            .Where(type => PersistenceModel.IsOrDerivesFrom(type, row))
            .Distinct<ITypeSymbol>(SymbolEqualityComparer.Default)
            .ToList();
        return types.Count == 0 ? [row] : types;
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
