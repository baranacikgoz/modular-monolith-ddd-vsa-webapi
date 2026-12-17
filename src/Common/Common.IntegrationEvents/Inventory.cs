using Common.Domain;

namespace Common.IntegrationEvents;

/// <summary>A warehouse confirmed a stock reservation: its quantity must leave the product's on-hand stock.</summary>
[BusinessTerm("Depo stok rezervasyonunu onayladı")]
public sealed record StockReservationCommittedIntegrationEvent(DefaultIdType ReservationId, DefaultIdType ProductId, int Quantity)
    : IntegrationEvent;

/// <summary>A product's on-hand quantity fell below its low stock threshold. Raised once per crossing, not per movement below.</summary>
[BusinessTerm("Ürün stoğu düşük stok eşiğinin altına indi")]
public sealed record StockLowThresholdCrossedIntegrationEvent(DefaultIdType ProductId, int QuantityOnHand, int LowStockThreshold)
    : IntegrationEvent;

/// <summary>A product's on-hand quantity is back at or above its low stock threshold.</summary>
[BusinessTerm("Ürün stoğu düşük stok eşiğine veya üstüne geri çıktı")]
public sealed record StockLowThresholdRecoveredIntegrationEvent(DefaultIdType ProductId, int QuantityOnHand, int LowStockThreshold)
    : IntegrationEvent;

/// <summary>
///     Consumed within Inventory itself, used as a queue message: the stock of a store's products changed (or a
///     mark waited too long), so the warehouse of this connection should be sent the current quantities. Every quantity
///     change of a save collects one, and the events of one connection collected in one save are written once: the
///     consumer pushes whatever is dirty when it runs, so one message stands for all of them.
/// </summary>
[BusinessTerm("Depoya güncel stok miktarlarının gönderilmesi gerekiyor")]
public sealed record StockPushDueIntegrationEvent(DefaultIdType ConnectionId) : IntegrationEvent, ICoalescableIntegrationEvent
{
    string? ICoalescableIntegrationEvent.CoalesceKey => ConnectionId.ToString();
}

/// <summary>
///     Consumed within Inventory itself, used as a queue message: a warehouse connection was created, so it knows none of its
///     store's stock yet and every stock level of the store has to be marked for a first full push. A message for a connection
///     that is gone or no longer active is a no-op.
/// </summary>
[BusinessTerm("Yeni depo bağlantısı için mağazanın tüm stoğu ilk gönderime işaretlenecek")]
public sealed record StockPushInitialMarkRequestedIntegrationEvent(DefaultIdType ConnectionId) : IntegrationEvent;

/// <summary>Queue message of one bulk stock adjustment job. Carries only the job id: the job row holds everything else, and a
/// message for a job that is no longer Queued is a no-op.</summary>
[BusinessTerm("Toplu stok düzeltme işi çalıştırılacak")]
public sealed record StockBulkAdjustRequestedIntegrationEvent(DefaultIdType JobId) : IntegrationEvent;

/// <summary>
///     Consumed within Inventory itself, used as a queue message: the release of this reservation was attempted and its
///     outcome was never recorded, so the warehouse system is asked what became of it. A message for a reservation that no
///     longer has a pending release attempt is a no-op.
/// </summary>
[BusinessTerm("Sonucu kaydedilmemiş rezervasyon serbest bırakma denemesi depoya sorulacak")]
public sealed record StockReleaseReconcileRequestedIntegrationEvent(DefaultIdType ReservationId) : IntegrationEvent;

/// <summary>
///     Consumed within Inventory itself, used as a queue message: the listed warehouse connections may store a secret under an
///     encryption key that is no longer the current one, so each stored value is checked and rewritten under the current key.
///     One message is one page of at most InventoryOptions.SweepPageSize connections and carries only ids, never a secret. A
///     connection whose values are all under the current key is left alone, so a repeated or late message is a no-op.
/// </summary>
[BusinessTerm("Depo bağlantılarının saklanan gizli bilgileri güncel anahtarla yeniden korunacak")]
public sealed record WarehouseSecretsReprotectRequestedIntegrationEvent(IReadOnlyCollection<DefaultIdType> ConnectionIds) : IntegrationEvent;
