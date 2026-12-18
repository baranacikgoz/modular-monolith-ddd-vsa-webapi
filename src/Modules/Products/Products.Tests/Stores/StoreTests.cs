using Common.Domain.StronglyTypedIds;
using Common.Tests.Helpers;
using Products.Domain.Products;
using Products.Domain.ProductTemplates;
using Products.Domain.Stores;
using Products.Domain.Stores.DomainEvents.v1;
using Products.Domain.Stores.DomainEvents.v2;
using Xunit;

namespace Products.Tests.Stores;

public class StoreTests
{
    private readonly ApplicationUserId _ownerId = new(TestIds.Next());
    private const string Name = "Sample Store";
    private const string Description = "Sample Description";
    private const string Address = "Sample Address";

    [Fact]
    public void Create_WithValidParameters_ReturnsStoreAndRaisesEvent()
    {
        // Act
        var store = Store.Create(_ownerId, Name, Description, Address);

        // Assert
        Assert.NotNull(store);
        Assert.Equal(_ownerId, store.OwnerId);
        Assert.Equal(Name, store.Name);
        Assert.Equal(Description, store.Description);
        Assert.Equal(Address, store.Address);
        Assert.Empty(store.Products);

        var events = store.Events;
        Assert.Single(events);
        var @event = Assert.IsType<V1StoreCreatedDomainEvent>(events.First());

        Assert.Equal(store.Id, @event.StoreId);
        Assert.Equal(_ownerId, @event.OwnerId);
        Assert.Equal(Name, @event.Name);
        Assert.Equal(Description, @event.Description);
        Assert.Equal(Address, @event.Address);
    }

    [Fact]
    public void Update_AllProperties_UpdatesPropertiesAndRaisesEvents()
    {
        // Arrange
        var store = Store.Create(_ownerId, Name, Description, Address);
        store.ClearEvents();

        var newName = "Updated Name";
        var newDescription = "Updated Description";
        var newAddress = "Updated Address";

        // Act
        store.Update(newName, newDescription, newAddress);

        // Assert
        Assert.Equal(newName, store.Name);
        Assert.Equal(newDescription, store.Description);
        Assert.Equal(newAddress, store.Address);

        var events = store.Events;
        Assert.Equal(3, events.Count);

        var nameEvent = Assert.IsType<V1StoreNameUpdatedDomainEvent>(events.ElementAt(0));
        Assert.Equal(newName, nameEvent.Name);

        var descEvent = Assert.IsType<V1StoreDescriptionUpdatedDomainEvent>(events.ElementAt(1));
        Assert.Equal(newDescription, descEvent.Description);

        var addressEvent = Assert.IsType<V2StoreAddressUpdatedDomainEvent>(events.ElementAt(2));
        Assert.Equal(newAddress, addressEvent.Address);
        Assert.Equal(Address, addressEvent.PreviousAddress);
    }

    [Fact]
    public void Update_WithSameValues_DoesNotRaiseEvents()
    {
        // Arrange
        var store = Store.Create(_ownerId, Name, Description, Address);
        store.ClearEvents();

        // Act
        store.Update(Name, Description, Address);

        // Assert
        Assert.Empty(store.Events);
    }

    [Fact]
    public void AddProduct_WithValidProduct_AddsToCollectionAndRaisesEvent()
    {
        // Arrange
        var store = Store.Create(_ownerId, Name, Description, Address);
        store.ClearEvents();

        var product = Product.Create(store.Id, new ProductTemplateId(TestIds.Next()), "P", "D", 1, 10m);

        // Act
        store.AddProduct(product);

        // Assert
        Assert.Single(store.Products);
        Assert.Contains(product, store.Products);

        var events = store.Events;
        Assert.Single(events);

        var @event = Assert.IsType<V1ProductAddedToStoreDomainEvent>(events.First());
        Assert.Equal(product.Id, @event.Product.ProductId);
        Assert.Equal(product.Name, @event.Product.Name);
    }

    [Fact]
    public void RemoveProduct_WithExistingProduct_RemovesFromCollectionAndRaisesEvent()
    {
        // Arrange
        var store = Store.Create(_ownerId, Name, Description, Address);
        var product = Product.Create(store.Id, new ProductTemplateId(TestIds.Next()), "P", "D", 1, 10m);
        store.AddProduct(product);
        store.ClearEvents();

        // Act
        store.RemoveProduct(product);

        // Assert
        Assert.Empty(store.Products);

        // Removing the last product cascades a second event (store now empty), on top of the
        // primary removal event - see Store.RemoveProduct.
        var events = store.Events;
        Assert.Equal(2, events.Count);

        var removedEvent = Assert.IsType<V1ProductRemovedFromStoreDomainEvent>(events.First());
        Assert.Equal(product.Id, removedEvent.Product.ProductId);
        Assert.Equal(product.Name, removedEvent.Product.Name);

        Assert.IsType<V1StoreEmptiedDomainEvent>(events.Last());
    }

    [Fact]
    public void RemoveProduct_WithOtherProductsRemaining_DoesNotRaiseStoreEmptiedEvent()
    {
        // Arrange
        var store = Store.Create(_ownerId, Name, Description, Address);
        var product1 = Product.Create(store.Id, new ProductTemplateId(TestIds.Next()), "P1", "D", 1, 10m);
        var product2 = Product.Create(store.Id, new ProductTemplateId(TestIds.Next()), "P2", "D", 1, 10m);
        store.AddProduct(product1);
        store.AddProduct(product2);
        store.ClearEvents();

        // Act
        store.RemoveProduct(product1);

        // Assert
        Assert.Single(store.Products);

        var events = store.Events;
        Assert.Single(events);
        Assert.IsType<V1ProductRemovedFromStoreDomainEvent>(events.Single());
    }
}
