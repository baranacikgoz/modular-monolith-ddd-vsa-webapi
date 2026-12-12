using Common.Domain.Events;

namespace IAM.Domain.ApiKeys.DomainEvents.v1;

public sealed record V1ApiKeyCreatedDomainEvent(
    ApiKeyId ApiKeyId,
    string Name,
    IReadOnlyList<string> Scopes,
    DateTimeOffset? ExpiresAt) : DomainEvent;
