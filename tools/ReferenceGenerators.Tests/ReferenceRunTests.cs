using System.Text.Json;
using ReferenceGenerators.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace ReferenceGenerators.Tests;

/// <summary>One run of the tool on a repository: what it writes, what it says, and the exit code a gate reads.</summary>
public sealed class ReferenceRunTests : IDisposable
{
    private const string OpenApi = """{ "paths": { "/ping": { "get": { "security": [] } } } }""";

    private const string Realm = """
        {
          "roles": { "realm": [ { "name": "basic" } ] },
          "clients": [ { "clientId": "backend-api", "authorizationSettings": { "decisionStrategy": "AFFIRMATIVE", "resources": [], "policies": [] } } ]
        }
        """;

    private const string PingOptions = """
        namespace Common.Application.Options;

        public sealed class PingOptions
        {
            public int Size { get; init; }
        }
        """;

    private readonly Workspace _workspace = new();

    public void Dispose() => _workspace.Dispose();

    private void WriteRepository(string optionsSource = PingOptions)
    {
        _workspace.Write("openapi/openapi.json", OpenApi);
        _workspace.Write("keycloak/realm-modular-monolith.json", Realm);
        _workspace.Write("src/Common/Common.Application/Options/PingOptions.cs", optionsSource);
        _workspace.Write("src/Host/Host/Configurations/ping.json", """{ "PingOptions": { "Size": 1 } }""");
    }

    private async Task<(int Exit, string Output, string Error)> Run(params string[] args)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var exit = await ReferenceRun.ExecuteAsync(args, _workspace.Root, output, error);
        return (exit, output.ToString(), error.ToString());
    }

    [Fact]
    public async Task ARunOnARepository_WritesOneDocumentPerGenerator_AndSucceeds()
    {
        WriteRepository();

        var (exit, output, error) = await Run("--host-bin", ShopHost.Directory);

        Assert.Equal(0, exit);
        Assert.Equal(string.Empty, error);
        foreach (var name in new[] { "authorization-matrix", "settings-reference", "business-glossary", "module-catalog" })
        {
            var file = _workspace.PathOf($"build/knowledge/{name}.json");
            Assert.True(File.Exists(file), $"{name}.json is written under build/knowledge of the root");
            Assert.Contains($"{name}:", output, StringComparison.Ordinal);
            using var document = JsonDocument.Parse(await File.ReadAllTextAsync(file));
            Assert.Equal(1, document.RootElement.GetProperty("version").GetInt32());
        }
    }

    [Fact]
    public async Task OnlyTheNamedGenerators_Run()
    {
        WriteRepository();

        var (exit, _, _) = await Run("--only", "authorization-matrix");

        Assert.Equal(0, exit);
        Assert.Equal([_workspace.PathOf("build/knowledge/authorization-matrix.json")], Directory.GetFiles(_workspace.PathOf("build/knowledge")));
    }

    [Fact]
    public async Task TheOutputFolder_CanBeChosen_AndIsResolvedFromTheWorkingDirectory()
    {
        WriteRepository();

        var (exit, _, _) = await Run("--only", "authorization-matrix", "--out", "elsewhere");

        Assert.Equal(0, exit);
        Assert.True(File.Exists(_workspace.PathOf("elsewhere/authorization-matrix.json")));
    }

    [Fact]
    public async Task AGeneratorThatIsNotKnown_IsMisuse_AndTheMessageListsTheKnownOnes()
    {
        WriteRepository();

        var (exit, _, error) = await Run("--only", "no-such-reference");

        Assert.Equal(2, exit);
        Assert.Contains("unknown generator no-such-reference", error, StringComparison.Ordinal);
        Assert.Contains("authorization-matrix, settings-reference, business-glossary, module-catalog", error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnArgumentThatIsNotKnown_IsMisuse_AndTheMessageSaysHowToCallTheTool()
    {
        var (exit, _, error) = await Run("--fast");

        Assert.Equal(2, exit);
        Assert.Contains("unknown argument --fast", error, StringComparison.Ordinal);
        Assert.Contains("usage: ReferenceGenerators", error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AGeneratorThatReadsTheHost_WithNoHostFolderGiven_IsMisuse()
    {
        WriteRepository();

        var (exit, _, error) = await Run("--only", "module-catalog");

        Assert.Equal(2, exit);
        Assert.Contains("--host-bin", error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AProblemOfAGenerator_FailsTheRun_ButItsDocumentIsStillWritten()
    {
        WriteRepository("""
            namespace Common.Application.Options;

            public sealed class PingOptions
            {
                public string ApiKey { get; init; } = string.Empty;
            }
            """);

        var (exit, _, error) = await Run("--only", "settings-reference");

        Assert.Equal(1, exit);
        Assert.Contains("settings-reference: PingOptions.ApiKey", error, StringComparison.Ordinal);
        Assert.True(File.Exists(_workspace.PathOf("build/knowledge/settings-reference.json")));
    }
}
