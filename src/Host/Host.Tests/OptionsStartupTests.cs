using Common.Tests;
using Microsoft.AspNetCore.Hosting;

namespace Host.Tests;

// Boots its own host, so it lives in the "Host" collection like DynamicModuleTests.
[Collection("Host")]
public class OptionsStartupTests
{
    private sealed class MisconfiguredHostFactory : IntegrationTestFactory
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            // More workers than Hangfire's own pool has connections, which BackgroundJobsOptionsValidator refuses.
            builder.UseSetting("BackgroundJobsOptions:WorkerCount", "1000");
        }
    }

    [Fact]
    public async Task Host_WithASettingItsValidatorRefuses_DoesNotStart()
    {
        await using var factory = new MisconfiguredHostFactory();
        await factory.InitializeAsync();

        var refusal = Assert.ThrowsAny<Exception>(() => factory.Services);

        Assert.Contains("Validation for BackgroundJobsOptions failed", refusal.Message, StringComparison.Ordinal);
    }
}
