using System.Diagnostics;
using Common.Application.Auth;
using Common.Application.Options;
using Common.Application.Persistence.Outbox;
using Common.Domain.StronglyTypedIds;
using Common.Infrastructure.EventBus;
using Common.Infrastructure.Persistence;
using Common.IntegrationEvents;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Npgsql;
using NSubstitute;
using Outbox.Persistence;
using Outbox.Telemetry;
using Respawn;
using Respawn.Graph;
using Xunit;

#pragma warning disable CA1707

namespace Outbox.Tests;

// Calls OutboxProcessor.ProcessBatchAsync directly (internal, via InternalsVisibleTo) instead of going
// through the BackgroundService's poll-interval timer: deterministic, no timing races. IsProcessor stays
// false (base IntegrationTestFactory default) so no auto-polling instance runs concurrently underneath.
public sealed class OutboxProcessorTests : IClassFixture<OutboxProcessorTestFactory>, IAsyncLifetime
{
    // This class doesn't inherit BaseIntegrationTest (it needs its own single-purpose factory, not the
    // shared IntegrationTestCollection one), so it doesn't get that base's per-test Respawn reset for free.
    // Without it, messages left behind by one test (e.g. released/retried rows) leak into a later test's
    // claim batch (ORDER BY CreatedOn LIMIT batchSize has no per-test filter) and skew its
    // RetryCount/consecutiveFailures assertions. Scoped to the Outbox schema only: this class never
    // touches any other module's tables.
    private static Respawner? _respawner;

    private readonly OutboxProcessorTestFactory _factory;

    /// <summary>The time of the host: the processor and the database compare it with the times the test seeds.</summary>
    private DateTimeOffset HostNow => TestClock.HostNow(_factory.Services);
    private readonly FakePublishEndpoint _fakePublishEndpoint;

    public OutboxProcessorTests(OutboxProcessorTestFactory factory)
    {
        _factory = factory;
        _ = factory.CreateClient(); // eager: IClassFixture rule
        _fakePublishEndpoint = factory.Services.GetRequiredService<FakePublishEndpoint>();
        _fakePublishEndpoint.OnPublish = _ => Task.CompletedTask; // reset before every test
    }

    public async ValueTask InitializeAsync()
    {
        if (_respawner == null)
        {
            await using var conn = new NpgsqlConnection(_factory.ConnectionString);
            await conn.OpenAsync();

            _respawner = await Respawner.CreateAsync(conn,
                new RespawnerOptions
                {
                    DbAdapter = DbAdapter.Postgres,
                    SchemasToInclude = new[] { "Outbox" },
                    TablesToIgnore = new[] { new Table("__EFMigrationsHistory") }
                });
        }

        await using var connection = new NpgsqlConnection(_factory.ConnectionString);
        await connection.OpenAsync();

        await _respawner.ResetAsync(connection);
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static OutboxOptions BuildOptions(int batchSize = 10, int maxRetryCount = 3, int publishConcurrency = 8) => new()
    {
        PollIntervalMs = 100_000, // never consulted: ProcessBatchAsync is called directly, not via the loop
        BatchSize = batchSize,
        MaxRetryCount = maxRetryCount,
        IsProcessor = false,
        BaseBackoffSeconds = 1,
        MaxBackoffSeconds = 2,
        PublishTimeoutMs = 2000,
        ClaimLeaseSeconds = 120,
        MaxConsecutiveFailures = 3,
        PublishConcurrency = publishConcurrency,
        LagThresholdMinutes = 5,
        MetricsCronSchedule = "*/5 * * * *",
        Cleanup = new OutboxCleanupSettings { Enabled = true, RetentionDays = 7, BatchSize = 1000, CronSchedule = "0 3 * * *" }
    };

    private OutboxProcessor CreateProcessor(OutboxOptions options) => new(
        _factory.Services.GetRequiredService<IServiceScopeFactory>(),
        Options.Create(options),
        _factory.Services.GetRequiredService<TimeProvider>(),
        _factory.Services.GetRequiredService<ILogger<OutboxProcessor>>());

    private async Task<long> SeedMessageAsync(DateTimeOffset createdOn, Action<OutboxMessage>? configure = null)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
        var message = OutboxMessage.Create(createdOn, new StoreCreatedIntegrationEvent(TestIds.Next(), new ApplicationUserId(TestIds.Next())));
        configure?.Invoke(message);
        db.OutboxMessages.Add(message);
        await db.SaveChangesAsync();
        return message.Id;
    }

    private async Task<OutboxMessage> GetMessageAsync(long id)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
        return await db.OutboxMessages.AsNoTracking().SingleAsync(m => m.Id == id);
    }

    [Fact]
    public async Task ProcessBatch_PublishSucceeds_MarksProcessed()
    {
        var messageId = await SeedMessageAsync(HostNow);

        using var processor = CreateProcessor(BuildOptions());
        var processed = await processor.ProcessBatchAsync(CancellationToken.None);
        var message = await GetMessageAsync(messageId);

        Assert.True(processed >= 1);
        Assert.True(message.IsProcessed);
        Assert.NotNull(message.ProcessedOn);
        Assert.Null(message.FailedOn);
    }

    [Fact]
    public async Task ProcessBatch_PublishFails_SchedulesRetryWithLease()
    {
        _fakePublishEndpoint.OnPublish = _ => throw new InvalidOperationException("simulated broker failure");

        var messageId = await SeedMessageAsync(HostNow);

        // Capture "before" here, not a fresh UtcNow after the DB round trip below: ComputeBackoff uses
        // full jitter (uniform in [0, cap)), so the scheduled backoff can be near-zero. Asserting against
        // a later clock read races the SaveChangesAsync + GetMessageAsync round trip and flakes on a slow
        // CI runner (see OutboxProcessorTests CI failure 2026-07-20). Assert against the timestamp taken
        // before ProcessBatchAsync ran instead: NextRetryAt is always computed after this point.
        var before = HostNow;
        using var processor = CreateProcessor(BuildOptions(maxRetryCount: 3));
        await processor.ProcessBatchAsync(CancellationToken.None);
        var message = await GetMessageAsync(messageId);

        Assert.Equal(1, message.RetryCount);
        Assert.NotNull(message.NextRetryAt);
        Assert.True(message.NextRetryAt >= before);
        Assert.False(message.IsProcessed);
        Assert.Null(message.FailedOn);
    }

    [Fact]
    public async Task ProcessBatch_RetriesExhausted_MarksFailed()
    {
        _fakePublishEndpoint.OnPublish = _ => throw new InvalidOperationException("simulated broker failure");

        const int maxRetryCount = 3;
        var messageId = await SeedMessageAsync(HostNow, message =>
        {
            for (var i = 0; i < maxRetryCount - 1; i++)
            {
                message.IncrementRetryCount(HostNow, TimeSpan.Zero);
            }

            message.ReleaseClaim(); // make immediately eligible: IncrementRetryCount left NextRetryAt set
        });

        using var processor = CreateProcessor(BuildOptions(maxRetryCount: maxRetryCount));
        await processor.ProcessBatchAsync(CancellationToken.None);
        var message = await GetMessageAsync(messageId);

        Assert.Equal(maxRetryCount, message.RetryCount);
        Assert.NotNull(message.FailedOn);
        Assert.False(message.IsProcessed);
    }

    [Fact]
    public async Task ProcessBatch_ThreeConsecutiveFailures_ReleasesUnattemptedClaims()
    {
        _fakePublishEndpoint.OnPublish = _ => throw new InvalidOperationException("simulated broker failure");

        var now = HostNow;
        var ids = new List<long>();
        for (var i = 0; i < 5; i++)
        {
            ids.Add(await SeedMessageAsync(now.AddMilliseconds(i)));
        }

        // See ProcessBatch_PublishFails_SchedulesRetryWithLease: assert against the timestamp taken
        // before ProcessBatchAsync ran, not a fresh UtcNow after the round trip below: full-jitter
        // backoff can be near-zero and a later clock read races the DB round trip.
        // PublishConcurrency 1 keeps the batch sequential in CreatedOn order, so exactly the first three
        // messages are attempted before the threshold releases the rest. With parallel publishing the
        // threshold is "failures in this batch", and which messages were already in flight is timing-dependent.
        var before = HostNow;
        using var processor = CreateProcessor(BuildOptions(batchSize: 10, maxRetryCount: 5, publishConcurrency: 1));
        await processor.ProcessBatchAsync(CancellationToken.None);

        for (var i = 0; i < 3; i++)
        {
            var attempted = await GetMessageAsync(ids[i]);
            Assert.Equal(1, attempted.RetryCount);
            Assert.NotNull(attempted.NextRetryAt);
            Assert.True(attempted.NextRetryAt >= before);
        }

        for (var i = 3; i < 5; i++)
        {
            var released = await GetMessageAsync(ids[i]);
            Assert.Equal(0, released.RetryCount);
            Assert.Null(released.NextRetryAt);
        }
    }

    [Fact]
    public async Task ProcessBatch_PublishConcurrency_RunsPublishesInParallelUpToTheLimit()
    {
        const int publishConcurrency = 4;
        const int messageCount = 12;
        var inFlight = 0;
        var maxInFlight = 0;
        var published = 0;

        _fakePublishEndpoint.OnPublish = async _ =>
        {
            var current = Interlocked.Increment(ref inFlight);
            // Record the high-water mark of simultaneous publishes.
            int observed;
            do
            {
                observed = Volatile.Read(ref maxInFlight);
            }
            while (current > observed && Interlocked.CompareExchange(ref maxInFlight, current, observed) != observed);

            await Task.Delay(50, CancellationToken.None); // long enough for the other slots to fill
            Interlocked.Decrement(ref inFlight);
            Interlocked.Increment(ref published);
        };

        var now = HostNow;
        var ids = new List<long>();
        for (var i = 0; i < messageCount; i++)
        {
            ids.Add(await SeedMessageAsync(now.AddMilliseconds(i)));
        }

        using var processor = CreateProcessor(BuildOptions(batchSize: messageCount, publishConcurrency: publishConcurrency));
        var processed = await processor.ProcessBatchAsync(CancellationToken.None);

        Assert.Equal(messageCount, processed);
        Assert.Equal(messageCount, published);
        Assert.True(maxInFlight > 1, $"expected parallel publishes, max in flight was {maxInFlight}");
        Assert.True(maxInFlight <= publishConcurrency, $"max in flight {maxInFlight} exceeded PublishConcurrency {publishConcurrency}");

        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
        var processedCount = await db.OutboxMessages.AsNoTracking().CountAsync(m => ids.Contains(m.Id) && m.IsProcessed);
        Assert.Equal(messageCount, processedCount);
    }

    [Fact]
    public async Task ProcessBatch_ConcurrentRuns_EachMessagePublishedOnce()
    {
        var publishCount = 0;
        _fakePublishEndpoint.OnPublish = _ =>
        {
            Interlocked.Increment(ref publishCount);
            return Task.CompletedTask;
        };

        var now = HostNow;
        var ids = new List<long>();
        for (var i = 0; i < 20; i++)
        {
            ids.Add(await SeedMessageAsync(now.AddMilliseconds(i)));
        }

        // BatchSize (12) < total messages (20): neither single ProcessBatchAsync call can claim everything
        // alone, so the two concurrent calls are forced to split the 20 rows between them. FOR UPDATE
        // SKIP LOCKED guarantees the split has no overlap: this is what's under test.
        using var processor = CreateProcessor(BuildOptions(batchSize: 12));
        await Task.WhenAll(
            processor.ProcessBatchAsync(CancellationToken.None),
            processor.ProcessBatchAsync(CancellationToken.None));

        Assert.Equal(20, publishCount);

        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
        var processedCount = await db.OutboxMessages.AsNoTracking().CountAsync(m => ids.Contains(m.Id) && m.IsProcessed);
        Assert.Equal(20, processedCount);
    }

    [Fact]
    public async Task ProcessBatch_MoreMessagesThanBatchSize_ClaimsTheOldestBatchSizeAndLeavesTheRestUnclaimed()
    {
        var now = HostNow;
        var ids = new List<long>();
        for (var i = 0; i < 5; i++)
        {
            ids.Add(await SeedMessageAsync(now.AddMilliseconds(i)));
        }

        using var processor = CreateProcessor(BuildOptions(batchSize: 3));
        var processed = await processor.ProcessBatchAsync(CancellationToken.None);

        Assert.Equal(3, processed);
        for (var i = 0; i < 3; i++)
        {
            Assert.True((await GetMessageAsync(ids[i])).IsProcessed);
        }

        for (var i = 3; i < 5; i++)
        {
            var left = await GetMessageAsync(ids[i]);
            Assert.False(left.IsProcessed);
            Assert.Null(left.NextRetryAt);
        }
    }

    [Fact]
    public async Task ProcessBatch_WhilePublishing_HoldsNoLockOnTheRowAndHasLeasedItForClaimLeaseSeconds()
    {
        var messageId = await SeedMessageAsync(HostNow);
        var leaseSecondsLeft = 0d;
        _fakePublishEndpoint.OnPublish = async _ =>
        {
            await using var connection = new NpgsqlConnection(_factory.ConnectionString);
            await connection.OpenAsync(CancellationToken.None);
            // NOWAIT fails at once, and with it the publish, if anybody holds a lock on the row.
            await using var command = new NpgsqlCommand(
                """
                SELECT EXTRACT(EPOCH FROM ("NextRetryAt" - NOW()))::float8
                FROM "Outbox"."OutboxMessages" WHERE "Id" = $1 FOR UPDATE NOWAIT
                """, connection) { Parameters = { new NpgsqlParameter { Value = messageId } } };
            leaseSecondsLeft = (double)(await command.ExecuteScalarAsync(CancellationToken.None))!;
        };
        var options = BuildOptions();

        using var processor = CreateProcessor(options);
        await processor.ProcessBatchAsync(CancellationToken.None);

        Assert.True((await GetMessageAsync(messageId)).IsProcessed);
        Assert.InRange(leaseSecondsLeft, options.ClaimLeaseSeconds - 30, options.ClaimLeaseSeconds);
    }

    [Fact]
    public async Task ProcessBatch_ARowLeftLeasedByAStoppedInstance_IsPickedUpOnlyAfterTheLeaseExpires()
    {
        var messageId = await SeedMessageAsync(HostNow);
        using var stopping = new CancellationTokenSource();
        _fakePublishEndpoint.OnPublish = async _ =>
        {
            await stopping.CancelAsync();
            stopping.Token.ThrowIfCancellationRequested();
        };
        using var processor = CreateProcessor(BuildOptions());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => processor.ProcessBatchAsync(stopping.Token));
        _fakePublishEndpoint.OnPublish = _ => Task.CompletedTask;

        var whileLeased = await processor.ProcessBatchAsync(CancellationToken.None);
        await ExpireLeaseAsync(messageId);
        var afterTheLease = await processor.ProcessBatchAsync(CancellationToken.None);

        Assert.Equal(0, whileLeased);
        Assert.Equal(1, afterTheLease);
        Assert.True((await GetMessageAsync(messageId)).IsProcessed);
    }

    [Theory]
    [InlineData(0, 4)]
    [InlineData(3, 32)]
    [InlineData(20, 60)]
    public async Task ProcessBatch_PublishFails_RetriesWithinAWindowThatDoublesWithEachRetryUpToMaxBackoffSeconds(
        int earlierRetries, int windowSeconds)
    {
        // Enough messages that the jitter cannot leave all of them in the lower half of the window.
        const int messageCount = 40;
        _fakePublishEndpoint.OnPublish = _ => throw new InvalidOperationException("simulated broker failure");
        var clock = new TestClock();
        var ids = new List<long>();
        for (var i = 0; i < messageCount; i++)
        {
            ids.Add(await SeedMessageAsync(TestClock.Start.AddMilliseconds(i), message =>
            {
                for (var retry = 0; retry < earlierRetries; retry++)
                {
                    message.IncrementRetryCount(TestClock.Start, TimeSpan.Zero);
                }

                message.ReleaseClaim();
            }));
        }

        var options = BuildOptions(batchSize: messageCount, maxRetryCount: 100);
        options.BaseBackoffSeconds = 4;
        options.MaxBackoffSeconds = 60;
        options.MaxConsecutiveFailures = messageCount + 1;

        using var processor = new OutboxProcessor(
            _factory.Services.GetRequiredService<IServiceScopeFactory>(), Options.Create(options), clock,
            NullLogger<OutboxProcessor>.Instance);
        await processor.ProcessBatchAsync(CancellationToken.None);

        var delays = new List<double>();
        foreach (var id in ids)
        {
            delays.Add(((await GetMessageAsync(id)).NextRetryAt!.Value - TestClock.Start).TotalSeconds);
        }

        Assert.All(delays, delay => Assert.InRange(delay, 0, windowSeconds));
        Assert.True(delays.Max() > windowSeconds / 2.0, $"the longest of the delays was {delays.Max()} seconds");
    }

    [Fact]
    public async Task ProcessBatch_AMessageWrittenDuringATracedRequest_IsPublishedInThatRequestsTrace()
    {
        using var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == OutboxTelemetry.ActivitySourceName,
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded
        };
        ActivitySource.AddActivityListener(listener);
        ActivityTraceId requestTrace;
        ActivitySpanId requestSpan;
        using (var request = new Activity("request"))
        {
            request.SetIdFormat(ActivityIdFormat.W3C);
            request.Start();
            requestTrace = request.TraceId;
            requestSpan = request.SpanId;
            await WriteThroughTheSaveAsync();
        }

        Activity? publishing = null;
        _fakePublishEndpoint.OnPublish = _ =>
        {
            publishing = Activity.Current;
            return Task.CompletedTask;
        };

        using var processor = CreateProcessor(BuildOptions());
        await processor.ProcessBatchAsync(CancellationToken.None);

        Assert.NotNull(publishing);
        Assert.Equal(requestTrace, publishing.TraceId);
        Assert.Equal(requestSpan, publishing.ParentSpanId);
    }

    [Fact]
    public async Task IsProcessorFalse_TheInstanceWritesOutboxRowsAndPublishesNone()
    {
        var publishCount = 0;
        _fakePublishEndpoint.OnPublish = _ =>
        {
            Interlocked.Increment(ref publishCount);
            return Task.CompletedTask;
        };
        await WriteThroughTheSaveAsync();
        var options = BuildOptions();
        Assert.False(options.IsProcessor);

        using var processor = CreateProcessor(options);
        await processor.StartAsync(CancellationToken.None);
        // A processor that polled would sit in its poll delay here and never finish.
        await processor.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken);

        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
        var written = Assert.Single(await db.OutboxMessages.AsNoTracking().ToListAsync());
        Assert.False(written.IsProcessed);
        Assert.Equal(0, publishCount);
        // Nor does the host, which is configured the same way, keep a processor polling.
        Assert.All(
            _factory.Services.GetServices<IHostedService>().OfType<OutboxProcessor>(),
            hosted => Assert.True(hosted.ExecuteTask!.IsCompleted));
    }

    /// <summary>Writes one integration event the way a module's save does, in the trace of the caller.</summary>
    private async Task WriteThroughTheSaveAsync()
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
        var collected = new IntegrationEventOutbox();
        collected.Collect(new StoreCreatedIntegrationEvent(TestIds.Next(), new ApplicationUserId(TestIds.Next())));

        await OutboxSaveHelper.SaveWithOutboxAsync(
            db,
            _factory.Services.GetRequiredService<TimeProvider>(),
            Substitute.For<ICurrentUser>(),
            NullLogger.Instance,
            scope.ServiceProvider.GetRequiredService<EventDispatcher>(),
            collected,
            token => db.SaveChangesAsync(token),
            CancellationToken.None);
    }

    /// <summary>Lets the lease of a row run out without waiting for it.</summary>
    private async Task ExpireLeaseAsync(long id)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<OutboxDbContext>();
        await db.Database.ExecuteSqlAsync(
            $"""UPDATE "Outbox"."OutboxMessages" SET "NextRetryAt" = NOW() - interval '1 second' WHERE "Id" = {id}""");
    }
}
