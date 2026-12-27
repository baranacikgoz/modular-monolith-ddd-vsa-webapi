# Architecture Decision Record

This document holds the *why* behind the architectural decisions in this codebase: the problem each decision solves, the trade-off it carries and where it stops. What the code does is in the code and its tests. It is meant for engineers evaluating the design, contributing to the project, or using it as a starting point.

---

## The Core Problem

The standard industry advice is: *"Build a modular monolith first, extract modules to microservices later when you need to scale them independently."*

In practice, "extract later" is a multi-month infrastructure project disguised as a refactor:

- New Git repository per extracted service
- New CI/CD pipeline per service
- Rewrite every in-process call into an HTTP or gRPC client
- Version the API
- Add retry, timeout, and circuit-breaker logic at every new call site
- Write consumer-driven contract tests
- Wire distributed tracing from scratch across service boundaries
- Handle partial failures that did not exist when the call was in-process
- Onboard new engineers across N repositories instead of one

Teams spend months on this infrastructure. The business feature that triggered the extraction ships late. The codebase that was easy to understand as a monolith is now spread across a dozen repositories that require context-switching to trace a single request.

This architecture removes "extract later" from the equation entirely, because there is nothing to extract.

---

## Design Goals

1. **Develop as a monolith, deploy as separate services**: same codebase, same binary, one environment variable controls the process topology.
2. **Boundaries enforced by the compiler, not convention**: a developer cannot accidentally create a cross-module dependency that the build does not catch.
3. **Communication contracts that survive split deployment without rewriting**: the call site that works in-process must work cross-process identically.
4. **Complexity arrives when the business earns it**: a shared database with a schema per module, a single binary and a single pipeline are the defaults. Running modules as separate processes is a config change (`EnabledModules`). A database per module is not: every module context shares one data source built from the single `DatabaseOptions.ConnectionString`, so giving a module its own database takes a code change, and a separate binary or pipeline takes build and delivery work.

---

## Key Decisions

### 1. Configuration-driven module loading

**Decision:** The host activates only the modules listed in `ModulesOptions.EnabledModules`. No module registers itself through a hardcoded call.

**Why:** Hardcoded registration means the process topology is a code decision. Making it a configuration decision means the same binary can run as a full monolith (`"*"`), a two-module subset (`["IAM", "Products"]`), or a single-module isolated process, with zero code changes, at deploy time.

---

### 2. Two module tiers: `IModule` and `ICoreModule`

**Decision:** Outbox and BackgroundJobs implement `ICoreModule` and load on every instance regardless of configuration. All other modules are opt-in.

**Why:** Outbox and BackgroundJobs are not business modules, they are the platform. Every instance that performs database writes uses `BaseDbContext`, which atomically writes domain events to `OutboxMessages` in the same transaction as the aggregate state change. For that to work, the Outbox module's EF configuration, `IOutboxDbContext`, and interceptors must be registered in DI on every writing instance, not because the Outbox processor needs to run everywhere, but because the transactional write infrastructure is a dependency of the module's own `DbContext`. BackgroundJobs manages scheduled infrastructure work. Requiring operators to remember to include both in every deployment configuration would be an error surface that serves no purpose.

---

### 3. `IInterModuleRequestClient<TRequest, TResponse>` as the only synchronous cross-module communication path

**Decision:** Direct method calls, shared services and HTTP between modules are not permitted. There is exactly one client implementation, and it always routes through MassTransit over RabbitMQ, whether the handler is in the same process or a remote one.

**Why:** The caller's code is identical in both topologies. When a module is moved to its own process, nothing at the call site changes: the communication contract was remote-ready from the first line of code written.

**Failure semantics:** because the call can always cross a process boundary, it is built to fail like one, with no retry and a timeout equal to what the caller waits. A caller that only enriches a response with another module's answer (the stock level on a product read) degrades instead of failing.

---

### 4. IntegrationEvents

**Decision:** When a significant state change occurs, the module collects an `IntegrationEvent` declared in `Common.IntegrationEvents` into the outbox, and other modules react independently. No module calls into another module to trigger this: it fires an event and forgets. Consumers never implement `IConsumer<T>` directly, because the base class carries the idempotency guarantee (see decision 10).

**Why:** This is a reactive pattern, not a communication pattern. The publishing module does not know or care who (if anyone) consumes the event. Consumers are decoupled from producers at every level: compile time, runtime, and deployment. A new module can start reacting to an existing event without any change to the publishing module.

**Contrast with `IInterModuleRequestClient`:** Use `IInterModuleRequestClient` when the caller needs a response and drives the interaction. Use `IntegrationEvents` when a module announces that something happened and other modules decide what to do about it.

**A third option, the projection:** when a module reads another module's data on its request path, keep a local read model fed by that module's events instead of calling it. Reserve the synchronous request for calls where the answer is needed before the caller can proceed and where the request makes no sense while the source module is down.

---

### 5. Transactional Outbox

**Decision:** No application code calls `IPublishEndpoint` directly. Domain events are written to `OutboxMessages` in the same database transaction as the aggregate state change, and a background processor publishes them.

**Why:** Calling `IPublishEndpoint` directly from application code creates a dual-write problem: the database write and the publish are two separate operations. If the process crashes between them, the state is saved but the event is never published, or the event is published but the state change is rolled back. Writing the outbox row atomically with the aggregate means either both commit or neither does. The transaction opens before the domain event handlers run, so a handler that writes with SQL of its own (a counter, a dirty mark) commits or rolls back with the change that raised the event.

**Tradeoff:** if a processor crashes after claiming and before publishing, the claim expires and another instance publishes the row, which can deliver an event twice. That is acceptable by design because every consumer is idempotent (decision 10), and in exchange a slow or down broker can never hold database connections or locks. For the same reason delivery order is not guaranteed (decision 11).

---

### 6. Each module owns its own `DbContext`

**Decision:** Each module defines its own `DbContext` interface and implementation (IAM owns no database, it brokers Keycloak). No module accesses another module's `DbContext`.

**Why:** This enforces data boundary ownership at the application layer. The data isolation exists architecturally before it exists physically: the day a module gets its own database, no other module's code has to change, because none of them reads its tables.

**Default:** Development and the PoC use a single shared Postgres database with a schema per module. Today all module contexts share one data source built from one connection string (goal 4), so a physical split is a code change in the persistence setup, not a configuration change.

**Tradeoff:** Cross-module queries that would be trivial with a shared `DbContext` (a JOIN across module tables) must instead be satisfied via `IInterModuleRequestClient` or event-driven denormalization. This adds friction to reads that span module boundaries, intentionally, because that friction signals that the read is crossing a bounded context and should be reconsidered.

---

### 7. DDD on writes, VSA on reads

**Decision:** Write operations go through an aggregate method that raises a domain event. Read operations are a direct projection to a DTO.

**Why:** Writes need invariant protection. Aggregates enforce business rules, raise domain events, and make the state transition explicit. Reads have no invariants to protect, they just need to be fast and return the right shape. Forcing reads through an aggregate adds indirection with no benefit. Direct projection to DTOs via `.Select()` is more readable, more performant, and easier to tune.

---

### 8. Compiler-enforced module boundaries

**Decision:** A module project never references another module project. Cross-module contracts are declared in `Common.IntegrationEvents` and `Common.InterModuleRequests`, which every module may depend on.

**Why:** Convention-based boundaries ("don't import from other modules") collapse under deadline pressure. The compiler does not have deadlines. If a cross-module reference is introduced, the build fails immediately, locally, before it reaches CI. This removes an entire class of architecture review comments.

---

### 9. Functional pipeline (Railway-Oriented)

**Decision:** Endpoint handlers chain operations on a `Result` rather than writing imperative `if (result.IsFailure) return ...` checks.

**Why:** Imperative early-return chains require reading every branch to understand the happy path. The functional pipeline makes the happy path the linear reading of the chain. Errors propagate automatically, a failed step short-circuits the rest of the chain without explicit checks at each step. The result is code where the reader understands the domain operation first and the error handling second.

**Where it stops:** one case stays imperative, and it is explained in the endpoint's own documentation: a flow that must save once before an external call and again after it, because the attempt marker has to be durable before the network call (see `Inventory.Endpoints/StockReservations/v1/Release`). A compensation after a failed call is a step of the chain like any other (`TapFailure`).

---

### 10. Idempotent consumers: a cache pre-filter and a transactional inbox

**Decision:** Every integration event consumer inherits `IntegrationEventHandlerBase<T>`, which marks the message in the consuming module's own `DbContext` in the same save as the handler's side effects, behind a cache pre-filter.

**Why:** The outbox gives at-least-once delivery (decision 5), so duplicates are expected, not exceptional. A cache alone is not a guarantee: it can be evicted, and distributed cache errors are swallowed. Putting the inbox mark in the same transaction as the side effects is what makes "process exactly once" true for state in the module's own database. Because the inbox table lives in the module's own schema, it moves with the module when it is split into its own process.

**Tradeoff:** A handler can also need a domain-level duplicate check on top, for two distinct messages announcing the same fact, which no per-message inbox can tell apart.

---

### 11. No ordering guarantee, projections for the cases that need order

**Decision:** Consumers never assume events arrive in the order they were raised. When order matters (a read model), the source version travels with the event and a stale or duplicate event is dropped. A reconciliation job can heal projection rows that missed an event.

**Why:** The processor publishes a claimed batch in parallel and consumers run concurrently, so order is not preserved. Pretending otherwise produces bugs that only appear under load. Making staleness a first-class, tested outcome removes the whole class.

---

### 12. Keycloak owns identity, the API brokers it

**Decision:** Users, roles, sessions, refresh-token rotation and fine-grained permissions live in Keycloak, versioned as code in `keycloak/realm-modular-monolith.json`. Clients only ever talk to this API, and IAM has no database of its own.

**Why:** Passwords, sessions, token rotation and a permission model are expensive to build and easy to get wrong. A policy change in Keycloak takes effect without a deploy, the realm file reviews like code, and tests boot the same realm in a container. A test keeps endpoint scopes and the realm in sync.

**Tradeoff:** Keycloak is a runtime dependency of sign-in and of permission decisions. A cached decision does not need Keycloak, a new one does. Its health is therefore reported on a separate dependency probe rather than gating readiness. The `trusted-login` client secret is as sensitive as every user's password and must stay on the API's network (see [`../keycloak/README.md`](../keycloak/README.md)). A deployed realm does not re-import, so new scopes, policies and roles are added by hand.

**Known limit:** the members of a realm role that is also held through another role or a group are kept in memory on every node that serves them, with no size cap.

---

### 13. Domain events are versioned and frozen

**Decision:** A shipped `V{n}...DomainEvent` record never changes. A new shape ships as `V{n+1}` and `V{n}` stays in the tree. `IntegrationEvent`s are exempt, because they are contracts between deployments rather than history.

**Why:** Domain events are stored in the audit log by their CLR type name. If an old event changes shape, the history that was written under the old shape can no longer be read.

---

### 14. Rules are tests and startup checks, not conventions

**Decision:** Whatever can be checked mechanically is: architecture tests, route-scope tests, an options validator per settings class that rejects placeholder providers in Production, the migration guard and the migration drift check in CI.

**Why:** Prose rules are followed when someone remembers them. A failing build is followed always, including by contributors and AI agents who never read the document.

---

### 15. Schema changes are reviewed SQL, configuration is a deploy-time artifact

**Decision:** The application never migrates the database itself. Migrations are scripted to idempotent SQL, reviewed, and applied by a DBA or deploy step. Configuration files are excluded from the published image and materialized at deploy time, and a missing file stops the host.

**Why:** One image is promoted unchanged from dev to production and only the mounted configuration differs. Secrets never live in the image, and a deploy that forgets its configuration fails loudly instead of booting on placeholders. The cost is a deliberate local step (`make ef-update-all`) to create a development database.

---

### 16. Failure is assumed at every external edge

**Decision:** Every outbound call has a timeout, bounded retries (or, for a call that changes state at the partner, none and a reconcile step) and a circuit breaker. Inbound endpoints that cost money or enable abuse have named rate limit policies. An address a caller typed in is called only after two independent checks.

**Why:** In a split deployment every module boundary is a network. Resilience that is added per call site later is the work this architecture exists to avoid, so it is part of the platform from the start. A state-changing call is never retried blindly because the partner may already have applied it, so its outcome is reconciled instead. An address typed in by a user and called by the server is a server-side request forgery surface, so one check on what the address says is not enough: the second check looks at what the name resolves to when the connection is made.

The partner is also the authority on what it holds. The local stock level mirrors it, so a reservation is a request that is not checked against the local quantity. The route that opens a store for another user has no per-user rate limit of its own, because an administrator opens stores on behalf of other people.

**Known limits:** the client that calls a caller-supplied address uses no proxy, so a deployment whose only way out is an egress proxy needs another control, such as an allow-listed egress route. An anonymous caller of the store application can use up the attempts of a pending email login token, the same exposure as the email login itself.

---

### 17. Heavy work is accepted, queued and polled

**Decision:** Work whose cost grows with the caller's data (a spreadsheet import, an export, a bulk change, a push of many rows to a third party) never runs inside the request. The endpoint stores a job row and one queue message in one transaction and answers 202 with the job to poll. The rules are `.claude/rules/12-heavy-work.md`.

**Why:** A request that loops over a user's data holds a connection, a transaction and memory for as long as the data is large, and a gateway timeout leaves the client not knowing what happened. The row and the message commit together, so a restart loses neither. The atomic claim keeps a redelivered message from running the work twice, and options (file size, row ceiling, batch size, batches per message) bound memory by configuration instead of by the input. A read over a range of days stays in the request because the range has a configured cap, which bounds its rows without paging. The database is not the queue, because RabbitMQ already provides prefetch, concurrency limits and redelivery.

**Tradeoff:** The client has to poll and the answer is eventually consistent. A consumer that dies mid-message leaves a `Running` row, so a sweep hands it back to the queue, and the sweep's lease has to stay shorter than the housekeeping window that fails stale rows.

---

### 18. Stored credentials are encrypted at rest with a deploy-time key

**Decision:** A secret the system must read back (a warehouse API credential, a webhook secret it verifies) is encrypted before it is stored, with a master key delivered by the deployment like every other secret. A secret that is only compared is hashed instead. A webhook secret is generated per connection, shown to the caller once and rotatable.

**Why:** A database dump or read-only SQL access must not hand out the credentials of every partner. One shared webhook secret means one leak compromises every partner, and rotating it means coordinating all of them. A secret per connection limits a leak to one connection and lets it be rotated alone. Every value carries the id of the key that protected it so the key can be rotated without downtime.

**Tradeoff:** The key is one more deploy-time dependency, and a value whose key is neither the current one nor listed can no longer be read.

---

## Honest Opinion

**This is not full microservices**, but it is more than a monolith. Each module can run as its own process and talks to the others only through messages, so it can be scaled on its own. What stays shared is one codebase and one build, one database server with a schema per module, and one release train. Integration events are not frozen the way domain events are, so keeping two differently built modules compatible is up to the team. This architecture gives you *deployment isolation on demand* and *development simplicity always*. If your team needs modules released independently, or each with its own database, you extract them into their own service: the events and requests are already the seam and the schema is already the module's own. This architecture solves everything before that point, which is where most teams spend most of their careers.

---

## What "split deployment" actually means

Running a module as an isolated process requires:

1. **Process split:** Set `ModulesOptions__EnabledModules__0=ModuleName` on the instance. Done.
2. **Communication:** Already works. `IInterModuleRequestClient` routes via RabbitMQ when the handler is not in the same process. No call sites change.
3. **Observability:** Already works. MassTransit propagates `TraceId` through RabbitMQ, so the distributed trace spans both processes under a single ID.

A **data split** is not part of this: every module shares one database server and one connection string (goal 4), and giving a module its own database takes a code change in the persistence setup.

`SplitDeploymentTests` (`src/Host/Host.Tests`) proves it with two hosts and one broker.
