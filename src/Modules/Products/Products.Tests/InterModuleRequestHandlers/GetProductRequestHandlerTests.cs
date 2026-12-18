using Common.InterModuleRequests.Products;
using Common.Tests.Helpers;
using Common.Tests.Scenarios;
using Microsoft.EntityFrameworkCore;
using Products.Domain.Stores;
using Products.Infrastructure.InterModuleRequestHandlers;
using Products.Tests.Support;
using Xunit;

namespace Products.Tests.InterModuleRequestHandlers;

public class GetProductRequestHandlerTests(IntegrationTestWebAppFactory factory) : ProductsIntegrationTest(factory)
{
    private async Task<GetProductResponse> ActAsync(DefaultIdType productId)
    {
        using (Act())
        {
            return await ScenarioActs.RequestHandlerAsync<GetProductRequestHandler, GetProductRequest, GetProductResponse>(
                Factory.Services, new GetProductRequest(productId));
        }
    }

    [Fact]
    public async Task HandleAsync_ProductOfAnActiveStore_ReturnsItsNameAndThatTheStoreIsActive()
    {
        var seeded = await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser, "Desk lamp");

        var response = await ActAsync(seeded.Products[0].Id.Value);

        Assert.Equal(new GetProductResponse("Desk lamp", true), response);
    }

    [Fact]
    public async Task HandleAsync_ProductOfASuspendedStore_ReturnsItsNameAndThatTheStoreIsNotActive()
    {
        var seeded = await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser, "Desk lamp");
        await Db.Stores.Where(s => s.Id == seeded.Store.Id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, StoreStatus.Suspended));

        var response = await ActAsync(seeded.Products[0].Id.Value);

        Assert.Equal(new GetProductResponse("Desk lamp", false), response);
    }

    [Fact]
    public async Task HandleAsync_UnknownProduct_ReturnsAnEmptyNameAndAnInactiveStoreInsteadOfThrowing()
    {
        var response = await ActAsync(TestIds.Next());

        Assert.Equal(new GetProductResponse(string.Empty, false), response);
    }
}
