using System.Text.Json;
using Common.Application.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using ZiggyCreatures.Caching.Fusion;

namespace Common.Infrastructure.Caching;

public static class Setup
{
    /// <summary>Service key of the size-limited memory cache FusionCache uses as its L1 (kept off the shared
    /// <see cref="IMemoryCache" />: with a size limit every entry must carry a size, which other users of the shared cache do not set).</summary>
    internal const string L1MemoryCacheServiceKey = "fusioncache-l1";

    public static IServiceCollection AddCommonCaching(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CachingOptions>(configuration.GetSection(nameof(CachingOptions)));

        var cachingOptions = configuration
                                 .GetSection(nameof(CachingOptions))
                                 .Get<CachingOptions>()
                             ?? throw new InvalidOperationException(
                                 $"Configuration for {nameof(CachingOptions)} is null.");

        // The L1 limit is an entry count: every entry is size 1. A fresh FusionCacheEntryOptions starts from this global
        // default, so the many call sites that build their own options (and the tag entries FusionCache itself creates)
        // need no Size, and a memory cache with a size limit does not reject an entry that lacks one. Set before the
        // first FusionCacheEntryOptions below is created.
        FusionCacheGlobalDefaults.EntryOptionsSize = 1;
        // A write or a removal returns once its notification is published, so a shutdown right after it cuts none off.
        // One that cannot be published is retried from memory. Global for the same reason as the size.
        FusionCacheGlobalDefaults.EntryOptionsAllowBackgroundBackplaneOperations = false;
        services.AddKeyedSingleton<IMemoryCache>(
            L1MemoryCacheServiceKey,
            (_, _) => new MemoryCache(new MemoryCacheOptions { SizeLimit = cachingOptions.MemoryCacheSizeLimit }));

        var defaults = cachingOptions.EntryDefaults;
        var builder = services
            .AddFusionCache()
            .WithRegisteredKeyedMemoryCache(L1MemoryCacheServiceKey)
            .WithDefaultEntryOptions(new FusionCacheEntryOptions
            {
                Duration = defaults.Duration,
                IsFailSafeEnabled = true,
                FailSafeMaxDuration = defaults.FailSafeMaxDuration,
                FailSafeThrottleDuration = defaults.FailSafeThrottleDuration,
                FactorySoftTimeout = defaults.FactorySoftTimeout,
                FactoryHardTimeout = defaults.FactoryHardTimeout,
            })
            .WithSystemTextJsonSerializer(CreateSerializerOptions());

        if (cachingOptions.UseRedis)
        {
            if (cachingOptions.Redis is null)
            {
                throw new InvalidOperationException($"Configuration for {nameof(CachingOptions.Redis)} is null.");
            }

            var redis = cachingOptions.Redis;
            var configurationOptions = ConfigurationOptions.Parse($"{redis.Host}:{redis.Port}");
            configurationOptions.Password = redis.Password;
            // Boot even if Redis is briefly unreachable: the multiplexer reconnects in the background and
            // FusionCache's fail-safe serves from L1 in the meantime, so a Redis blip never takes the app down.
            configurationOptions.AbortOnConnectFail = false;
            // One server can serve several applications. Every channel of every connection made from these options
            // carries the application's name, and so does every key written through a connection handed out below.
            configurationOptions.ChannelPrefix = RedisChannel.Literal(redis.AppName);

            // The shared multiplexer is for application code (health check, rate limiter, one-time codes), and the
            // container disposes it after its users. A library that closes its connection gets one of its own.
            var multiplexer = ConnectionMultiplexer.Connect(configurationOptions);
            services.AddSingleton<IConnectionMultiplexer>(_ =>
                NamespacedConnectionMultiplexer.Over(multiplexer, redis.AppName));
            services.AddSingleton<OpenRedisConnection>(_ =>
                async log => NamespacedConnectionMultiplexer.Over(
                    await ConnectionMultiplexer.ConnectAsync(configurationOptions.Clone(), log), redis.AppName));

            services.AddStackExchangeRedisCache(o =>
            {
                o.ConfigurationOptions = configurationOptions.Clone();
                o.InstanceName = redis.AppName;
            });

            // FusionCache does NOT auto-discover a DI-registered IDistributedCache: it must be wired explicitly.
            builder.TryWithRegisteredDistributedCache();

            builder.WithStackExchangeRedisBackplane(
                o => o.ConfigurationOptions = configurationOptions.Clone());
        }

        return services;
    }

    // Value tuples expose their items as fields; without IncludeFields they serialize to {} and read back as defaults.
    internal static JsonSerializerOptions CreateSerializerOptions()
    {
        return new JsonSerializerOptions { IncludeFields = true };
    }
}
