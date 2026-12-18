using Common.Domain;
using Common.Domain.Events;

namespace Inventory.Domain.WarehouseConnections.DomainEvents.v1;

[BusinessTerm("Depo bağlantısının erişim bilgileri değiştirildi")]
public sealed record V1WarehouseConnectionCredentialsReplacedDomainEvent(WarehouseConnectionId WarehouseConnectionId) : DomainEvent;
