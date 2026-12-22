using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

/// <summary>
///     Decides which body a call runs. A virtual call is resolved only against the concrete class being walked:
///     with no such class its value is "unknown", never what the base body returns. A base body that returns null must not
///     decide what an override does, because that would close a branch that really runs. What such a call may do is still
///     listed: <see cref="Overrides" /> gives the body of every class the object can be.
/// </summary>
internal sealed class MethodResolver(ProgramIndex index)
{
    /// <summary>
    ///     The class a call runs on, as far as it is certain. Calls on this keep the walked class. A call on another
    ///     object knows its class only when the declared type is sealed: otherwise a subclass could override a virtual
    ///     member, so the class stays unknown and a virtual call on it is left undecided.
    /// </summary>
    public static string? ConcreteTypeOf(ExpressionSyntax? receiver, Frame frame, SemanticModel model)
    {
        if (receiver is null or ThisExpressionSyntax or BaseExpressionSyntax)
        {
            return frame.ThisType;
        }

        return model.GetTypeInfo(receiver).Type is { IsSealed: true, TypeKind: TypeKind.Class } type ? ProgramIndex.Key(type) : null;
    }

    public static ExpressionSyntax? ReceiverOf(ExpressionSyntax expression) => expression switch
    {
        MemberAccessExpressionSyntax access => access.Expression,
        MemberBindingExpressionSyntax => expression.Ancestors().OfType<ConditionalAccessExpressionSyntax>().FirstOrDefault()?.Expression,
        _ => null
    };

    public static IMethodSymbol? TargetOf(InvocationExpressionSyntax call, SemanticModel model)
    {
        var info = model.GetSymbolInfo(call);
        return info.Symbol as IMethodSymbol ?? info.CandidateSymbols.OfType<IMethodSymbol>().FirstOrDefault();
    }

    public string? Resolve(IMethodSymbol target, ExpressionSyntax? receiver, string? receiverType)
    {
        var original = target.ReducedFrom ?? target;
        var key = ProgramIndex.Key(original);
        if (!IsOverridable(original) || receiver is BaseExpressionSyntax)
        {
            return index.Bodies.ContainsKey(key) ? key : null;
        }

        return receiverType is not null
            ? index.FindInHierarchy(receiverType, original.Name, original.Parameters.Length)
            : null;
    }

    /// <summary>
    ///     Every body an overridable call can run when the class of the object is not certain, with the class it runs on.
    ///     A member that the framework or a package declares first (ToString, Dispose) is left out: any class can override it, so
    ///     the list would say nothing about the call.
    /// </summary>
    public IEnumerable<Implementation> Overrides(IMethodSymbol target, string declaredType)
    {
        if (!IsOverridable(target) || !index.Declares(ProgramIndex.Key(FirstDeclarationOf(target).ContainingType)))
        {
            yield break;
        }

        foreach (var type in index.ConcreteClassesOf(declaredType))
        {
            if (index.FindInHierarchy(type, target.Name, target.Parameters.Length) is { } body)
            {
                yield return new Implementation(body, type);
            }
        }
    }

    private static bool IsOverridable(IMethodSymbol method) => method.IsVirtual || method.IsAbstract || method.IsOverride;

    private static IMethodSymbol FirstDeclarationOf(IMethodSymbol method)
    {
        while (method.OverriddenMethod is { } overridden)
        {
            method = overridden;
        }

        return method;
    }
}
