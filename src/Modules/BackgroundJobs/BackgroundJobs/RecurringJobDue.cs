using System.Globalization;
using Hangfire;
using Hangfire.Storage;

namespace BackgroundJobs;

/// <summary>
///     When each recurring job must next succeed: the next scheduled run as of its last success, kept in Hangfire's
///     storage so that a restart or another replica knows it. Whatever the schedule, a job that stops succeeding
///     leaves this time in the past.
/// </summary>
internal static class RecurringJobDue
{
    internal const string Key = "backgroundjobs:next-success-due";

    public static void RecordSuccess(IStorageConnection connection, string recurringJobId)
    {
        var next = connection.GetRecurringJobs([recurringJobId]).Single().NextExecution;
        if (next is not null)
        {
            Write(connection, recurringJobId, next.Value);
        }
    }

    /// <summary>A job that has not succeeded yet is due at the first run it was seen with.</summary>
    public static IReadOnlyList<(string JobName, string RecurringJobId, long UnixSeconds)> Read(JobStorage storage)
    {
        using var connection = storage.GetConnection();
        var stored = connection.GetAllEntriesFromHash(Key);
        var result = new List<(string, string, long)>();

        foreach (var job in connection.GetRecurringJobs())
        {
            long due;
            if (stored is not null && stored.TryGetValue(job.Id, out var value))
            {
                due = long.Parse(value, CultureInfo.InvariantCulture);
            }
            else if (job.NextExecution is { } next)
            {
                due = Write(connection, job.Id, next);
            }
            else
            {
                continue;
            }

            result.Add((job.Job?.Type.Name ?? job.Id, job.Id, due));
        }

        return result;
    }

    private static long Write(IStorageConnection connection, string recurringJobId, DateTime nextExecutionUtc)
    {
        var seconds = new DateTimeOffset(DateTime.SpecifyKind(nextExecutionUtc, DateTimeKind.Utc)).ToUnixTimeSeconds();
        using var transaction = connection.CreateWriteTransaction();
        transaction.SetRangeInHash(Key,
            [new KeyValuePair<string, string>(recurringJobId, seconds.ToString(CultureInfo.InvariantCulture))]);
        transaction.Commit();
        return seconds;
    }
}
