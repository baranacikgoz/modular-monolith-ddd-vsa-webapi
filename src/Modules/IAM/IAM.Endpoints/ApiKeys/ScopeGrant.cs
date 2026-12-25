using Common.Domain.ResultMonad;
using IAM.Application.Keycloak;
using IAM.Domain.ApiKeys;
using IAM.Domain.Errors;

namespace IAM.Endpoints.ApiKeys;

internal static class ScopeGrant
{
    /// <summary>A key holds only scopes of its own mode: a platform scope on a user's key would reach everyone's data.</summary>
    public static HashSet<string> GrantableTo(this IEnumerable<ApiKeyScope> scopes, ApiKeyMode mode)
    {
        return scopes
            .Where(scope => scope.Mode == mode)
            .Select(scope => scope.Name)
            .ToHashSet(StringComparer.Ordinal);
    }

    public static async Task<Result> EnsureGrantableAsync(this IKeycloakApiKeyStore store,
        IReadOnlyCollection<string> scopes, ApiKeyMode mode, CancellationToken cancellationToken)
    {
        var grantable = (await store.ListScopesAsync(cancellationToken)).GrantableTo(mode);

        return scopes.All(grantable.Contains) ? Result.Success : ApiKeyErrors.ApiKeyScopeNotGrantable;
    }
}
