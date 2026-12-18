using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace BehaviorTracer.Analysis;

/// <summary>
///     Whether an expression stands for an object that was created on the way here, so it holds nothing from before: one built
///     with <c>new</c>, one that a factory hands out, or a local, a parameter or a callback parameter that holds one.
/// </summary>
internal sealed class Newness(ProgramIndex index)
{
    private const int MaxDepth = 8;

    /// <summary>The member of a result or of an optional value that holds the object.</summary>
    private const string HeldMember = "Value";

    public bool IsNew(ExpressionSyntax? expression, SemanticModel model, Frame frame)
    {
        if (expression is null or ThisExpressionSyntax or BaseExpressionSyntax)
        {
            return frame.Subject.IsNew;
        }

        return model.GetTypeInfo(expression).Type is { } type
               && Holds(expression, new Asked(model, type, p => frame.Subject.NewArguments?.Contains(p.Name) == true), 0);
    }

    private bool Holds(ExpressionSyntax expression, Asked asked, int depth)
    {
        if (depth > MaxDepth)
        {
            return false;
        }

        return expression switch
        {
            ParenthesizedExpressionSyntax parenthesized => Holds(parenthesized.Expression, asked, depth),
            PostfixUnaryExpressionSyntax suppressed => Holds(suppressed.Operand, asked, depth),
            AwaitExpressionSyntax awaited => Holds(awaited.Expression, asked, depth),
            ConditionalExpressionSyntax either => Holds(either.WhenTrue, asked, depth) && Holds(either.WhenFalse, asked, depth),
            BaseObjectCreationExpressionSyntax => Is(asked.Model.GetTypeInfo(expression).Type, asked.Type),
            MemberAccessExpressionSyntax { Name.Identifier.Text: HeldMember } held => Holds(held.Expression, asked, depth),
            InvocationExpressionSyntax call => HandsOut(call, asked, depth),
            _ => NameHolds(expression, asked, depth)
        };
    }

    private bool NameHolds(ExpressionSyntax expression, Asked asked, int depth) =>
        asked.Model.GetSymbolInfo(expression).Symbol switch
        {
            ILocalSymbol local => local.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax()
                                      is VariableDeclaratorSyntax { Initializer.Value: { } value }
                                  && Holds(value, asked, depth + 1),
            IParameterSymbol { ContainingSymbol: IMethodSymbol { MethodKind: MethodKind.AnonymousFunction } } callback =>
                CalledBackOn(callback) is { } source && Holds(source, asked, depth + 1),
            IParameterSymbol parameter => asked.IsNewParameter(parameter),
            _ => false
        };

    // The expression a callback is handed to: order => .. in Open().Tap(order => ..) receives what Open() holds.
    private static ExpressionSyntax? CalledBackOn(IParameterSymbol parameter) =>
        parameter.ContainingSymbol.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax()
            is LambdaExpressionSyntax
            {
                Parent: ArgumentSyntax
                {
                    Parent: ArgumentListSyntax { Parent: InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax call } }
                }
            }
            ? call.Expression
            : null;

    // A method hands out a new object where every way out that yields an object yields a new one. A way out that yields an
    // error yields none, and a parameter handed back is whatever was passed in.
    private bool HandsOut(InvocationExpressionSyntax call, Asked asked, int depth)
    {
        if (asked.Model.GetOperation(call) is not IInvocationOperation operation
            || !index.TryGetBody(ProgramIndex.Key(operation.TargetMethod.ReducedFrom ?? operation.TargetMethod), out var body))
        {
            return false;
        }

        var inside = new Asked(
            body.Model, asked.Type,
            parameter => operation.Arguments.FirstOrDefault(a => a.Parameter?.Name == parameter.Name)?.Value.Syntax
                             is ExpressionSyntax passed
                         && Holds(passed, asked, depth + 1));
        var yielded = Returned(body.Node)
            .Where(r => body.Model.GetTypeInfo(r).Type is { Name: not Conventions.ErrorTypeName })
            .ToList();
        return yielded.Count > 0 && yielded.TrueForAll(r => Holds(r, inside, depth + 1));
    }

    private static IEnumerable<ExpressionSyntax> Returned(SyntaxNode method)
    {
        var body = method switch
        {
            MethodDeclarationSyntax declared => declared.ExpressionBody?.Expression,
            LocalFunctionStatementSyntax local => local.ExpressionBody?.Expression,
            _ => null
        };
        if (body is not null)
        {
            return [body];
        }

        return method
            .DescendantNodes(n => n == method || n is not (AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax))
            .OfType<ReturnStatementSyntax>()
            .Select(r => r.Expression)
            .OfType<ExpressionSyntax>();
    }

    private static bool Is(ITypeSymbol? created, ITypeSymbol asked)
    {
        for (var type = created; type is not null; type = type.BaseType)
        {
            if (ProgramIndex.Key(type) == ProgramIndex.Key(asked))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>The type whose object is asked about, seen from one body.</summary>
    private sealed record Asked(SemanticModel Model, ITypeSymbol Type, Func<IParameterSymbol, bool> IsNewParameter);
}
