using Common.Infrastructure.Resiliency;
using IAM.Application.Keycloak;

namespace IAM.Infrastructure.Keycloak;

/// <summary>Lets an outage of Keycloak out as a <see cref="DependencyOutageException" />. Every other outcome passes unchanged.</summary>
internal sealed class OutageReportingKeycloakPermissionClient(IKeycloakPermissionClient inner) : IKeycloakPermissionClient
{
    public Task<bool> DecideAsync(string accessToken, string permission, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.DecideAsync(accessToken, permission, cancellationToken), cancellationToken);

    public Task<IReadOnlyList<GrantedPermission>> ListPermissionsAsync(string accessToken, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.ListPermissionsAsync(accessToken, cancellationToken), cancellationToken);
}
