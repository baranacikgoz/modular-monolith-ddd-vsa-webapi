using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ReferenceGenerators.Settings;

/// <summary>What the author wrote above a declaration: the summary of the XML documentation, or failing that plain comment lines.</summary>
internal static class SourceComments
{
    public static string? Summary(SyntaxNode declaration)
    {
        foreach (var trivia in declaration.GetLeadingTrivia())
        {
            if (trivia.GetStructure() is not DocumentationCommentTriviaSyntax documentation)
            {
                continue;
            }

            var summary = documentation.Content.OfType<XmlElementSyntax>()
                .FirstOrDefault(element => element.StartTag.Name.LocalName.Text == "summary");
            if (summary is not null)
            {
                var text = Collapse(Render(summary.Content));
                return text.Length == 0 ? null : text;
            }
        }

        return null;
    }

    /// <summary>The plain <c>//</c> lines right above a declaration, joined. Null when there are none.</summary>
    public static string? Comment(SyntaxNode declaration)
    {
        var lines = declaration.GetLeadingTrivia()
            .Where(trivia => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia))
            .Select(trivia => trivia.ToString().TrimStart('/').Trim())
            .Where(line => line.Length > 0)
            .ToList();

        return lines.Count == 0 ? null : Collapse(string.Join(' ', lines));
    }

    private static string Render(SyntaxList<XmlNodeSyntax> nodes)
    {
        var text = new StringBuilder();
        foreach (var node in nodes)
        {
            switch (node)
            {
                case XmlTextSyntax xmlText:
                    text.Append(string.Concat(xmlText.TextTokens.Select(token => token.Text)));
                    break;
                case XmlEmptyElementSyntax empty:
                    text.Append(Reference(empty.Attributes));
                    break;
                case XmlElementSyntax element:
                    text.Append(Render(element.Content));
                    break;
            }
        }

        return text.ToString();
    }

    // <see cref="Type" /> and <see langword="null" /> read as the name they point to.
    private static string Reference(SyntaxList<XmlAttributeSyntax> attributes)
    {
        foreach (var attribute in attributes)
        {
            switch (attribute)
            {
                case XmlCrefAttributeSyntax cref:
                    return cref.Cref.ToString();
                case XmlNameAttributeSyntax name:
                    return name.Identifier.ToString();
                case XmlTextAttributeSyntax text:
                    return string.Concat(text.TextTokens.Select(token => token.Text));
            }
        }

        return string.Empty;
    }

    private static string Collapse(string text)
    {
        return string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }
}
