using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Products.DomainEvents.v1;

[BusinessTerm("Ürün açıklaması güncellendi")]
public sealed record V1ProductDescriptionUpdatedDomainEvent(ProductId ProductId, string Description) : DomainEvent;
