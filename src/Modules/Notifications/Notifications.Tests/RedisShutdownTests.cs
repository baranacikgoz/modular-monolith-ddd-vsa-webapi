#pragma warning disable CA1515, CA1707

using System.Collections.Concurrent;
using Common.Tests;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;
using ZiggyCreatures.Caching.Fusion;
using CachingSetup = Common.Infrastructure.Caching.Setup;
using HubsSetup = Notifications.Infrastructure.Hubs.Setup;

namespace Notifications.Tests;

public sealed class ShutdownProbeHub : Hub;

/// <summary>Every consumer of Redis, registered as the application registers it, then disposed with the host.</summary>
public sealed class RedisShutdownTests(RedisContainerFixture redis) : IClassFixture<RedisContainerFixture>
{
    // The container disposes in reverse order of creation, so which consumer was used first decides who closes first.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Dispose_AfterCacheAndSignalRWereUsed_LogsNothingAndDoesNotThrow(bool hubFirst)
    {
        var ct = TestContext.Current.CancellationToken;
        var settings = redis.CachingConfiguration();
        settings["SignalROptions:UseRedisBackplane"] = "true";
        // Dialled only when caching has no Redis of its own.
        settings["SignalROptions:RedisConnectionString"] = "unused:6379";
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        using var problems = new ProblemLog();
        var services = new ServiceCollection();
        services.AddLogging(logging => logging.Services.AddSingleton<ILoggerProvider>(problems));
        CachingSetup.AddCommonCaching(services, configuration);
        // A running application subscribed long ago. This one is closed at once, so it waits for its subscription:
        // otherwise the close can cut the subscription off, which says nothing about the order of closing.
        services.ConfigureAll<FusionCacheOptions>(o => o.WaitForInitialBackplaneSubscribe = true);
        HubsSetup.AddNotificationsSignalR(services, configuration);
        var provider = services.BuildServiceProvider();

        async Task UseHubAsync()
        {
            await provider.GetRequiredService<IHubContext<ShutdownProbeHub>>().Clients.All.SendAsync("probe", ct);
        }

        async Task UseCacheAsync()
        {
            await provider.GetRequiredService<IDistributedCache>().SetStringAsync("shutdown-probe", "value", ct);
            await provider.GetRequiredService<IFusionCache>().SetAsync("shutdown-probe-fusion", 1, token: ct);
        }

        await (hubFirst ? UseHubAsync() : UseCacheAsync());
        await (hubFirst ? UseCacheAsync() : UseHubAsync());

        await provider.DisposeAsync();

        Assert.Empty(problems.Messages);
    }

    private sealed class ProblemLog : ILoggerProvider, ILogger
    {
        public ConcurrentQueue<string> Messages { get; } = new();

        public ILogger CreateLogger(string categoryName) => this;

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Warning;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(logLevel))
            {
                Messages.Enqueue($"{formatter(state, exception)} {exception?.GetType().Name}");
            }
        }

        public void Dispose()
        {
        }
    }
}
