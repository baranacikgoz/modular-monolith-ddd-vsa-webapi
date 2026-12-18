using Common.Domain;
using Common.Domain.Events;

namespace Inventory.Domain.StockLevels.DomainEvents.v1;

[BusinessTerm("Düşük stok eşiği değiştirildi")]
public sealed record V1StockLowThresholdChangedDomainEvent(
    StockLevelId StockLevelId,
    DefaultIdType ProductId,
    int PreviousThreshold,
    int NewThreshold
) : DomainEvent;
