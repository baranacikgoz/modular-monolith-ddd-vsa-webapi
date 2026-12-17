using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Stores.DomainEvents.v1;

[BusinessTerm("Mağaza adı güncellendi")]
public sealed record V1StoreNameUpdatedDomainEvent(StoreId StoreId, string Name) : DomainEvent;
