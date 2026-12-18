using System.Net;
using System.Net.Http.Json;
using Common.IntegrationEvents;
using Common.Tests;
using Common.Tests.Helpers;
using Inventory.Domain.StockLevels;
using Inventory.Tests.Support;
using Xunit;

namespace Inventory.Tests.Endpoints.StockLevels;

[Collection("IntegrationTestCollection")]
public class AdjustTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private static Uri RouteOf(StockLevelId id) => new($"/v1/stock-levels/{id}/adjust", UriKind.Relative);

    [Fact]
    public async Task Adjust_ValidRequest_ReturnsNoContentAndRecordsTheReasonOnTheLedger()
    {
        var stockLevel = await StockLevelTestData.SeedStockLevelAsync(Factory.Services, quantityOnHand: 10);
        var client = StockLevelTestData.AuthedClient(Factory);

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(RouteOf(stockLevel.Id), new { quantity = -4, reason = "Damaged in storage" });
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(6, (await StockLevelTestData.ReloadStockLevelAsync(Factory.Services, stockLevel.Id)).QuantityOnHand);
        var movement = Assert.Single(await StockLevelTestData.LedgerOfAsync(Factory.Services, stockLevel.Id));
        Assert.Equal(StockMovementType.Adjusted, movement.Type);
        Assert.Equal(-4, movement.Quantity);
        Assert.Equal("Damaged in storage", movement.Reason);
    }

    [Fact]
    public async Task Adjust_CrossingBelowTheThreshold_QueuesTheCrossedIntegrationEvent()
    {
        var stockLevel = await StockLevelTestData.SeedStockLevelAsync(Factory.Services, quantityOnHand: 10, lowStockThreshold: 5);
        var client = StockLevelTestData.AuthedClient(Factory);

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(RouteOf(stockLevel.Id), new { quantity = -6, reason = "Count correction" });
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var queued = await StockLevelTestData.QueuedEventsAsync<StockLowThresholdCrossedIntegrationEvent>(Factory.Services);
        var crossed = Assert.Single(queued, e => e.ProductId == stockLevel.ProductId);
        Assert.Equal(4, crossed.QuantityOnHand);
        Assert.Equal(5, crossed.LowStockThreshold);
    }

    [Fact]
    public async Task Adjust_RecoveringToTheThreshold_QueuesTheRecoveredIntegrationEvent()
    {
        var stockLevel = await StockLevelTestData.SeedStockLevelAsync(Factory.Services, quantityOnHand: 3, lowStockThreshold: 5);
        var client = StockLevelTestData.AuthedClient(Factory);

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(RouteOf(stockLevel.Id), new { quantity = 2, reason = "Count correction" });
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var queued = await StockLevelTestData.QueuedEventsAsync<StockLowThresholdRecoveredIntegrationEvent>(Factory.Services);
        var recovered = Assert.Single(queued, e => e.ProductId == stockLevel.ProductId);
        Assert.Equal(5, recovered.QuantityOnHand);
        Assert.Equal(5, recovered.LowStockThreshold);
    }

    [Fact]
    public async Task Adjust_BeyondTheLargestQuantityAStockLevelCanHold_IsRefusedAndNothingChanges()
    {
        var stockLevel = await StockLevelTestData.SeedStockLevelAsync(Factory.Services, quantityOnHand: int.MaxValue - 1);
        var client = StockLevelTestData.AuthedClient(Factory);

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(RouteOf(stockLevel.Id), new { quantity = 5, reason = "Count correction" });
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("QuantityLimitExceeded", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(int.MaxValue - 1, (await StockLevelTestData.ReloadStockLevelAsync(Factory.Services, stockLevel.Id)).QuantityOnHand);
        Assert.Empty(await StockLevelTestData.LedgerOfAsync(Factory.Services, stockLevel.Id));
    }

    [Fact]
    public async Task Adjust_BelowZero_ReturnsInsufficientStockAndWritesNothing()
    {
        var stockLevel = await StockLevelTestData.SeedStockLevelAsync(Factory.Services, quantityOnHand: 3);
        var client = StockLevelTestData.AuthedClient(Factory);

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(RouteOf(stockLevel.Id), new { quantity = -4, reason = "Count correction" });
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("InsufficientStock", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Empty(await StockLevelTestData.LedgerOfAsync(Factory.Services, stockLevel.Id));
    }

    [Fact]
    public async Task Adjust_UnknownStockLevel_ReturnsNotFound()
    {
        var client = StockLevelTestData.AuthedClient(Factory);

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(RouteOf(new StockLevelId(TestIds.Next())), new { quantity = 1, reason = "Count correction" });
        }

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(0, "Count correction")]
    [InlineData(1, "")]
    public async Task Adjust_ZeroQuantityOrBlankReason_ReturnsBadRequest(int quantity, string reason)
    {
        var stockLevel = await StockLevelTestData.SeedStockLevelAsync(Factory.Services);
        var client = StockLevelTestData.AuthedClient(Factory);

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(RouteOf(stockLevel.Id), new { quantity, reason });
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(await StockLevelTestData.LedgerOfAsync(Factory.Services, stockLevel.Id));
    }

    [Fact]
    public async Task Adjust_StoreWithAWarehouseConnection_QueuesAPushOfItsStock()
    {
        var store = await StockPushTestData.SeedStoreAsync(Factory.Services);
        var client = StockLevelTestData.AuthedClient(Factory);

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PostAsJsonAsync(RouteOf(store.StockLevels.Single().Id), new { quantity = -2, reason = "Damaged" });
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var due = Assert.Single(await StockLevelTestData.QueuedEventsAsync<StockPushDueIntegrationEvent>(Factory.Services));
        Assert.Equal(store.Connection!.Id.Value, due.ConnectionId);
    }
}
