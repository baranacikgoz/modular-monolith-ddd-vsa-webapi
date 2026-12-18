using Common.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Outbox.Persistence;
using Xunit;

#pragma warning disable CA1515, CA1707 // Test types are public for xUnit; underscores in test names

namespace Common.Tests.Persistence;

public sealed class MigrationGuardTests(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task EnsureNoMigrationsPending_PendingMigrationsOutsideATestRun_RefusesToStartAndAppliesNone()
    {
        await using var application = await ApplicationOverAnEmptyDatabaseAsync(testRun: false);

        var refusal = Assert.Throws<InvalidOperationException>(() => Guard(application));

        Assert.Contains("pending migration", refusal.Message, StringComparison.Ordinal);
        Assert.Empty(await AppliedAsync(application));
    }

    [Fact]
    public async Task EnsureNoMigrationsPending_PendingMigrationsInATestRun_AppliesThemAndStarts()
    {
        await using var application = await ApplicationOverAnEmptyDatabaseAsync(testRun: true);

        Guard(application);

        Assert.NotEmpty(await AppliedAsync(application));
    }

    [Fact]
    public async Task EnsureNoMigrationsPending_EveryMigrationApplied_Starts()
    {
        await using var application = await ApplicationOverAnEmptyDatabaseAsync(testRun: false);
        await using (var scope = application.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<OutboxDbContext>().Database.MigrateAsync();
        }

        var refusal = Record.Exception(() => Guard(application));

        Assert.Null(refusal);
    }

    private static void Guard(IServiceProvider application)
    {
        MigrationGuard.EnsureNoMigrationsPending<OutboxDbContext>(application, NullLogger.Instance, "Outbox");
    }

    private static async Task<List<string>> AppliedAsync(ServiceProvider application)
    {
        await using var scope = application.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
        return [.. await db.Database.GetAppliedMigrationsAsync()];
    }

    private async Task<ServiceProvider> ApplicationOverAnEmptyDatabaseAsync(bool testRun)
    {
        var database = $"migration_guard_{Guid.NewGuid():N}";
        await using (var connection = new NpgsqlConnection(Factory.ConnectionString))
        {
            await connection.OpenAsync();
#pragma warning disable CA2100 // The name is made here from a GUID, and a database name cannot be a parameter.
            await using var create = new NpgsqlCommand($"CREATE DATABASE {database}", connection);
#pragma warning restore CA2100
            await create.ExecuteNonQueryAsync();
        }

        var connectionString = new NpgsqlConnectionStringBuilder(Factory.ConnectionString) { Database = database }.ConnectionString;
        var services = new ServiceCollection().AddDbContext<OutboxDbContext>(o => o.UseNpgsql(connectionString));
        if (testRun)
        {
            services.AddSingleton<IAutoMigrateMarker>(new AutoMigrateMarker());
        }

        return services.BuildServiceProvider();
    }
}
