using Microsoft.Extensions.DependencyInjection;

namespace Common.Application.Auth;

/// <summary>
///     Scopes an API key may hold, declared by the module that owns their routes. A scope nobody declared can never be
///     put on a key, and a key stops passing a scope that is no longer declared.
/// </summary>
public sealed record ApiKeyGrantableScopes(IReadOnlyList<string> Scopes);

public static class ApiKeyGrantableScopeExtensions
{
    private const string ApiKeysResource = "api-keys";

    public static IServiceCollection AddApiKeyGrantableScopes(this IServiceCollection services, params string[] scopes)
    {
        foreach (var scope in scopes)
        {
            // An own-data scope is decided by who the caller is, and a key that manages keys could grant itself more.
            if (scope.EndsWith("-own", StringComparison.Ordinal) ||
                string.Equals(KeycloakPermission.FromScope(scope).Resource, ApiKeysResource, StringComparison.Ordinal))
            {
                throw new ArgumentException($"Scope '{scope}' can never be granted to an API key.", nameof(scopes));
            }
        }

        return services.AddSingleton(new ApiKeyGrantableScopes([.. scopes]));
    }
}
