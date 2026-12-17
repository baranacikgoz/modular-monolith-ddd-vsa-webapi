using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Stores.DomainEvents.v1;

[BusinessTerm("Mağaza kapatıldı")]
public sealed record V1StoreDeactivatedDomainEvent(StoreId StoreId) : DomainEvent;
