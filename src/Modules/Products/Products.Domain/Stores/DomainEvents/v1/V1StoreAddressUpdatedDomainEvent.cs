using Common.Domain;
using Common.Domain.Events;

namespace Products.Domain.Stores.DomainEvents.v1;

[BusinessTerm("Mağaza adresi güncellendi, eski adres kaydı olmayan ilk sürüm")]
public sealed record V1StoreAddressUpdatedDomainEvent(StoreId StoreId, string Address) : DomainEvent;
