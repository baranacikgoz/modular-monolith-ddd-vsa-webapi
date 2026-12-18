using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Products.DomainEvents.v1;

[BusinessTerm("Ürün fiyatı artırıldı")]
public sealed record V1ProductPriceIncreasedDomainEvent(ProductId ProductId, decimal Price) : DomainEvent;
