using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Domain.ResultMonad;
using IAM.Application.Keycloak;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace IAM.Endpoints.ApiKeys.v1.Revoke;

internal static class Endpoint
{
    internal static void MapEndpoint(RouteGroupBuilder apiKeysApiGroup)
    {
        apiKeysApiGroup
            .MapDelete("{id}", RevokeApiKeyAsync)
            .WithDescription("Revoke an API key. It stays listed.")
            .RequireScope(KeycloakScopes.ApiKeys.Manage)
            .Produces(StatusCodes.Status204NoContent)
            .TransformResultToNoContentResponse();
    }

    private static async Task<Result> RevokeApiKeyAsync(
        [AsParameters] ApiKeyIdRequest request,
        IKeycloakApiKeyStore store,
        CancellationToken cancellationToken) =>
        await store.RevokeAsync(request.Id, cancellationToken);
}
