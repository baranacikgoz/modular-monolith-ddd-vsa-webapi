using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Stores.DomainEvents.v1;

[BusinessTerm("Mağaza askıya alındı")]
public sealed record V1StoreSuspendedDomainEvent(StoreId StoreId) : DomainEvent;
