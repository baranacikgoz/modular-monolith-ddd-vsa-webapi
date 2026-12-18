using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

/// <summary>
///     Decides which body a call runs. A virtual call is resolved only against the concrete class being walked:
///     with no such class the answer is "unknown", never the base body. A base body that returns null must not decide
///     what an override does, because that would close a branch that really runs.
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

    public string? Resolve(IMethodSymbol target, InvocationExpressionSyntax call, string? receiverType)
    {
        var original = target.ReducedFrom ?? target;
        var key = ProgramIndex.Key(original);
        var overridable = original.IsVirtual || original.IsAbstract || original.IsOverride;
        if (!overridable || call.Expression is MemberAccessExpressionSyntax { Expression: BaseExpressionSyntax })
        {
            return index.Bodies.ContainsKey(key) ? key : null;
        }

        return receiverType is not null
            ? index.FindInHierarchy(receiverType, original.Name, original.Parameters.Length)
            : null;
    }
}
