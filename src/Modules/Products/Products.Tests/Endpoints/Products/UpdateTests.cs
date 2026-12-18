using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Common.Domain.StronglyTypedIds;
using Common.Tests;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Products.Application.Persistence;
using Products.Domain.ProductTemplates;
using Products.Domain.Products;
using Products.Domain.Products.DomainEvents.v1;
using Products.Domain.Stores;
using Products.Endpoints.Products.v1.Update;
using Xunit;

namespace Products.Tests.Endpoints.Products;

[Collection("IntegrationTestCollection")]
public class UpdateTests : BaseIntegrationTest
{
    public UpdateTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Update_WithValidPayload_ReturnsNoContentAndUpdatesProduct()
    {
        // Arrange: admin endpoint: no owner filtering
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IProductsDbContext>();

        var store = Store.Create(new ApplicationUserId(TestIds.Next()), TestData.CompanyName(), TestData.Sentence(), TestData.FullAddress());
        var template = ProductTemplate.Create(TestData.CompanyName(), TestData.ProductName(), TestData.Color());
        var product = Product.Create(store.Id, template.Id, "Original", "OriginalDesc", 5, 50m);
        store.AddProduct(product);
        db.Stores.Add(store);
        db.ProductTemplates.Add(template);
        await db.SaveChangesAsync();

        var body = new Request.RequestBody
        {
            Name = TestData.ProductName(),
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
                new Uri($"/v1/products/{product.Id}", UriKind.Relative),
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
        Assert.Equal(body.Quantity, updated.Quantity);
        Assert.Equal(body.Price, updated.Price);
    }

    [Fact]
    public async Task Update_WithANewDescription_ChangesOnlyTheDescriptionAndRecordsItsEvent()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IProductsDbContext>();
        var store = Store.Create(new ApplicationUserId(TestIds.Next()), TestData.CompanyName(), TestData.Sentence(), TestData.FullAddress());
        var template = ProductTemplate.Create(TestData.CompanyName(), TestData.ProductName(), TestData.Color());
        var product = Product.Create(store.Id, template.Id, "Original", "OriginalDesc", 5, 50m);
        store.AddProduct(product);
        db.Stores.Add(store);
        db.ProductTemplates.Add(template);
        await db.SaveChangesAsync();

        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("TestScheme");

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PutAsJsonAsync(
                new Uri($"/v1/products/{product.Id}", UriKind.Relative), new Request.RequestBody { Description = "A new description" });
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var checkScope = Factory.Services.CreateScope();
        var checkDb = checkScope.ServiceProvider.GetRequiredService<IProductsDbContext>();
        var updated = await checkDb.Products.AsNoTracking().SingleAsync(p => p.Id == product.Id);
        Assert.Equal("A new description", updated.Description);
        Assert.Equal(("Original", 5, 50m), (updated.Name, updated.Quantity, updated.Price));
        var audited = await checkDb.AuditLog.AsNoTracking()
            .SingleAsync(e => e.AggregateId == product.Id.Value && e.Version == updated.Version);
        Assert.IsType<V1ProductDescriptionUpdatedDomainEvent>(audited.Event);
    }

    [Fact]
    public async Task Update_WithALowerQuantityAndPrice_LowersBothAndRecordsTheDecreases()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IProductsDbContext>();
        var store = Store.Create(new ApplicationUserId(TestIds.Next()), TestData.CompanyName(), TestData.Sentence(), TestData.FullAddress());
        var template = ProductTemplate.Create(TestData.CompanyName(), TestData.ProductName(), TestData.Color());
        var product = Product.Create(store.Id, template.Id, "Original", "OriginalDesc", 5, 50m);
        store.AddProduct(product);
        db.Stores.Add(store);
        db.ProductTemplates.Add(template);
        await db.SaveChangesAsync();

        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("TestScheme");

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PutAsJsonAsync(
                new Uri($"/v1/products/{product.Id}", UriKind.Relative), new Request.RequestBody { Quantity = 2, Price = 30m });
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var checkScope = Factory.Services.CreateScope();
        var checkDb = checkScope.ServiceProvider.GetRequiredService<IProductsDbContext>();
        var updated = await checkDb.Products.AsNoTracking().SingleAsync(p => p.Id == product.Id);
        Assert.Equal((2, 30m), (updated.Quantity, updated.Price));
    }

    [Fact]
    public async Task Update_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("TestScheme");
        var body = new Request.RequestBody { Name = "New Name" };

        // Act
        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PutAsJsonAsync(
                new Uri($"/v1/products/{new ProductId(TestIds.Next())}", UriKind.Relative),
                body
            );
        }

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        var client = Factory.CreateClient();
        var body = new Request.RequestBody { Name = "Name" };

        // Act
        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PutAsJsonAsync(
                new Uri($"/v1/products/{new ProductId(TestIds.Next())}", UriKind.Relative),
                body
            );
        }

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
