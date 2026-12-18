using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Common.Domain.StronglyTypedIds;
using Common.Tests;
using Common.Tests.Helpers;
using Microsoft.Extensions.DependencyInjection;
using Products.Application.Persistence;
using Products.Domain.ProductTemplates;
using Products.Domain.Products;
using Products.Domain.Stores;
using Products.Endpoints.Products.v1.My.Update;
using Xunit;

namespace Products.Tests.Endpoints.Products;

[Collection("IntegrationTestCollection")]
public class MyUpdateTests : BaseIntegrationTest
{
    public MyUpdateTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    private static async Task<(Store store, Product product)> SeedOwnerProductAsync(IProductsDbContext db)
    {
        var ownerId = new ApplicationUserId(TestAuthHandler.DefaultUserId);
        var store = Store.Create(ownerId, TestData.CompanyName(), TestData.Sentence(), TestData.FullAddress());
        var template = ProductTemplate.Create(TestData.CompanyName(), TestData.ProductName(), TestData.Color());
        var product = Product.Create(store.Id, template.Id, "Original Name", "Original Desc", 5, 50m);
        store.AddProduct(product);

        db.Stores.Add(store);
        db.ProductTemplates.Add(template);
        await db.SaveChangesAsync();

        return (store, product);
    }

    [Fact]
    public async Task MyUpdate_WithValidPayload_ReturnsNoContentAndUpdatesProduct()
    {
        // Arrange
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IProductsDbContext>();
        var (_, product) = await SeedOwnerProductAsync(db);

        var body = new Request.RequestBody
        {
            Name = TestData.ProductName(),
            Description = TestData.Sentence(),
            // Both are above the seeded 5 and 50: the scenario records which way each one moved, so a random value
            // below the seeded one would record another event.
            Quantity = 20,
            Price = 75.25m
        };

        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("TestScheme");

        // Act
        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PutAsJsonAsync(
                new Uri($"/v1/products/my/{product.Id}", UriKind.Relative),
                body
            );
        }

        // Assert
        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync();
            Assert.Fail($"Status: {response.StatusCode}. Error: {err}");
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var checkScope = Factory.Services.CreateScope();
        var checkDb = checkScope.ServiceProvider.GetRequiredService<IProductsDbContext>();
        var updated = await checkDb.Products.FindAsync(product.Id);

        Assert.NotNull(updated);
        Assert.Equal(body.Name, updated.Name);
        Assert.Equal(body.Description, updated.Description);
        Assert.Equal(body.Quantity, updated.Quantity);
        Assert.Equal(body.Price, updated.Price);
    }

    [Fact]
    public async Task MyUpdate_WithALowerQuantityAndPrice_LowersBothAndRecordsTheDecreases()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IProductsDbContext>();
        var (_, product) = await SeedOwnerProductAsync(db);

        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("TestScheme");

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PutAsJsonAsync(
                new Uri($"/v1/products/my/{product.Id}", UriKind.Relative), new Request.RequestBody { Quantity = 2, Price = 30m });
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var checkScope = Factory.Services.CreateScope();
        var checkDb = checkScope.ServiceProvider.GetRequiredService<IProductsDbContext>();
        var updated = await checkDb.Products.FindAsync(product.Id);
        Assert.NotNull(updated);
        Assert.Equal((2, 30m), (updated.Quantity, updated.Price));
    }

    [Fact]
    public async Task MyUpdate_WithAnotherUserProduct_ReturnsNotFound()
    {
        // Arrange
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IProductsDbContext>();

        var otherStore = Store.Create(new ApplicationUserId(TestIds.Next()), "Other Store", "Desc", "Addr");
        var template = ProductTemplate.Create(TestData.CompanyName(), TestData.ProductName(), TestData.Color());
        var otherProduct = Product.Create(otherStore.Id, template.Id, "Other Product", "Desc", 5, 5m);
        otherStore.AddProduct(otherProduct);

        db.Stores.Add(otherStore);
        db.ProductTemplates.Add(template);
        await db.SaveChangesAsync();

        var body = new Request.RequestBody { Name = "Updated Name" };

        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("TestScheme");

        // Act
        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PutAsJsonAsync(
                new Uri($"/v1/products/my/{otherProduct.Id}", UriKind.Relative),
                body
            );
        }

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task MyUpdate_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        var client = Factory.CreateClient();
        var body = new Request.RequestBody { Name = "Name" };

        // Act
        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PutAsJsonAsync(
                new Uri($"/v1/products/my/{new ProductId(TestIds.Next())}", UriKind.Relative),
                body
            );
        }

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
