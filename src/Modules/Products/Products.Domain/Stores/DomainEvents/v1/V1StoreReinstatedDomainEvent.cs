using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Stores.DomainEvents.v1;

[BusinessTerm("Askıya alınan mağaza yeniden açıldı")]
public sealed record V1StoreReinstatedDomainEvent(StoreId StoreId) : DomainEvent;
