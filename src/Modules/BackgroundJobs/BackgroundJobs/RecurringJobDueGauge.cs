using System.Diagnostics.Metrics;
using BackgroundJobs.Telemetry;
using Hangfire;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BackgroundJobs;

/// <summary>Exports <see cref="RecurringJobDue" />. An alert compares it with the current time.</summary>
internal sealed partial class RecurringJobDueGauge(
    IMeterFactory meterFactory,
    JobStorage storage,
    ILogger<RecurringJobDueGauge> logger) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
#pragma warning disable CA2000 // The factory owns the meter and disposes it with the host, before the storage it reads.
        meterFactory.Create(BackgroundJobsTelemetry.MeterName).CreateObservableGauge(
            "backgroundjobs.next_success_due.timestamp_seconds",
            Observe,
            description: "Unix timestamp by which each recurring job is due to succeed again");
#pragma warning restore CA2000

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    private IEnumerable<Measurement<long>> Observe()
    {
        try
        {
            return
            [
                .. RecurringJobDue.Read(storage).Select(job => new Measurement<long>(job.UnixSeconds,
                    new KeyValuePair<string, object?>("job.name", job.JobName),
                    new KeyValuePair<string, object?>("recurring_job.id", job.RecurringJobId)))
            ];
        }
#pragma warning disable CA1031 // A metrics callback must not throw into the exporter.
        catch (Exception ex)
#pragma warning restore CA1031
        {
            LogReadFailed(logger, ex);
            return [];
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Could not read the recurring jobs' due times for metrics.")]
    private static partial void LogReadFailed(ILogger logger, Exception exception);
}
