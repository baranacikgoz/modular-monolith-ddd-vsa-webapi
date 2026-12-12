using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Domain.ResultMonad;
using IAM.Application.Keycloak;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace IAM.Endpoints.ApiKeys.v1.Update;

internal static class Endpoint
{
    internal static void MapEndpoint(RouteGroupBuilder apiKeysApiGroup)
    {
        apiKeysApiGroup
            .MapPut("{id}", UpdateApiKeyAsync)
            .WithDescription("Replace an API key's name, scopes and expiry. Who it acts for does not change.")
            .RequireScope(KeycloakScopes.ApiKeys.Manage)
            .Produces(StatusCodes.Status204NoContent)
            .TransformResultToNoContentResponse();
    }

    private static async Task<Result> UpdateApiKeyAsync(
        [AsParameters] Request request,
        IKeycloakApiKeyStore store,
        CancellationToken cancellationToken)
    {
        return await store
            .GetAsync(request.Id, cancellationToken)
            .BindAsync(current => store.EnsureGrantableAsync(
                    request.Body.Scopes, ApiKeyResponse.ModeOf(current), cancellationToken)
                .BindAsync(() => store.UpdateAsync(request.Id,
                    new UpdateKeycloakApiKey(request.Body.Name, request.Body.Scopes, request.Body.ExpiresAt),
                    cancellationToken)));
    }
}
