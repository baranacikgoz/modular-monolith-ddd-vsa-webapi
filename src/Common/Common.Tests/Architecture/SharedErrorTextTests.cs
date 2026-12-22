using System.Reflection;
using System.Xml.Linq;
using Common.Domain.ResultMonad;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Common.Tests.Architecture;

#pragma warning disable CA1515 // Consider making public types internal

/// <summary>
///     A shared error is answered as "[resource name] [text of the error]". The localizer returns the bare key where a
///     resource has no text, so a missing entry never fails, it only shows a key to the user.
/// </summary>
public sealed class SharedErrorTextTests
{
    private const string ResourceFolder = "src/Common/Common.Application/Localization/Resources";

    // The calls that take the name of a resource as their first argument and answer with a shared error about it.
    private static readonly HashSet<string> _namingCalls = new(StringComparer.Ordinal)
    {
        nameof(Error.NotFound),
        nameof(Error.ViolatesUniqueConstraint),
        nameof(Error.SameValue),
        "SingleAsResultAsync",
        "FirstAsResultAsync"
    };

    public static TheoryData<string> ResourceFiles => ["ResxLocalizer.resx", "ResxLocalizer.en.resx"];

    [Theory]
    [MemberData(nameof(ResourceFiles))]
    public void EverySharedError_HasAText(string resourceFile)
    {
        var keys = typeof(Error).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Where(method => method.ReturnType == typeof(Error))
            .Select(method => method.Name)
            .ToList();

        Assert.Contains(nameof(Error.NotFound), keys);
        Assert.Empty(WithoutText(resourceFile, keys));
    }

    [Theory]
    [MemberData(nameof(ResourceFiles))]
    public void EveryResourceNameOfASharedError_HasAText(string resourceFile)
    {
        var names = SolutionSources.Production
            .SelectMany(file => file.Root.DescendantNodes().OfType<InvocationExpressionSyntax>())
            .Where(call => _namingCalls.Contains(CalledName(call)))
            .Select(call => NameGiven(call.ArgumentList.Arguments.FirstOrDefault()?.Expression))
            .OfType<string>()
            .ToList();

        Assert.NotEmpty(names);
        Assert.Empty(WithoutText(resourceFile, names));
    }

    private static string CalledName(InvocationExpressionSyntax call)
    {
        return call.Expression switch
        {
            MemberAccessExpressionSyntax access => access.Name.Identifier.ValueText,
            SimpleNameSyntax name => name.Identifier.ValueText,
            _ => string.Empty
        };
    }

    // A name that is only known at run time (typeof(T).Name, a parameter) is not seen.
    private static string? NameGiven(ExpressionSyntax? argument)
    {
        return argument switch
        {
            LiteralExpressionSyntax { Token.Value: string text } => text,
            InvocationExpressionSyntax
            {
                Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" },
                ArgumentList.Arguments: [{ Expression: var named }]
            } => named is MemberAccessExpressionSyntax member ? member.Name.Identifier.ValueText : named.ToString(),
            _ => null
        };
    }

    private static List<string> WithoutText(string resourceFile, IEnumerable<string> keys)
    {
        var texts = XDocument.Load(Path.Combine(TestPaths.RepositoryRoot, ResourceFolder, resourceFile)).Root!
            .Elements("data")
            .Where(data => !string.IsNullOrWhiteSpace((string?)data.Element("value")))
            .Select(data => (string)data.Attribute("name")!)
            .ToHashSet(StringComparer.Ordinal);

        return keys.Where(key => !texts.Contains(key)).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();
    }
}
