using Common.IntegrationEvents;
using Common.Tests;
using Common.Tests.Helpers;
using Inventory.Application.IntegrationEventHandlers;
using Inventory.Application.Persistence;
using Inventory.Domain.StockLevels;
using Inventory.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Inventory.Tests.IntegrationEventHandlers;

[Collection("IntegrationTestCollection")]
public class CreateStockLevelOnProductCreatedTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private Task DeliverAsync(ProductCreatedIntegrationEvent @event)
    {
        return ConsumerHarness.DeliverAsync<CreateStockLevelOnProductCreatedHandler, ProductCreatedIntegrationEvent>(
            Factory.Services, @event);
    }

    private async Task<List<StockLevel>> StockLevelsOfAsync(DefaultIdType productId)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();
        return await db.StockLevels.AsNoTracking().Where(s => s.ProductId == productId).ToListAsync();
    }

    [Fact]
    public async Task Consume_ProductWithoutAStockLevel_CreatesOneHoldingTheQuantityOfTheEvent()
    {
        var productId = TestIds.Next();

        using (Act())
        {
            await DeliverAsync(new ProductCreatedIntegrationEvent(productId, "Widget", "A widget", 5));
        }

        var stockLevel = Assert.Single(await StockLevelsOfAsync(productId));
        Assert.Equal(5, stockLevel.QuantityOnHand);
    }

    [Fact]
    public async Task Consume_ProductThatAlreadyHasAStockLevel_CreatesNoSecondOneAndKeepsTheQuantity()
    {
        var productId = TestIds.Next();
        await StockLevelTestData.SeedStockLevelAsync(Factory.Services, quantityOnHand: 2, productId: productId);

        using (Act())
        {
            await DeliverAsync(new ProductCreatedIntegrationEvent(productId, "Widget", "A widget", 5));
        }

        var stockLevel = Assert.Single(await StockLevelsOfAsync(productId));
        Assert.Equal(2, stockLevel.QuantityOnHand);
    }
}
