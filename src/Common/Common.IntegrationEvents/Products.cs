using Common.Domain;
using Common.Domain.StronglyTypedIds;

namespace Common.IntegrationEvents;

[BusinessTerm("Mağaza açıldı")]
public sealed record StoreCreatedIntegrationEvent(DefaultIdType StoreId, ApplicationUserId OwnerId) : IntegrationEvent;

[BusinessTerm("Ürün oluşturuldu")]
public sealed record ProductCreatedIntegrationEvent(DefaultIdType ProductId, string Name, string Description, int Quantity)
    : IntegrationEvent;

/// <summary>
///     The facts a read model in another module keeps about a product. <paramref name="Version" /> is the Product
///     aggregate version, so a consumer applies it through <c>UpsertIfNewerAsync</c> and drops a late or redelivered
///     event as stale.
/// </summary>
[BusinessTerm("Ürün bilgisi değişti, diğer modüllerin ürün kopyası güncellenecek")]
public sealed record ProductChangedIntegrationEvent(DefaultIdType ProductId, DefaultIdType StoreId, string Name, long Version)
    : IntegrationEvent;

/// <summary>A store passed the approval step; the owner may now act as a store owner.</summary>
[BusinessTerm("Mağaza başvurusu onaylandı")]
public sealed record StoreApprovedIntegrationEvent(DefaultIdType StoreId, ApplicationUserId OwnerId) : IntegrationEvent;

/// <summary>Queue message of one product import job. Carries only the job id: the job row holds everything else, and a
/// message for a job that is no longer Queued is a no-op.</summary>
[BusinessTerm("Toplu ürün içe aktarma işi çalıştırılacak")]
public sealed record ProductImportRequestedIntegrationEvent(DefaultIdType JobId) : IntegrationEvent;

/// <summary>
///     A product was removed with its image rows, or one image row was removed from a product, so these public-store
///     objects are no longer referenced by anything. Products consumes it to delete them: raised in the same save as the
///     removal, so an object is never left behind by a crash between the two, and deleting an object that is already gone is
///     not an error. The consumer keeps a key that an image row points at again by then.
/// </summary>
[BusinessTerm("Hiçbir kayda bağlı olmayan ürün görseli dosyaları silinecek")]
public sealed record ProductImageObjectsOrphanedIntegrationEvent(DefaultIdType ProductId, IReadOnlyList<string> ObjectKeys)
    : IntegrationEvent;

/// <summary>Queue message of one product export job, same contract as <see cref="ProductImportRequestedIntegrationEvent" />.</summary>
[BusinessTerm("Toplu ürün dışa aktarma işi çalıştırılacak")]
public sealed record ProductExportRequestedIntegrationEvent(DefaultIdType JobId) : IntegrationEvent;
