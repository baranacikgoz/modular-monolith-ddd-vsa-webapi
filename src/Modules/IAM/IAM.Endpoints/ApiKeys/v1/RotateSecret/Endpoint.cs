using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Application.Logging;
using Common.Domain.ResultMonad;
using IAM.Application.Keycloak;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace IAM.Endpoints.ApiKeys.v1.RotateSecret;

internal static class Endpoint
{
    internal static void MapEndpoint(RouteGroupBuilder apiKeysApiGroup)
    {
        apiKeysApiGroup
            .MapPost("{id}/rotate", RotateApiKeyAsync)
            .WithDescription("Issue a new secret for an API key. The old key stops working and the new one is returned once.")
            .RequireScope(KeycloakScopes.ApiKeys.Manage)
            .Produces<ApiKeySecretResponse>()
            .RedactResponseBodyInLogs()
            .TransformResultTo<ApiKeySecretResponse>();
    }

    private static async Task<Result<ApiKeySecretResponse>> RotateApiKeyAsync(
        [AsParameters] ApiKeyIdRequest request,
        IKeycloakApiKeyStore store,
        CancellationToken cancellationToken)
    {
        var key = await store.RotateSecretAsync(request.Id, cancellationToken);
        return key.Map(value => new ApiKeySecretResponse { Id = request.Id, Key = value });
    }
}
