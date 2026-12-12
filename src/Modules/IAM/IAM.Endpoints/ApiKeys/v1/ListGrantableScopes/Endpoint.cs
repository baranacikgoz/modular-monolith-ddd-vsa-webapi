using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Domain.ResultMonad;
using IAM.Infrastructure.Auth.ApiKey;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace IAM.Endpoints.ApiKeys.v1.ListGrantableScopes;

internal static class Endpoint
{
    internal static void MapEndpoint(RouteGroupBuilder apiKeysApiGroup)
    {
        apiKeysApiGroup
            .MapGet("grantable-scopes", ListGrantableScopesAsync)
            .WithDescription("The scopes the caller may put on a new API key.")
            .RequireScope(KeycloakScopes.ApiKeys.Create)
            .Produces<Response>()
            .TransformResultTo<Response>();
    }

    private static async Task<Result<Response>> ListGrantableScopesAsync(
        ApiKeyGrants grants,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        return new Response { Scopes = await grants.ListForCallerAsync(httpContext, cancellationToken) };
    }
}
