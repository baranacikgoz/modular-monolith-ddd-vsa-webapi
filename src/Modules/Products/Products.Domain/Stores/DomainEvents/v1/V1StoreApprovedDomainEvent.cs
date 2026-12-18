using Common.Domain;
using Common.Domain.Events;
using Common.Domain.StronglyTypedIds;

namespace Products.Domain.Stores.DomainEvents.v1;

[BusinessTerm("Mağaza başvurusu onaylandı")]
public sealed record V1StoreApprovedDomainEvent(StoreId StoreId, ApplicationUserId OwnerId) : DomainEvent;
