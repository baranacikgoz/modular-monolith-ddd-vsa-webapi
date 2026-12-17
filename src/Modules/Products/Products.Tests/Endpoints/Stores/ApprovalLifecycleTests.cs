using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Common.Application.Pagination;
using Common.IntegrationEvents;
using Common.Domain.StronglyTypedIds;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Products.Domain.Stores;
using Products.Tests.Support;
using Xunit;
using GetApplicationResponse = Products.Endpoints.Stores.v1.GetApplication.Response;
using ListApplicationsResponse = Products.Endpoints.Stores.v1.ListApplications.Response;
using MyGetResponse = Products.Endpoints.Stores.v1.My.Get.Response;
using SearchResponse = Products.Endpoints.Stores.v1.Search.Response;

namespace Products.Tests.Endpoints.Stores;

public class ApprovalLifecycleTests(IntegrationTestWebAppFactory factory) : ProductsIntegrationTest(factory)
{
    private async Task<Store> SeedAsync(StoreStatus status, ApplicationUserId? owner = null)
    {
        var store = Store.Apply(owner ?? new ApplicationUserId(TestIds.Next()), $"Store {TestIds.Token()}", "Description", "Address");
        store.ClearEvents();

        // Walk the status through the aggregate, the only place that changes it.
        if (status is StoreStatus.Active or StoreStatus.Suspended or StoreStatus.Inactive)
        {
            store.Approve();
        }

        if (status == StoreStatus.Suspended)
        {
            store.Suspend();
        }

        if (status == StoreStatus.Inactive)
        {
            store.Deactivate();
        }

        store.ClearEvents();
        Db.Stores.Add(store);
        await Db.SaveChangesAsync();
        return store;
    }

    private async Task<StoreStatus> StatusOfAsync(StoreId id)
    {
        return await Db.Stores.AsNoTracking().Where(s => s.Id == id).Select(s => s.Status).SingleAsync();
    }

    private static async Task<string?> ErrorKeyAsync(HttpResponseMessage response)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("errorKey").GetString();
    }

    private static Uri Route(StoreId id, string action) => new($"/v1/stores/{id}/{action}", UriKind.Relative);

    [Fact]
    public async Task Approve_PendingStore_ActivatesItAndQueuesTheApprovedEventForTheOwner()
    {
        var owner = new ApplicationUserId(TestIds.Next());
        var store = await SeedAsync(StoreStatus.PendingApproval, owner);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().PostAsync(Route(store.Id, "approve"), content: null);
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(StoreStatus.Active, await StatusOfAsync(store.Id));
        var approved = Assert.Single((await OutboxEventsAsync()).OfType<StoreApprovedIntegrationEvent>());
        Assert.Equal(store.Id.Value, approved.StoreId);
        Assert.Equal(owner, approved.OwnerId);
    }

    [Fact]
    public async Task Approve_InactiveStore_ReturnsConflictAndPublishesNothing()
    {
        var store = await SeedAsync(StoreStatus.Inactive);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().PostAsync(Route(store.Id, "approve"), content: null);
        }

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("NotPendingApproval", await ErrorKeyAsync(response));
        Assert.Empty(await OutboxEventsAsync());
    }

    [Fact]
    public async Task Approve_WithoutAuthentication_ReturnsUnauthorized()
    {
        var store = await SeedAsync(StoreStatus.PendingApproval);

        HttpResponseMessage response;
        using (Act())
        {
            response = await Factory.CreateClient().PostAsync(Route(store.Id, "approve"), content: null);
        }

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Suspend_ActiveStore_SuspendsIt()
    {
        var store = await SeedAsync(StoreStatus.Active);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().PostAsync(Route(store.Id, "suspend"), content: null);
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(StoreStatus.Suspended, await StatusOfAsync(store.Id));
    }

    [Fact]
    public async Task Suspend_PendingStore_ReturnsConflict()
    {
        var store = await SeedAsync(StoreStatus.PendingApproval);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().PostAsync(Route(store.Id, "suspend"), content: null);
        }

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("NotActive", await ErrorKeyAsync(response));
    }

    [Fact]
    public async Task Reinstate_SuspendedStore_ActivatesIt()
    {
        var store = await SeedAsync(StoreStatus.Suspended);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().PostAsync(Route(store.Id, "reinstate"), content: null);
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(StoreStatus.Active, await StatusOfAsync(store.Id));
    }

    [Fact]
    public async Task Reinstate_DeactivatedStore_ReturnsConflict()
    {
        var store = await SeedAsync(StoreStatus.Inactive);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().PostAsync(Route(store.Id, "reinstate"), content: null);
        }

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("NotSuspended", await ErrorKeyAsync(response));
    }

    [Fact]
    public async Task Deactivate_SuspendedStore_ClosesItForGood()
    {
        var store = await SeedAsync(StoreStatus.Suspended);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().PostAsync(Route(store.Id, "deactivate"), content: null);
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(StoreStatus.Inactive, await StatusOfAsync(store.Id));
    }

    [Fact]
    public async Task ListApplications_ReturnsOnlyPendingStoresOldestFirst()
    {
        var first = await SeedAsync(StoreStatus.PendingApproval);
        await SeedAsync(StoreStatus.Active);
        var second = await SeedAsync(StoreStatus.PendingApproval);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().GetAsync(new Uri("/v1/stores/applications?PageNumber=1&PageSize=10", UriKind.Relative));
        }

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.Content.ReadFromJsonAsync<PaginationResponse<ListApplicationsResponse>>(JsonSerializerOptions);
        Assert.Equal([first.Id, second.Id], page!.Data.Select(a => a.Id));
    }

    [Theory]
    [InlineData(StoreStatus.PendingApproval)]
    [InlineData(StoreStatus.Suspended)]
    [InlineData(StoreStatus.Inactive)]
    public async Task Get_StoreNotActive_ReturnsNotFound(StoreStatus status)
    {
        var store = await SeedAsync(status);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().GetAsync(new Uri($"/v1/stores/{store.Id}", UriKind.Relative));
        }

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetApplication_PendingStore_ReturnsTheApplication()
    {
        var owner = new ApplicationUserId(TestIds.Next());
        var store = await SeedAsync(StoreStatus.PendingApproval, owner);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().GetAsync(new Uri($"/v1/stores/applications/{store.Id}", UriKind.Relative));
        }

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var application = await response.Content.ReadFromJsonAsync<GetApplicationResponse>(JsonSerializerOptions);
        Assert.Equal(store.Id, application!.Id);
        Assert.Equal(owner, application.OwnerId);
        Assert.Equal(store.Name, application.Name);
        Assert.Equal("Description", application.Description);
        Assert.Equal("Address", application.Address);
        Assert.Equal(StoreStatus.PendingApproval, application.Status);
    }

    [Theory]
    [InlineData(StoreStatus.Active)]
    [InlineData(StoreStatus.Suspended)]
    [InlineData(StoreStatus.Inactive)]
    public async Task GetApplication_StoreThatIsNotAnApplication_ReturnsNotFound(StoreStatus status)
    {
        var store = await SeedAsync(status);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().GetAsync(new Uri($"/v1/stores/applications/{store.Id}", UriKind.Relative));
        }

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetApplication_WithoutAuthentication_ReturnsUnauthorized()
    {
        var store = await SeedAsync(StoreStatus.PendingApproval);

        HttpResponseMessage response;
        using (Act())
        {
            response = await Factory.CreateClient().GetAsync(new Uri($"/v1/stores/applications/{store.Id}", UriKind.Relative));
        }

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    /// <summary>Search lists what Get answers: only Active stores. An application, a suspended store and a closed one are out.</summary>
    [Theory]
    [InlineData(StoreStatus.PendingApproval)]
    [InlineData(StoreStatus.Suspended)]
    [InlineData(StoreStatus.Inactive)]
    public async Task Search_StoreNotActive_IsNotListed(StoreStatus status)
    {
        var notActive = await SeedAsync(status);
        var active = await SeedAsync(StoreStatus.Active);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().GetAsync(new Uri("/v1/stores/search?PageNumber=1&PageSize=50", UriKind.Relative));
        }

        var page = await response.Content.ReadFromJsonAsync<PaginationResponse<SearchResponse>>(JsonSerializerOptions);
        Assert.NotNull(page);
        Assert.Contains(page.Data, s => s.Id == active.Id);
        Assert.DoesNotContain(page.Data, s => s.Id == notActive.Id);
        Assert.All(page.Data, s => Assert.Equal(StoreStatus.Active, s.Status));
    }

    [Fact]
    public async Task MyGet_ForAnApplicant_ShowsThatTheStoreIsPending()
    {
        await SeedAsync(StoreStatus.PendingApproval, DefaultUser);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().GetAsync(new Uri("/v1/stores/my", UriKind.Relative));
        }

        var store = await response.Content.ReadFromJsonAsync<MyGetResponse>(JsonSerializerOptions);
        Assert.Equal(StoreStatus.PendingApproval, store!.Status);
    }
}
