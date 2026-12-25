---
paths:
  - "src/**"
---

## 1. Platform services

These exist. Never build a second one beside them.

| Need | Use | Never |
| :-- | :-- | :-- |
| Publish | `Aggregate.RaiseEvent(e)`, `outbox.Collect(...)` in a domain event handler | Publish on the bus from application code. Only `OutboxProcessor` and the classes in an `IntegrationEventHandlers` folder name `IPublishEndpoint`, `IBus` or `IBusControl` (`SourceRuleTests`). A module without a database has no outbox, so its integration event handler publishes with `IPublishEndpoint` |
| Consume | `IntegrationEventHandlerBase<T>` with `IInboxStore<I{M}DbContext>` of your own module | Inject the non-generic `IInboxStore`. A module without a database takes `StatelessInboxStore`, and its consumer must be idempotent on its own |
| Save transaction | `OutboxSaveHelper` opens it before it dispatches the domain events, so their handlers run inside it, also one that writes its own SQL | Open, commit or roll back a transaction you did not open |
| Audit | `ApplyAuditingInterceptor`, `AuditLogRetentionService` | Set audit fields or delete `AuditLog` rows by hand |
| Identity | Keycloak. `.RequireScope(KeycloakScopes.X.Y)`, the scope in the realm file first (`keycloak/README.md`). `.RequireAnyScope(...)` where one of several is enough | Call the Keycloak REST API outside `IAM.Infrastructure/Keycloak`. Expect a deployed realm to import a changed file: it does not. Accept a scope for some records beside the one for all of them without checking the record |
| A secret the system reads back | `SecretProtector`, key rotation through `PreviousEncryptionKeys` | Store it in clear, put it on the bus in clear, write crypto by hand. A secret that is only compared is hashed, not encrypted |
| A credential a caller presents | `SecretGenerator` | Invent one |
| User names on a page | `ActorNames.ResolveAsync`, one request per page | Ask per row, or fail the read when IAM does not answer |
| Queued work | `JobRow<TId>`, `JobClaimExtensions`, `JobHousekeepingJob<,>`, §12 | Claim a job with a read followed by a write |
| Files | `IPublicObjectStore`, `IPrivateObjectStore`, `ImageSignature` | Use the S3 SDK in a module, or trust a client's file name or content type |

An administration read asks `-view-all`, the owner's `my` twin asks `-view-own` and runs the same code over the owner's query. A row outside the caller's set is "not found", never "forbidden". A right held by a realm role needs a token that carries the role: a user who was just approved must refresh it.

Telemetry is a `static {M}Telemetry` class registered through `IModule.ActivitySourceNames` and `MeterNames`. A metric counted outside `.TapAsync` also counts failures. Never start a span that adds no insight.
