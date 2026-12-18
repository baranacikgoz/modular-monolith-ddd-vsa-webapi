using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.Products;
using Common.Tests.Scenarios;
using Microsoft.Extensions.DependencyInjection;
using Products.Infrastructure.InterModuleRequestHandlers;
using Products.Tests.Support;
using Xunit;

namespace Products.Tests.InterModuleRequestHandlers;

/// <summary>
///     The two ways a test reaches the products page handler as its act: through the request client, as another module
///     does, and by calling the handler the container builds. Both name the same entry point.
/// </summary>
public class GetProductsPageRequestScenarioTests(IntegrationTestWebAppFactory factory) : ProductsIntegrationTest(factory)
{
    [Fact]
    public async Task SendAsync_ThroughTheRequestClient_ReturnsTheNewestProductsAndIsTheCallOfTheProductsPageHandler()
    {
        await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser, "P1", "P2", "P3");
        var client = Scope.ServiceProvider.GetRequiredService<IInterModuleRequestClient<GetProductsPageRequest, GetProductsPageResponse>>();

        GetProductsPageResponse page;
        using (Act())
        {
            page = await client.SendAsync(new GetProductsPageRequest(null, 2), CancellationToken.None);
        }

        Assert.Equal(2, page.Products.Count);
        Assert.NotNull(page.NextAfterProductId);
    }

    [Fact]
    public async Task RequestHandlerAsync_OfTheHandlerTheContainerBuilds_ReturnsTheNewestProductsAndIsTheCallOfTheProductsPageHandler()
    {
        await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser, "P1", "P2", "P3");

        GetProductsPageResponse page;
        using (Act())
        {
            page = await ScenarioActs.RequestHandlerAsync<GetProductsPageRequestHandler, GetProductsPageRequest, GetProductsPageResponse>(
                Factory.Services, new GetProductsPageRequest(null, 2));
        }

        Assert.Equal(2, page.Products.Count);
        Assert.NotNull(page.NextAfterProductId);
    }
}
