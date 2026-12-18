using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Common.Domain.StronglyTypedIds;
using Common.InterModuleRequests.Inventory;
using Common.Tests;
using Common.Tests.Helpers;
using Fault = MassTransit.Fault;
using RequestFaultException = MassTransit.RequestFaultException;
using RequestTimeoutException = MassTransit.RequestTimeoutException;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Products.Application.Persistence;
using Products.Domain.ProductTemplates;
using Products.Domain.Products;
using Products.Domain.Stores;
using Products.Endpoints.Products.v1.Get;
using Xunit;

namespace Products.Tests.Endpoints.Products;

[Collection("IntegrationTestCollection")]
public class GetTests : BaseIntegrationTest
{
    private readonly IntegrationTestWebAppFactory _factory;

    public GetTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Get_WithExistingId_ReturnsProductResponse()
    {
        // Arrange
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IProductsDbContext>();

        var ownerId = new ApplicationUserId(TestIds.Next());
        var store = Store.Create(ownerId, TestData.CompanyName(), TestData.Sentence(), TestData.FullAddress());
        var template = ProductTemplate.Create(TestData.CompanyName(), TestData.ProductName(), TestData.Color());
        var product = Product.Create(store.Id, template.Id, "My Product", "My Desc", 10, 99.99m);
        store.AddProduct(product);
        db.Stores.Add(store);
        db.ProductTemplates.Add(template);
        await db.SaveChangesAsync();

        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("TestScheme");

        // Act
        HttpResponseMessage response;
        using (Act())
        {
            response = await client.GetAsync(new Uri($"/v1/products/{product.Id}", UriKind.Relative));
        }

        // Assert
        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync();
            Assert.Fail($"Status: {response.StatusCode}. Error: {err}");
        }

        var result = await response.Content.ReadFromJsonAsync<Response>(JsonSerializerOptions);
        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
        Assert.Equal("My Product", result.Name);
        Assert.Equal(10, result.Quantity);
        Assert.Equal(99.99m, result.Price);
    }

    [Fact]
    public async Task Get_WhenInventoryFails_ReturnsTheProductWithNothingAvailable()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IProductsDbContext>();

        var store = Store.Create(new ApplicationUserId(TestIds.Next()), TestData.CompanyName(), TestData.Sentence(), TestData.FullAddress());
        var template = ProductTemplate.Create(TestData.CompanyName(), TestData.ProductName(), TestData.Color());
        var product = Product.Create(store.Id, template.Id, "Faulted Product", "My Desc", 10, 99.99m);
        store.AddProduct(product);
        db.Stores.Add(store);
        db.ProductTemplates.Add(template);
        await db.SaveChangesAsync();

        var fault = Substitute.For<Fault>();
        fault.Exceptions.Returns([]);
        var failure = new RequestFaultException(nameof(GetStockLevelRequest), fault);
        _factory.StockLevelClient
            .SendAsync(Arg.Is<GetStockLevelRequest>(r => r.ProductId == product.Id.Value), Arg.Any<CancellationToken>())
            .ThrowsAsync(failure);

        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("TestScheme");

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.GetAsync(new Uri($"/v1/products/{product.Id}", UriKind.Relative));
        }

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<Response>(JsonSerializerOptions);
        Assert.NotNull(result);
        Assert.Equal("Faulted Product", result.Name);
        Assert.Equal(0, result.AvailableQuantity);
    }

    [Fact]
    public async Task Get_WhenInventoryDoesNotAnswer_ReturnsTheProductWithNothingAvailable()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IProductsDbContext>();

        var store = Store.Create(new ApplicationUserId(TestIds.Next()), TestData.CompanyName(), TestData.Sentence(), TestData.FullAddress());
        var template = ProductTemplate.Create(TestData.CompanyName(), TestData.ProductName(), TestData.Color());
        var product = Product.Create(store.Id, template.Id, "Unanswered Product", "My Desc", 10, 99.99m);
        store.AddProduct(product);
        db.Stores.Add(store);
        db.ProductTemplates.Add(template);
        await db.SaveChangesAsync();

        _factory.StockLevelClient
            .SendAsync(Arg.Is<GetStockLevelRequest>(r => r.ProductId == product.Id.Value), Arg.Any<CancellationToken>())
            .ThrowsAsync(new RequestTimeoutException("Inventory did not answer."));

        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("TestScheme");

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.GetAsync(new Uri($"/v1/products/{product.Id}", UriKind.Relative));
        }

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<Response>(JsonSerializerOptions);
        Assert.NotNull(result);
        Assert.Equal("Unanswered Product", result.Name);
        Assert.Equal(0, result.AvailableQuantity);
    }

    [Fact]
    public async Task Get_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("TestScheme");

        // Act
        HttpResponseMessage response;
        using (Act())
        {
            response = await client.GetAsync(new Uri($"/v1/products/{new ProductId(TestIds.Next())}", UriKind.Relative));
        }

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        HttpResponseMessage response;
        using (Act())
        {
            response = await client.GetAsync(new Uri($"/v1/products/{new ProductId(TestIds.Next())}", UriKind.Relative));
        }

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_WithMalformedId_ReturnsBadRequest()
    {
        // Arrange
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("TestScheme");

        // Act
        HttpResponseMessage response;
        using (Act())
        {
            response = await client.GetAsync(new Uri("/v1/products/not-a-guid", UriKind.Relative));
        }

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
