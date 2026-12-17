using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

/// <summary>One thing that has to hold for a node to run: <see cref="Expression" /> is <see cref="Want" />, or, when there is no expression, the <see cref="Note" /> describes a position the tracer cannot decide.</summary>
internal sealed record PathCondition(ExpressionSyntax? Expression, bool Want, string? Note);

/// <summary>
///     The conditions on the way from the start of a method to a node: the branch it sits in (<c>if</c>, <c>else</c>,
///     <c>?:</c>, the right side of <c>&amp;&amp;</c> and <c>||</c>), every earlier statement of an enclosing block that
///     leaves the method when its condition holds, and the loops, catches and switch sections around it.
/// </summary>
internal static class PathConditions
{
    public static IEnumerable<PathCondition> Of(SyntaxNode node, SyntaxNode root)
    {
        var child = node;
        for (var parent = node.Parent; parent is not null; child = parent, parent = parent.Parent)
        {
            foreach (var condition in Around(parent, child))
            {
                yield return condition;
            }

            if (parent == root)
            {
                yield break;
            }
        }
    }

    private static IEnumerable<PathCondition> Around(SyntaxNode parent, SyntaxNode child)
    {
        switch (parent)
        {
            case IfStatementSyntax branch when child == branch.Statement:
                yield return new PathCondition(branch.Condition, true, null);
                break;
            case IfStatementSyntax branch when branch.Else is not null && child == branch.Else:
                yield return new PathCondition(branch.Condition, false, null);
                break;
            case ConditionalExpressionSyntax conditional when child == conditional.WhenTrue:
                yield return new PathCondition(conditional.Condition, true, null);
                break;
            case ConditionalExpressionSyntax conditional when child == conditional.WhenFalse:
                yield return new PathCondition(conditional.Condition, false, null);
                break;
            case BinaryExpressionSyntax binary when child == binary.Right && binary.IsKind(SyntaxKind.LogicalAndExpression):
                yield return new PathCondition(binary.Left, true, null);
                break;
            case BinaryExpressionSyntax binary when child == binary.Right && binary.IsKind(SyntaxKind.LogicalOrExpression):
                yield return new PathCondition(binary.Left, false, null);
                break;
            case CatchClauseSyntax handler when child == handler.Block:
                yield return new PathCondition(null, true, $"catch {handler.Declaration?.Type.ToString() ?? "(any)"}");
                break;
            case SwitchSectionSyntax section:
                yield return new PathCondition(null, true, "case " + string.Join(", ", section.Labels.Select(l => ConditionText.Compact(l).TrimEnd(':'))));
                break;
            case ForEachStatementSyntax loop when child == loop.Statement:
                yield return new PathCondition(null, true, $"for each {loop.Identifier.Text} in {ConditionText.Compact(loop.Expression)}");
                break;
            case WhileStatementSyntax loop when child == loop.Statement:
                yield return new PathCondition(null, true, $"while {ConditionText.Compact(loop.Condition)}");
                break;
            case BlockSyntax block:
                foreach (var earlier in EarlyExits(block, child))
                {
                    yield return earlier;
                }

                break;
        }
    }

    // A statement before the node that leaves the method when its condition holds means the node runs only when it does not.
    private static IEnumerable<PathCondition> EarlyExits(BlockSyntax block, SyntaxNode child)
    {
        foreach (var statement in block.Statements)
        {
            if (statement == child)
            {
                yield break;
            }

            if (statement is IfStatementSyntax { Else: null } exit && Leaves(exit.Statement))
            {
                yield return new PathCondition(exit.Condition, false, null);
            }
        }
    }

    private static bool Leaves(StatementSyntax statement) => statement switch
    {
        ReturnStatementSyntax or ThrowStatementSyntax => true,
        BlockSyntax { Statements: [.., var last] } => Leaves(last),
        _ => false
    };
}
