using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

internal static class ConditionText
{
    private const int MaxLength = 140;

    /// <summary>The source text of a node on one line, shortened when it is long.</summary>
    public static string Compact(SyntaxNode node)
    {
        var text = new StringBuilder();
        var lastWasSpace = false;
        foreach (var character in node.ToString())
        {
            if (char.IsWhiteSpace(character))
            {
                if (!lastWasSpace)
                {
                    text.Append(' ');
                }

                lastWasSpace = true;
                continue;
            }

            text.Append(character);
            lastWasSpace = false;
        }

        return text.Length > MaxLength ? string.Concat(text.ToString(0, MaxLength - 3), "...") : text.ToString();
    }

    /// <summary>
    ///     The condition without the operands the call site has already decided: in <c>a || b || c</c> where <c>a</c> is
    ///     false, only <c>b || c</c> is open and only that is worth showing.
    /// </summary>
    public static string Reduced(ExpressionSyntax expression, SemanticModel model, Frame frame, Evaluator evaluator)
    {
        var kind = expression.Kind();
        if (kind is not (SyntaxKind.LogicalOrExpression or SyntaxKind.LogicalAndExpression))
        {
            return Compact(expression);
        }

        var open = Flatten(expression, kind).Where(part => evaluator.Evaluate(part, model, frame).AsBool() is null).ToList();
        if (open.Count == 0)
        {
            return Compact(expression);
        }

        return string.Join(kind == SyntaxKind.LogicalOrExpression ? " || " : " && ", open.Select(Compact));
    }

    private static IEnumerable<ExpressionSyntax> Flatten(ExpressionSyntax expression, SyntaxKind kind)
    {
        if (expression is ParenthesizedExpressionSyntax { Expression: BinaryExpressionSyntax inner } && inner.IsKind(kind))
        {
            expression = inner;
        }

        if (expression is BinaryExpressionSyntax binary && binary.IsKind(kind))
        {
            return Flatten(binary.Left, kind).Concat(Flatten(binary.Right, kind));
        }

        return [expression];
    }
}
