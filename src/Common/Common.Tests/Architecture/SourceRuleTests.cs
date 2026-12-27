using System.Text.RegularExpressions;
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

    // Module files that may ask a result whether it failed. Extended the same way.
    private static readonly HashSet<string> _branchingFiles = new(StringComparer.Ordinal)
    {
        // Saves an attempt marker before the call to the warehouse and the outcome after it.
        "src/Modules/Inventory/Inventory.Endpoints/StockReservations/v1/Release/Endpoint.cs"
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
    public void Modules_ChainResultsInsteadOfBranchingOnThem()
    {
        var offenders = SolutionSources.FilesNaming("IsFailure")
            .Where(name => name.StartsWith("src/Modules/", StringComparison.Ordinal) && !_branchingFiles.Contains(name));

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

    // A feature of a newer major, or a behaviour an older one had, passes the tests and fails on a real server.
    [Theory]
    [InlineData("postgres", TestImages.Postgres)]
    [InlineData("redis", TestImages.Redis)]
    [InlineData("rabbitmq", TestImages.RabbitMq)]
    [InlineData("keycloak", TestImages.Keycloak)]
    public void TestContainers_RunTheVersionOfTheLocalOnes(string product, string testImage)
    {
        var localImages = Directory.GetFiles(TestPaths.RepositoryRoot, "docker-compose*.yml")
            .SelectMany(File.ReadAllLines)
            .Select(line => line.Trim())
            .Where(line => line.StartsWith("image:", StringComparison.Ordinal))
            .Select(line => line["image:".Length..].Trim())
            .Where(image => image.Split(':')[0].Split('/')[^1].StartsWith(product, StringComparison.Ordinal))
            .ToList();
        var tested = VersionOf(testImage);

        Assert.NotEmpty(localImages);
        Assert.All(localImages, image => Assert.Equal(tested, VersionOf(image).Take(tested.Length)));
    }

    [Fact]
    public void TestContainers_TakeTheirImageFromTestImages()
    {
        var offenders = Directory
            .EnumerateFiles(Path.Combine(TestPaths.RepositoryRoot, "src"), "*.cs", SearchOption.AllDirectories)
            .Where(path => ContainerBuiltFromALiteral().IsMatch(File.ReadAllText(path)))
            .Select(path => Path.GetRelativePath(TestPaths.RepositoryRoot, path));

        Assert.Empty(offenders);
    }

    [Fact]
    public void ServiceProvider_IsNeverBuiltDuringRegistration()
    {
        Assert.Empty(SolutionSources.FilesNaming("BuildServiceProvider"));
    }

    // EF Core compiles a query again for every new text of its tag, so an id in the tag costs a compilation per id. The
    // call site is a constant, and it tells the callers apart that all have a HandleAsync.
    [Fact]
    public void Queries_AreTaggedWithTheirCallSiteOnly()
    {
        Assert.Empty(SolutionSources.FilesNaming("TagWith"));
    }

    // The database shows a running statement by its text only, and one of ExecuteSql takes no tag: it starts with a
    // comment that names its method.
    [Fact]
    public void RawStatements_NameTheMethodThatSendsThem()
    {
        var senders = SolutionSources.Production
            .SelectMany(file => file.Root.DescendantNodes().OfType<IdentifierNameSyntax>())
            .Where(name => name.Identifier.ValueText.StartsWith("ExecuteSql", StringComparison.Ordinal))
            .Select(name => name.FirstAncestorOrSelf<MethodDeclarationSyntax>()!)
            .Select(method => (
                Name: $"{method.FirstAncestorOrSelf<TypeDeclarationSyntax>()!.Identifier.ValueText}.{method.Identifier.ValueText}",
                Text: method.ToString()))
            .ToList();

        Assert.NotEmpty(senders);
        Assert.Empty(senders
            .Where(sender => !sender.Text.Contains($"-- {sender.Name}\n", StringComparison.Ordinal))
            .Select(sender => sender.Name));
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

    private static string[] VersionOf(string image)
    {
        return image[(image.LastIndexOf(':') + 1)..].Split('-')[0].Split('.');
    }

    [GeneratedRegex("(PostgreSql|Redis|RabbitMq|Keycloak|LocalStack|Container)Builder\\(\"")]
    private static partial Regex ContainerBuiltFromALiteral();
}

#pragma warning restore CA1515
