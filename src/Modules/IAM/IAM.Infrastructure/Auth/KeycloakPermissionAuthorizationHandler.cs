using System.Security.Claims;
using Common.Application.Auth;
using IAM.Application.Keycloak;
using IAM.Infrastructure.Telemetry;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;

namespace IAM.Infrastructure.Auth;

/// <summary>
///     Meets a requirement when the permissions <see cref="GrantedPermissionReader" /> holds for the caller's token have
///     one that it accepts. A transport failure propagates, so an unreachable Keycloak fails closed (500) instead of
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

        var granted = await DecideAsync(context.User, accessToken, requirement.Accepted, httpContext.RequestAborted);

        if (granted)
        {
            context.Succeed(requirement);
        }
    }

    private async Task<bool> DecideAsync(ClaimsPrincipal user, string accessToken, AcceptedPermissions accepted,
        CancellationToken cancellationToken)
    {
        var cached = await grantedPermissions.ReadCachedAsync(user, accessToken, cancellationToken);

        // A token whose set cannot be cached is asked about the accepted permissions only.
        var granted = cached is null
            ? await IsAnyGrantedAsync(accessToken, accepted, cancellationToken)
            : accepted.AnyOf.Any(permission => cached.PolicyNames.Contains(permission.PolicyName(), StringComparer.Ordinal));

        IamTelemetry.RecordAuthorizationDecision(granted, cached?.FromCache ?? false);
        return granted;
    }

    private async Task<bool> IsAnyGrantedAsync(string accessToken, AcceptedPermissions accepted, CancellationToken cancellationToken)
    {
        foreach (var permission in accepted.AnyOf)
        {
            if (await permissionClient.DecideAsync(accessToken, permission.PolicyName(), cancellationToken))
            {
                return true;
            }
        }

        return false;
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
