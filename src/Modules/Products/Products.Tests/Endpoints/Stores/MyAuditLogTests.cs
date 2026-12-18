using System.Net;
using System.Text.Json;
using Common.Domain.StronglyTypedIds;
using Common.Tests.Helpers;
using Products.Domain.Stores.DomainEvents.v1;
using Products.Tests.Support;
using Xunit;

namespace Products.Tests.Endpoints.Stores;

public class MyAuditLogTests(IntegrationTestWebAppFactory factory) : ProductsIntegrationTest(factory)
{
    private static readonly Uri Route = new("/v1/stores/my/audit-log?PageNumber=1&PageSize=10", UriKind.Relative);

    [Fact]
    public async Task MyAuditLog_OfMyStore_ReturnsItsHistoryNewestFirstAndNotAnotherStores()
    {
        var seeded = await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser);
        await ProductsSeed.StoreWithProductsAsync(Db, new ApplicationUserId(TestIds.Next()));
        seeded.Store.Update("Renamed", null, null);
        await Db.SaveChangesAsync();

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().GetAsync(Route);
        }

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var types = json.RootElement.GetProperty("data").EnumerateArray()
            .Select(item => item.GetProperty("eventType").GetString()).ToList();
        Assert.Equal([nameof(V1StoreNameUpdatedDomainEvent), nameof(V1StoreCreatedDomainEvent)], types);
    }

    [Fact]
    public async Task MyAuditLog_WithoutAStore_Returns404()
    {
        await ProductsSeed.StoreWithProductsAsync(Db, new ApplicationUserId(TestIds.Next()));

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().GetAsync(Route);
        }

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
