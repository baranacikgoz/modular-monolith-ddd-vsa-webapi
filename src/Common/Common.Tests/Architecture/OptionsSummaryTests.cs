using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Common.Tests.Architecture;

#pragma warning disable CA1515 // Consider making public types internal

/// <summary>
///     The settings reference (<c>make reference-docs</c>) says what a configuration file controls with the summary of the
///     class it binds to, and nothing else says it, so a class without one is listed with no purpose.
/// </summary>
public sealed class OptionsSummaryTests
{
    private const string OptionsFolder = "src/Common/Common.Application/Options/";

    [Fact]
    public void EveryOptionsClass_SaysWhatItControls()
    {
        var silent = SolutionSources.Production
            .Where(file => file.Name.StartsWith(OptionsFolder, StringComparison.Ordinal))
            .SelectMany(file => file.Root.DescendantNodes().OfType<TypeDeclarationSyntax>())
            .Where(type => type.Identifier.Text.EndsWith("Options", StringComparison.Ordinal))
            .Where(type => !type.GetLeadingTrivia().ToFullString().Contains("<summary>", StringComparison.Ordinal))
            .Select(type => type.Identifier.Text)
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.True(silent.Count == 0, "Give each class a <summary> that says what it controls:\n" + string.Join("\n", silent));
    }
}
