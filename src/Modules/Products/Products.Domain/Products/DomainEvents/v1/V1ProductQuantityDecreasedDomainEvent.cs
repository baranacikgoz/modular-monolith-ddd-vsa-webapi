using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Products.DomainEvents.v1;

[BusinessTerm("Ürün adedi azaltıldı")]
public sealed record V1ProductQuantityDecreasedDomainEvent(ProductId ProductId, int Quantity) : DomainEvent;
