using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Products.DomainEvents.v1;

[BusinessTerm("Ürüne görsel eklendi")]
public sealed record V1ProductImageAddedDomainEvent(ProductId ProductId, ProductImageId ImageId, string ObjectKey) : DomainEvent;
