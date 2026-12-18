using Common.Domain;
using Common.Domain.Events;

namespace Inventory.Domain.WarehouseConnections.DomainEvents.v1;

[BusinessTerm("Depo bağlantısı kapatıldı")]
public sealed record V1WarehouseConnectionDeactivatedDomainEvent(WarehouseConnectionId WarehouseConnectionId) : DomainEvent;
