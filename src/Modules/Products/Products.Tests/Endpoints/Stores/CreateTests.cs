using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Common.Domain.StronglyTypedIds;
using Common.IntegrationEvents;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Products.Domain.Stores;
using Products.Domain.Stores.DomainEvents.v1;
using Products.Tests.Support;
using Xunit;
using Response = Products.Endpoints.Stores.v1.Create.Response;

namespace Products.Tests.Endpoints.Stores;

public class CreateTests(IntegrationTestWebAppFactory factory) : ProductsIntegrationTest(factory)
{
    private static readonly Uri Route = new("/v1/stores", UriKind.Relative);

    // ownerId is written as a raw Guid because the strongly typed id converter only reads.
    private static object Body(ApplicationUserId owner) =>
        new { ownerId = owner.Value, name = "Corner Shop", description = "Everyday goods", address = "1 Market Street" };

    [Fact]
    public async Task Create_ForAUserWithoutAStore_OpensAnActiveStoreAndAnnouncesItAndItsAccess()
    {
        var owner = new ApplicationUserId(TestIds.Next());

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().PostAsJsonAsync(Route, Body(owner));
        }

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<Response>(JsonSerializerOptions);
        var store = await Db.Stores.AsNoTracking().SingleAsync(s => s.Id == body!.Id);
        Assert.Equal((owner, "Corner Shop", "Everyday goods", "1 Market Street", StoreStatus.Active),
            (store.OwnerId, store.Name, store.Description, store.Address, store.Status));
        var audit = await Db.AuditLog.AsNoTracking().SingleAsync(e => e.AggregateId == store.Id.Value);
        Assert.IsType<V1StoreCreatedDomainEvent>(audit.Event);
        var events = await OutboxEventsAsync();
        Assert.Single(events.OfType<StoreCreatedIntegrationEvent>());
        Assert.Single(events.OfType<StoreAccessChangedIntegrationEvent>());
    }

    [Fact]
    public async Task Create_ForAUserWhoAlreadyHasAStore_ReturnsConflictAndSavesNothing()
    {
        var owner = new ApplicationUserId(TestIds.Next());
        await ProductsSeed.StoreWithProductsAsync(Db, owner);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().PostAsJsonAsync(Route, Body(owner));
        }

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("ViolatesUniqueConstraint", json.RootElement.GetProperty("errorKey").GetString());
        Assert.Equal(1, await Db.Stores.CountAsync());
    }
}
