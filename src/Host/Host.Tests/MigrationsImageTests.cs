using System.Text;
using Common.Infrastructure.Persistence;
using Common.Tests;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using DotNet.Testcontainers.Images;
using DotNet.Testcontainers.Networks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;
using Testcontainers.PostgreSql;

#pragma warning disable CA2100 // Every name in the SQL below is a literal of this file.

namespace Host.Tests;

/// <summary>
///     A deployed database gets its schema from the image of <c>migrations/Dockerfile</c>, which runs before the
///     application: the application applies nothing and refuses to start while a migration is missing.
/// </summary>
[Collection("Host")]
public sealed class MigrationsImageTests(MigrationsImage image) : IClassFixture<MigrationsImage>
{
    // The modules are the ones Configurations/modules.json enables, so a module that is enabled and left out of the image
    // fails here and not at the deployment.
    [Fact]
    public async Task EmptyDatabase_AfterARun_LetsTheApplicationStart()
    {
        var database = await image.CreateDatabaseAsync("starts");

        var run = await image.RunAsync("starts");

        Assert.True(run.ExitCode == 0, run.Log);
        await using var application = new DeployedApplication(database);
        await application.InitializeAsync();
    }

    [Fact]
    public async Task EmptyDatabase_AfterARun_HasTheSchemaTheMigrationsOfTheModelBuild()
    {
        await image.CreateDatabaseAsync("by_image");
        var byModel = await image.CreateDatabaseAsync("by_model");
        await using var application = new HostTestFactory().WithModules("").WithSettings(ConnectedTo(byModel));
        await application.InitializeAsync();

        var run = await image.RunAsync("by_image");

        Assert.True(run.ExitCode == 0, run.Log);
        var schemas = await image.MigratedSchemasAsync("by_image");
        Assert.NotEmpty(schemas);
        Assert.Equal(await image.DumpAsync("by_model", schemas), await image.DumpAsync("by_image", schemas));
    }

    [Fact]
    public async Task MigratedDatabase_AfterAnotherRun_IsUnchanged()
    {
        await image.CreateDatabaseAsync("again");
        await image.RunAsync("again");
        var schemas = await image.MigratedSchemasAsync("again");
        var before = await image.DumpAsync("again", schemas);

        var run = await image.RunAsync("again");

        Assert.True(run.ExitCode == 0, run.Log);
        Assert.Equal(before, await image.DumpAsync("again", schemas));
    }

    // The run is what holds a release back, so a script that does not apply may never look like a finished run.
    [Theory]
    [InlineData("rejected", "SELECT '20260101000000_Rejected' FROM no_such_table;", "no_such_table")]
    [InlineData("unordered", "SELECT 1;", "names no migration")]
    public async Task ScriptThatCannotBeApplied_FailsTheRun(string database, string script, string reason)
    {
        await image.CreateDatabaseAsync(database);

        var run = await image.RunAsync(database, script);

        Assert.NotEqual(0, run.ExitCode);
        Assert.Contains(reason, run.Log, StringComparison.Ordinal);
    }

    private static Dictionary<string, string?> ConnectedTo(string connectionString)
    {
        return new Dictionary<string, string?>
        {
            { "ConnectionString", connectionString },
            { "DatabaseOptions:ConnectionString", connectionString }
        };
    }

    /// <summary>The application as a deployment runs it: the enabled modules, on a database it may not migrate.</summary>
    private sealed class DeployedApplication : HostTestFactory
    {
        public DeployedApplication(string connectionString)
        {
            WithModules("").WithSettings(ConnectedTo(connectionString));
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.ConfigureTestServices(services => services.RemoveAll<IAutoMigrateMarker>());
        }
    }
}

/// <summary>The migrations image, built from this checkout, and a server to run it against.</summary>
public sealed class MigrationsImage : IAsyncLifetime
{
    private const string Server = "database";

    // Owns its database and is no superuser, like the user of a deployment.
    private const string Owner = "deployer";

    private readonly INetwork _network = new NetworkBuilder().Build();
    private readonly PostgreSqlContainer _postgres;

    private readonly IFutureDockerImage _image = new ImageFromDockerfileBuilder()
        .WithDockerfileDirectory(Path.Combine(TestPaths.RepositoryRoot, "migrations"))
        .Build();

    public MigrationsImage()
    {
        _postgres = new PostgreSqlBuilder(TestImages.Postgres)
            .WithNetwork(_network)
            .WithNetworkAliases(Server)
            .Build();
    }

    public async ValueTask InitializeAsync()
    {
        await Task.WhenAll(_postgres.StartAsync(), _image.CreateAsync());
        await ExecuteAsync($"CREATE ROLE {Owner} LOGIN PASSWORD '{Owner}'");
    }

    public async ValueTask DisposeAsync()
    {
        await _postgres.DisposeAsync();
        await _image.DisposeAsync();
        await _network.DisposeAsync();
    }

    /// <summary>Creates an empty database and returns the connection string of its owner.</summary>
    public async Task<string> CreateDatabaseAsync(string name)
    {
        await ExecuteAsync($"CREATE DATABASE {name} OWNER {Owner}");
        return new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString())
        {
            Database = name,
            Username = Owner,
            Password = Owner
        }.ConnectionString;
    }

    public Task<(long ExitCode, string Log)> RunAsync(string database)
    {
        return RunAsync(Container(database));
    }

    /// <summary>Runs the image with one more module, which has this script.</summary>
    public Task<(long ExitCode, string Log)> RunAsync(string database, string script)
    {
        return RunAsync(Container(database)
            .WithResourceMapping(Encoding.UTF8.GetBytes(script), FilePath.Of("/migrations/Another/Script.sql")));
    }

    public async Task<IReadOnlyList<string>> MigratedSchemasAsync(string database)
    {
        var connectionString =
            new NpgsqlConnectionStringBuilder(_postgres.GetConnectionString()) { Database = database }.ConnectionString;
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(
            "SELECT schemaname FROM pg_tables WHERE tablename = '__EFMigrationsHistory' ORDER BY schemaname", connection);
        await using var reader = await command.ExecuteReaderAsync();

        var schemas = new List<string>();
        while (await reader.ReadAsync())
        {
            schemas.Add(reader.GetString(0));
        }

        return schemas;
    }

    /// <summary>The definition of everything in the schemas, as pg_dump writes it.</summary>
    public async Task<string> DumpAsync(string database, IEnumerable<string> schemas)
    {
        var dump = await _postgres.ExecAsync(
        [
            "pg_dump", "--username", PostgreSqlBuilder.DefaultUsername, "--schema-only", "--no-owner", "--no-privileges",
            .. schemas.Select(schema => $"--schema=\"{schema}\""), database
        ]);
        Assert.True(dump.ExitCode == 0, dump.Stderr);

        // Every dump carries a key of its own in these two lines.
        return string.Join('\n', dump.Stdout.Split('\n').Where(line =>
            !line.StartsWith(@"\restrict", StringComparison.Ordinal) &&
            !line.StartsWith(@"\unrestrict", StringComparison.Ordinal)));
    }

    private ContainerBuilder Container(string database)
    {
        return new ContainerBuilder(_image)
            .WithNetwork(_network)
            .WithEnvironment("PGHOST", Server)
            .WithEnvironment("PGUSER", Owner)
            .WithEnvironment("PGPASSWORD", Owner)
            .WithEnvironment("PGDATABASE", database)
            .WithWaitStrategy(Wait.ForUnixContainer()
                .UntilMessageIsLogged(".", strategy => strategy.WithMode(WaitStrategyMode.OneShot)));
    }

    private static async Task<(long ExitCode, string Log)> RunAsync(ContainerBuilder builder)
    {
        await using var container = builder.Build();
        await container.StartAsync();
        var exitCode = await container.GetExitCodeAsync();
        var (output, errors) = await container.GetLogsAsync();
        return (exitCode, output + errors);
    }

    private async Task ExecuteAsync(string sql)
    {
        await using var connection = new NpgsqlConnection(_postgres.GetConnectionString());
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }
}
