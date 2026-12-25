using Common.Application.Auth;
using Common.Domain.ResultMonad;
using Common.Domain.StronglyTypedIds;
using Common.Infrastructure.Resiliency;
using IAM.Application.Keycloak;
using IAM.Infrastructure.Telemetry;
using Microsoft.Extensions.Logging;

namespace IAM.Infrastructure.Keycloak;

/// <summary>
///     Second half of every user creation, shared by the phone and email self-registration endpoints and by the
///     <c>ProvisionUserRequest</c> handler (mirrors <c>LoginCompletion</c>).
/// </summary>
public static partial class RegistrationCompletion
{
    /// <summary>
    ///     The user already exists in Keycloak from <c>CreateUserAsync</c>; role assignment is the second of two
    ///     non-transactional Admin REST calls. When it does not succeed, whether it returns an error or throws, delete the
    ///     user so a retry sees a clean "not registered" state instead of a roleless account that 409s forever.
    /// </summary>
    public static async Task<Result<ApplicationUserId>> AssignBasicRoleOrRollbackAsync(
        ApplicationUserId userId, IKeycloakAdminClient adminClient, ILogger logger, CancellationToken cancellationToken)
    {
        Result assigned;
        try
        {
            assigned = await adminClient.AssignRealmRoleAsync(userId, KeycloakRoles.Basic, cancellationToken);
        }
        catch
        {
            await RollBackAsync(userId, adminClient, logger);
            throw;
        }

        if (assigned.Error is not { } error)
        {
            return userId;
        }

        await RollBackAsync(userId, adminClient, logger);
        return Result<ApplicationUserId>.Failure(error);
    }

    /// <summary>A caller that has left does not stop the delete: only the timeouts of the Keycloak client end it.</summary>
    private static async Task RollBackAsync(ApplicationUserId userId, IKeycloakAdminClient adminClient, ILogger logger)
    {
        try
        {
            await adminClient.DeleteUserAsync(userId, CancellationToken.None);
        }
        catch (Exception ex) when (HttpClientOutage.IsCauseOf(ex, CancellationToken.None))
        {
            LogRegistrationRollbackFailed(logger, userId, ex);
            IamTelemetry.RecordOrphanedUserLeftRoleless();
        }
    }

    [LoggerMessage(Level = LogLevel.Error,
        Message = "Role assignment failed for newly created Keycloak user {UserId} and the compensating delete also failed; the user is left roleless.")]
    private static partial void LogRegistrationRollbackFailed(ILogger logger, ApplicationUserId userId, Exception ex);
}
