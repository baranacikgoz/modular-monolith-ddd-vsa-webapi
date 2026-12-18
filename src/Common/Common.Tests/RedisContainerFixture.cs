using System.Globalization;
using Testcontainers.Redis;
using Xunit;

#pragma warning disable CA1515

namespace Common.Tests;

/// <summary>A password-protected Redis server, with the configuration that makes the application use it.</summary>
public sealed class RedisContainerFixture : IAsyncLifetime
{
    private const string Password = "redis-test";

    private readonly RedisContainer _container = new RedisBuilder("redis:7.4")
        .WithCommand("--requirepass", Password)
        .Build();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await _container.DisposeAsync();
    }

    /// <summary>Makes the server hold, for the given time, every command that changes something, a publish included.</summary>
    public async Task PauseWritesAsync(TimeSpan duration)
    {
        // Sent from inside the server: the application's connections are not allowed to send admin commands.
        var result = await _container.ExecAsync(
        [
            "redis-cli", "-a", Password, "CLIENT", "PAUSE",
            ((long)duration.TotalMilliseconds).ToString(CultureInfo.InvariantCulture), "WRITE"
        ]);
        Assert.True(result.ExitCode == 0 && result.Stdout.Trim() == "OK", $"{result.Stdout}{result.Stderr}");
    }

    public Dictionary<string, string?> CachingConfiguration()
    {
        return new Dictionary<string, string?>
        {
            ["CachingOptions:UseRedis"] = "true",
            ["CachingOptions:Redis:Host"] = _container.Hostname,
            ["CachingOptions:Redis:Port"] = _container.GetMappedPublicPort(RedisBuilder.RedisPort)
                .ToString(CultureInfo.InvariantCulture),
            ["CachingOptions:Redis:Password"] = Password,
            ["CachingOptions:Redis:AppName"] = "redis-tests:",
            ["CachingOptions:AllowInMemoryOnlyInProduction"] = "false",
            ["CachingOptions:EntryDefaults:Duration"] = "00:05:00",
            ["CachingOptions:EntryDefaults:FailSafeMaxDuration"] = "02:00:00",
            ["CachingOptions:EntryDefaults:FailSafeThrottleDuration"] = "00:00:30",
            ["CachingOptions:EntryDefaults:FactorySoftTimeout"] = "00:00:30",
            ["CachingOptions:EntryDefaults:FactoryHardTimeout"] = "00:00:30",
            ["CachingOptions:IdempotencyKeyDuration"] = "1.00:00:00",
            ["CachingOptions:IdempotencyL1Duration"] = "01:00:00",
            ["CachingOptions:MemoryCacheSizeLimit"] = "1000",
        };
    }
}
