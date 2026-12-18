using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace ReferenceGenerators.Tests;

/// <summary>The command line of the tool.</summary>
public class OptionsTests
{
    private static readonly string _working = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "working"));

    private static Options Parse(params string[] args) =>
        Options.Parse(args, _working, out var error) ?? throw new InvalidOperationException(error);

    [Fact]
    public void WithNoArguments_TheRootIsTheWorkingDirectory_AndTheOutputIsUnderIt()
    {
        var options = Parse();

        Assert.Equal(_working, options.Root);
        Assert.Equal(Path.Combine(_working, "build", "knowledge"), options.OutputDirectory);
        Assert.Null(options.HostBinDirectory);
        Assert.Empty(options.Only);
    }

    [Fact]
    public void TheDefaultOutput_FollowsTheRoot_NotTheWorkingDirectory()
    {
        var options = Parse("--root", "repository");

        Assert.Equal(Path.Combine(_working, "repository"), options.Root);
        Assert.Equal(Path.Combine(_working, "repository", "build", "knowledge"), options.OutputDirectory);
    }

    [Fact]
    public void TheSourcesAreFoundBelowTheRoot()
    {
        var options = Parse();

        Assert.Equal(Path.Combine(_working, "openapi", "openapi.json"), options.OpenApiFile);
        Assert.Equal(Path.Combine(_working, "keycloak", "realm-modular-monolith.json"), options.RealmFile);
        Assert.Equal(Path.Combine(_working, "src", "Common", "Common.Application", "Options"), options.OptionsDirectory);
        Assert.Equal(Path.Combine(_working, "src", "Host", "Host", "Configurations"), options.ConfigurationsDirectory);
    }

    [Fact]
    public void AGivenOutputAndHostFolder_AreResolvedFromTheWorkingDirectory_AndOnlyCanBeRepeated()
    {
        var options = Parse("--out", "docs-out", "--host-bin", "host/bin", "--only", "module-catalog", "--only", "business-glossary");

        Assert.Equal(Path.Combine(_working, "docs-out"), options.OutputDirectory);
        Assert.Equal(Path.Combine(_working, "host", "bin"), options.HostBinDirectory);
        Assert.Equal(["module-catalog", "business-glossary"], options.Only);
    }

    [Fact]
    public void AnArgumentThatIsNotKnown_IsRefused()
    {
        Assert.Null(Options.Parse(["--fast"], _working, out var error));
        Assert.StartsWith("unknown argument --fast.", error, StringComparison.Ordinal);
    }

    [Fact]
    public void AnArgumentWithNoValue_IsRefused()
    {
        Assert.Null(Options.Parse(["--root"], _working, out var error));
        Assert.StartsWith("--root needs a value.", error, StringComparison.Ordinal);
    }
}
