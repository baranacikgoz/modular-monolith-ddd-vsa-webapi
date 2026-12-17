using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Products.DomainEvents.v1;

[BusinessTerm("Ürün adedi artırıldı")]
public sealed record V1ProductQuantityIncreasedDomainEvent(ProductId ProductId, int Quantity) : DomainEvent;
