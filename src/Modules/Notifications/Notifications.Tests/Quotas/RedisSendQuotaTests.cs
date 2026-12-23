using Common.Tests;
using Common.Tests.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Notifications.Application.Quotas;
using Notifications.Infrastructure.Quotas;
using Xunit;
using CachingSetup = Common.Infrastructure.Caching.Setup;

namespace Notifications.Tests.Quotas;

/// <summary>One instance of the application on a Redis server, with its own connection and its own memory.</summary>
file static class QuotaInstance
{
    public static ServiceProvider On(RedisContainerFixture redis)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(redis.CachingConfiguration()).Build();
        var services = new ServiceCollection();
        services.AddLogging(logging => logging.ClearProviders());
        services.AddSingleton<TimeProvider>(new TestClock());
        CachingSetup.AddCommonCaching(services, configuration);
        services.AddSendQuotas(configuration);
        return services.BuildServiceProvider();
    }
}

/// <summary>The scripts of <see cref="RedisSendQuota" /> against a real server, two instances of the application on it.</summary>
public sealed class RedisSendQuotaTests(RedisContainerFixture redis) : IClassFixture<RedisContainerFixture>
{
    private static readonly TimeSpan _window = TimeSpan.FromMinutes(1);

    [Fact]
    public async Task TryTake_FromTwoInstancesAtOnce_NeverPassesTheLimit()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var one = QuotaInstance.On(redis);
        await using var other = QuotaInstance.On(redis);
        ISendQuota[] quotas = [one.GetRequiredService<ISendQuota>(), other.GetRequiredService<ISendQuota>()];
        var key = TestIds.Token();

        var taken = await Task.WhenAll(Enumerable.Range(0, 40).Select(i => quotas[i % 2].TryTakeAsync(key, 5, _window, ct)));

        Assert.IsType<RedisSendQuota>(quotas[0]);
        Assert.Equal(5, taken.Count(place => place is not null));
    }

    [Fact]
    public async Task GiveBack_FreesOnePlace_AndNeverMoreThanWereTaken()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var instance = QuotaInstance.On(redis);
        var quota = instance.GetRequiredService<ISendQuota>();
        var key = TestIds.Token();
        var place = await quota.TryTakeAsync(key, 1, _window, ct);
        Assert.NotNull(place);
        Assert.Null(await quota.TryTakeAsync(key, 1, _window, ct));

        await place.GiveBackAsync();
        await place.GiveBackAsync();

        Assert.NotNull(await quota.TryTakeAsync(key, 1, _window, ct));
        Assert.Null(await quota.TryTakeAsync(key, 1, _window, ct));
    }

    [Fact]
    public async Task TryTake_AfterTheWindow_IsFreeAgain()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var instance = QuotaInstance.On(redis);
        var quota = instance.GetRequiredService<ISendQuota>();
        var key = TestIds.Token();
        Assert.NotNull(await quota.TryTakeAsync(key, 1, TimeSpan.FromMilliseconds(200), ct));

        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(TimeSpan.FromSeconds(10));
        while (await quota.TryTakeAsync(key, 1, _window, ct) is null)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(50), deadline.Token);
        }
    }
}

/// <summary>Its own server, because the test takes it away.</summary>
public sealed class RedisSendQuotaOutageTests(RedisContainerFixture redis) : IClassFixture<RedisContainerFixture>
{
    [Fact]
    public async Task TryTake_WhileRedisIsGone_StillAllowsUpToTheLimitInThisProcess()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var instance = QuotaInstance.On(redis);
        var quota = instance.GetRequiredService<ISendQuota>();
        var key = TestIds.Token();
        await redis.StopAsync();

        var place = await quota.TryTakeAsync(key, 1, TimeSpan.FromMinutes(1), ct);
        Assert.NotNull(place);
        Assert.Null(await quota.TryTakeAsync(key, 1, TimeSpan.FromMinutes(1), ct));
        await place.GiveBackAsync();
        Assert.NotNull(await quota.TryTakeAsync(key, 1, TimeSpan.FromMinutes(1), ct));
    }

    [Fact]
    public async Task GiveBack_OfAPlaceTakenInRedisThatIsGone_DoesNotThrow()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var server = new RedisContainerFixture();
        await server.InitializeAsync();
        await using var instance = QuotaInstance.On(server);
        var place = await instance.GetRequiredService<ISendQuota>().TryTakeAsync(TestIds.Token(), 1, TimeSpan.FromMinutes(1), ct);
        await server.StopAsync();

        Assert.NotNull(place);
        await place.GiveBackAsync();
    }
}
