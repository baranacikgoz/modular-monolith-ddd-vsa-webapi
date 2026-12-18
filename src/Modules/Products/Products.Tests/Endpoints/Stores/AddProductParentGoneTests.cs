using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Common.Domain.StronglyTypedIds;
using Common.IntegrationEvents;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Products.Domain.Products;
using Products.Domain.Products.Errors;
using Products.Domain.ProductTemplates;
using Products.Tests.Support;
using Xunit;

namespace Products.Tests.Endpoints.Stores;

/// <summary>The template is deleted between the read and the save, so the foreign key refuses the product.</summary>
public class AddProductParentGoneTests(IntegrationTestWebAppFactory factory) : ProductsIntegrationTest(factory)
{
    // productTemplateId is written as a raw Guid because the strongly typed id converter only reads.
    private static object Body(ProductTemplate template)
    {
        return new { productTemplateId = template.Id.Value, name = "Lamp", description = "Description", quantity = 1, price = 10m };
    }

    private void DeleteTemplateBeforeTheProductIsSaved(ProductTemplate template)
    {
        ConcurrentWriter.BeforeSaveOf<Product>(
            () => WriteAsAnotherProcessAsync($"""DELETE FROM "Products"."ProductTemplates" WHERE "Id" = {template.Id.Value}"""));
    }

    private async Task AssertRefusedAndNothingAddedAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(ProductErrors.ParentNoLongerExists.Key, json.RootElement.GetProperty("errorKey").GetString());
        Assert.Equal(0, await Db.Products.CountAsync());
        Assert.Empty((await OutboxEventsAsync()).OfType<ProductCreatedIntegrationEvent>());
    }

    [Fact]
    public async Task AddProduct_TemplateDeletedBeforeTheSave_ReturnsConflictAndAddsNothing()
    {
        var seeded = await ProductsSeed.StoreWithProductsAsync(Db, new ApplicationUserId(TestIds.Next()));
        DeleteTemplateBeforeTheProductIsSaved(seeded.Template);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().PostAsJsonAsync(
                new Uri($"/v1/stores/{seeded.Store.Id}/products", UriKind.Relative), Body(seeded.Template));
        }

        await AssertRefusedAndNothingAddedAsync(response);
    }

    [Fact]
    public async Task MyAddProduct_TemplateDeletedBeforeTheSave_ReturnsConflictAndAddsNothing()
    {
        var seeded = await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser);
        DeleteTemplateBeforeTheProductIsSaved(seeded.Template);

        HttpResponseMessage response;
        using (Act())
        {
            response = await AuthorizedClient().PostAsJsonAsync(new Uri("/v1/stores/my/products", UriKind.Relative), Body(seeded.Template));
        }

        await AssertRefusedAndNothingAddedAsync(response);
    }
}
