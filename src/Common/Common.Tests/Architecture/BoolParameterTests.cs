using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Common.Tests.Architecture;

#pragma warning disable CA1515 // Consider making public types internal

/// <summary>
/// Shared code does not take a bool that switches its behaviour: a caller that needs something else wraps the type or
/// brings its own (CLAUDE.md §14). An inter-module request counts as a call. Any other record is left out, because a
/// bool there is a fact that travels and not a switch. Private members, overrides and the dispose pattern are left out
/// too: the first serve one class, the others repeat a signature.
/// </summary>
public sealed partial class BoolParameterTests
{
    private const string SharedCode = "src/Common/";

    // The parameters that exist today, each with its whole signature so that a new overload is a new row. This list only
    // gets shorter. A repository that forks this one adds its own from a second part of this class.
    private static readonly HashSet<string> _known = new(StringComparer.Ordinal)
    {
        "PaginationQueryableExtensions.PaginateKeyedAsync(IQueryable<TRow>, Expression<Func<TRow, TDto>>, PaginationRequest, Expression<Func<TRow, object>>, Expression<Func<TRow, object>>, bool descending, CancellationToken)",
        "PersistenceQueryableExtensions.WhereIf(IQueryable<T>, Expression<Func<T, bool>>, bool condition)",
        "RedisFixedWindowRateLimiter.RedisFixedWindowRateLimiter(IConnectionMultiplexer, string, int, TimeSpan, bool failOpen, ILogger)",
        "Setup.AddResilientHttpClient(IServiceCollection, Action<HttpClient>, Action<HttpStandardResilienceOptions>?, bool useStandardPipeline)",
        "Setup.AddResilientHttpClient(IServiceCollection, Action<IServiceProvider, HttpClient>, Action<HttpStandardResilienceOptions, IServiceProvider>?, bool useStandardPipeline)",
        "StringExtensions.ContainsOnlyTurkishCharacters(string, bool allowWhiteSpace)",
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
    public void Detector_FindsSwitches_AndIgnoresFactsPrivatesAndRepeatedSignatures()
    {
        const string source = """
            public class Sample(bool primary) : Base
            {
                public Sample(int x, bool constructed) : this(constructed) { }
                public void Method(string name, bool flag) { }
                internal void Nullable(bool? maybe) { }
                protected override void Write(bool flush) { }
                protected virtual void Dispose(bool disposing) { }
                private void Hidden(bool hidden) { }
                public void Callback(System.Func<string, bool> predicate, out bool result) { result = true; }
                private sealed class Nested(bool inner) { public void Deep(bool deep) { } }
            }
            public interface ISample { void Call(bool requested); }
            public sealed record Fact(bool IsActive);
            public sealed record Ask(string Name, bool KeepName) : IInterModuleRequest<Fact>;
            """;

        var found = Find(CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken)
            .GetRoot(TestContext.Current.CancellationToken)).Order(StringComparer.Ordinal);

        string[] expected =
        [
            "Ask.Ask(string, bool KeepName)",
            "ISample.Call(bool requested)",
            "Sample.Method(string, bool flag)",
            "Sample.Nullable(bool? maybe)",
            "Sample.Sample(bool primary)",
            "Sample.Sample(int, bool constructed)",
        ];

        Assert.Equal(expected, found);
    }

    private static IEnumerable<string> Find(SyntaxNode root)
    {
        return root.DescendantNodes()
            .OfType<ParameterSyntax>()
            .Where(parameter => IsBool(parameter.Type)
                                && !parameter.Modifiers.Any(SyntaxKind.OutKeyword)
                                && !parameter.Ancestors().OfType<MemberDeclarationSyntax>().Any(IsPrivateOrRepeated))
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
            RecordDeclarationSyntax record when IsInterModuleRequest(record) => type,
            _ => null,
        };

        return member is null ? null : $"{type}.{member}({Signature(parameter)})";
    }

    /// <summary>The types of every parameter, and the name of the one that is reported.</summary>
    private static string Signature(ParameterSyntax reported)
    {
        var parameters = ((BaseParameterListSyntax)reported.Parent!).Parameters;

        return string.Join(", ", parameters.Select(parameter =>
            parameter == reported ? $"{parameter.Type} {parameter.Identifier.ValueText}" : $"{parameter.Type}"));
    }

    private static bool IsInterModuleRequest(RecordDeclarationSyntax record)
    {
        return record.BaseList?.Types.Any(type =>
            type.Type is GenericNameSyntax { Identifier.ValueText: "IInterModuleRequest" }) == true;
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

    private static bool IsPrivateOrRepeated(MemberDeclarationSyntax member)
    {
        return member.Modifiers.Any(SyntaxKind.OverrideKeyword)
               || member is MethodDeclarationSyntax { Identifier.ValueText: "Dispose", ParameterList.Parameters.Count: 1 }
               || (member.Modifiers.Any(SyntaxKind.PrivateKeyword) && !member.Modifiers.Any(SyntaxKind.ProtectedKeyword));
    }
}

#pragma warning restore CA1515
