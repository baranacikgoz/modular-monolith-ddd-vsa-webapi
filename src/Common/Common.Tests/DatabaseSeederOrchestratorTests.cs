using System.Collections.Concurrent;
using Common.Application.Persistence;
using Common.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

#pragma warning disable CA1515, CA1707 // Test types are public for xUnit; underscores in test names

namespace Common.Tests;

public sealed class DatabaseSeederOrchestratorTests
{
    [Fact]
    public async Task Seeders_RunInPriorityOrder_OnlyAfterTheHostHasStarted()
    {
        var ct = TestContext.Current.CancellationToken;
        var ran = new List<int>();
        await using var services = new ServiceCollection()
            .AddSingleton<IDatabaseSeeder>(new RecordingSeeder(20, ran))
            .AddSingleton<IDatabaseSeeder>(new RecordingSeeder(1, ran))
            .AddSingleton<IDatabaseSeeder>(new RecordingSeeder(10, ran))
            .BuildServiceProvider();
        using var lifetime = new ControlledLifetime();
        var tracker = new SeedingCompletionTracker();
        using var orchestrator = new DatabaseSeederOrchestrator(
            services.GetRequiredService<IServiceScopeFactory>(), lifetime, tracker,
            NullLogger<DatabaseSeederOrchestrator>.Instance);

        await orchestrator.StartAsync(ct);
        await lifetime.Awaited.Task.WaitAsync(ct);
        // A negative check: time for seeders that did not wait for the host to run.
        await Task.Delay(TimeSpan.FromMilliseconds(100), ct);
        var ranBeforeTheHostStarted = ran.Count;

        await lifetime.StartedAsync();
        await tracker.WaitForSeedingAsync(ct).WaitAsync(TimeSpan.FromSeconds(30), ct);

        Assert.Equal(0, ranBeforeTheHostStarted);
        Assert.Equal([1, 10, 20], ran);
    }

    [Fact]
    public async Task Seeding_CutShortByTheHostStopping_LogsNoError()
    {
        var ct = TestContext.Current.CancellationToken;
        var seeder = new BlockedSeeder();
        await using var services = new ServiceCollection().AddSingleton<IDatabaseSeeder>(seeder).BuildServiceProvider();
        using var lifetime = new ControlledLifetime();
        var logger = new LevelLogger();
        using var orchestrator = new DatabaseSeederOrchestrator(
            services.GetRequiredService<IServiceScopeFactory>(), lifetime, new SeedingCompletionTracker(), logger);
        await orchestrator.StartAsync(ct);
        await lifetime.StartedAsync();
        await seeder.Entered.Task.WaitAsync(TimeSpan.FromSeconds(30), ct);

        await orchestrator.StopAsync(ct);

        Assert.DoesNotContain(LogLevel.Error, logger.Levels);
    }

    private sealed class BlockedSeeder : IDatabaseSeeder
    {
        public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public int Priority => 1;

        public Task SeedAsync(CancellationToken cancellationToken)
        {
            Entered.TrySetResult();
            return Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
        }
    }

    private sealed class LevelLogger : ILogger<DatabaseSeederOrchestrator>
    {
        public ConcurrentQueue<LogLevel> Levels { get; } = new();

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Levels.Enqueue(logLevel);
    }

    private sealed class RecordingSeeder(int priority, List<int> ran) : IDatabaseSeeder
    {
        public int Priority => priority;

        public Task SeedAsync(CancellationToken cancellationToken)
        {
            ran.Add(priority);
            return Task.CompletedTask;
        }
    }

    private sealed class ControlledLifetime : IHostApplicationLifetime, IDisposable
    {
        private readonly CancellationTokenSource _started = new();

        /// <summary>Completes once somebody has asked for the started token.</summary>
        public TaskCompletionSource Awaited { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public CancellationToken ApplicationStarted
        {
            get
            {
                Awaited.TrySetResult();
                return _started.Token;
            }
        }

        public CancellationToken ApplicationStopping => CancellationToken.None;

        public CancellationToken ApplicationStopped => CancellationToken.None;

        public Task StartedAsync()
        {
            return _started.CancelAsync();
        }

        public void StopApplication()
        {
        }

        public void Dispose()
        {
            _started.Dispose();
        }
    }
}
