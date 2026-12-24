using Polly;

namespace Common.Infrastructure.Resiliency;

/// <summary>
///     Which exceptions of a client registered by <c>AddResilientHttpClient</c> mean that the other side could not be
///     asked or did not answer.
/// </summary>
public static class HttpClientOutage
{
    /// <summary>
    ///     True for a failed connection, for the client's own timeout and for the resilience pipeline giving up (out of
    ///     time, an open circuit, too many calls at once: <see cref="ExecutionRejectedException" />). A call that ended
    ///     because its caller cancelled <paramref name="cancellationToken" /> is not an outage.
    /// </summary>
    public static bool IsCauseOf(Exception exception, CancellationToken cancellationToken)
    {
        return exception is HttpRequestException or ExecutionRejectedException
               || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested);
    }
}
