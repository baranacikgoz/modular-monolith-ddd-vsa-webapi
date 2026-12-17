using Common.Domain;
using Common.Domain.Events;

namespace Inventory.Domain.StockReservations.DomainEvents.v1;

[BusinessTerm("Stok rezervasyonu serbest bırakıldı")]
public sealed record V1StockReservationReleasedDomainEvent(
    StockReservationId StockReservationId,
    DefaultIdType ProductId,
    int Quantity,
    DateTimeOffset ReleasedAt) : DomainEvent;
