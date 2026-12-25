using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Domain.ResultMonad;
using Common.Infrastructure.Persistence.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Products.Application.Persistence;
using Products.Domain.Stores;

namespace Products.Endpoints.Stores.v1.Update;

internal static class Endpoint
{
    internal static void MapEndpoint(RouteGroupBuilder storesApiGroup)
    {
        storesApiGroup
            .MapPut("{id}", UpdateStoreAsync)
            .WithDescription("Update a store.")
            .RequireScope(KeycloakScopes.Stores.Update)
            .TransformResultToNoContentResponse();
    }

    private static async Task<Result> UpdateStoreAsync(
        [AsParameters] Request request,
        IProductsDbContext dbContext,
        CancellationToken cancellationToken)
    {
        return await dbContext
            .Stores
            .TagWithCallSite()
            .Where(s => s.Id == request.Id)
            .SingleAsResultAsync(nameof(Store), cancellationToken)
            .TapAsync(store => store.Update(request.Body.Name, request.Body.Description, request.Body.Address))
            .TapAsync(async _ => await dbContext.SaveChangesAsync(cancellationToken));
    }
}
