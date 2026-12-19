using Common.Tests;
using Hangfire;
using Hangfire.Common;
using Hangfire.PostgreSql;
using Hangfire.PostgreSql.Factories;
using Hangfire.Storage;
using Microsoft.Extensions.Logging.Abstractions;
using Testcontainers.PostgreSql;
using Xunit;

#pragma warning disable CA1707 // Remove the underscores from member name

namespace BackgroundJobs.Tests;

/// <summary>Public because Hangfire's <c>Job.FromExpression</c> only accepts public types and methods.</summary>
public static class DueProbeJob
{
    public static void Succeed()
    {
        // Returning is the success.
    }

    [AutomaticRetry(Attempts = 0)]
    public static void Fail()
    {
        throw new InvalidOperationException("probe failure");
    }
}

/// <summary>Against real Hangfire and a real Postgres storage, which the due times live in.</summary>
public sealed class RecurringJobDueIntegrationTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder(TestImages.Postgres).Build();

    public async ValueTask InitializeAsync()
    {
        await _postgres.StartAsync(TestContext.Current.CancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await _postgres.DisposeAsync();
    }

    [Fact]
    public void Read_JobThatNeverSucceeded_IsDueAtItsFirstScheduledRun()
    {
        var storage = CreateStorage();
        new RecurringJobManager(storage).AddOrUpdate("never-ran", Job.FromExpression(() => DueProbeJob.Succeed()), Cron.Yearly(), new RecurringJobOptions());

        var due = Assert.Single(RecurringJobDue.Read(storage));

        Assert.Equal(nameof(DueProbeJob), due.JobName);
        Assert.Equal("never-ran", due.RecurringJobId);
        Assert.Equal(NextExecution(storage, "never-ran"), due.UnixSeconds);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Run_OfARecurringJob_MovesItsDueTimeOnlyWhenItSucceeds(bool succeeds)
    {
        var storage = CreateStorage();
        var filters = new JobFilterCollection { new JobMetricsFilter(NullLogger<JobMetricsFilter>.Instance) };
        var recurring = new RecurringJobManager(storage, filters);
        var job = succeeds ? Job.FromExpression(() => DueProbeJob.Succeed()) : Job.FromExpression(() => DueProbeJob.Fail());
        recurring.AddOrUpdate("probe", job, Cron.Yearly(), new RecurringJobOptions());
        Store(storage, "probe", "1");
        using var server = new BackgroundJobServer(new BackgroundJobServerOptions { FilterProvider = filters, ServerName = "due-test" }, storage);

        var jobId = recurring.TriggerJob("probe");

        var expectedState = succeeds ? "Succeeded" : "Failed";
        await WaitForStateAsync(storage, jobId, expectedState);
        var due = Assert.Single(RecurringJobDue.Read(storage)).UnixSeconds;
        Assert.Equal(succeeds ? NextExecution(storage, "probe") : 1, due);
    }

    private PostgreSqlStorage CreateStorage()
    {
        var options = new PostgreSqlStorageOptions { QueuePollInterval = TimeSpan.FromMilliseconds(100) };
        return new PostgreSqlStorage(new NpgsqlConnectionFactory(_postgres.GetConnectionString(), options, null), options);
    }

    private static long NextExecution(PostgreSqlStorage storage, string recurringJobId)
    {
        using var connection = storage.GetConnection();
        var next = connection.GetRecurringJobs([recurringJobId]).Single().NextExecution!.Value;
        return new DateTimeOffset(DateTime.SpecifyKind(next, DateTimeKind.Utc)).ToUnixTimeSeconds();
    }

    private static void Store(PostgreSqlStorage storage, string recurringJobId, string value)
    {
        using var connection = storage.GetConnection();
        using var transaction = connection.CreateWriteTransaction();
        transaction.SetRangeInHash(RecurringJobDue.Key, [new KeyValuePair<string, string>(recurringJobId, value)]);
        transaction.Commit();
    }

    private static async Task WaitForStateAsync(PostgreSqlStorage storage, string jobId, string state)
    {
        using var connection = storage.GetConnection();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        while (connection.GetStateData(jobId)?.Name != state)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(100), timeout.Token);
        }
    }
}
