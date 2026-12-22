# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-22)

## Corpus Check
- 997 files · ~205,505 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7785 nodes · 23660 edges · 332 communities (257 shown, 75 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 1911 edges (avg confidence: 0.82)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `c5757f04`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockMovement
- system_diagnostics
- Inventory.Domain.WarehouseConnections
- IReadOnlyList
- OutboxMessage
- IReadOnlyCollection
- PaginationRequest
- CancellationToken
- InterModuleRequestHandlerDefinition
- Task
- Common.Domain.ResultMonad
- Evaluator
- Setup.AddNotificationsSignalR
- ProductImportJobRunner.cs
- CreateStoreRateLimitingPolicy
- AuditLogEntry
- DateTimeOffset
- ValueTask
- Common.Domain.StronglyTypedIds
- ApiKeyResponse
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- DomainEvent
- AlertRecipientsReconcileJobRegistrar
- ResiliencyOptions
- IReadOnlyList
- IInterModuleRequestClient
- IIntegrationEventOutbox
- RouteGroupBuilder
- Setup.MapStockLevelsEndpoints
- PaginationQueryableExtensions
- RouteHandlerBuilderExtensions.TransformResultTo
- AuditableEntityResponse
- ProjectionUpsertExtensions.UpsertIfNewerAsync
- BackgroundJobsOptions
- AdminRepresentations.cs
- microsoft_entityframeworkcore
- CancellationToken
- SmsOptions
- Endpoint.SearchAsync
- TraceScope
- DefaultIdType
- SolutionReflection
- OutboxOptions
- NotificationPayload
- Outbox Misuse Check
- BrevoEmailGateway
- ProgramIndex
- host
- ReprotectWarehouseSecretsHandler
- IamModule.MapEndpoints
- VerifyPhoneOtpResponse
- KeyedResiliencePipelines
- EmailOptions
- DeviceRegistryReconciliationService
- Cross-Module Reference Violation
- PersonalDataRedaction
- PolicyEvaluation
- ApiKeyResponse
- ModuleCatalogGenerator.Generate
- DatabaseSeederOrchestrator
- IIntegrationEventOutbox.Collect
- RolePolicyKind.Passing
- ValidationContextExtensions.IsProduction
- BehaviorTracer.Analysis
- RealmAuthorization
- Persistence conventions
- IServiceCollection
- Result
- Setup.MapProductTemplatesEndpoints
- INamedTypeSymbol
- Request
- AsNoTracking Coverage Check
- ProductsCacheKeys
- Response
- IEnumerable
- KeycloakOptions
- ICaptchaService
- TimeProvider
- Request
- DefaultIdType
- PaginationRequestValidator
- EntityTypeBuilder
- CachingOptions.cs
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- AlertRecipientsReconciliationJob.FetchPageAsync
- Dictionary
- FixedWindow
- Products/v1/Update/Request.cs
- Setup.AddCustomSwagger
- ProductId
- Setup.AddAuthInfrastructure
- Response
- RequestBody
- ProductsOptions
- ProductImage
- Response
- JobRow
- NotificationsTelemetry
- Newness
- Endpoint.EndpointsByScope
- FullTextSearchOptions
- Common.InterModuleRequests.Contracts
- Response
- OtpOptions
- StoreId
- Common.Domain
- CaptchaOptions
- AuthorizationOperationFilter.Apply
- Setup.AddCustomSwagger
- IlScanner
- GrantedPermissionReader
- Endpoint.ReserveSeriesAsync
- CurrentUser
- HttpClient
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- SecurityHeadersMiddleware
- Endpoint.EndpointsByScope
- Stores/v1/Update/Request.cs
- OptionsSource
- BulkImportOptions
- Request
- ReferenceGenerators.Authorization
- docker-compose.yml (Base Stack)
- Setup
- ObjectStorageOptions
- NonEffectList
- PushOptions
- ProjectionReconciliationJob
- HttpContext
- services
- mm.postgres
- Host.Swagger
- Type
- mm.rabbitmq
- Program.cs
- Request
- WarehouseOutcomeUnknownException
- ChunkEncodingFreeS3Client
- IApplicationBuilder
- InterModuleRequestOptions
- JsonSerializerOptions
- WarehouseConnectionResponse
- Keycloak realm as code
- AuthorizationMatrixGenerator.Generate
- NetGsmSmsGateway
- V1StoreCreatedDomainEvent
- Request
- EmailOtpDispatchOutcome
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- SmsOtpDispatchOutcome
- Request
- ProductImportJob
- WarehouseConnectionId
- Request
- Request
- CustomValidator
- StockReservationId
- CancellationToken
- IDecisionStrategy
- Request
- Notifications.Application/IAssemblyReference.cs
- InventoryDbContext
- Request
- PaginationCursor
- IInterModuleRequest
- RateLimitingMiddleware.WriteTooManyRequestsToResponse
- Request
- RequestBody
- FlagsEnumDocumentFilter.CombinedValue
- OutboxOptions.cs
- ProductExportJobRunner
- RabbitMqOptions
- ConstraintViolationExtensions.SaveChangesDetectingConflictAsync
- DatabaseOptions.cs
- Response
- ModulesOptions.cs
- Request
- StockBulkAdjustJobRunner.SaveBatchAsync
- JobStatus
- IInterModuleRequest
- Response
- FeatureFlags
- Response
- RequestBody
- MigrationGuard.EnsureNoMigrationsPending
- Attribute
- Uri
- StockBulkAdjustJobRunner.ReadSlice
- ProductSummariesReconciliationJobRegistrar
- IServiceProvider
- Setup
- KeycloakScopes
- ReCaptchaService
- OutboundAddressRefusedException
- ProductImportJobRunner
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- DisableChunkEncodingHandler
- Request
- WorkbookReader.ReadRows
- CorsOptions
- IAM.Domain
- RouteHandlerBuilderExtensions.TransformResultTo
- AuditLogOptions
- IamModule
- IResxLocalizer
- Request
- Request
- Response
- ProductTemplateId
- JwtBearerConfigureOptions
- InventoryOptions
- system_diagnostics
- Request
- SecretProtector
- SendForEmail/Request.cs
- InterModuleRequestHandler
- Key decisions
- Response
- Request
- ResultTelemetryExtensions
- ListImports/Request.cs
- RouteHandlerBuilderExtensions.RequireScope
- Request
- Stores/v1/My/AuditLog/Request.cs
- Error
- Request
- Response
- ListBulkAdjustments/Request.cs
- List/Request.cs
- FirebasePushGateway
- Response
- PathConditions
- Request
- Request
- WarehouseConnections/v1/My/Search/Request.cs
- StronglyTypedIdBinder.cs
- RegistrationOptions.cs
- BackgroundJobsModule.AddServices
- Request
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- SearchLanguageResolver
- ObservabilityOptions
- Request
- Response
- Request
- Inventory.Application/IAssemblyReference.cs
- Products/v1/My/Update/Request.cs
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- Response
- Request
- Request
- ICoalescableIntegrationEvent
- RequestBody
- ReverseProxyOptions
- Request
- ApplicationUserId
- Request
- Request
- Request
- Request
- Request
- Request
- Request
- Request
- Request
- Request
- Request
- Request
- ModuleCatalogGenerator
- Inventory.Endpoints
- IAM.Endpoints
- Products.Endpoints
- Notifications.Infrastructure
- Request
- ObjectStorageRetryMode
- Request
- Request
- Request
- Common.Application.Options
- SecretProtectionOptions
- RowOutcome
- fluentvalidation
- Common.Infrastructure.Extensions
- Request
- Request
- Request
- Request
- Audit Architecture Command
- Localization Drift Check (IResxLocalizer)
- Mapping Library Usage Check
- REPR Minimal API (No Controllers)
- Manage Migration Command
- Debezium CDC Connector
- EF Core Migration
- Idempotent SQL Script
- InterModuleRequests (Sync Cross-Module)
- BackgroundJobs Module
- Outbox Module
- REPR Pattern (Minimal API Endpoints)

## God Nodes (most connected - your core abstractions)
1. `Result` - 346 edges
2. `Common.Application.Options` - 216 edges
3. `Common.Domain.ResultMonad` - 198 edges
4. `ApplicationUserId` - 138 edges
5. `Common.Application.Auth` - 127 edges
6. `CustomValidator` - 125 edges
7. `Common.Application.Extensions` - 115 edges
8. `Common.Domain.StronglyTypedIds` - 111 edges
9. `Common.Application.Validation` - 108 edges
10. `IInventoryDbContext` - 108 edges

## Surprising Connections (you probably didn't know these)
- `Queued work: accept, queue, poll` --references--> `ObjectStorageOptions`  [INFERRED]
  docs/getting-started.md → src/Common/Common.Application/Options/ObjectStorageOptions.cs
- `5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor` --references--> `FullTextSearchOptions`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Application/Options/FullTextSearchOptions.cs
- `Gotchas` --references--> `FullTextSearchOptions`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Application/Options/FullTextSearchOptions.cs
- `Troubleshooting` --references--> `SecretProtectionOptions`  [INFERRED]
  docs/getting-started.md → src/Common/Common.Application/Options/SecretProtectionOptions.cs
- `Full-Text Search` --references--> `ApplySearchLanguageInterceptor`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Infrastructure/Persistence/Auditing/ApplySearchLanguageInterceptor.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Local Infrastructure Stack** — docker_compose_postgres, docker_compose_rabbitmq, docker_compose_redis, docker_compose_aspire_dashboard [EXTRACTED 1.00]

## Communities (332 total, 75 thin omitted)

### Community 0 - "StockMovement"
Cohesion: 0.08
Nodes (26): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+18 more)

### Community 1 - "system_diagnostics"
Cohesion: 0.06
Nodes (6): Host.Infrastructure, HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, StringExtensions

### Community 2 - "Inventory.Domain.WarehouseConnections"
Cohesion: 0.05
Nodes (21): Common.Domain.Outbound, Inventory.Application.WarehouseConnections, Inventory.Endpoints.StockReservations.v1.ReserveSeries, Inventory.Domain.WarehouseConnections.Errors, Inventory.Endpoints.StockReservations.v1.WebhookCallback, Common.Infrastructure.Outbound, Inventory.Infrastructure.Gateway, Inventory.Domain.StockReservations (+13 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.10
Nodes (20): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, MethodBody, ScheduledJobDiscovery, CardWriter, BehaviorCard (+12 more)

### Community 5 - "OutboxMessage"
Cohesion: 0.05
Nodes (28): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+20 more)

### Community 6 - "IReadOnlyCollection"
Cohesion: 0.07
Nodes (13): HttpClientKeyedExtensions, WarehouseStockQuantity, Endpoint, FormApiWarehouseGateway, HoldEnvelope, HoldResult, JsonApiWarehouseGateway, ErrorResponseBody (+5 more)

### Community 7 - "PaginationRequest"
Cohesion: 0.07
Nodes (27): PaginationRequest, After, IncludeTotal, PageNumber, PageSize, ShouldIncludeTotal, Skip, Take (+19 more)

### Community 8 - "CancellationToken"
Cohesion: 0.04
Nodes (20): IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore, S3PrivateObjectStore (+12 more)

### Community 9 - "InterModuleRequestHandlerDefinition"
Cohesion: 0.15
Nodes (6): ConcurrencyConfiguratorExtensions, InterModuleRequestHandlerDefinition, RequestType, RunStockBulkAdjustJobHandlerDefinition, PushStockToWarehouseHandlerDefinition, RunProductExportJobHandlerDefinition

### Community 10 - "Task"
Cohesion: 0.05
Nodes (8): IBackgroundJobs, IRecurringBackgroundJobs, OtpCacheEntry, AsyncExtensions, BackgroundJobsService, RecurringBackgroundJobsService, StockCounterWriter, ProductsSearchCacheExtensions

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (32): Inventory.Application.StockLevels, Inventory.Endpoints.StockLevels.v1.Search, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Common.Application.Search, Products.Endpoints.Stores, Products.Domain.Products.Errors, IAM.Endpoints.ApiKeys.v1.RotateSecret (+24 more)

### Community 12 - "Evaluator"
Cohesion: 0.09
Nodes (13): ConditionText, Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice (+5 more)

### Community 13 - "Setup.AddNotificationsSignalR"
Cohesion: 0.10
Nodes (8): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup, Setup, SubjectUserIdProvider, OtpService, RedisOtpService, Setup

### Community 14 - "ProductImportJobRunner.cs"
Cohesion: 0.06
Nodes (13): Products.Infrastructure.Spreadsheets, Products.Application.Exports, Products.Infrastructure.Imports, Products.Endpoints.Products.v1.Import, Products.Application.Imports, Common.Application.Jobs, Common.Infrastructure.Storage, Products.Infrastructure.Caching (+5 more)

### Community 15 - "CreateStoreRateLimitingPolicy"
Cohesion: 0.12
Nodes (12): RetryAfterHeaderExtensions, ProductsModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, Policies (+4 more)

### Community 16 - "AuditLogEntry"
Cohesion: 0.08
Nodes (19): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, IntegrationEventOutbox, HasPending (+11 more)

### Community 17 - "DateTimeOffset"
Cohesion: 0.05
Nodes (13): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, IServiceAccountTokenProvider (+5 more)

### Community 18 - "ValueTask"
Cohesion: 0.08
Nodes (9): Common.Application.EndpointFilters, ProblemResponse, ResultToAcceptedResponseTransformer, ResultToCreatedResponseTransformer, ResultToResponseTransformer, ResultToResponseTransformer, StringLocalizerExtensions, RequestTraceId (+1 more)

### Community 19 - "Common.Domain.StronglyTypedIds"
Cohesion: 0.04
Nodes (19): IAM.Endpoints.Users.VersionNeutral.Search, Common.InterModuleRequests, Common.Domain.StronglyTypedIds, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Notifications.Infrastructure.Email.Brevo, Products.Endpoints.Stores.v1.ListApplications, IAM.Endpoints.Users.VersionNeutral.Get (+11 more)

### Community 20 - "ApiKeyResponse"
Cohesion: 0.12
Nodes (9): ApiKeySecretResponse, Id, Key, Setup, Endpoint, Endpoint, Endpoint, Endpoint (+1 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.05
Nodes (15): ImageSignature, HmacSignatureVerifier, RequestResponseBodyLoggingMiddleware, BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length (+7 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.07
Nodes (13): StronglyTypedIdHelper, DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken (+5 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.06
Nodes (36): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+28 more)

### Community 24 - "DomainEvent"
Cohesion: 0.05
Nodes (38): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+30 more)

### Community 25 - "AlertRecipientsReconcileJobRegistrar"
Cohesion: 0.22
Nodes (7): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, AlertRecipientsReconcileJobRegistrar

### Community 26 - "ResiliencyOptions"
Cohesion: 0.06
Nodes (25): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+17 more)

### Community 27 - "IReadOnlyList"
Cohesion: 0.03
Nodes (54): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, Options, PlatformTypes, AuditInput, AuditResult (+46 more)

### Community 28 - "IInterModuleRequestClient"
Cohesion: 0.12
Nodes (15): UserSignedInIntegrationEvent, IInterModuleRequestClient, BindDeviceSessionRequest, BindDeviceSessionResponse, DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse, IKeycloakTokenClient, KeycloakTokens (+7 more)

### Community 29 - "IIntegrationEventOutbox"
Cohesion: 0.11
Nodes (10): IIntegrationEventOutbox, RequestInitialStockPushOnWarehouseConnectionCreatedHandler, StockReleaseReconcileSweepJobRegistrar, StockReleaseReconcileSweepService, V1ProductNameUpdatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, V1ProductImagesRemovedWithProductDomainEventHandlers, ProductImageObjectsOrphanedIntegrationEventPublishingHandler (+2 more)

### Community 30 - "RouteGroupBuilder"
Cohesion: 0.08
Nodes (17): Setup, Endpoint, Endpoint, Setup, Endpoint, Endpoint, Endpoint, Endpoint (+9 more)

### Community 31 - "Setup.MapStockLevelsEndpoints"
Cohesion: 0.08
Nodes (14): Setup, Endpoint, Endpoint, Response, CommittedReservations, CommittedUnits, Day, Endpoint (+6 more)

### Community 32 - "PaginationQueryableExtensions"
Cohesion: 0.11
Nodes (8): PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie, ParameterReplacer

### Community 33 - "RouteHandlerBuilderExtensions.TransformResultTo"
Cohesion: 0.11
Nodes (14): LogRedaction, None, QueryString, RequestBody, ResponseBody, LogRedactionExtensions, LogRedactionMetadata, Endpoint (+6 more)

### Community 34 - "AuditableEntityResponse"
Cohesion: 0.04
Nodes (55): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, StoreStatus, Active (+47 more)

### Community 35 - "ProjectionUpsertExtensions.UpsertIfNewerAsync"
Cohesion: 0.20
Nodes (5): ProjectionUpsertExtensions, ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.07
Nodes (21): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, RequestLoggingOptions, ExcludedPathPrefixes (+13 more)

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.10
Nodes (19): ErrorRepresentation, Error, ErrorDescription, ErrorMessage, Field, GroupRepresentation, Id, RoleRepresentation (+11 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.06
Nodes (29): Common.Infrastructure.Persistence.Inbox, Inventory.Domain.WebhookDeliveries, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence, Products.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Persistence.Seeding, Inventory.Infrastructure.IntegrationEventHandlers, Inventory.Infrastructure.InterModuleRequestHandlers (+21 more)

### Community 39 - "CancellationToken"
Cohesion: 0.04
Nodes (10): IVariantFeatureManagerExtensions, IInboxStore, StockPushDueIntegrationEvent, CoalesceKey, GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, MarkStockPushDirtyOnStockQuantityChangedHandler (+2 more)

### Community 40 - "SmsOptions"
Cohesion: 0.09
Nodes (21): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+13 more)

### Community 41 - "Endpoint.SearchAsync"
Cohesion: 0.29
Nodes (6): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, Request, ProductName, SearchProductsByTermRequestHandler

### Community 42 - "TraceScope"
Cohesion: 0.08
Nodes (16): EffectLog, Subject, PlatformWalk, Subjects, Tracer, TraceRun, Absorbing, Effects (+8 more)

### Community 43 - "DefaultIdType"
Cohesion: 0.07
Nodes (16): IWarehouseGateway, IWarehouseGatewayFactory, Response, Outcome, Endpoint, DummyWarehouseGateway, StockPushLease, PushedMark (+8 more)

### Community 44 - "SolutionReflection"
Cohesion: 0.13
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 45 - "OutboxOptions"
Cohesion: 0.05
Nodes (27): OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes, MaxBackoffSeconds (+19 more)

### Community 46 - "NotificationPayload"
Cohesion: 0.11
Nodes (6): INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage, NotificationGroupName, SignalRNotificationDispatcher

### Community 48 - "BrevoEmailGateway"
Cohesion: 0.08
Nodes (18): CriticalAlertRaisedIntegrationEvent, EmailMessage, NotifyRoleOnCriticalAlertRaisedHandler, BrevoEmailGateway, SendContact, Email, Name, SendErrorBody (+10 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.10
Nodes (9): MethodResolver, HandlerEntry, Implementation, ProgramIndex, AllHandlers, Bodies, Errors, HubMethods (+1 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "ReprotectWarehouseSecretsHandler"
Cohesion: 0.16
Nodes (4): WarehouseSecretsReprotectRequestedIntegrationEvent, ReprotectWarehouseSecretsHandler, WarehouseSecretReprotectSweepJobRegistrar, WarehouseSecretReprotectSweepService

### Community 52 - "IamModule.MapEndpoints"
Cohesion: 0.15
Nodes (7): IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Setup

### Community 53 - "VerifyPhoneOtpResponse"
Cohesion: 0.15
Nodes (12): OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse, VerifyPhoneOtpResponseExtensions, OtpVerificationOutcome (+4 more)

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.22
Nodes (5): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration

### Community 55 - "EmailOptions"
Cohesion: 0.07
Nodes (28): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+20 more)

### Community 56 - "DeviceRegistryReconciliationService"
Cohesion: 0.15
Nodes (10): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator, GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds (+2 more)

### Community 59 - "PolicyEvaluation"
Cohesion: 0.25
Nodes (5): Holders, PolicyEvaluation, Problems, Roles, RealmPolicy

### Community 60 - "ApiKeyResponse"
Cohesion: 0.07
Nodes (24): ApiKeyScope, CreatedKeycloakApiKey, IKeycloakApiKeyStore, KeycloakApiKey, NewKeycloakApiKey, UpdateKeycloakApiKey, ApiKeyMode, Platform (+16 more)

### Community 61 - "ModuleCatalogGenerator.Generate"
Cohesion: 0.21
Nodes (7): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant

### Community 63 - "IIntegrationEventOutbox.Collect"
Cohesion: 0.05
Nodes (27): Inventory.Application.StockReservations.DomainEventHandlers.v1, DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, StoreAccessChangedIntegrationEvent, V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers (+19 more)

### Community 64 - "RolePolicyKind.Passing"
Cohesion: 0.18
Nodes (10): AggregatePolicyKind, Type, ClientPolicyKind, Type, IPolicyKind, Type, RolePolicyKind, RoleEntryJson (+2 more)

### Community 65 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.10
Nodes (11): EmailOptionsValidator, InventoryOptionsValidator, KeycloakOptionsValidator, OtpOptionsValidator, SecretProtectionOptionsValidator, SignalROptions, RedisConnectionString, RequireRedisBackplaneInProduction (+3 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.08
Nodes (14): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, NuGetFolder, ProjectCompilation, LoadedProgram, WorkspaceLoader (+6 more)

### Community 67 - "RealmAuthorization"
Cohesion: 0.21
Nodes (7): RealmAuthorization, DecisionStrategy, Policies, Resources, Roles, RealmResource, RealmRole

### Community 68 - "Persistence conventions"
Cohesion: 0.11
Nodes (7): ValueObject, PackageDimensions, HeightCm, LengthCm, VolumeCm3, WeightKg, WidthCm

### Community 69 - "IServiceCollection"
Cohesion: 0.07
Nodes (19): IDatabaseSeeder, Priority, Setup, Setup, Setup, Setup, Setup, Setup (+11 more)

### Community 70 - "Result"
Cohesion: 0.17
Nodes (4): Result, Error, IsFailure, Value

### Community 71 - "Setup.MapProductTemplatesEndpoints"
Cohesion: 0.11
Nodes (13): Setup, Endpoint, Endpoint, Endpoint, Response, Brand, Color, Model (+5 more)

### Community 72 - "INamedTypeSymbol"
Cohesion: 0.05
Nodes (27): CandidateKind, GatewayLikeInterface, MakerOfMarkedObjects, WayOutTypeUser, OutboundCandidate, Why, OutboundCandidates, OutboundScan (+19 more)

### Community 73 - "Request"
Cohesion: 0.20
Nodes (10): Request, AttributeItem, Name, Value, Body, Id, RequestBody, Attributes (+2 more)

### Community 76 - "Response"
Cohesion: 0.20
Nodes (9): PackageDimensionsResponse, Response, Attributes, Description, Name, PackageDimensions, Price, Quantity (+1 more)

### Community 77 - "IEnumerable"
Cohesion: 0.09
Nodes (11): Cascade, Database, None, Tracker, Dependent, Cascades, Holder, PersistenceModel (+3 more)

### Community 78 - "KeycloakOptions"
Cohesion: 0.10
Nodes (21): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+13 more)

### Community 79 - "ICaptchaService"
Cohesion: 0.18
Nodes (7): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, ICaptchaService, Response, ClientKey, DummyCaptchaService, NoCaptchaService, Setup

### Community 80 - "TimeProvider"
Cohesion: 0.10
Nodes (18): JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, IInboxCleanupTarget, ModuleName, ApplyAuditingInterceptor (+10 more)

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "DefaultIdType"
Cohesion: 0.04
Nodes (48): IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration, MemoryCacheSizeLimit (+40 more)

### Community 83 - "PaginationRequestValidator"
Cohesion: 0.11
Nodes (14): PaginationRequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator (+6 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.08
Nodes (15): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, AuditableEntityConfiguration, JobRowConfiguration, TrigramIndexExtensions, ProcessedMessageConfiguration (+7 more)

### Community 85 - "CachingOptions.cs"
Cohesion: 0.15
Nodes (13): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+5 more)

### Community 86 - "ILogger"
Cohesion: 0.05
Nodes (14): EventDispatcher, AuditLogRetentionService, OutboxSaveHelper, GlobalExceptionHandlingMiddleware, LoginCompletion, KeycloakTokenClient, RegistrationCompletion, StockBulkAdjustJobRunner (+6 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.06
Nodes (22): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator, Name (+14 more)

### Community 89 - "AlertRecipientsReconciliationJob.FetchPageAsync"
Cohesion: 0.17
Nodes (8): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, AlertRecipientsCursor, AlertRecipientsReconciliationJob

### Community 90 - "Dictionary"
Cohesion: 0.13
Nodes (11): StaleScenarioAudit, TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames (+3 more)

### Community 91 - "FixedWindow"
Cohesion: 0.27
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 93 - "Setup.AddCustomSwagger"
Cohesion: 0.24
Nodes (4): FlagsEnumSchemaFilter, NullableReferenceSchemaFilter, ProblemDetailsSchemaFilter, StronglyTypedIdSchemaFilter

### Community 94 - "ProductId"
Cohesion: 0.04
Nodes (39): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, V1ProductDescriptionUpdatedDomainEvent, V1ProductNameUpdatedDomainEvent, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions (+31 more)

### Community 95 - "Setup.AddAuthInfrastructure"
Cohesion: 0.15
Nodes (4): KeycloakPermissionPolicyProvider, KeycloakPermissionRequirement, Permission, Setup

### Community 96 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 97 - "RequestBody"
Cohesion: 0.15
Nodes (12): Request, Body, Id, RequestBody, Description, Name, Price, ProductTemplateId (+4 more)

### Community 98 - "ProductsOptions"
Cohesion: 0.06
Nodes (31): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+23 more)

### Community 99 - "ProductImage"
Cohesion: 0.10
Nodes (15): V1ProductImageRemovedDomainEventHandlers, RemovedImageObjectOrphanedIntegrationEventPublishingHandler, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage, ContentType, ObjectKey, ProductId (+7 more)

### Community 100 - "Response"
Cohesion: 0.05
Nodes (39): IAM.Endpoints.Users.VersionNeutral.Me.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email, Enabled (+31 more)

### Community 101 - "JobRow"
Cohesion: 0.07
Nodes (19): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+11 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.09
Nodes (8): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, NotificationsTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.18
Nodes (11): IAM.Endpoints.ApiKeys.v1.ListScopes, Response, Description, Endpoints, Mode, Name, Resource, ScopeEndpoint (+3 more)

### Community 105 - "FullTextSearchOptions"
Cohesion: 0.17
Nodes (12): Full-Text Search, Gotchas, Non-goals, The problem, What the options control, and what they do not, FullTextSearchOptions, CultureToConfig, DefaultConfig (+4 more)

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.04
Nodes (45): Notifications.Application.Otp, IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Common.Endpoints, IAM.Endpoints.Tokens.VersionNeutral.Create, IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, IAM.Infrastructure.Keycloak.Representations, IAM.Endpoints.Users.VersionNeutral.SelfRegister, IAM.Endpoints.Otp.VersionNeutral.SendForLogin (+37 more)

### Community 107 - "Response"
Cohesion: 0.33
Nodes (5): Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 108 - "OtpOptions"
Cohesion: 0.05
Nodes (25): CacheKeys, For, OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow (+17 more)

### Community 109 - "StoreId"
Cohesion: 0.05
Nodes (33): V1ProductAddedToStoreDomainEvent, ProductSnapshot, V1ProductAddedToStoreDomainEventExtensions, V1ProductImagesRemovedWithProductDomainEvent, V1ProductRemovedFromStoreDomainEvent, ProductSnapshot, V1ProductRemovedFromStoreDomainEventExtensions, V1StoreAddressUpdatedDomainEvent (+25 more)

### Community 110 - "Common.Domain"
Cohesion: 0.08
Nodes (9): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Inventory.Application.StockLevels.DomainEventHandlers.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1 (+1 more)

### Community 111 - "CaptchaOptions"
Cohesion: 0.13
Nodes (14): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+6 more)

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.23
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "Setup.AddCustomSwagger"
Cohesion: 0.12
Nodes (10): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+2 more)

### Community 114 - "IlScanner"
Cohesion: 0.16
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 115 - "GrantedPermissionReader"
Cohesion: 0.06
Nodes (23): IKeycloakPermissionClient, GrantedPermission, GrantedPermissionReader, GrantedPermissionSet, AccessTokenReader, KeycloakPermissionAuthorizationHandler, HttpContentJsonExtensions, KeycloakPaths (+15 more)

### Community 116 - "Endpoint.ReserveSeriesAsync"
Cohesion: 0.26
Nodes (6): GetProductRequest, GetProductResponse, Endpoint, Response, Ids, GetProductRequestHandler

### Community 117 - "CurrentUser"
Cohesion: 0.09
Nodes (14): ApiKeyClients, IBackgroundUserContext, UserId, BackgroundUserContext, UserId, CurrentUser, BackgroundUserIdAsString, IdAsString (+6 more)

### Community 118 - "HttpClient"
Cohesion: 0.21
Nodes (3): Setup, ServiceAccountTokenProvider, WarehouseGatewayFactory

### Community 119 - "depends_on"
Cohesion: 0.22
Nodes (9): mm.aspire-dashboard, mm.keycloak, mm.postgres, mm.rabbitmq, depends_on, condition, condition, condition (+1 more)

### Community 120 - "healthcheck"
Cohesion: 0.56
Nodes (9): interval, retries, start_period, test, timeout, healthcheck, healthcheck, healthcheck (+1 more)

### Community 121 - "mm.keycloak"
Cohesion: 0.22
Nodes (9): command, container_name, environment, image, networks, ports, restart, volumes (+1 more)

### Community 122 - "mm.redis"
Cohesion: 0.22
Nodes (9): command, container_name, environment, image, networks, ports, restart, volumes (+1 more)

### Community 123 - "SecurityHeadersMiddleware"
Cohesion: 0.17
Nodes (5): SecurityHeadersOptions, Headers, SecurityHeadersOptionsValidator, RequestBodyLimitMiddleware, SecurityHeadersMiddleware

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.20
Nodes (9): Request, Body, Id, RequestBody, Address, Description, Name, RequestBodyValidator (+1 more)

### Community 126 - "OptionsSource"
Cohesion: 0.06
Nodes (20): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+12 more)

### Community 127 - "BulkImportOptions"
Cohesion: 0.18
Nodes (7): BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, RequestBodyLimitMetadata, MaxBodyBytes

### Community 128 - "Request"
Cohesion: 0.17
Nodes (12): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken (+4 more)

### Community 129 - "ReferenceGenerators.Authorization"
Cohesion: 0.25
Nodes (4): ReferenceGenerators.Authorization, ApiOperation, Route, ApiOperations

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "Setup"
Cohesion: 0.08
Nodes (6): Setup, Setup, Setup, Setup, Setup, ModuleRegistry

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.08
Nodes (23): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+15 more)

### Community 134 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "Host.Swagger"
Cohesion: 0.21
Nodes (3): Host, Host.Swagger, Program

### Community 141 - "Type"
Cohesion: 0.22
Nodes (7): HostModel, DomainEvents, IntegrationEvents, Methods, Requests, Solution, TypeFacts

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "Request"
Cohesion: 0.18
Nodes (11): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, FirstName, LastName (+3 more)

### Community 147 - "IApplicationBuilder"
Cohesion: 0.15
Nodes (3): Setup, Setup, Setup

### Community 148 - "InterModuleRequestOptions"
Cohesion: 0.17
Nodes (8): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestOptionsValidator, MassTransitInterModuleRequestClient

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "WarehouseConnectionResponse"
Cohesion: 0.10
Nodes (14): Setup, Endpoint, Endpoint, Endpoint, Endpoint, Response, WebhookPath, WebhookSecret (+6 more)

### Community 151 - "Keycloak realm as code"
Cohesion: 0.20
Nodes (10): API keys, Editing the realm, Identity audit trail, Keycloak realm as code, Model, Production, Realms that already exist, Secrets (+2 more)

### Community 152 - "AuthorizationMatrixGenerator.Generate"
Cohesion: 0.18
Nodes (9): AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry, RouteRef, ScopeEntry, AuthorizationMatrixGenerator (+1 more)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.10
Nodes (18): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional, NetGsmSmsGateway, SendMessageBody, Msg, No (+10 more)

### Community 154 - "V1StoreCreatedDomainEvent"
Cohesion: 0.29
Nodes (4): V1StoreCreatedDomainEventHandlers, SimulateSomeBusinessHandler, StoreCreatedIntegrationEventPublishingHandler, V1StoreCreatedDomainEvent

### Community 155 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator, RequestValidator

### Community 156 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.16
Nodes (9): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable (+1 more)

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 160 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 161 - "ProductImportJob"
Cohesion: 0.11
Nodes (15): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+7 more)

### Community 162 - "WarehouseConnectionId"
Cohesion: 0.07
Nodes (24): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, V1WarehouseConnectionCredentialsReplacedDomainEvent, V1WarehouseConnectionDeactivatedDomainEvent (+16 more)

### Community 163 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, ProviderReference, TargetStatus, RequestBodyValidator, RequestValidator

### Community 164 - "Request"
Cohesion: 0.22
Nodes (8): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord, RequestValidator

### Community 165 - "CustomValidator"
Cohesion: 0.05
Nodes (28): AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, HealthCheckOptionsValidator, JobHousekeepingOptionsValidator, ObservabilityOptionsValidator, RequestLoggingOptionsValidator, ResxLocalizationOptionsValidator (+20 more)

### Community 166 - "StockReservationId"
Cohesion: 0.03
Nodes (58): V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent, ProviderStatusSnapshot, Active, Committed, Expired (+50 more)

### Community 167 - "CancellationToken"
Cohesion: 0.03
Nodes (58): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, FeatureFlagResultExtensions, PaginationResponse (+50 more)

### Community 168 - "IDecisionStrategy"
Cohesion: 0.29
Nodes (6): AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name

### Community 169 - "Request"
Cohesion: 0.25
Nodes (7): Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 171 - "InventoryDbContext"
Cohesion: 0.04
Nodes (52): ProjectionEntity, SourceVersion, AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy (+44 more)

### Community 172 - "Request"
Cohesion: 0.22
Nodes (8): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken, RequestValidator

### Community 173 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

### Community 174 - "IInterModuleRequest"
Cohesion: 0.20
Nodes (7): CollectionExtensions, ActorNames, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, Endpoint

### Community 175 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.21
Nodes (3): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RateLimitingMiddleware

### Community 176 - "Request"
Cohesion: 0.22
Nodes (9): Request, MaxPrice, MaxQuantity, MinPrice, MinQuantity, Name, OwnerId, SearchTerm (+1 more)

### Community 177 - "RequestBody"
Cohesion: 0.13
Nodes (14): Request, Body, RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence (+6 more)

### Community 179 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 180 - "ProductExportJobRunner"
Cohesion: 0.09
Nodes (13): StringExtensions, ProductExportJobId, Request, Id, RequestValidator, Request, Id, RequestValidator (+5 more)

### Community 181 - "RabbitMqOptions"
Cohesion: 0.14
Nodes (13): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+5 more)

### Community 183 - "DatabaseOptions.cs"
Cohesion: 0.25
Nodes (5): DatabaseOptions, ConnectionString, DatabaseOptionsValidator, Setup, Setup

### Community 184 - "Response"
Cohesion: 0.15
Nodes (14): GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler, Endpoint, PackageDimensionsResponse, Response, Attributes, AvailableQuantity (+6 more)

### Community 185 - "ModulesOptions.cs"
Cohesion: 0.50
Nodes (3): ModulesOptions, EnabledModules, ModulesOptionsValidator

### Community 186 - "Request"
Cohesion: 0.22
Nodes (8): Request, Description, Name, Price, ProductTemplateId, Quantity, Sku, RequestValidator

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.19
Nodes (10): StockBulkAdjustRowError, AdjustmentRow, RowParser, BatchSummary, RowOutcome, Adjusted, Rejected, RowResult (+2 more)

### Community 188 - "JobStatus"
Cohesion: 0.33
Nodes (5): JobStatus, Failed, Queued, Running, Succeeded

### Community 189 - "IInterModuleRequest"
Cohesion: 0.12
Nodes (12): IInterModuleRequest, IssueVerificationTokenRequest, IssueVerificationTokenResponse, VerifyEmailOtpRequest, VerifyEmailOtpResponse, VerifyEmailOtpResponseExtensions, Response, EmailVerificationToken (+4 more)

### Community 190 - "Response"
Cohesion: 0.33
Nodes (5): Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 191 - "FeatureFlags"
Cohesion: 0.33
Nodes (5): FeatureFlags, Checkout, IAM, Notifications, Products

### Community 192 - "Response"
Cohesion: 0.33
Nodes (5): Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 193 - "RequestBody"
Cohesion: 0.11
Nodes (15): Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator, RequestValidator (+7 more)

### Community 194 - "MigrationGuard.EnsureNoMigrationsPending"
Cohesion: 0.39
Nodes (3): AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard

### Community 195 - "Attribute"
Cohesion: 0.08
Nodes (22): PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute, OutboundAttribute (+14 more)

### Community 196 - "Uri"
Cohesion: 0.07
Nodes (17): AnyAddress, IOutboundAddressRule, PublicAddressesOnly, IHostAddressResolver, SystemHostAddressResolver, OutboundConnectGuard, Setup, WarehouseAddressRule (+9 more)

### Community 199 - "IServiceProvider"
Cohesion: 0.07
Nodes (8): AuditLogRetentionJobRegistrar, RecurringJobDue, RecurringJobDueGauge, StockJobRequeueJobRegistrar, StockJobsHousekeepingRegistrar, StockReservationExpirySweepJobRegistrar, DeviceRegistryReconcileJobRegistrar, ProductJobsHousekeepingRegistrar

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.18
Nodes (7): ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 205 - "ProductImportJobRunner"
Cohesion: 0.17
Nodes (10): ProductImportRowError, ProductImportJobRunner, BatchSummary, RowResult, Created, Unchanged, Updated, ProductRow (+2 more)

### Community 211 - "Request"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 215 - "RouteHandlerBuilderExtensions.TransformResultTo"
Cohesion: 0.09
Nodes (16): RouteHandlerBuilderExtensions, Endpoint, Endpoint, Response, Id, Endpoint, Endpoint, Endpoint (+8 more)

### Community 216 - "AuditLogOptions"
Cohesion: 0.29
Nodes (6): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator

### Community 217 - "IamModule"
Cohesion: 0.29
Nodes (6): IamModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority

### Community 218 - "IResxLocalizer"
Cohesion: 0.18
Nodes (5): CommonValidations, RequestValidator, RequestValidator, Request, RequestValidator

### Community 219 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 220 - "Request"
Cohesion: 0.29
Nodes (6): WarehouseConnectionStatus, Active, Deactivated, Request, Status, StoreId

### Community 221 - "Response"
Cohesion: 0.17
Nodes (10): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Endpoint, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent (+2 more)

### Community 222 - "ProductTemplateId"
Cohesion: 0.06
Nodes (31): ProductExportJob, FileName, ObjectKey, StoreId, ProductTemplate, Brand, Color, IsActive (+23 more)

### Community 223 - "JwtBearerConfigureOptions"
Cohesion: 0.18
Nodes (3): ApiKeyBearer, ApiKeyFormat, JwtBearerConfigureOptions

### Community 224 - "InventoryOptions"
Cohesion: 0.05
Nodes (36): InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays, MaxOccurrencesPerSeries (+28 more)

### Community 225 - "system_diagnostics"
Cohesion: 0.10
Nodes (4): IAM.Infrastructure.Auth.ApiKeys, IAM.Infrastructure.Auth, LoginMethods, SessionRevokedReasons

### Community 226 - "Request"
Cohesion: 0.40
Nodes (5): Request, Body, Id, RequestBody, Threshold

### Community 227 - "SecretProtector"
Cohesion: 0.10
Nodes (16): SecretProtector, DeprovisionUserRequest, DeprovisionUserResponse, ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered (+8 more)

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "InterModuleRequestHandler"
Cohesion: 0.10
Nodes (17): ResxLocalizationOptions, DefaultCulture, SupportedCultures, IInterModuleRequestHandler, InterModuleRequestHandler, DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse (+9 more)

### Community 230 - "Key decisions"
Cohesion: 0.17
Nodes (11): 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids, 8. Which entities get which layers (+3 more)

### Community 231 - "Response"
Cohesion: 0.29
Nodes (7): Response, Id, LowStockThreshold, ProductId, ProductName, QuantityOnHand, StoreId

### Community 232 - "Request"
Cohesion: 0.29
Nodes (7): Request, MaxPrice, MaxQuantity, MinPrice, MinQuantity, Name, SearchTerm

### Community 234 - "ListImports/Request.cs"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Products.v1.ListImports, Request, RequestValidator

### Community 235 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.08
Nodes (16): RouteHandlerBuilderExtensions, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+8 more)

### Community 236 - "Request"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg, WidthCm (+2 more)

### Community 237 - "Stores/v1/My/AuditLog/Request.cs"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.My.AuditLog, Request, RequestValidator

### Community 238 - "Error"
Cohesion: 0.05
Nodes (31): Inventory.Domain.StockLevels.Errors, Error, Key, ParameterName, StatusCode, SubErrors, Value, IResult (+23 more)

### Community 239 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 240 - "Response"
Cohesion: 0.09
Nodes (17): Setup, Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId, ProviderReference, ProviderStatus (+9 more)

### Community 241 - "ListBulkAdjustments/Request.cs"
Cohesion: 0.50
Nodes (3): Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, Request, RequestValidator

### Community 242 - "List/Request.cs"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.ApiKeys.v1.List, Request, RequestValidator

### Community 243 - "FirebasePushGateway"
Cohesion: 0.12
Nodes (4): IPushGateway, DummyPushGateway, FirebasePushGateway, NoPushGateway

### Community 244 - "Response"
Cohesion: 0.33
Nodes (5): Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 245 - "PathConditions"
Cohesion: 0.11
Nodes (4): ErrorKeys, PathCondition, PathConditions, SourceComments

### Community 246 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 247 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 248 - "WarehouseConnections/v1/My/Search/Request.cs"
Cohesion: 0.50
Nodes (3): Inventory.Endpoints.WarehouseConnections.v1.My.Search, Request, RequestValidator

### Community 250 - "RegistrationOptions.cs"
Cohesion: 0.50
Nodes (3): RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator

### Community 252 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 261 - "ObservabilityOptions"
Cohesion: 0.06
Nodes (28): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+20 more)

### Community 262 - "Request"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, PhoneNumber, RequestValidator

### Community 263 - "Response"
Cohesion: 0.33
Nodes (5): Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 264 - "Request"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, PhoneNumber, RequestValidator

### Community 266 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 269 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 270 - "Request"
Cohesion: 0.40
Nodes (5): Request, Brand, Color, Model, SearchTerm

### Community 271 - "Request"
Cohesion: 0.50
Nodes (3): Request, RefreshToken, RequestValidator

### Community 273 - "RequestBody"
Cohesion: 0.22
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 276 - "ApplicationUserId"
Cohesion: 0.03
Nodes (50): ApplicationUserId, IsEmpty, Value, Id, IKeycloakAdminClient, KeycloakApiKeyPage, KeycloakUser, KeycloakUserPage (+42 more)

### Community 277 - "Request"
Cohesion: 0.50
Nodes (3): Request, PhoneNumber, RequestValidator

### Community 278 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 279 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 280 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 281 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 282 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 283 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 284 - "Request"
Cohesion: 0.50
Nodes (3): Request, StoreId, RequestValidator

### Community 285 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 286 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 287 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 289 - "ModuleCatalogGenerator"
Cohesion: 0.19
Nodes (4): SecretSettingNames, ModuleCatalogGenerator, Name, SecretNames

### Community 294 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 295 - "ObjectStorageRetryMode"
Cohesion: 0.67
Nodes (3): ObjectStorageRetryMode, Adaptive, Standard

### Community 299 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, ExpiresAt, Name, Scopes, RequestValidator

### Community 302 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 314 - "Request"
Cohesion: 0.40
Nodes (4): Request, File, Id, RequestValidator

### Community 316 - "Common.Application.Options"
Cohesion: 0.04
Nodes (34): Notifications.Application.Sms, Common.Application.Persistence.Inbox, Notifications.Infrastructure.Email, Inventory.Application.Persistence, Inventory.Application.ProductSummaries, Inventory.Application.IntegrationEventHandlers, Notifications.Infrastructure.Alerts, Common.IntegrationEvents (+26 more)

### Community 317 - "SecretProtectionOptions"
Cohesion: 0.15
Nodes (10): Project Instructions (CLAUDE.md), Connect a store to a warehouse system, Getting started, Queued work: accept, queue, poll, Troubleshooting, Your first requests, README (Boilerplate Overview), SecretProtectionOptions (+2 more)

### Community 318 - "RowOutcome"
Cohesion: 0.40
Nodes (5): RowOutcome, Created, Rejected, Unchanged, Updated

### Community 323 - "fluentvalidation"
Cohesion: 0.03
Nodes (73): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Products.v1.My.SetAttributes, Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Inventory.Endpoints.StockReservations.v1.Commit, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment (+65 more)

### Community 327 - "Common.Infrastructure.Extensions"
Cohesion: 0.05
Nodes (28): Common.Infrastructure.Modules, IAM.Endpoints.Captcha.VersionNeutral, Notifications.Infrastructure.Devices, Notifications.Application.Push, Common.Endpoints.Versioning, Common.Infrastructure.RateLimiting, Notifications.Infrastructure.Push, Products.Infrastructure.RateLimiting (+20 more)

### Community 328 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 330 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 339 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 340 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

## Knowledge Gaps
- **1414 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1409 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2121 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **75 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ApplicationUserId` connect `ApplicationUserId` to `StockMovement`, `CancellationToken`, `AuditLogEntry`, `DateTimeOffset`, `DeviceRegistration`, `DomainEvent`, `IInterModuleRequestClient`, `AuditableEntityResponse`, `CancellationToken`, `NotificationPayload`, `DeviceRegistryReconciliationService`, `ApiKeyResponse`, `IIntegrationEventOutbox.Collect`, `DefaultIdType`, `EntityTypeBuilder`, `ILogger`, `AlertRecipientsReconciliationJob.FetchPageAsync`, `ProductsOptions`, `Response`, `JobRow`, `StoreId`, `CurrentUser`, `JsonSerializerOptions`, `V1StoreCreatedDomainEvent`, `CancellationToken`, `InventoryDbContext`, `IInterModuleRequest`, `Request`, `SecretProtector`, `InterModuleRequestHandler`, `Error`, `Request`, `Request`?**
  _High betweenness centrality (0.048) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1414 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockMovement` be split into smaller, more focused modules?**
  _Cohesion score 0.07575757575757576 - nodes in this community are weakly interconnected._
- **Why does `Common.Application.Options` connect `Common.Application.Options` to `system_diagnostics`, `Inventory.Domain.WarehouseConnections`, `Common.Domain.ResultMonad`, `ProductImportJobRunner.cs`, `Common.Domain.StronglyTypedIds`, `ResiliencyOptions`, `IReadOnlyList`, `microsoft_entityframeworkcore`, `IamModule.MapEndpoints`, `DeviceRegistryReconciliationService`, `CachingOptions.cs`, `FixedWindow`, `ProductsOptions`, `Common.InterModuleRequests.Contracts`, `SecurityHeadersMiddleware`, `PushOptions`, `Host.Swagger`, `OutboxOptions.cs`, `DatabaseOptions.cs`, `ModulesOptions.cs`, `Attribute`, `system_diagnostics`, `RegistrationOptions.cs`, `ModuleCatalogGenerator`, `fluentvalidation`, `Common.Infrastructure.Extensions`?**
  _High betweenness centrality (0.047) - this node is a cross-community bridge._
- **Should `system_diagnostics` be split into smaller, more focused modules?**
  _Cohesion score 0.0625 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `CancellationToken` to `IReadOnlyCollection`, `CancellationToken`, `Task`, `DateTimeOffset`, `DomainEvent`, `IInterModuleRequestClient`, `CancellationToken`, `Endpoint.SearchAsync`, `DefaultIdType`, `NotificationPayload`, `BrevoEmailGateway`, `VerifyPhoneOtpResponse`, `EmailOptions`, `ApiKeyResponse`, `IIntegrationEventOutbox.Collect`, `Persistence conventions`, `Result`, `ICaptchaService`, `ProductId`, `ProductImage`, `OtpOptions`, `StoreId`, `GrantedPermissionReader`, `Endpoint.ReserveSeriesAsync`, `NetGsmSmsGateway`, `EmailOtpDispatchOutcome`, `SmsOtpDispatchOutcome`, `ProductImportJob`, `WarehouseConnectionId`, `StockReservationId`, `IInterModuleRequest`, `ConstraintViolationExtensions.SaveChangesDetectingConflictAsync`, `Response`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `IInterModuleRequest`, `StockBulkAdjustJobRunner.ReadSlice`, `ReCaptchaService`, `ProductImportJobRunner`, `ProductTemplateId`, `SecretProtector`, `ResultTelemetryExtensions`, `Error`, `ApplicationUserId`?**
  _High betweenness centrality (0.042) - this node is a cross-community bridge._
- **Should `Inventory.Domain.WarehouseConnections` be split into smaller, more focused modules?**
  _Cohesion score 0.04627766599597585 - nodes in this community are weakly interconnected._