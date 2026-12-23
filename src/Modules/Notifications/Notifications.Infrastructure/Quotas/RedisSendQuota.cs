using Microsoft.Extensions.Logging;
using Notifications.Application.Quotas;
using StackExchange.Redis;

namespace Notifications.Infrastructure.Quotas;

/// <summary>
///     Counts across every instance: each script is one atomic step. While Redis does not answer,
///     <paramref name="fallback" /> counts in this process, so an outage neither stops messages nor lifts the limit.
/// </summary>
internal sealed partial class RedisSendQuota(
    IConnectionMultiplexer redis,
    InProcessSendQuota fallback,
    ILogger<RedisSendQuota> logger) : ISendQuota
{
    // KEYS[1] = quota key, ARGV[1] = limit, ARGV[2] = window in milliseconds. Returns 1 when a place was taken.
    private const string TakeScript =
        """
        local taken = tonumber(redis.call('GET', KEYS[1]) or '0')
        if taken >= tonumber(ARGV[1]) then
            return 0
        end
        redis.call('SET', KEYS[1], taken + 1, 'PX', ARGV[2])
        return 1
        """;

    // A key that expired has nothing to give back: counting it down would leave a key that never expires.
    private const string GiveBackScript =
        """
        local taken = tonumber(redis.call('GET', KEYS[1]) or '0')
        if taken > 0 then
            redis.call('DECR', KEYS[1])
        end
        return 1
        """;

    public async Task<SendQuotaPlace?> TryTakeAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken)
    {
        try
        {
            var taken = (long)await redis.GetDatabase().ScriptEvaluateAsync(
                TakeScript, [KeyOf(key)], [limit, (long)window.TotalMilliseconds]) == 1;
            return taken ? new SendQuotaPlace(() => GiveBackAsync(key)) : null;
        }
        // A server that is connected but does not answer in time throws a TimeoutException, not a RedisException.
        catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
        {
            LogCountedInProcess(logger, ex);
            return await fallback.TryTakeAsync(key, limit, window, cancellationToken);
        }
    }

    private async Task GiveBackAsync(string key)
    {
        try
        {
            await redis.GetDatabase().ScriptEvaluateAsync(GiveBackScript, [KeyOf(key)]);
        }
        catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
        {
            // The place comes free with the others of its key.
            LogNotGivenBack(logger, ex);
        }
    }

    private static RedisKey KeyOf(string key) => $"quota:{key}";

    [LoggerMessage(Level = LogLevel.Warning, Message = "Redis did not answer: send quotas are counted in this process only.")]
    private static partial void LogCountedInProcess(ILogger logger, Exception exception);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Redis did not answer: a place of a send quota stays taken until its window ends.")]
    private static partial void LogNotGivenBack(ILogger logger, Exception exception);
}
