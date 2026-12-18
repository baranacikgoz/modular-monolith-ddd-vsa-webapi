using Common.Domain;
using Common.Domain.Events;

namespace Inventory.Domain.StockReservations.DomainEvents.v1;

[BusinessTerm("Stok rezervasyonunun süresi doldu")]
public sealed record V1StockReservationExpiredDomainEvent(
    StockReservationId StockReservationId,
    DefaultIdType ProductId,
    int Quantity,
    DateTimeOffset ExpiredAt) : DomainEvent;
