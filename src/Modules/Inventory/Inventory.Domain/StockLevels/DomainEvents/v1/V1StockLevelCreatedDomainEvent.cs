using Common.Domain;
using Common.Domain.Events;

namespace Inventory.Domain.StockLevels.DomainEvents.v1;

[BusinessTerm("Ürünün stok kaydı açıldı")]
public sealed record V1StockLevelCreatedDomainEvent(
    StockLevelId StockLevelId,
    DefaultIdType ProductId,
    int QuantityOnHand) : DomainEvent;
