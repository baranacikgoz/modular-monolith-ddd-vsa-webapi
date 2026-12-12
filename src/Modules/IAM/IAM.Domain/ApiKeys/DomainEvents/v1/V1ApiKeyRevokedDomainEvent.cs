using Common.Domain.Events;

namespace IAM.Domain.ApiKeys.DomainEvents.v1;

public sealed record V1ApiKeyRevokedDomainEvent(ApiKeyId ApiKeyId, DateTimeOffset RevokedAt) : DomainEvent;
