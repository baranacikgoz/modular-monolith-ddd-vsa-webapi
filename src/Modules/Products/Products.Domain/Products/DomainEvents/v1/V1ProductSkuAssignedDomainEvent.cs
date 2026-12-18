using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Products.DomainEvents.v1;

[BusinessTerm("Ürüne stok kodu (SKU) verildi")]
public sealed record V1ProductSkuAssignedDomainEvent(ProductId ProductId, string Sku) : DomainEvent;
