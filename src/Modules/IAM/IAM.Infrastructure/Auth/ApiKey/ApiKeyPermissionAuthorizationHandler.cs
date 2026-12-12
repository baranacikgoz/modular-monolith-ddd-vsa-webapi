using Microsoft.AspNetCore.Authorization;

namespace IAM.Infrastructure.Auth.ApiKey;

/// <summary>
///     Answers a <c>RequireScope</c> policy for an API-key principal from the scopes its key carries, with no call to
///     Keycloak. A principal that is not an API key is left to <see cref="KeycloakPermissionAuthorizationHandler" />,
///     and a key without the scope is simply not granted (403).
/// </summary>
internal sealed class ApiKeyPermissionAuthorizationHandler : AuthorizationHandler<KeycloakPermissionRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,
        KeycloakPermissionRequirement requirement)
    {
        if (ApiKeyDefaults.IsApiKeyPrincipal(context.User) &&
            context.User.HasClaim(ApiKeyDefaults.ScopeClaimType, requirement.Permission.Scope))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
