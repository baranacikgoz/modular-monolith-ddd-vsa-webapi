using Common.Tests;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Outbox.Tests;

/// <summary>
///     The host the recurring jobs run in: no processor, no broker, and one module with a consumer inbox (Notifications)
///     for the inbox cleanup to prune. Hangfire builds a job from the container without a registration, the tests ask the
///     container for it, so the jobs are registered here.
/// </summary>
public class OutboxJobsTestFactory : IntegrationTestFactory
{
    protected override string[] GetActiveModules() => ["Outbox", "Notifications"];

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        // Smaller than what a test seeds, so a run that stopped after its first batch would leave rows behind.
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
            new Dictionary<string, string?> { { "OutboxOptions:Cleanup:BatchSize", "2" } }));

        builder.ConfigureTestServices(services =>
        {
            services.AddScoped<OutboxCleanupJob>();
            services.AddScoped<InboxCleanupJob>();
            services.AddScoped<OutboxMetricsJob>();
        });
    }
}

[CollectionDefinition("OutboxJobsCollection")]
public class OutboxJobsCollection : ICollectionFixture<OutboxJobsTestFactory>;
