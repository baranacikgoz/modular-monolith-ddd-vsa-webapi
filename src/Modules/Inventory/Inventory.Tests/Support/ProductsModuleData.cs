using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Common.Tests.Helpers;
using Xunit;

namespace Inventory.Tests.Support;

/// <summary>A store of the Products module, as its own endpoint answered it.</summary>
internal sealed record SeededProductsStore(DefaultIdType Id, string Name);

/// <summary>A product of the Products module, as its own endpoint was asked to create it.</summary>
internal sealed record SeededProduct(DefaultIdType Id, DefaultIdType StoreId, string Name);

/// <summary>
///     Seeds Products through its real HTTP endpoints: Inventory.Tests deliberately does not reference Products.Domain,
///     see the module boundary rule. The caller of <paramref name="client" /> ends up owning what is created.
/// </summary>
internal static class ProductsModuleData
{
    public static async Task<SeededProductsStore> CreateStoreAsync(HttpClient client, JsonSerializerOptions options)
    {
        var name = TestData.CompanyName();
        var response = await client.PostAsJsonAsync(
            new Uri("/v1/stores/my", UriKind.Relative),
            new Products.Endpoints.Stores.v1.My.Create.Request(name, TestData.Sentence(), TestData.FullAddress()));
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        var store = await response.Content.ReadFromJsonAsync<Products.Endpoints.Stores.v1.My.Create.Response>(options);

        return new SeededProductsStore(store!.Id.Value, name);
    }

    public static async Task<SeededProduct> AddProductAsync(
        HttpClient client, JsonSerializerOptions options, DefaultIdType storeId, int quantity = 100, decimal price = 9.99m)
    {
        var templateResponse = await client.PostAsJsonAsync(
            new Uri("/v1/product-templates", UriKind.Relative),
            new Products.Endpoints.ProductTemplates.v1.Create.Request
            {
                Brand = TestData.CompanyName(), Model = TestData.ProductName(), Color = TestData.Color()
            });
        Assert.True(templateResponse.IsSuccessStatusCode, await templateResponse.Content.ReadAsStringAsync());
        var template = await templateResponse.Content.ReadFromJsonAsync<Products.Endpoints.ProductTemplates.v1.Create.Response>(options);

        // Built as a plain anonymous object (raw Guid, not the typed ProductTemplateId) because
        // StronglyTypedIdReadOnlyJsonConverter.Write throws NotImplementedException - it only supports
        // reading a strongly-typed id back out of a response, never serializing one into a request. Same
        // workaround MyAddProductTests uses for this exact property.
        var name = TestData.ProductName();
        var addProductJson = JsonSerializer.Serialize(new
        {
            productTemplateId = template!.Id.Value,
            name,
            description = TestData.Sentence(),
            quantity,
            price
        });
        using var addProductContent = new StringContent(addProductJson, Encoding.UTF8, "application/json");
        var productResponse = await client.PostAsync(
            new Uri($"/v1/stores/{storeId}/products", UriKind.Relative), addProductContent);
        Assert.True(productResponse.IsSuccessStatusCode, await productResponse.Content.ReadAsStringAsync());
        var product = await productResponse.Content.ReadFromJsonAsync<Products.Endpoints.Stores.v1.AddProduct.Response>(options);

        return new SeededProduct(product!.Id.Value, storeId, name);
    }

    public static async Task DeactivateStoreAsync(HttpClient client, DefaultIdType storeId)
    {
        var response = await client.PostAsync(new Uri($"/v1/stores/{storeId}/deactivate", UriKind.Relative), content: null);
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
    }
}
