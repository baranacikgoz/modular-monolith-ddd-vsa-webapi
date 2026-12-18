using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Common.Tests.Architecture;

#pragma warning disable CA1515 // Consider making public types internal

/// <summary>Rules of the rulebook that the source text decides.</summary>
public sealed partial class SourceRuleTests
{
    private const string OutboxProcessor = "src/Modules/Outbox/Outbox/OutboxProcessor.cs";

    // Files that may take an IStringLocalizer: a key that exists only at run time. A repository that forks this one adds
    // its own from a second part of this class.
    private static readonly HashSet<string> _localizerFiles = new(StringComparer.Ordinal)
    {
        "src/Common/Common.Application/EndpointFilters/ResultToResponseTransformer.cs",
        "src/Common/Common.Application/Extensions/StringLocalizerExtensions.cs"
    };

    [Fact]
    public void TheScan_ReadsTheProductionSources()
    {
        var names = SolutionSources.Production.Select(file => file.Name).ToList();

        Assert.Contains(OutboxProcessor, names);
        Assert.DoesNotContain(names, name => name.Contains(".Tests/", StringComparison.Ordinal));
    }

    [Fact]
    public void OnlyTheOutboxAndIntegrationEventHandlers_UseTheBus()
    {
        var offenders = SolutionSources.FilesNaming("IPublishEndpoint", "IBus", "IBusControl")
            .Where(name => name != OutboxProcessor && !name.Contains("/IntegrationEventHandlers/", StringComparison.Ordinal));

        Assert.Empty(offenders);
    }

    [Fact]
    public void Texts_AreReadThroughTheResxLocalizer()
    {
        var offenders = SolutionSources.FilesNaming("IStringLocalizer").Where(name => !_localizerFiles.Contains(name));

        Assert.Empty(offenders);
    }

    [Fact]
    public void NoMappingLibrary_IsReferenced()
    {
        var packages = File.ReadAllText(Path.Combine(TestPaths.RepositoryRoot, "Directory.Packages.props"));

        Assert.DoesNotContain("AutoMapper", packages, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Mapster", packages, StringComparison.OrdinalIgnoreCase);
    }

    // A new major of the database cannot read the data directory the old one left, so the tag never moves by itself.
    [Fact]
    public void LocalPostgres_PinsItsMajorVersion()
    {
        var images = Directory.GetFiles(TestPaths.RepositoryRoot, "docker-compose*.yml")
            .SelectMany(File.ReadAllLines)
            .Select(line => line.Trim())
            .Where(line => line.StartsWith("image: postgres", StringComparison.Ordinal))
            .ToList();

        Assert.NotEmpty(images);
        Assert.All(images, image => Assert.Matches("^image: postgres:[0-9]+", image));
    }

    [Fact]
    public void ServiceProvider_IsNeverBuiltDuringRegistration()
    {
        Assert.Empty(SolutionSources.FilesNaming("BuildServiceProvider"));
    }

    [Fact]
    public void Aggregates_AreNotEventSourced()
    {
        Assert.Empty(SolutionSources.FilesNaming("ApplyEvent", "LoadFromHistory"));
    }

    [Fact]
    public void Host_NamesNoModuleWhenItRegistersThem()
    {
        var registrations = SolutionAssemblies.ModuleNames
            .SelectMany(module => new[] { $"Add{module}", $"Add{module}Module" })
            .ToHashSet(StringComparer.Ordinal);

        var offenders = SolutionSources.Production
            .Where(file => file.Name.StartsWith("src/Host/", StringComparison.Ordinal))
            .SelectMany(file => file.Root.DescendantNodes()
                .OfType<MemberAccessExpressionSyntax>()
                .Where(access => registrations.Contains(access.Name.Identifier.ValueText))
                .Select(access => $"{file.Name}: {access.Name.Identifier.ValueText}"));

        Assert.Empty(offenders);
    }

    [Fact]
    public void RequestValidators_AreNotInTheirOwnFiles()
    {
        var offenders = SolutionSources.Production
            .Select(file => file.Name)
            .Where(name => name.EndsWith("/RequestValidator.cs", StringComparison.Ordinal));

        Assert.Empty(offenders);
    }
}

#pragma warning restore CA1515
