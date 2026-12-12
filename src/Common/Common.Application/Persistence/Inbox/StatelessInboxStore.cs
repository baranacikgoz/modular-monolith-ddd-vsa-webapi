namespace Common.Application.Persistence.Inbox;

/// <summary>
///     Inbox for a consumer that commits nothing to a database (IAM's Keycloak calls). There is no transaction to
///     join, so nothing is marked and nothing is cleaned up; such a consumer keeps only the cache pre-filter of
///     <c>IntegrationEventHandlerBase</c> and must be idempotent on its own (an idempotent third-party call, a
///     conditional write). Register it explicitly in that module's installer. A consumer that writes to its module's
///     database injects the transactional <c>IInboxStore&lt;TDbContext&gt;</c> of <c>AddModuleDbContext</c> instead.
/// </summary>
public sealed class StatelessInboxStore : IInboxStore
{
    public static StatelessInboxStore Instance { get; } = new();

    public void Mark(string consumerName, DefaultIdType messageId)
    {
        // No transaction to join: nothing to mark.
    }

    public Task SaveIfPendingAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    public Task<int> CleanupAsync(DateTimeOffset olderThan, int batchSize, CancellationToken cancellationToken)
    {
        return Task.FromResult(0);
    }
}
