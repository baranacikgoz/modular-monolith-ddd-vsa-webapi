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

    // One per test, so that a subscription an earlier test is still closing is not taken for this one's.
    private readonly string _channel = $"tests-{Guid.NewGuid():N}";

    private ServiceProvider BuildInstance()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(redis.CachingConfiguration())
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        CachingSetup.AddCommonCaching(services, configuration);
        services.ConfigureAll<FusionCacheOptions>(o => o.BackplaneChannelPrefix = _channel);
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
    public Task FusionCache_AWrite_ReturnsOnlyAfterTheOtherInstancesWereTold()
    {
        // Options built at the call site, as the application does it: after the caching was registered.
        return AssertWaitsForTheNotificationAsync((cache, key, ct) => cache.SetAsync(
            key, "two", new FusionCacheEntryOptions(TimeSpan.FromMinutes(1)) { SkipDistributedCacheWrite = true },
            token: ct));
    }

    [Fact]
    public Task FusionCache_ARemovalWithTheDefaultOptions_ReturnsOnlyAfterTheOtherInstancesWereTold()
    {
        return AssertWaitsForTheNotificationAsync(
            (cache, key, ct) => cache.RemoveAsync(key, options => options.SkipDistributedCacheWrite = true, ct));
    }

    // The change skips the distributed cache, so its notification is all that reaches Redis.
    private async Task AssertWaitsForTheNotificationAsync(Func<IFusionCache, string, CancellationToken, ValueTask> change)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var instance = BuildInstance();
        var cache = instance.GetRequiredService<IFusionCache>();
        await redis.WaitForSubscriberAsync($"{_channel}*", ct);
        var key = $"told:{Guid.NewGuid():N}";
        await cache.SetAsync(key, "one", token: ct);

        await redis.PauseWritesAsync();
        Task pending;
        bool returnedWhileHeld;
        try
        {
            pending = change(cache, key, ct).AsTask();
            await Task.Delay(TimeSpan.FromMilliseconds(200), ct);
            returnedWhileHeld = pending.IsCompleted;
        }
        finally
        {
            await redis.ResumeAsync();
        }

        Assert.False(returnedWhileHeld);
        await pending;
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
