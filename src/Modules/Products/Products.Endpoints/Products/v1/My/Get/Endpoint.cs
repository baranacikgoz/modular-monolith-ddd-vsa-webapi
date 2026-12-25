using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Domain.ResultMonad;
using Common.Infrastructure.Persistence.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Products.Application.Persistence;
using Products.Domain.Products;

namespace Products.Endpoints.Products.v1.My.Get;

internal static class Endpoint
{
    internal static void MapEndpoint(RouteGroupBuilder myProductsApiGroup)
    {
        myProductsApiGroup
            .MapGet("my/{id}", GetMyProductAsync)
            .WithDescription("Get my product.")
            .RequireScope(KeycloakScopes.Products.ViewOwn)
            .TransformResultTo<Response>();
    }

    private static async Task<Result<Response>> GetMyProductAsync(
        [AsParameters] Request request,
        ICurrentUser currentUser,
        IProductsDbContext dbContext,
        CancellationToken cancellationToken)
    {
        return await dbContext
            .Products
            .TagWithCallSite()
            .Where(p => p.Store.OwnerId == currentUser.Id && p.Id == request.Id)
            .Select(p => new Response
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Sku = p.Sku,
                Attributes = p.Attributes,
                PackageDimensions = (object?)p.PackageDimensions == null
                    ? null
                    : new PackageDimensionsResponse(
                        p.PackageDimensions.LengthCm, p.PackageDimensions.WidthCm, p.PackageDimensions.HeightCm, p.PackageDimensions.WeightKg),
                Quantity = p.Quantity,
                CreatedBy = p.CreatedBy,
                CreatedOn = p.CreatedOn,
                LastModifiedBy = p.LastModifiedBy,
                LastModifiedOn = p.LastModifiedOn
            })
            .SingleAsResultAsync(resourceName: nameof(Product), cancellationToken);

    }
}
