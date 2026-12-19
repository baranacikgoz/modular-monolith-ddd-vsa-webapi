using Common.Tests;
using Hangfire;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.PostgreSql;
using Xunit;

#pragma warning disable CA1707 // Remove the underscores from member name

namespace BackgroundJobs.Tests;

[Collection(BackgroundJobsModuleCollection.Name)]
public sealed class HangfireStorageTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder(TestImages.Postgres).Build();

    public async ValueTask InitializeAsync()
    {
        await _postgres.StartAsync(TestContext.Current.CancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        BackgroundJobsModuleApp.ForgetTheApplication();
        await _postgres.DisposeAsync();
    }

    [Fact]
    public async Task Module_OnAnEmptyDatabase_CreatesItsOwnBackgroundJobsSchema()
    {
        await using var app = BackgroundJobsModuleApp.CreateBuilder(_postgres.GetConnectionString()).Build();

        _ = app.Services.GetRequiredService<JobStorage>();

        await using var connection = new NpgsqlConnection(_postgres.GetConnectionString());
        await connection.OpenAsync(TestContext.Current.CancellationToken);
        await using var command = new NpgsqlCommand(
            "SELECT table_schema FROM information_schema.tables WHERE table_name = 'job'", connection);
        await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);
        var schemas = new List<string>();
        while (await reader.ReadAsync(TestContext.Current.CancellationToken))
        {
            schemas.Add(reader.GetString(0));
        }

        Assert.Equal(["BackgroundJobs"], schemas);
    }
}
