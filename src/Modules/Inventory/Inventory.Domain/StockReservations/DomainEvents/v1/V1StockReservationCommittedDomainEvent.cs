using Common.Domain;
using Common.Domain.Events;

namespace Inventory.Domain.StockReservations.DomainEvents.v1;

[BusinessTerm("Stok rezervasyonu depo onayıyla kesinleşti")]
public sealed record V1StockReservationCommittedDomainEvent(
    StockReservationId StockReservationId,
    DefaultIdType ProductId,
    int Quantity,
    string ProviderReference,
    DateTimeOffset CommittedAt) : DomainEvent;
