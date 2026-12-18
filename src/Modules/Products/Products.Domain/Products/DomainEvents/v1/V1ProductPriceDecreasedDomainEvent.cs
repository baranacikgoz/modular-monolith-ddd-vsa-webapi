using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Products.DomainEvents.v1;

[BusinessTerm("Ürün fiyatı düşürüldü")]
public sealed record V1ProductPriceDecreasedDomainEvent(ProductId ProductId, decimal Price) : DomainEvent;
