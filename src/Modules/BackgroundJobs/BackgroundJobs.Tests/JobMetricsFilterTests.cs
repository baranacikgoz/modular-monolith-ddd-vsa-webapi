using System.Diagnostics.Metrics;
using BackgroundJobs.Telemetry;
using Common.Tests.Helpers;
using Hangfire;
using Hangfire.Common;
using Hangfire.Server;
using Hangfire.Storage;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

#pragma warning disable CA1707 // Remove the underscores from member name

namespace BackgroundJobs.Tests;

/// <summary>Public because Hangfire's <c>Job.FromExpression</c> only accepts public types and methods.</summary>
public static class MeteredSuccessJob
{
    public static void Run()
    {
        // Only the name of the type matters: the metrics of a job are tagged with it.
    }
}

/// <inheritdoc cref="MeteredSuccessJob" />
public static class MeteredFailureJob
{
    public static void Run()
    {
        // As above.
    }
}

public sealed class JobMetricsFilterTests
{
    private const string Executions = "backgroundjobs.executions.total";
    private const string LastSuccess = "backgroundjobs.last_success.timestamp_seconds";

    [Fact]
    public void OnPerformed_ARunThatSucceeded_CountsASuccessAndSetsTheLastSuccessGaugeOfTheJob()
    {
        var measured = RunThroughTheFilter(Job.FromExpression(() => MeteredSuccessJob.Run()), exception: null);

        Assert.Equal("success", Assert.Single(measured, m => m.Instrument == Executions).Outcome);
        Assert.True(Assert.Single(measured, m => m.Instrument == LastSuccess).Value >= TestClock.Start.ToUnixTimeSeconds());
    }

    [Fact]
    public void OnPerformed_ARunThatThrew_CountsAFailureAndSetsNoLastSuccess()
    {
        var measured = RunThroughTheFilter(
            Job.FromExpression(() => MeteredFailureJob.Run()), new InvalidOperationException("the job failed"));

        Assert.Equal("failure", Assert.Single(measured, m => m.Instrument == Executions).Outcome);
        Assert.DoesNotContain(measured, m => m.Instrument == LastSuccess);
    }

    /// <summary>What the meters of the module report about this job, for one run that the filter saw from start to end.</summary>
    private static List<(string Instrument, long Value, string? Outcome)> RunThroughTheFilter(Job job, Exception? exception)
    {
        var measured = new List<(string Instrument, long Value, string? Outcome)>();
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, meterListener) =>
        {
            if (instrument.Meter.Name == BackgroundJobsTelemetry.MeterName && instrument.Name is Executions or LastSuccess)
            {
                meterListener.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<long>((instrument, value, tags, _) =>
        {
            var named = tags.ToArray().ToDictionary(tag => tag.Key, tag => (string?)tag.Value);
            if (named["job.name"] == job.Type.Name)
            {
                measured.Add((instrument.Name, value, named.GetValueOrDefault("job.outcome")));
            }
        });
        listener.Start();

        var context = new PerformContext(
            Substitute.For<JobStorage>(), Substitute.For<IStorageConnection>(),
            new BackgroundJob("job-1", job, TestClock.Start.UtcDateTime), Substitute.For<IJobCancellationToken>());
        var filter = new JobMetricsFilter(NullLogger<JobMetricsFilter>.Instance);
        filter.OnPerforming(new PerformingContext(context));
        filter.OnPerformed(new PerformedContext(context, null, false, exception));
        listener.RecordObservableInstruments();

        return measured;
    }
}
