using Common.Domain.StronglyTypedIds;
using Common.Tests.Helpers;
using Products.Domain.Products;
using Products.Domain.Products.DomainEvents.v1;
using Products.Domain.ProductTemplates;
using Products.Domain.Stores;
using Xunit;

namespace Products.Tests.Products;

public class ProductSkuTests
{
    private readonly StoreId _storeId = new StoreId(TestIds.Next());
    private readonly ProductTemplateId _templateId = new ProductTemplateId(TestIds.Next());

    [Fact]
    public void Create_WithoutSku_LeavesItEmptyAndRaisesOnlyTheCreatedEvent()
    {
        var product = Product.Create(_storeId, _templateId, "Name", "Description", 1, 10m);

        Assert.Null(product.Sku);
        Assert.IsType<V1ProductCreatedDomainEvent>(Assert.Single(product.Events));
    }

    [Fact]
    public void Create_WithSku_KeepsItAndRaisesTheSkuAssignedEventAfterTheCreatedEvent()
    {
        var product = Product.Create(_storeId, _templateId, "Name", "Description", 1, 10m, "SKU-1");

        Assert.Equal("SKU-1", product.Sku);
        Assert.Collection(
            product.Events,
            first => Assert.IsType<V1ProductCreatedDomainEvent>(first),
            second =>
            {
                var assigned = Assert.IsType<V1ProductSkuAssignedDomainEvent>(second);
                Assert.Equal(product.Id, assigned.ProductId);
                Assert.Equal("SKU-1", assigned.Sku);
                Assert.Equal(2, assigned.Version);
            });
    }

    [Fact]
    public void EveryChangeToAProduct_KeepsTheSkuItWasCreatedWith()
    {
        var store = Store.Create(new ApplicationUserId(TestIds.Next()), "Store", "Description", "Address");
        var product = Product.Create(store.Id, _templateId, "Name", "Description", 1, 10m, "SKU-1");
        store.AddProduct(product);

        Assert.False(store.UpdateProduct(product, "New name", "New description", 7, 25m).IsFailure);
        Assert.False(store.SetProductAttributes(product, [new ProductAttribute("Color", "Red")], 5).IsFailure);
        Assert.False(store.SetProductPackageDimensions(product, PackageDimensions.Create(1, 2, 3, 4).Value!).IsFailure);
        var image = store.AddProductImage(product, "key", "image/png", 10, 5).Value!;
        Assert.False(store.RemoveProductImage(product, image).IsFailure);

        Assert.Equal("SKU-1", product.Sku);
        Assert.Single(product.Events.OfType<V1ProductSkuAssignedDomainEvent>());
    }
}
