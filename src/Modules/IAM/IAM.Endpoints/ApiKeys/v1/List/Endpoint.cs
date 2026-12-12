using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Application.Pagination;
using Common.Domain.ResultMonad;
using IAM.Application.Keycloak;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace IAM.Endpoints.ApiKeys.v1.List;

internal static class Endpoint
{
    internal static void MapEndpoint(RouteGroupBuilder apiKeysApiGroup)
    {
        apiKeysApiGroup
            .MapGet("", ListApiKeysAsync)
            .WithDescription("List API keys, newest first, revoked ones included.")
            .RequireScope(KeycloakScopes.ApiKeys.View)
            .Produces<PaginationResponse<ApiKeyResponse>>()
            .TransformResultTo<PaginationResponse<ApiKeyResponse>>();
    }

    private static async Task<Result<PaginationResponse<ApiKeyResponse>>> ListApiKeysAsync(
        [AsParameters] Request request,
        IKeycloakApiKeyStore store,
        CancellationToken cancellationToken)
    {
        var page = await store.ListAsync(request.Skip, request.Take, cancellationToken);
        var data = page.Keys.Select(ApiKeyResponse.From).ToList();

        return new PaginationResponse<ApiKeyResponse>(data, page.TotalCount, request.PageNumber, request.PageSize);
    }
}
