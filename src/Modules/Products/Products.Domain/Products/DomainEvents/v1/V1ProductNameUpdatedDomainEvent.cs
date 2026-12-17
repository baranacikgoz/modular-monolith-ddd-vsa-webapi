using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Products.DomainEvents.v1;

[BusinessTerm("Ürün adı güncellendi")]
public sealed record V1ProductNameUpdatedDomainEvent(ProductId ProductId, string Name) : DomainEvent;
