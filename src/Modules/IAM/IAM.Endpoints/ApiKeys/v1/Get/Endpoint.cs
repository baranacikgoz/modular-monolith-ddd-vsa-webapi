using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Domain.ResultMonad;
using IAM.Application.Keycloak;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace IAM.Endpoints.ApiKeys.v1.Get;

internal static class Endpoint
{
    internal static void MapEndpoint(RouteGroupBuilder apiKeysApiGroup)
    {
        apiKeysApiGroup
            .MapGet("{id}", GetApiKeyAsync)
            .WithDescription("Get one API key.")
            .RequireScope(KeycloakScopes.ApiKeys.View)
            .Produces<ApiKeyResponse>()
            .TransformResultTo<ApiKeyResponse>();
    }

    private static async Task<Result<ApiKeyResponse>> GetApiKeyAsync(
        [AsParameters] ApiKeyIdRequest request,
        IKeycloakApiKeyStore store,
        CancellationToken cancellationToken)
    {
        var key = await store.GetAsync(request.Id, cancellationToken);
        return key.Map(ApiKeyResponse.From);
    }
}
