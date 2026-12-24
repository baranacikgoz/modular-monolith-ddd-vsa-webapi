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
    ///     non-transactional Admin REST calls. On failure, delete the user so a retry sees a clean "not registered"
    ///     state instead of a roleless account that 409s forever.
    /// </summary>
    public static async Task<Result<ApplicationUserId>> AssignBasicRoleOrRollbackAsync(
        ApplicationUserId userId, IKeycloakAdminClient adminClient, ILogger logger, CancellationToken cancellationToken)
    {
        var assigned = await adminClient.AssignRealmRoleAsync(userId, KeycloakRoles.Basic, cancellationToken);
        if (assigned.Error is not { } error)
        {
            return userId;
        }

        try
        {
            await adminClient.DeleteUserAsync(userId, cancellationToken);
        }
        // A caller that left during the rollback leaves the same roleless user behind, so it is recorded as well.
        catch (Exception ex) when (HttpClientOutage.IsCauseOf(ex, cancellationToken) || ex is OperationCanceledException)
        {
            LogRegistrationRollbackFailed(logger, userId, ex);
            IamTelemetry.RecordOrphanedUserLeftRoleless();
        }

        return Result<ApplicationUserId>.Failure(error);
    }

    [LoggerMessage(Level = LogLevel.Error,
        Message = "Role assignment failed for newly created Keycloak user {UserId} and the compensating delete also failed; the user is left roleless.")]
    private static partial void LogRegistrationRollbackFailed(ILogger logger, ApplicationUserId userId, Exception ex);
}
