using System.Net;
using System.Net.Http.Json;
using Common.Domain.StronglyTypedIds;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Products.Domain.Stores;
using Products.Domain.Stores.DomainEvents.v1;
using Products.Domain.Stores.DomainEvents.v2;
using Products.Tests.Support;
using Xunit;

namespace Products.Tests.Endpoints.Stores;

public class UpdateTests(IntegrationTestWebAppFactory factory) : ProductsIntegrationTest(factory)
{
    [Fact]
    public async Task Update_ActiveStore_ChangesNameDescriptionAndAddressAndRecordsAnEventForEach()
    {
        var seeded = await ProductsSeed.StoreWithProductsAsync(Db, new ApplicationUserId(TestIds.Next()));
        var id = seeded.Store.Id;

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().PutAsJsonAsync(
                new Uri($"/v1/stores/{id}", UriKind.Relative),
                new { name = "Renamed", description = "A new description", address = "2 New Road" });
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var store = await Db.Stores.AsNoTracking().SingleAsync(s => s.Id == id);
        Assert.Equal(("Renamed", "A new description", "2 New Road"), (store.Name, store.Description, store.Address));
        var events = (await Db.AuditLog.AsNoTracking().Where(e => e.AggregateId == id.Value).ToListAsync())
            .Select(e => e.Event.GetType()).ToList();
        Assert.Contains(typeof(V1StoreNameUpdatedDomainEvent), events);
        Assert.Contains(typeof(V1StoreDescriptionUpdatedDomainEvent), events);
        Assert.Contains(typeof(V2StoreAddressUpdatedDomainEvent), events);
    }
}
