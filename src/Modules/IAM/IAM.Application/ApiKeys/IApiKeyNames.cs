using Common.Domain.StronglyTypedIds;

namespace IAM.Application.ApiKeys;

/// <summary>A key acts under its own id, so wherever an actor is named the key has to be found beside the users.</summary>
public interface IApiKeyNames
{
    /// <summary>The names of those ids that belong to a key, revoked ones included.</summary>
    Task<IReadOnlyDictionary<ApplicationUserId, string>> FindAsync(
        IReadOnlyCollection<ApplicationUserId> ids, CancellationToken cancellationToken);
}
