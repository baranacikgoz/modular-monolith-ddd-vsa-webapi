using System.Security.Claims;
using Common.Application.Auth;
using IAM.Application.Keycloak;
using IAM.Infrastructure.Auth.ApiKey;
using IAM.Infrastructure.Telemetry;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace IAM.Infrastructure.Auth;

/// <summary>
///     Answers a <c>resource#scope</c> requirement from the permissions <see cref="GrantedPermissionReader" /> holds for
///     the caller's token. A transport failure propagates, so an unreachable Keycloak fails closed (500) instead of
///     silently denying or allowing.
/// </summary>
internal sealed class KeycloakPermissionAuthorizationHandler(
    IKeycloakPermissionClient permissionClient,
    GrantedPermissionReader grantedPermissions,
    IHttpContextAccessor httpContextAccessor
) : AuthorizationHandler<KeycloakPermissionRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context,
        KeycloakPermissionRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
        {
            return;
        }

        // An API key has no token Keycloak could decide on, even when the request also carries a bearer header:
        // ApiKeyPermissionAuthorizationHandler decides it from the key's own scopes.
        if (ApiKeyDefaults.IsApiKeyPrincipal(context.User))
        {
            return;
        }

        // Endpoint authorization passes the HttpContext as the resource; Hangfire's dashboard filter and
        // IAuthorizationService callers pass none, so fall back to the ambient request.
        var httpContext = context.Resource as HttpContext ?? httpContextAccessor.HttpContext;
        if (httpContext is null)
        {
            return;
        }

        var accessToken = await AccessTokenReader.ReadAsync(httpContext);
        if (accessToken is null)
        {
            return;
        }

        var permission = requirement.Permission.PolicyName();
        var cancellationToken = httpContext.RequestAborted;

        var granted = await DecideAsync(context.User, accessToken, permission, cancellationToken);

        if (granted)
        {
            context.Succeed(requirement);
        }
    }

    private async Task<bool> DecideAsync(ClaimsPrincipal user, string accessToken, string permission,
        CancellationToken cancellationToken)
    {
        var cached = await grantedPermissions.ReadCachedAsync(user, accessToken, cancellationToken);

        // A token whose set cannot be cached is asked about this one permission only.
        var granted = cached is null
            ? await permissionClient.DecideAsync(accessToken, permission, cancellationToken)
            : cached.PolicyNames.Contains(permission, StringComparer.Ordinal);

        IamTelemetry.RecordAuthorizationDecision(granted, cached?.FromCache ?? false);
        return granted;
    }
}

/// <summary>Reads the bearer token JwtBearer validated for this request (<c>SaveToken = true</c>).</summary>
public static class AccessTokenReader
{
    public static async Task<string?> ReadAsync(HttpContext httpContext)
    {
        var token = await httpContext.GetTokenAsync(JwtBearerDefaults.AuthenticationScheme, "access_token");
        if (!string.IsNullOrEmpty(token))
        {
            return token;
        }

        // Fallback for principals authenticated by a different handler that still carries a bearer header.
        var authorization = httpContext.Request.Headers.Authorization.ToString();
        const string prefix = "Bearer ";
        return authorization.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && authorization.Length > prefix.Length
            ? authorization[prefix.Length..].Trim()
            : null;
    }
}
