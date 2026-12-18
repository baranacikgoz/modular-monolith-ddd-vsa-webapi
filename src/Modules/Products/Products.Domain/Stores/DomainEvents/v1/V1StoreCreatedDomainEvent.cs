using Common.Domain;
using Common.Domain.Events;
using Common.Domain.StronglyTypedIds;

namespace Products.Domain.Stores.DomainEvents.v1;

[BusinessTerm("Mağaza onay beklemeden açıldı")]
public sealed record V1StoreCreatedDomainEvent(
    StoreId StoreId,
    ApplicationUserId OwnerId,
    string Name,
    string Description,
    string Address) : DomainEvent;
