using Common.Domain.ResultMonad;
using Common.Domain.StronglyTypedIds;
using Common.Infrastructure.Resiliency;
using IAM.Application.Keycloak;

namespace IAM.Infrastructure.Keycloak;

/// <summary>Lets an outage of Keycloak out as a <see cref="DependencyOutageException" />. Every other outcome passes unchanged.</summary>
internal sealed class OutageReportingKeycloakAdminClient(IKeycloakAdminClient inner) : IKeycloakAdminClient
{
    public Task<Result<ApplicationUserId>> CreateUserAsync(CreateKeycloakUser user, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.CreateUserAsync(user, cancellationToken), cancellationToken);

    public Task<Result> AssignRealmRoleAsync(ApplicationUserId userId, string roleName, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.AssignRealmRoleAsync(userId, roleName, cancellationToken), cancellationToken);

    public Task<Result> RemoveRealmRoleAsync(ApplicationUserId userId, string roleName, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.RemoveRealmRoleAsync(userId, roleName, cancellationToken), cancellationToken);

    public Task<Result> UpdateUserAsync(ApplicationUserId userId, UpdateKeycloakUser update, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.UpdateUserAsync(userId, update, cancellationToken), cancellationToken);

    public Task DeleteUserAsync(ApplicationUserId userId, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.DeleteUserAsync(userId, cancellationToken), cancellationToken);

    public Task<Result<KeycloakUser>> GetUserAsync(ApplicationUserId userId, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.GetUserAsync(userId, cancellationToken), cancellationToken);

    public Task<KeycloakUser?> FindUserByUsernameAsync(string username, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.FindUserByUsernameAsync(username, cancellationToken), cancellationToken);

    public Task<KeycloakUser?> FindUserByEmailAsync(string email, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.FindUserByEmailAsync(email, cancellationToken), cancellationToken);

    public Task<KeycloakUserPage> SearchUsersAsync(string? searchTerm, int skip, int take, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.SearchUsersAsync(searchTerm, skip, take, cancellationToken), cancellationToken);

    public Task<IReadOnlyList<ApplicationUserId>> GetUserIdsInRoleAsync(string roleName, int max, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.GetUserIdsInRoleAsync(roleName, max, cancellationToken), cancellationToken);

    public Task<IReadOnlyList<KeycloakUser>> GetUsersInRoleAsync(string roleName, int skip, int take, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.GetUsersInRoleAsync(roleName, skip, take, cancellationToken), cancellationToken);

    public Task<IReadOnlyList<string>> GetRolesContainingAsync(string roleName, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.GetRolesContainingAsync(roleName, cancellationToken), cancellationToken);

    public Task<IReadOnlyList<KeycloakUser>> GetUsersInGroupsHoldingRolesAsync(IReadOnlyCollection<string> roleNames, int pageSize, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.GetUsersInGroupsHoldingRolesAsync(roleNames, pageSize, cancellationToken), cancellationToken);

    public Task<IReadOnlyList<KeycloakUserSession>> GetUserSessionsAsync(ApplicationUserId userId, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.GetUserSessionsAsync(userId, cancellationToken), cancellationToken);

    public Task DeleteSessionAsync(string sessionId, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.DeleteSessionAsync(sessionId, cancellationToken), cancellationToken);

    public Task LogoutUserAsync(ApplicationUserId userId, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.LogoutUserAsync(userId, cancellationToken), cancellationToken);
}
