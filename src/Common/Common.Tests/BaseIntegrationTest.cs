using System.Text.Json;
using Common.Infrastructure.Persistence;
using Common.Tests.OpenApi;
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
        Scope.Dispose();
        GC.SuppressFinalize(this);

        // A response that does not fit openapi/openapi.json fails the test whose request caused it.
        if (violations.Count > 0)
        {
            Assert.Fail($"{violations.Count} response(s) do not fit openapi/openapi.json:\n - {string.Join("\n - ", violations)}");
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
