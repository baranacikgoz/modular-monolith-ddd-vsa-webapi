using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Products.DomainEvents.v1;

[BusinessTerm("Üründen görsel kaldırıldı")]
public sealed record V1ProductImageRemovedDomainEvent(ProductId ProductId, ProductImageId ImageId, string ObjectKey) : DomainEvent;
