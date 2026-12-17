using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Common.Tests.Architecture;

/// <summary>
///     What makes a test run differ from the one before: an identifier or value that is made up on the spot, and a read of the
///     system clock. Found by the way the source names it, so a call through a helper of the test project that wraps one is
///     found where it is written.
/// </summary>
internal static class RandomSources
{
    /// <summary>Type and member that a test must not name. A member of <c>*</c> is any member of the type.</summary>
    private static readonly (string Type, string Member)[] _members =
    [
        ("Guid", "NewGuid"),
        ("DefaultIdType", "NewGuid"),
        ("Guid", "CreateVersion7"),
        ("DefaultIdType", "CreateVersion7"),
        ("Random", "Shared"),
        ("RandomNumberGenerator", "*"),
        ("DateTime", "Now"),
        ("DateTime", "UtcNow"),
        ("DateTime", "Today"),
        ("DateTimeOffset", "Now"),
        ("DateTimeOffset", "UtcNow"),
        ("TimeProvider", "System"),
        ("Environment", "TickCount"),
        ("Environment", "TickCount64"),
        ("Path", "GetRandomFileName"),
        ("Path", "GetTempFileName"),
        ("Path", "GetTempPath")
    ];

    private static readonly string[] _libraries = ["Bogus", "AutoFixture"];

    /// <summary>One line per place of <paramref name="root" /> that is such a source, as <c>line: what</c>.</summary>
    public static IEnumerable<string> In(SyntaxNode root)
    {
        foreach (var node in root.DescendantNodes())
        {
            var what = node switch
            {
                MemberAccessExpressionSyntax access => Member(access) ?? IdentifierFactory(access),
                ObjectCreationExpressionSyntax creation => Creation(creation),
                UsingDirectiveSyntax directive => Library(directive),
                _ => null
            };

            if (what is not null)
            {
                yield return $"{node.GetLocation().GetLineSpan().StartLinePosition.Line + 1}: {what}";
            }
        }
    }

    private static string? Member(MemberAccessExpressionSyntax access)
    {
        var type = TypeNamed(access.Expression);
        if (type is null)
        {
            return null;
        }

        var member = access.Name.Identifier.ValueText;
        return _members.Any(known => known.Type == type && (known.Member == "*" || known.Member == member))
            ? $"{type}.{member}"
            : null;
    }

    /// <summary>The factory of a strongly typed identifier (<c>StoreId.New()</c>), which draws a version 7 identifier.</summary>
    private static string? IdentifierFactory(MemberAccessExpressionSyntax access) =>
        TypeNamed(access.Expression) is { } type
        && access.Name.Identifier.ValueText == "New"
        && type.EndsWith("Id", StringComparison.Ordinal)
            ? $"{type}.New"
            : null;

    /// <summary>The name of a type as written, with or without its namespace (<c>Guid</c>, <c>System.Guid</c>, <c>global::System.Guid</c>).</summary>
    private static string? TypeNamed(ExpressionSyntax expression) => expression switch
    {
        IdentifierNameSyntax identifier => identifier.Identifier.ValueText,
        MemberAccessExpressionSyntax qualified => qualified.Name.Identifier.ValueText,
        AliasQualifiedNameSyntax aliased => aliased.Name.Identifier.ValueText,
        _ => null
    };

    private static string? Creation(ObjectCreationExpressionSyntax creation)
    {
        var type = creation.Type.ToString().Split('.')[^1];
        if (type is "Random" or "Faker" || type.StartsWith("Faker<", StringComparison.Ordinal))
        {
            return $"new {type}";
        }

        // A strongly typed identifier built without a value draws a version 7 identifier.
        return type.EndsWith("Id", StringComparison.Ordinal) && creation.ArgumentList is { Arguments.Count: 0 }
            ? $"new {type}()"
            : null;
    }

    private static string? Library(UsingDirectiveSyntax directive)
    {
        var name = directive.Name?.ToString() ?? string.Empty;
        return _libraries.Any(library => name == library || name.StartsWith(library + ".", StringComparison.Ordinal))
            ? $"using {name}"
            : null;
    }
}
