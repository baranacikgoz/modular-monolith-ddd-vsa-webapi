using Common.Domain.ResultMonad;
using Common.Infrastructure.Resiliency;
using IAM.Application.Keycloak;

namespace IAM.Infrastructure.Keycloak;

/// <summary>Lets an outage of Keycloak out as a <see cref="DependencyOutageException" />. Every other outcome passes unchanged.</summary>
internal sealed class OutageReportingKeycloakApiKeyStore(IKeycloakApiKeyStore inner) : IKeycloakApiKeyStore
{
    public Task<IReadOnlyList<ApiKeyScope>> ListScopesAsync(CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.ListScopesAsync(cancellationToken), cancellationToken);

    public Task<KeycloakApiKeyPage> ListAsync(int skip, int take, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.ListAsync(skip, take, cancellationToken), cancellationToken);

    public Task<Result<KeycloakApiKey>> GetAsync(string keyId, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.GetAsync(keyId, cancellationToken), cancellationToken);

    public Task<CreatedKeycloakApiKey> CreateAsync(NewKeycloakApiKey key, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.CreateAsync(key, cancellationToken), cancellationToken);

    public Task<Result> UpdateAsync(string keyId, UpdateKeycloakApiKey update, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.UpdateAsync(keyId, update, cancellationToken), cancellationToken);

    public Task<Result<string>> RotateSecretAsync(string keyId, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.RotateSecretAsync(keyId, cancellationToken), cancellationToken);

    public Task<Result> RevokeAsync(string keyId, CancellationToken cancellationToken) =>
        KeycloakOutage.ReportAsync(() => inner.RevokeAsync(keyId, cancellationToken), cancellationToken);
}
