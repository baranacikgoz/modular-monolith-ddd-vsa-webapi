using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

/// <summary>
///     The key each declared refusal answers with, read from the object its declaration builds. A refusal is answered by
///     its key, which need not be the name of the member that declares it.
/// </summary>
internal sealed class ErrorKeys
{
    private readonly Dictionary<string, (SyntaxNode Node, SemanticModel Model)> _declarations = new(StringComparer.Ordinal);

    public void Add(SyntaxNode node, SemanticModel model)
    {
        if (node is PropertyDeclarationSyntax or MethodDeclarationSyntax or VariableDeclaratorSyntax
            && model.GetDeclaredSymbol(node) is { } member
            && IsError(member))
        {
            _declarations[ProgramIndex.Key(member)] = (node, model);
        }
    }

    /// <summary>The one key the member answers with, or null where its declaration does not settle on one.</summary>
    public string? Of(ISymbol member)
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);
        Collect(member, keys, new HashSet<string>(StringComparer.Ordinal));
        return keys.Count == 1 ? keys.First() : null;
    }

    // The declaration either sets the key itself or hands out the error of another member (a factory of the platform).
    private void Collect(ISymbol member, HashSet<string> keys, HashSet<string> seen)
    {
        var key = ProgramIndex.Key(member);
        if (!seen.Add(key) || !_declarations.TryGetValue(key, out var declared))
        {
            return;
        }

        foreach (var node in declared.Node.DescendantNodes(n => !SetsTheKey(n)))
        {
            if (node is AssignmentExpressionSyntax assignment && SetsTheKey(assignment))
            {
                if (declared.Model.GetConstantValue(assignment.Right).Value is string constant)
                {
                    keys.Add(constant);
                }
            }
            else if (node is IdentifierNameSyntax name && declared.Model.GetSymbolInfo(name).Symbol is { } referred && IsError(referred))
            {
                Collect(referred, keys, seen);
            }
        }
    }

    private static bool SetsTheKey(SyntaxNode node) =>
        node is AssignmentExpressionSyntax
        {
            Parent: InitializerExpressionSyntax,
            Left: IdentifierNameSyntax { Identifier.Text: Conventions.ErrorKeyProperty }
        };

    private static bool IsError(ISymbol member) =>
        member switch
        {
            IPropertySymbol property => property.Type,
            IFieldSymbol field => field.Type,
            IMethodSymbol method => method.ReturnType,
            _ => null
        } is { Name: Conventions.ErrorTypeName };
}
