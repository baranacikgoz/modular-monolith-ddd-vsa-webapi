using System.Text.Json;
using Common.Infrastructure.Persistence;
using Common.Tests.OpenApi;
using Common.Tests.Scenarios;
using Common.Tests.SystemTextJson;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Npgsql;
using Respawn;
using Respawn.Graph;
using Xunit;

namespace Common.Tests;

[Collection("IntegrationTestCollection")]
public abstract class BaseIntegrationTest : IAsyncLifetime
{
    private static Respawner? _respawner;

    private JsonSerializerOptions? _jsonSerializerOptions;

    protected BaseIntegrationTest(IntegrationTestFactory factory)
    {
        Factory = factory;
        Scope = factory.Services.CreateScope();
    }

    protected IntegrationTestFactory Factory { get; }
    protected IServiceScope Scope { get; }

    /// <summary>
    ///     The clock the code under test reads. A test takes its instants and gives the services it builds by hand this one, and
    ///     never names the system clock: the host and its database compare times with each other, so a time that is not the
    ///     host's would be early or late for them.
    /// </summary>
    protected TimeProvider HostClock => Scope.ServiceProvider.GetRequiredService<TimeProvider>();

    /// <summary>The time of <see cref="HostClock" />.</summary>
    protected DateTimeOffset HostNow => HostClock.GetUtcNow();

    protected JsonSerializerOptions JsonSerializerOptions
    {
        get
        {
            if (_jsonSerializerOptions == null)
            {
                var options = Scope.ServiceProvider.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;
                _jsonSerializerOptions = new JsonSerializerOptions(options);
                _jsonSerializerOptions.Converters.Insert(0, new NullableStronglyTypedIdReadOnlyJsonConverter());
            }

            return _jsonSerializerOptions;
        }
    }

    /// <summary>
    ///     Marks the call the test is about: one request to an endpoint, or one call that a harness names through
    ///     <see cref="ScenarioActs" />, inside a <c>using</c> block. What it changes, raises and answers is the scenario this test's name states, committed in
    ///     <c>scenarios/</c> (<c>make scenarios</c> rewrites it), and the steps that arrange the test stay outside the block.
    /// </summary>
    protected IDisposable Act()
    {
        var test = TestContext.Current.Test?.TestDisplayName
                   ?? throw new InvalidOperationException("An act needs a running test.");
        return Factory.Services.GetRequiredService<ScenarioLog>().Begin(GetType().Assembly.GetName().Name!, test);
    }

    /// <summary>What another process does while an act runs, inside a <c>using</c> block: no part of the scenario.</summary>
    protected IDisposable Aside()
    {
        return Factory.Services.GetRequiredService<ScenarioLog>().Aside();
    }

    public virtual async ValueTask InitializeAsync()
    {
        var tracker = Scope.ServiceProvider.GetRequiredService<SeedingCompletionTracker>();
        await tracker.WaitForSeedingAsync();

        if (_respawner == null)
        {
            await using var conn = new NpgsqlConnection(Factory.ConnectionString);
            await conn.OpenAsync();

            _respawner = await Respawner.CreateAsync(conn,
                new RespawnerOptions
                {
                    DbAdapter = DbAdapter.Postgres,
                    SchemasToInclude =
                        new[] { "public", "Outbox", "Products", "BackgroundJobs", "Notifications", "Inventory" },
                    TablesToIgnore = new[] { new Table("__EFMigrationsHistory") }
                });
        }

        await using var connection = new NpgsqlConnection(Factory.ConnectionString);
        await connection.OpenAsync();

        await _respawner.ResetAsync(connection);
    }

    public virtual ValueTask DisposeAsync()
    {
        var violations = Factory.Services.GetRequiredService<OpenApiConformanceLog>().Drain();
        var scenarioProblems = Factory.Services.GetRequiredService<ScenarioLog>().Drain();
        Scope.Dispose();
        GC.SuppressFinalize(this);

        // A response that does not fit openapi/openapi.json fails the test whose request caused it.
        if (violations.Count > 0)
        {
            Assert.Fail($"{violations.Count} response(s) do not fit openapi/openapi.json:\n - {string.Join("\n - ", violations)}");
        }

        // So does an act that does not fit the committed scenarios, see Act.
        if (scenarioProblems.Count > 0)
        {
            Assert.Fail($"{scenarioProblems.Count} scenario problem(s):\n - {string.Join("\n - ", scenarioProblems)}");
        }

        return ValueTask.CompletedTask;
    }
}

[CollectionDefinition("IntegrationTestCollection")]
public class IntegrationTestCollection : ICollectionFixture<IntegrationTestFactory>
{
    // This class has no code, and is never created. Its purpose is simply
    // to be the place to apply [CollectionDefinition] and all the
    // ICollectionFixture<> interfaces.
}
