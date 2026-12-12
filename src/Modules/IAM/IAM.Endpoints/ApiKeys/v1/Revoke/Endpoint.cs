using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Domain.ResultMonad;
using Common.Infrastructure.Persistence.Extensions;
using IAM.Application.Persistence;
using IAM.Domain.ApiKeys;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace IAM.Endpoints.ApiKeys.v1.Revoke;

internal static class Endpoint
{
    internal static void MapEndpoint(RouteGroupBuilder apiKeysApiGroup)
    {
        apiKeysApiGroup
            .MapPost("{id}/revoke", RevokeApiKeyAsync)
            .WithDescription("Revoke an API key for good. Revoking a revoked key changes nothing.")
            .RequireScope(KeycloakScopes.ApiKeys.Revoke)
            .Produces(StatusCodes.Status204NoContent)
            .TransformResultToNoContentResponse();
    }

    private static async Task<Result> RevokeApiKeyAsync(
        [AsParameters] Request request,
        IIamDbContext dbContext,
        TimeProvider timeProvider,
        CancellationToken cancellationToken)
    {
        return await dbContext
            .ApiKeys
            .TagWith(nameof(RevokeApiKeyAsync), request.Id)
            .Where(k => k.Id == request.Id)
            .SingleAsResultAsync(nameof(ApiKey), cancellationToken)
            .TapAsync(apiKey => apiKey.Revoke(timeProvider.GetUtcNow()))
            .TapAsync(async _ => await dbContext.SaveChangesAsync(cancellationToken));
    }
}
