---
paths:
  - "src/Modules/*/*.Endpoints/**"
  - "src/Modules/*/*.Application/**"
  - "src/Modules/*/*.Domain/**"
  - "src/Modules/*/*.Infrastructure/**"
  - "src/Common/Common.IntegrationEvents/**"
  - "src/Common/Common.InterModuleRequests/**"
  - "src/Host/**"
---

## 6. Cross-module and events

Whether a change may use a call, an event or a projection: §14.

### Events

- Never change a shipped `V{n}...DomainEvent`, not even by a nullable member: add `V{n+1}` and keep the old one, because the audit log reads it back by type name. Integration events are exempt.
- Never put an entity, a value object or a domain enum into a domain event: take a snapshot record nested in the event.
- Never reshape an event to keep a value out of the audit log: mark it `[property: PiiData]` or `[property: SensitiveData]`.
- Never raise before the mutation is done, and never build the event from the state after it.
- Never depend on delivery order: a consumer that needs it carries the source version (`UpsertIfNewerAsync`).
- Never give two consumers the same class name, in any module: queue and idempotency key are named after the class alone.
- Never add a domain event, an integration event or an inter-module request without `[BusinessTerm("...")]`: one Turkish line that names the type in the business's own words, never an endpoint (`BusinessTermTests`).
- Never coalesce an event that reports one fact per item. `ICoalescableIntegrationEvent` is for a trigger whose consumer recomputes from the current state.

### Copies of another module's data

- Never read the source module on a request path. The copy is a `ProjectionEntity`, fed through `UpsertIfNewerAsync` and healed by a `ProjectionReconciliationJob` through the source's pager request, which no request path may use.
- Never treat a missing row of an access copy as access.
- Never return an unbounded id list from a cross-module filter: cap it and say `IsTruncated`.

### Calls between modules

`InterModuleRequestHandlerDefinition` gives a handler no retry and the timeout its caller waits. A timeout reaches the client as 503 with `Retry-After`, a fault as 502 without it.

### Third parties

- Never retry a state-changing call whose outcome can be unknown. Save an attempt marker first and send the local id as the idempotency key. A timeout leaves the marker, and a reconcile call resolves it. Only an explicit "no such record" in the body lets the marker go, never a bare 404.
- Never call the third party from a sweep: it publishes, a consumer calls.
- Never let one refused item hold back a batch: halve the batch, count the attempts of the item, park it. A throttle or an outage stops the run with every mark in place.
- Never verify a webhook with one global secret, and never apply a delivery twice: a unique index on (connection, delivery id), saved with the effect.

A consumer has no request culture: the text of an alert is written in the default culture.
