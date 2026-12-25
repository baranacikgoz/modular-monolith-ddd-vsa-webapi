using Common.Infrastructure.Resiliency;
using IAM.Domain.Errors;

namespace IAM.Infrastructure.Keycloak;

/// <summary>Names an outage of Keycloak, for the clients that let one out as an exception.</summary>
internal static class KeycloakOutage
{
    public static async Task<T> ReportAsync<T>(Func<Task<T>> call, CancellationToken cancellationToken)
    {
        try
        {
            return await call();
        }
        catch (Exception ex) when (KeycloakFailure.IsOutage(ex, cancellationToken))
        {
            throw new DependencyOutageException(IdentityErrors.IdentityProviderUnavailable, ex);
        }
    }

    public static Task ReportAsync(Func<Task> call, CancellationToken cancellationToken)
    {
        return ReportAsync(async () =>
        {
            await call();
            return true;
        }, cancellationToken);
    }
}
