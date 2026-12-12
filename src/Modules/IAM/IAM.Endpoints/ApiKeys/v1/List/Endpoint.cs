using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Application.Pagination;
using Common.Domain.ResultMonad;
using Common.Endpoints;
using Common.Infrastructure.Persistence.Extensions;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.IAM;
using IAM.Application.Persistence;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IAM.Endpoints.ApiKeys.v1.List;

internal static class Endpoint
{
    internal static void MapEndpoint(RouteGroupBuilder apiKeysApiGroup)
    {
        apiKeysApiGroup
            .MapGet("", ListApiKeysAsync)
            .WithDescription("List API keys, newest first, revoked and expired ones included. A raw key is never returned.")
            .RequireScope(KeycloakScopes.ApiKeys.View)
            .Produces<PaginationResponse<Response>>()
            .TransformResultTo<PaginationResponse<Response>>();
    }

    private static async Task<Result<PaginationResponse<Response>>> ListApiKeysAsync(
        [AsParameters] Request request,
        IIamDbContext dbContext,
        IInterModuleRequestClient<GetUsersRequest, GetUsersResponse> usersClient,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        var logger = loggerFactory.CreateLogger(typeof(Endpoint).FullName!);

        return await dbContext
            .ApiKeys
            .AsNoTracking()
            .TagWith(nameof(ListApiKeysAsync))
            .PaginateAsync(
                request: request,
                selector: k => new Response
                {
                    Id = k.Id,
                    Name = k.Name,
                    Hint = k.Hint,
                    Scopes = k.Scopes,
                    ExpiresAt = k.ExpiresAt,
                    RevokedAt = k.RevokedAt,
                    CreatedBy = k.CreatedBy,
                    CreatedOn = k.CreatedOn,
                    LastModifiedBy = k.LastModifiedBy,
                    LastModifiedOn = k.LastModifiedOn
                },
                orderByDescending: k => k.CreatedOn,
                tiebreaker: k => k.Id,
                cancellationToken: cancellationToken)
            .MapAsync(async page =>
            {
                var names = await ActorNames.ResolveAsync(
                    usersClient, page.Data.Select(k => k.CreatedBy), logger, cancellationToken);

                return page with
                {
                    Data = page.Data
                        .Select(k => k with { CreatedByName = k.CreatedBy is { } actor && names.TryGetValue(actor, out var name) ? name : null })
                        .ToList()
                };
            });
    }
}
