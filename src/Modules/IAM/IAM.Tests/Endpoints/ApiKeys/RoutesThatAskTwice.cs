using Common.Application.Auth;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace IAM.Tests.Endpoints.ApiKeys;

/// <summary>Routes of the test host that ask for a scope twice. No route of the template does.</summary>
internal sealed class RoutesThatAskTwice : IStartupFilter
{
    /// <summary>
    ///     Asks for <c>users:view</c>, and for one of four others as well: two that a platform key may hold, one that only a
    ///     user's key may hold and one that no key may hold.
    /// </summary>
    public const string NeedsTwoScopes = "/tests/needs-two-scopes";

    /// <summary>Asks for <c>users:view</c>, and for <c>users:view</c> or <c>users:search</c> as well.</summary>
    public const string OneScopeMeetsBoth = "/tests/one-scope-meets-both";

    /// <summary>Asks for <c>users:view</c>, and for <c>api-keys:view</c> as well, which no key may hold.</summary>
    public const string NoKeyOpensIt = "/tests/no-key-opens-it";

    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
    {
        return app =>
        {
            next(app);
            app.UseEndpoints(endpoints =>
            {
                // The host has read its own routes by now. A group is a source of its own, so these are still found.
                var group = endpoints.MapGroup(string.Empty);
                group.MapGet(NeedsTwoScopes, () => Results.NoContent())
                    .RequireScope(KeycloakScopes.Users.View)
                    .RequireAnyScope(
                        KeycloakScopes.Users.Search,
                        KeycloakScopes.Products.View,
                        KeycloakScopes.Products.ViewOwn,
                        KeycloakScopes.ApiKeys.View);
                group.MapGet(OneScopeMeetsBoth, () => Results.NoContent())
                    .RequireScope(KeycloakScopes.Users.View)
                    .RequireAnyScope(KeycloakScopes.Users.View, KeycloakScopes.Users.Search);
                group.MapGet(NoKeyOpensIt, () => Results.NoContent())
                    .RequireScope(KeycloakScopes.Users.View)
                    .RequireScope(KeycloakScopes.ApiKeys.View);
            });
        };
    }
}
