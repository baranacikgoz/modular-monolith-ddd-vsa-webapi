using Common.Application.Auth;
using Microsoft.AspNetCore.Http;

namespace IAM.Infrastructure.Auth.ApiKey;

/// <summary>What the signed-in caller may put on a key: the grantable scopes they hold themselves.</summary>
public sealed class ApiKeyGrants(
    IEnumerable<ApiKeyGrantableScopes> grantableScopes,
    GrantedPermissionReader grantedPermissions)
{
    public async Task<IReadOnlyList<string>> ListForCallerAsync(HttpContext httpContext, CancellationToken cancellationToken)
    {
        var accessToken = await AccessTokenReader.ReadAsync(httpContext);
        if (accessToken is null)
        {
            return [];
        }

        var held = (await grantedPermissions.ListAsync(httpContext.User, accessToken, cancellationToken))
            .ToHashSet(StringComparer.Ordinal);

        return grantableScopes
            .SelectMany(g => g.Scopes)
            .Where(scope => held.Contains(KeycloakPermission.FromScope(scope).PolicyName()))
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();
    }
}
