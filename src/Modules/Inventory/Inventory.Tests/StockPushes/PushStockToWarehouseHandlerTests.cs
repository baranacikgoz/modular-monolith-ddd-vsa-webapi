using Common.Tests.Helpers;
using System.Net;
using Common.Application.Persistence.Inbox;
using Common.Infrastructure.Outbound;
using Common.IntegrationEvents;
using Common.Tests;
using Inventory.Application.Persistence;
using Inventory.Domain.StockPushes;
using Inventory.Domain.WarehouseConnections;
using Inventory.Infrastructure.Gateway;
using Inventory.Infrastructure.StockPushes;
using Inventory.Tests.Support;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

namespace Inventory.Tests.StockPushes;

[Collection("IntegrationTestCollection")]
public class PushStockToWarehouseHandlerTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        factory.Warehouse.Reset();
        factory.Warehouse.Responder = _ => FakeWarehouseHandler.Json(HttpStatusCode.OK, new { confirmationReference = "wh-batch" });
    }

    [Fact]
    public async Task Consume_DueEvent_PushesTheStoresMarksOnceEvenWhenDeliveredAgain()
    {
        var store = await StockPushTestData.SeedStoreAsync(Factory.Services);
        await StockPushTestData.ReceiveAsync(Factory.Services, store.StockLevels.Single().Id, 5);
        var @event = new StockPushDueIntegrationEvent(store.Connection!.Id.Value);

        await ConsumerHarness.DeliverAsync<PushStockToWarehouseHandler, StockPushDueIntegrationEvent>(Factory.Services, @event);
        using (Act())
        {
            await ConsumerHarness.DeliverAsync<PushStockToWarehouseHandler, StockPushDueIntegrationEvent>(Factory.Services, @event);
        }

        Assert.Single(factory.Warehouse.Requests);
        Assert.Empty(await StockPushTestData.DirtyItemsAsync(Factory.Services));
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();
        Assert.True(await db.Set<ProcessedMessage>().AsNoTracking()
            .AnyAsync(m => m.ConsumerName == nameof(PushStockToWarehouseHandler) && m.MessageId == @event.Id));
    }

    private async Task<SeededStore> SeedStoreWithMarkedStockAsync(WarehouseProvider provider = WarehouseProvider.JsonApi)
    {
        var store = await StockPushTestData.SeedStoreAsync(Factory.Services, provider: provider);
        await StockPushTestData.ReceiveAsync(Factory.Services, store.StockLevels.Single().Id, 5);
        return store;
    }

    private Task ConsumeAsync(SeededStore store)
    {
        return ConsumerHarness.DeliverAsync<PushStockToWarehouseHandler, StockPushDueIntegrationEvent>(
            Factory.Services, new StockPushDueIntegrationEvent(store.Connection!.Id.Value));
    }

    private async Task<int> DueEventsAsync()
    {
        return (await OutboxQueue.QueuedEventsAsync<StockPushDueIntegrationEvent>(Factory.Services)).Count;
    }

    private async Task<StockPushDirtyItem> SingleMarkAsync()
    {
        return Assert.Single(await StockPushTestData.DirtyItemsAsync(Factory.Services));
    }

    [Fact]
    public async Task Consume_MarkedStock_PushesItsQuantityToTheWarehouseAndClearsTheMark()
    {
        var store = await SeedStoreWithMarkedStockAsync();
        var queuedBefore = await DueEventsAsync();

        using (Act())
        {
            await ConsumeAsync(store);
        }

        var request = Assert.Single(factory.Warehouse.Requests);
        Assert.Contains("\"quantity\":15", request.Body, StringComparison.Ordinal);
        Assert.Empty(await StockPushTestData.DirtyItemsAsync(Factory.Services));
        Assert.Equal(queuedBefore, await DueEventsAsync());
    }

    [Fact]
    public async Task Consume_StockMarkedAgainWhileItWasPushed_KeepsTheMarkAndQueuesAnotherPush()
    {
        var store = await SeedStoreWithMarkedStockAsync();
        var queuedBefore = await DueEventsAsync();
        var markedOn = HostNow;
        factory.Warehouse.Responder = _ =>
        {
            StockPushTestData.MarkAsync(Factory.Services, store.StockLevels.Single(), store.StoreId, markedOn).GetAwaiter().GetResult();
            return FakeWarehouseHandler.Json(HttpStatusCode.OK, new { confirmationReference = "wh-batch" });
        };

        using (Act())
        {
            await ConsumeAsync(store);
        }

        await SingleMarkAsync();
        Assert.Equal(queuedBefore + 1, await DueEventsAsync());
    }

    [Fact]
    public async Task Consume_WarehouseRejectingTheItem_CountsTheAttemptAgainstItAndQueuesNothing()
    {
        var store = await SeedStoreWithMarkedStockAsync();
        var queuedBefore = await DueEventsAsync();
        factory.Warehouse.Responder = _ => new HttpResponseMessage(HttpStatusCode.BadRequest);

        using (Act())
        {
            await ConsumeAsync(store);
        }

        Assert.Equal(1, (await SingleMarkAsync()).PushAttempts);
        Assert.Equal(queuedBefore, await DueEventsAsync());
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.OK)] // an answer without a reference
    public async Task Consume_WarehouseThatCannotTakeThePush_KeepsTheMarkUncountedAndQueuesNothing(HttpStatusCode answer)
    {
        var store = await SeedStoreWithMarkedStockAsync();
        var queuedBefore = await DueEventsAsync();
        factory.Warehouse.Responder = _ => new HttpResponseMessage(answer);

        using (Act())
        {
            await ConsumeAsync(store);
        }

        Assert.Single(factory.Warehouse.Requests);
        Assert.Equal(0, (await SingleMarkAsync()).PushAttempts);
        Assert.Equal(queuedBefore, await DueEventsAsync());
    }

    [Fact]
    public async Task Consume_WarehouseNotAnswering_KeepsTheMarkUncountedAndQueuesNothing()
    {
        var store = await SeedStoreWithMarkedStockAsync();
        var queuedBefore = await DueEventsAsync();
        factory.Warehouse.Responder = _ => throw new HttpRequestException("Connection reset.");

        using (Act())
        {
            await ConsumeAsync(store);
        }

        Assert.Equal(0, (await SingleMarkAsync()).PushAttempts);
        Assert.Equal(queuedBefore, await DueEventsAsync());
    }

    [Fact]
    public async Task Consume_WarehouseAddressRefusedAtConnect_KeepsTheMarkUncountedAndQueuesNothing()
    {
        var store = await SeedStoreWithMarkedStockAsync();
        var queuedBefore = await DueEventsAsync();
        factory.Warehouse.Responder = _ => throw new HttpRequestException(
            "Refused.", OutboundAddressRefusedException.ForHost("warehouse.internal"));

        using (Act())
        {
            await ConsumeAsync(store);
        }

        Assert.Equal(0, (await SingleMarkAsync()).PushAttempts);
        Assert.Equal(queuedBefore, await DueEventsAsync());
    }

    [Fact]
    public async Task Consume_OpenCircuitOfTheConnection_SendsNothingAndKeepsTheMark()
    {
        var store = await SeedStoreWithMarkedStockAsync();
        factory.Warehouse.Responder = _ => new HttpResponseMessage(HttpStatusCode.InternalServerError);
        await WarehouseConnectionTestData.TripCircuitAsync(Factory.Services, store.Connection!);
        factory.Warehouse.Reset();
        var queuedBefore = await DueEventsAsync();

        using (Act())
        {
            await ConsumeAsync(store);
        }

        Assert.Empty(factory.Warehouse.Requests);
        Assert.Equal(0, (await SingleMarkAsync()).PushAttempts);
        Assert.Equal(queuedBefore, await DueEventsAsync());
    }

    [Fact]
    public async Task Consume_DeactivatedConnection_SendsNothingAndKeepsTheMarkUncounted()
    {
        var store = await SeedStoreWithMarkedStockAsync();
        await WarehouseConnectionTestData.DeactivateAsync(Factory.Services, store.Connection!.Id);

        using (Act())
        {
            await ConsumeAsync(store);
        }

        Assert.Empty(factory.Warehouse.Requests);
        Assert.Equal(0, (await SingleMarkAsync()).PushAttempts);
    }

    [Fact]
    public async Task Consume_CredentialSealedUnderAnUnknownKey_CountsTheAttemptWithoutCallingTheWarehouse()
    {
        var store = await SeedStoreWithMarkedStockAsync();
        await WarehouseConnectionTestData.SealCredentialUnderAsync(Factory.Services, store.Connection!.Id, WarehouseSecretKeys.Stranger);

        using (Act())
        {
            await ConsumeAsync(store);
        }

        Assert.Empty(factory.Warehouse.Requests);
        Assert.Equal(1, (await SingleMarkAsync()).PushAttempts);
    }

    [Fact]
    public async Task Consume_DummyConnectionOnAProductionHost_CountsTheAttemptAndPushesNothing()
    {
        var store = await SeedStoreWithMarkedStockAsync(WarehouseProvider.Dummy);
        factory.ActsAsProduction = true;
        try
        {
            using (Act())
            {
                await ConsumeAsync(store);
            }
        }
        finally
        {
            factory.ActsAsProduction = false;
        }

        Assert.Equal(1, (await SingleMarkAsync()).PushAttempts);
    }

    [Fact]
    public async Task Consume_WhileAnotherRunHoldsTheConnection_SendsNothingAndKeepsTheMark()
    {
        var store = await SeedStoreWithMarkedStockAsync();
        await using var scope = Factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();
        await db.Database.OpenConnectionAsync();
        Assert.True(await StockPushLease.TryAcquireAsync(db, store.Connection!.Id, CancellationToken.None));

        using (Act())
        {
            await ConsumeAsync(store);
        }

        await StockPushLease.ReleaseAsync(db, store.Connection.Id);
        Assert.Empty(factory.Warehouse.Requests);
        await SingleMarkAsync();
    }

    [Fact]
    public void Definition_PrefetchCountAndConcurrentMessageLimitAreTheOptionsValue()
    {
        var definition = new PushStockToWarehouseHandlerDefinition(TestInventoryOptions.Wrapped(o => o.StockPushConcurrentMessageLimit = 3));
        var endpoint = Substitute.For<IReceiveEndpointConfigurator>();

        ((IConsumerDefinition<PushStockToWarehouseHandler>)definition).Configure(
            endpoint, Substitute.For<IConsumerConfigurator<PushStockToWarehouseHandler>>(), Substitute.For<IRegistrationContext>());

        Assert.Equal(3, endpoint.PrefetchCount);
        Assert.Equal(3, endpoint.ConcurrentMessageLimit);
    }

    /// <summary>The consumer is picked up by the Host's assembly scan; this is the check that a rename or a moved namespace does not silently drop its queue.</summary>
    [Fact]
    public void Host_HasAReceiveEndpointForTheConsumer()
    {
        var health = Factory.Services.GetRequiredService<IBusControl>().CheckHealth();

        Assert.Contains(health.Endpoints.Keys, name => name.EndsWith($"/{nameof(PushStockToWarehouseHandler)}", StringComparison.Ordinal));
    }
}
