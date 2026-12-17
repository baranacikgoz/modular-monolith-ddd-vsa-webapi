using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Common.Tests.Architecture;

#pragma warning disable CA1515 // Consider making public types internal

/// <summary>
/// Shared code does not take a bool that switches its behaviour: a caller that needs something else wraps the type or
/// brings its own (CLAUDE.md §14). Records are left out, because a bool there is a fact that travels and not a switch.
/// Private members and overrides are left out too: the first serve one class, the second repeat a signature.
/// </summary>
public sealed partial class BoolParameterTests
{
    private const string SharedCode = "src/Common/";

    // The parameters that exist today. This list only gets shorter. A repository that forks this one adds its own from a
    // second part of this class.
    private static readonly HashSet<string> _known = new(StringComparer.Ordinal)
    {
        "PersistenceQueryableExtensions.WhereIf(condition)",
        "PaginationQueryableExtensions.PaginateKeyedAsync(descending)",
        "Setup.AddResilientHttpClient(useStandardPipeline)",
        "RedisFixedWindowRateLimiter.RedisFixedWindowRateLimiter(failOpen)",
        "StringExtensions.ContainsOnlyTurkishCharacters(allowWhiteSpace)",
    };

    [Fact]
    public void SharedCode_TakesNoNewBoolParameter()
    {
        var found = SolutionSources.Production
            .Where(file => file.Name.StartsWith(SharedCode, StringComparison.Ordinal))
            .SelectMany(file => Find(file.Root))
            .ToHashSet(StringComparer.Ordinal);

        Assert.Empty(found.Except(_known, StringComparer.Ordinal));
        Assert.Empty(_known.Except(found, StringComparer.Ordinal));
    }

    [Fact]
    public void Detector_FindsSwitches_AndIgnoresFactsPrivatesAndOverrides()
    {
        const string source = """
            public class Sample(bool primary) : Base
            {
                public Sample(int x, bool constructed) : this(constructed) { }
                public void Method(string name, bool flag) { }
                internal void Nullable(bool? maybe) { }
                protected override void Dispose(bool disposing) { }
                private void Hidden(bool hidden) { }
                public void Callback(System.Func<string, bool> predicate, out bool result) { result = true; }
                private sealed class Nested(bool inner) { public void Deep(bool deep) { } }
            }
            public interface ISample { void Call(bool requested); }
            public sealed record Fact(bool IsActive);
            """;

        var found = Find(CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken)
            .GetRoot(TestContext.Current.CancellationToken)).Order(StringComparer.Ordinal);

        string[] expected =
        [
            "ISample.Call(requested)",
            "Sample.Method(flag)",
            "Sample.Nullable(maybe)",
            "Sample.Sample(constructed)",
            "Sample.Sample(primary)",
        ];

        Assert.Equal(expected, found);
    }

    private static IEnumerable<string> Find(SyntaxNode root)
    {
        return root.DescendantNodes()
            .OfType<ParameterSyntax>()
            .Where(parameter => IsBool(parameter.Type)
                                && !parameter.Modifiers.Any(SyntaxKind.OutKeyword)
                                && !parameter.Ancestors().OfType<MemberDeclarationSyntax>().Any(IsPrivateOrOverride))
            .Select(Describe)
            .OfType<string>();
    }

    private static string? Describe(ParameterSyntax parameter)
    {
        var type = parameter.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault()?.Identifier.ValueText;

        var member = parameter.Parent?.Parent switch
        {
            MethodDeclarationSyntax method => method.Identifier.ValueText,
            ConstructorDeclarationSyntax => type,
            ClassDeclarationSyntax or StructDeclarationSyntax => type,
            _ => null,
        };

        return member is null ? null : $"{type}.{member}({parameter.Identifier.ValueText})";
    }

    private static bool IsBool(TypeSyntax? type)
    {
        return type switch
        {
            NullableTypeSyntax nullable => IsBool(nullable.ElementType),
            PredefinedTypeSyntax predefined => predefined.Keyword.IsKind(SyntaxKind.BoolKeyword),
            _ => false,
        };
    }

    private static bool IsPrivateOrOverride(MemberDeclarationSyntax member)
    {
        return member.Modifiers.Any(SyntaxKind.OverrideKeyword)
               || (member.Modifiers.Any(SyntaxKind.PrivateKeyword) && !member.Modifiers.Any(SyntaxKind.ProtectedKeyword));
    }
}

#pragma warning restore CA1515
