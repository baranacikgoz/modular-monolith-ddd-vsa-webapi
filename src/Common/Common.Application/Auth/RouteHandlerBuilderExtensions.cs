using Microsoft.AspNetCore.Builder;

namespace Common.Application.Auth;

public static class RouteHandlerBuilderExtensions
{
    /// <summary>
    ///     Requires the caller to hold <paramref name="scope" /> (a <see cref="KeycloakScopes" /> value such as
    ///     <c>stores:create-own</c>) according to Keycloak Authorization Services. The resource is the scope's
    ///     prefix. Evaluated by the IAM module's permission policy provider.
    /// </summary>
    public static RouteHandlerBuilder RequireScope(this RouteHandlerBuilder builder, string scope)
    {
        return builder.RequireAnyScope(scope);
    }

    /// <summary>
    ///     Requires the caller to hold at least one of <paramref name="scopes" />. This says nothing about the records the
    ///     caller may reach: a route that accepts a scope for some records beside the one for all of them checks the
    ///     record itself.
    /// </summary>
    public static RouteHandlerBuilder RequireAnyScope(this RouteHandlerBuilder builder, params string[] scopes)
    {
        return builder.RequireAuthorization(AcceptedPermissions.FromScopes(scopes).PolicyName());
    }
}
