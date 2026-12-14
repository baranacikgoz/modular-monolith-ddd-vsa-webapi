using System.Diagnostics;
using BackgroundJobs.Telemetry;
using Hangfire.Server;
using Microsoft.Extensions.Logging;

namespace BackgroundJobs;

/// <summary>
///     Hangfire server filter recording execution count (by job name and outcome) and duration
///     for every job: the only signal that a recurring job (OTP sweep, cleanup, ...) is silently failing.
/// </summary>
internal sealed partial class JobMetricsFilter(ILogger<JobMetricsFilter> logger) : IServerFilter
{
    private const string StopwatchKey = nameof(JobMetricsFilter) + ".Stopwatch";

    public void OnPerforming(PerformingContext context) =>
        context.Items[StopwatchKey] = Stopwatch.StartNew();

    public void OnPerformed(PerformedContext context)
    {
        if (context.Items.ContainsKey(SkipOverlappingRecurringJobFilter.SkippedItemKey))
        {
            BackgroundJobsTelemetry.RecordJobSkipped(context.BackgroundJob.Job.Type.Name);
            return;
        }

        var durationMs = context.Items.TryGetValue(StopwatchKey, out var value) && value is Stopwatch stopwatch
            ? stopwatch.Elapsed.TotalMilliseconds
            : 0d;

        var succeeded = context.Exception is null && !context.Canceled;
        BackgroundJobsTelemetry.RecordJobExecuted(context.BackgroundJob.Job.Type.Name, succeeded, durationMs);

        var recurringJobId = context.GetJobParameter<string>(SkipOverlappingRecurringJobFilter.RecurringJobIdParameter);
        if (succeeded && !string.IsNullOrEmpty(recurringJobId))
        {
            RecordDue(context, recurringJobId);
        }
    }

    private void RecordDue(PerformedContext context, string recurringJobId)
    {
        try
        {
            RecurringJobDue.RecordSuccess(context.Connection, recurringJobId);
        }
#pragma warning disable CA1031 // The job has done its work: a throw here would fail it and run it a second time.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            LogDueNotRecorded(logger, recurringJobId, ex);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Could not record the next due time of {RecurringJobId}.")]
    private static partial void LogDueNotRecorded(ILogger logger, string recurringJobId, Exception exception);
}
