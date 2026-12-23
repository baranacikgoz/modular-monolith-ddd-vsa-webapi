namespace Notifications.Application.Quotas;

/// <summary>
///     How many messages one key may still send. A place is taken before the send, so requests that arrive together can
///     never send more than the limit.
/// </summary>
public interface ISendQuota
{
    /// <summary>
    ///     Takes one place, or answers null when <paramref name="limit" /> are taken. The places of a key come free
    ///     together, one <paramref name="window" /> after the last one was taken.
    /// </summary>
    Task<SendQuotaPlace?> TryTakeAsync(string key, int limit, TimeSpan window, CancellationToken cancellationToken);
}
