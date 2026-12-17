using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Stores.DomainEvents.v1;

[BusinessTerm("Mağaza açıklaması güncellendi")]
public sealed record V1StoreDescriptionUpdatedDomainEvent(StoreId StoreId, string Description) : DomainEvent;
