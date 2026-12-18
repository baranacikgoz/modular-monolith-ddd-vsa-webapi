using Common.Domain;
using Common.Domain.Events;

namespace Inventory.Domain.WarehouseConnections.DomainEvents.v1;

[BusinessTerm("Depodan gelen bildirimlerin doğrulama anahtarı yenilendi")]
public sealed record V1WarehouseConnectionWebhookSecretRotatedDomainEvent(WarehouseConnectionId WarehouseConnectionId) : DomainEvent;
