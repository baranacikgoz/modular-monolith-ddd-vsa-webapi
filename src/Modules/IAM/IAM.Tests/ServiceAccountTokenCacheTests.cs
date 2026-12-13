using IAM.Infrastructure.Keycloak;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace IAM.Tests;

#pragma warning disable CA1707 // Remove the underscores from member name

public class ServiceAccountTokenCacheTests
{
    [Fact]
    public async Task Release_AfterTheContainerIsDisposed_StillLetsTheQueuedCallerIn()
    {
        var provider = new ServiceCollection().AddSingleton<ServiceAccountTokenCache>().BuildServiceProvider();
        var cache = provider.GetRequiredService<ServiceAccountTokenCache>();
        await cache.WaitAsync(CancellationToken.None);
        var queued = cache.WaitAsync(CancellationToken.None);

        await provider.DisposeAsync();
        cache.Release();

        await queued.WaitAsync(TimeSpan.FromSeconds(5));
    }
}
