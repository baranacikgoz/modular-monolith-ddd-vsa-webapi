namespace Notifications.Infrastructure.Push;

/// <summary>What happens to a token the push provider no longer knows: the app was removed or got a new token.</summary>
internal interface IDeadPushTokens
{
    /// <summary>
    ///     Best effort, after the messages are out: it never throws, because a caller that retries would send them again,
    ///     and it takes no cancellation, because what it learned is lost with the caller.
    /// </summary>
    Task ForgetAsync(IReadOnlyCollection<string> tokens);
}
