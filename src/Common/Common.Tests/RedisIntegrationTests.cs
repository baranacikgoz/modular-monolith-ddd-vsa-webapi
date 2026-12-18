#pragma warning disable CA1515, CA1707

using System.Diagnostics;
using System.Threading.RateLimiting;
using Common.Infrastructure.RateLimiting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging.Abstractions;
using StackExchange.Redis;
using Xunit;
using ZiggyCreatures.Caching.Fusion;
using CachingSetup = Common.Infrastructure.Caching.Setup;

namespace Common.Tests;

/// <summary>The Redis-backed platform services against a real server, through the application's own registration.</summary>
public sealed class RedisIntegrationTests(RedisContainerFixture redis) : IClassFixture<RedisContainerFixture>
{
    private static readonly TimeSpan PropagationTimeout = TimeSpan.FromSeconds(10);

    private ServiceProvider BuildInstance()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(redis.CachingConfiguration())
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        CachingSetup.AddCommonCaching(services, configuration);
        services.AddHealthChecks()
            .AddRedis(sp => sp.GetRequiredService<IConnectionMultiplexer>(), "redis");
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task FusionCache_ValueChangedOnOneInstance_OtherInstanceReadsTheNewValue()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var first = BuildInstance();
        await using var second = BuildInstance();
        var writer = first.GetRequiredService<IFusionCache>();
        var reader = second.GetRequiredService<IFusionCache>();
        var key = $"shared:{Guid.NewGuid():N}";

        await writer.SetAsync(key, "one", token: ct);
        // Through the distributed cache: the reader has never seen the key.
        Assert.Equal("one", await reader.GetOrDefaultAsync<string>(key, token: ct));

        await writer.SetAsync(key, "two", token: ct);

        // The reader now holds "one" in memory, so only a backplane notification can make it read "two".
        var elapsed = Stopwatch.StartNew();
        var seen = await reader.GetOrDefaultAsync<string>(key, token: ct);
        while (seen != "two" && elapsed.Elapsed < PropagationTimeout)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(20), ct);
            seen = await reader.GetOrDefaultAsync<string>(key, token: ct);
        }

        Assert.Equal("two", seen);
    }

    [Fact]
    public async Task FusionCache_AWrite_ReturnsOnlyAfterTheOtherInstancesWereTold()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var instance = BuildInstance();
        var cache = instance.GetRequiredService<IFusionCache>();
        var key = $"told:{Guid.NewGuid():N}";
        await cache.SetAsync(key, "one", token: ct);

        await redis.PauseWritesAsync(TimeSpan.FromSeconds(2));
        // Options built at the call site, without the distributed cache: the notification is all that reaches Redis.
        var options = new FusionCacheEntryOptions(TimeSpan.FromMinutes(1)) { SkipDistributedCacheWrite = true };
        var write = cache.SetAsync(key, "two", options, token: ct).AsTask();
        await Task.Delay(TimeSpan.FromMilliseconds(200), ct);

        Assert.False(write.IsCompleted);
        await write;
    }

    [Fact]
    public async Task RedisFixedWindowRateLimiter_OverPermitLimit_RefusesWithRetryAfter()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var instance = BuildInstance();
        var window = TimeSpan.FromMinutes(1);
        await using var limiter = new RedisFixedWindowRateLimiter(
            instance.GetRequiredService<IConnectionMultiplexer>(),
            $"limit:{Guid.NewGuid():N}",
            permitLimit: 2,
            window,
            failOpen: false,
            NullLogger.Instance);

        using var first = await limiter.AcquireAsync(1, ct);
        using var second = await limiter.AcquireAsync(1, ct);
        using var third = await limiter.AcquireAsync(1, ct);

        Assert.True(first.IsAcquired);
        Assert.True(second.IsAcquired);
        Assert.False(third.IsAcquired);
        Assert.True(third.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter));
        Assert.InRange(retryAfter, TimeSpan.FromTicks(1), window);
    }

    [Fact]
    public async Task RedisHealthCheck_ReachableServer_Healthy()
    {
        await using var instance = BuildInstance();

        var report = await instance.GetRequiredService<HealthCheckService>()
            .CheckHealthAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HealthStatus.Healthy, report.Status);
    }
}
