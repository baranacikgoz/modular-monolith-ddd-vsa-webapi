using Common.Domain;
using Common.Domain.Events;

namespace Inventory.Domain.StockReservations.DomainEvents.v1;

[BusinessTerm("Stok rezerve edildi")]
public sealed record V1StockReservationReservedDomainEvent(
    StockReservationId StockReservationId,
    DefaultIdType ProductId,
    int Quantity,
    DateTimeOffset ReservationDeadline) : DomainEvent;
