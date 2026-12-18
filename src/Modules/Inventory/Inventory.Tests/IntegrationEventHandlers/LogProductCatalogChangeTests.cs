using Common.IntegrationEvents;
using Common.Tests;
using Common.Tests.Helpers;
using Inventory.Application.IntegrationEventHandlers;
using Inventory.Application.Persistence;
using Inventory.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Inventory.Tests.IntegrationEventHandlers;

[Collection("IntegrationTestCollection")]
public class LogProductCatalogChangeTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task Consume_ProductCreated_OnlyLogsItAndWritesNoInventoryRow()
    {
        var productId = TestIds.Next();

        using (Act())
        {
            await ConsumerHarness.DeliverAsync<LogProductCatalogChangeHandler, ProductCreatedIntegrationEvent>(
                Factory.Services, new ProductCreatedIntegrationEvent(productId, "Widget", "A widget", 5));
        }

        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();
        Assert.False(await db.StockLevels.AnyAsync(s => s.ProductId == productId));
        Assert.False(await db.ProductSummaries.AnyAsync(p => p.ProductId == productId));
    }
}
