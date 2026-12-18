using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.Inventory;
using Common.Tests;
using Common.Tests.Helpers;
using Inventory.Tests.Support;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Inventory.Tests.InterModuleRequestHandlers;

[Collection("IntegrationTestCollection")]
public class GetStockLevelRequestHandlerTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private IInterModuleRequestClient<GetStockLevelRequest, GetStockLevelResponse> Client =>
        Scope.ServiceProvider.GetRequiredService<IInterModuleRequestClient<GetStockLevelRequest, GetStockLevelResponse>>();

    [Fact]
    public async Task HandleAsync_ProductWithActiveAndCommittedReservations_SubtractsOnlyTheActiveOnesFromAvailable()
    {
        var stockLevel = await StockLevelTestData.SeedStockLevelAsync(Factory.Services, quantityOnHand: 30);
        await WarehouseConnectionTestData.SeedReservationAsync(Factory.Services, stockLevel.ProductId);
        await WarehouseConnectionTestData.SeedReservationAsync(Factory.Services, stockLevel.ProductId, committed: true);
        var client = Client;

        GetStockLevelResponse response;
        using (Act())
        {
            response = await client.SendAsync(new GetStockLevelRequest(stockLevel.ProductId), CancellationToken.None);
        }

        Assert.Equal(30, response.QuantityOnHand);
        Assert.Equal(20, response.AvailableQuantity);
    }

    [Fact]
    public async Task HandleAsync_ProductWithoutAStockLevel_AnswersZeroInsteadOfFailing()
    {
        var client = Client;

        GetStockLevelResponse response;
        using (Act())
        {
            response = await client.SendAsync(new GetStockLevelRequest(TestIds.Next()), CancellationToken.None);
        }

        Assert.Equal(0, response.QuantityOnHand);
        Assert.Equal(0, response.AvailableQuantity);
    }
}
