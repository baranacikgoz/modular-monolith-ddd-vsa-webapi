using Common.Domain.Aggregates;
using Common.Domain.StronglyTypedIds;
using IAM.Domain.ApiKeys.DomainEvents.v1;

namespace IAM.Domain.ApiKeys;

public readonly record struct ApiKeyId(DefaultIdType Value) : IStronglyTypedId
{
    public static ApiKeyId New()
    {
        return new ApiKeyId(DefaultIdType.CreateVersion7());
    }

    public override string ToString()
    {
        return Value.ToString();
    }

    public static bool TryParse(string str, out ApiKeyId id)
    {
        return StronglyTypedIdHelper.TryDeserialize(str, out id);
    }
}

/// <summary>
///     A credential of a machine caller. Its id is the caller's identity: what the key writes is recorded under it.
///     Only the hash of the raw key is kept.
/// </summary>
public class ApiKey : AggregateRoot<ApiKeyId>
{
    public ApiKey() : base(new ApiKeyId(DefaultIdType.Empty))
    {
    } // ORMs need parameterless ctor

    public string Name { get; private set; } = string.Empty;

    /// <summary>Lowercase hex SHA-256 of the raw key.</summary>
    public string KeyHash { get; private set; } = string.Empty;

    /// <summary>The first characters of the raw key, so a person can tell keys apart. Not a secret.</summary>
    public string Hint { get; private set; } = string.Empty;

    public IReadOnlyList<string> Scopes { get; private set; } = [];

    public DateTimeOffset? ExpiresAt { get; private set; }

    public DateTimeOffset? RevokedAt { get; private set; }

    public static ApiKey Create(
        string name, string keyHash, string hint, IEnumerable<string> scopes, DateTimeOffset? expiresAt)
    {
        var id = ApiKeyId.New();
        var granted = scopes.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();

        var @event = new V1ApiKeyCreatedDomainEvent(id, name, granted, expiresAt);

        var apiKey = new ApiKey
        {
            Id = id, Name = name, KeyHash = keyHash, Hint = hint, Scopes = granted, ExpiresAt = expiresAt
        };
        apiKey.RaiseEvent(@event);

        return apiKey;
    }

    public void Revoke(DateTimeOffset revokedAt)
    {
        if (RevokedAt is not null)
        {
            return;
        }

        var @event = new V1ApiKeyRevokedDomainEvent(Id, revokedAt);
        RevokedAt = revokedAt;
        RaiseEvent(@event);
    }
}
