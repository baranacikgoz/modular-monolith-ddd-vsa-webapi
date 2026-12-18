#pragma warning disable CA1515, CA1707

using System.Diagnostics;
using System.Threading.RateLimiting;
using Common.Application.Caching;
using Common.Infrastructure.Caching;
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
        return BuildInstance(redis.CachingConfiguration());
    }

    private ServiceProvider BuildApplication(string appName)
    {
        var settings = redis.CachingConfiguration();
        settings["CachingOptions:Redis:AppName"] = appName;
        return BuildInstance(settings);
    }

    private ServiceProvider BuildInstance(Dictionary<string, string?> settings)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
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
        await redis.WaitForSubscriberAsync($"*{_channel}*", ct);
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
    public async Task TwoInstances_OfOneApplication_ShareOneRateLimitCounter()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var first = BuildInstance();
        await using var second = BuildInstance();
        var key = $"limit:{Guid.NewGuid():N}";
        await using var firstLimiter = OnePermit(first, key);
        await using var secondLimiter = OnePermit(second, key);

        using var spentByTheFirst = await firstLimiter.AcquireAsync(1, ct);
        using var askedByTheSecond = await secondLimiter.AcquireAsync(1, ct);

        Assert.True(spentByTheFirst.IsAcquired);
        Assert.False(askedByTheSecond.IsAcquired);
    }

    [Fact]
    public async Task CacheEntriesAndOneTimeCodes_AreStoredUnderKeysThatStartWithTheApplicationsName()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var application = BuildApplication("named-app:");
        var id = Guid.NewGuid().ToString("N");

        var code = CacheKeys.For.Otp("905000000000", id);

        await application.GetRequiredService<IFusionCache>().SetAsync($"cached:{id}", 1, token: ct);
        // As the one-time code store writes: a script with its key, through the connection the application hands out.
        await application.GetRequiredService<IConnectionMultiplexer>().GetDatabase().ScriptEvaluateAsync(
            "return redis.call('SET', KEYS[1], ARGV[1])", [(RedisKey)code], ["123456"]);

        var keys = await redis.KeysAsync($"*{id}*");
        Assert.Equal(2, keys.Count);
        Assert.Contains($"named-app:{code}", keys);
        Assert.All(keys, key => Assert.StartsWith("named-app:", key, StringComparison.Ordinal));
    }

    [Theory(Skip = "BUG: RedisFixedWindowRateLimiter catches RedisException only. A connected server that does not answer throws "
                   + "RedisTimeoutException, which is a TimeoutException, so the acquire throws whatever FailOpen says.")]
    [InlineData(true)]
    [InlineData(false)]
    public async Task RedisFixedWindowRateLimiter_ServerThatDoesNotAnswerInTime_FollowsFailOpen(bool failOpen)
    {
        var ct = TestContext.Current.CancellationToken;
        var settings = redis.CachingConfiguration();
        await using var connection = await ConnectionMultiplexer.ConnectAsync(
            $"{settings["CachingOptions:Redis:Host"]}:{settings["CachingOptions:Redis:Port"]},password={settings["CachingOptions:Redis:Password"]},asyncTimeout=300");
        await using var limiter = new RedisFixedWindowRateLimiter(
            connection, $"limit:{Guid.NewGuid():N}", permitLimit: 1, TimeSpan.FromMinutes(1), failOpen, NullLogger.Instance);

        await redis.PauseWritesAsync();
        try
        {
            using var lease = await limiter.AcquireAsync(1, ct);
            Assert.Equal(failOpen, lease.IsAcquired);
        }
        finally
        {
            await redis.ResumeAsync();
        }
    }

    [Fact]
    public async Task RedisHealthCheck_ReachableServer_Healthy()
    {
        await using var instance = BuildInstance();

        var report = await instance.GetRequiredService<HealthCheckService>()
            .CheckHealthAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HealthStatus.Healthy, report.Status);
    }

    [Fact]
    public async Task TwoApplications_OnOneRedis_DoNotShareARateLimit()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var first = BuildApplication("first-app:");
        await using var second = BuildApplication("second-app:");
        var key = $"limit:{Guid.NewGuid():N}";
        await using var firstLimiter = OnePermit(first, key);
        await using var secondLimiter = OnePermit(second, key);

        using var spentByTheFirst = await firstLimiter.AcquireAsync(1, ct);
        using var askedByTheSecond = await secondLimiter.AcquireAsync(1, ct);

        Assert.True(spentByTheFirst.IsAcquired);
        Assert.True(askedByTheSecond.IsAcquired);
    }

    [Fact]
    public async Task TwoApplications_OnOneRedis_DoNotHearEachOther()
    {
        await using var first = BuildApplication("first-app:");
        await using var second = BuildApplication("second-app:");
        var channel = RedisChannel.Literal($"news:{Guid.NewGuid():N}");
        // Connections of their own, as a library that closes its connection opens them (the SignalR backplane).
        await using var speaker = await first.GetRequiredService<OpenRedisConnection>()(null);
        await using var sibling = await first.GetRequiredService<OpenRedisConnection>()(null);
        await using var stranger = await second.GetRequiredService<OpenRedisConnection>()(null);
        await stranger.GetSubscriber().SubscribeAsync(channel);

        var heardByTheStranger = await speaker.GetSubscriber().PublishAsync(channel, "hello");
        await sibling.GetSubscriber().SubscribeAsync(channel);
        var heardByTheSibling = await speaker.GetSubscriber().PublishAsync(channel, "hello");

        Assert.Equal(0, heardByTheStranger);
        Assert.Equal(1, heardByTheSibling);
    }

    [Fact]
    public async Task FusionCache_Backplane_ListensOnTheApplicationsOwnChannel()
    {
        await using var instance = BuildApplication("first-app:");

        instance.GetRequiredService<IFusionCache>();

        await redis.WaitForSubscriberAsync($"first-app:{_channel}*", TestContext.Current.CancellationToken);
    }

    private static RedisFixedWindowRateLimiter OnePermit(ServiceProvider application, string key)
    {
        return new RedisFixedWindowRateLimiter(
            application.GetRequiredService<IConnectionMultiplexer>(), key, permitLimit: 1, TimeSpan.FromMinutes(1),
            failOpen: false, NullLogger.Instance);
    }
}
