using System.Globalization;
using Testcontainers.Redis;
using Xunit;

#pragma warning disable CA1515

namespace Common.Tests;

/// <summary>A password-protected Redis server, with the configuration that makes the application use it.</summary>
public sealed class RedisContainerFixture : IAsyncLifetime
{
    private const string Password = "redis-test";

    private readonly RedisContainer _container = new RedisBuilder(TestImages.Redis)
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

    /// <summary>The server goes away for good.</summary>
    public async Task StopAsync()
    {
        await _container.StopAsync();
    }

    /// <summary>Makes the server hold every command that changes something, a publish included, until
    /// <see cref="ResumeAsync" />.</summary>
    public async Task PauseWritesAsync()
    {
        // Longer than any test, so that the pause cannot end by itself.
        Assert.Equal("OK", await CliAsync("CLIENT", "PAUSE", "60000", "WRITE"));
    }

    public async Task ResumeAsync()
    {
        Assert.Equal("OK", await CliAsync("CLIENT", "UNPAUSE"));
    }

    /// <summary>Returns once somebody is subscribed to a channel that matches the pattern.</summary>
    public async Task WaitForSubscriberAsync(string pattern, CancellationToken cancellationToken)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        deadline.CancelAfter(TimeSpan.FromSeconds(30));
        while ((await CliAsync("PUBSUB", "CHANNELS", pattern)).Length == 0)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(10), deadline.Token);
        }
    }

    /// <summary>The names of the keys that match the pattern, as the server holds them.</summary>
    public async Task<List<string>> KeysAsync(string pattern)
    {
        var keys = await CliAsync("--scan", "--pattern", pattern);
        return [.. keys.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
    }

    // Run inside the server: the application's connections are not allowed to send admin commands.
    private async Task<string> CliAsync(params string[] command)
    {
        var result = await _container.ExecAsync(["redis-cli", "-a", Password, .. command]);
        Assert.True(result.ExitCode == 0, result.Stderr);
        return result.Stdout.Trim();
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
