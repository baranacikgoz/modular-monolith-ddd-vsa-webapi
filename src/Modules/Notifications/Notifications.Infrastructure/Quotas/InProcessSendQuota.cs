using Notifications.Application.Quotas;

namespace Notifications.Infrastructure.Quotas;

/// <summary>
///     Counts in this process only: exact for a single instance. The counters are its own and not entries of a cache,
///     because a cache may drop an entry, and a dropped counter lifts its limit.
/// </summary>
internal sealed class InProcessSendQuota(TimeProvider timeProvider) : ISendQuota
{
    private const int SmallestSweep = 1024;

    private readonly Lock _lock = new();
    private readonly Dictionary<string, Counter> _counters = new(StringComparer.Ordinal);
    private int _sweepAt = SmallestSweep;

    public Task<SendQuotaPlace?> TryTakeAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        lock (_lock)
        {
            if (!_counters.TryGetValue(key, out var counter) || counter.Until <= now)
            {
                Sweep(now);
                counter = new Counter();
                _counters[key] = counter;
            }

            if (counter.Taken >= limit)
            {
                return Task.FromResult<SendQuotaPlace?>(null);
            }

            counter.Taken++;
            counter.Until = now + window;
            return Task.FromResult<SendQuotaPlace?>(new SendQuotaPlace(() => GiveBackAsync(counter)));
        }
    }

    private Task GiveBackAsync(Counter counter)
    {
        lock (_lock)
        {
            counter.Taken--;
        }

        return Task.CompletedTask;
    }

    /// <summary>
    ///     Drops the counters whose window is over, each time their number has doubled since the last time, so a sweep
    ///     costs no more than the keys that were added.
    /// </summary>
    private void Sweep(DateTimeOffset now)
    {
        if (_counters.Count < _sweepAt)
        {
            return;
        }

        foreach (var (key, _) in _counters.Where(c => c.Value.Until <= now).ToList())
        {
            _counters.Remove(key);
        }

        _sweepAt = Math.Max(SmallestSweep, _counters.Count * 2);
    }

    private sealed class Counter
    {
        public int Taken { get; set; }
        public DateTimeOffset Until { get; set; }
    }
}
