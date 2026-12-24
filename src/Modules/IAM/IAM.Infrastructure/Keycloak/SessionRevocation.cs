using Common.Infrastructure.Resiliency;
using IAM.Application.Keycloak;
using IAM.Infrastructure.Telemetry;
using Microsoft.Extensions.Logging;

namespace IAM.Infrastructure.Keycloak;

/// <summary>Ends a session that the system itself no longer accepts, as a side step of a request that asked for something else.</summary>
public static partial class SessionRevocation
{
    /// <summary>
    ///     Best effort: a revocation that Keycloak does not take is logged, and the session still expires on its own. It
    ///     takes no cancellation token, because a caller that has left must not keep the session alive: only the timeouts
    ///     of the Keycloak client end the call.
    /// </summary>
    public static async Task TryRevokeAsync(
        IKeycloakAdminClient adminClient, string sessionId, string reason, ILogger logger)
    {
        try
        {
            await adminClient.DeleteSessionAsync(sessionId, CancellationToken.None);
            IamTelemetry.RecordSessionRevoked(reason);
        }
        catch (Exception ex) when (HttpClientOutage.IsCauseOf(ex, CancellationToken.None))
        {
            LogRevocationFailed(logger, sessionId, reason, ex);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "Could not revoke Keycloak session {SessionId} ({Reason}); it will expire on its own.")]
    private static partial void LogRevocationFailed(ILogger logger, string sessionId, string reason, Exception ex);
}
