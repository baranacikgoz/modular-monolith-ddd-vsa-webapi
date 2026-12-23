# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-22)

## Corpus Check
- 998 files · ~206,231 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7807 nodes · 23741 edges · 340 communities (264 shown, 76 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 1923 edges (avg confidence: 0.82)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `6f3c09fb`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockMovement
- Host.Infrastructure
- KeycloakTokenClient
- IReadOnlyList
- OutboxMessage
- IReadOnlyCollection
- PaginationRequest
- ProductImportJobEnqueuer.EnqueueAsync
- InterModuleRequestHandlerDefinition
- Task
- Common.Domain.ResultMonad
- Evaluator
- IConnectionMultiplexer
- IKeycloakApiKeyStore
- GlobalExceptionHandlingMiddleware
- AuditLogEntry
- IDbContext
- ValueTask
- Common.Domain.StronglyTypedIds
- DomainEvent
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- StockLevel
- AlertRecipientsReconciliationJob
- ResiliencyOptions
- Baseline
- Endpoint.RegisterAsync
- Store.RemoveProduct
- RouteGroupBuilder
- RouteGroupBuilder
- PaginationQueryableExtensions
- RouteGroupBuilder
- Response
- ProjectionUpsertOutcome
- BackgroundJobsModule
- AdminRepresentations.cs
- microsoft_entityframeworkcore
- Task
- SmsOptions
- Endpoint.SearchAsync
- TraceScope
- DefaultIdType
- SolutionReflection
- OutboxOptions
- ReprotectWarehouseSecretsHandler
- Outbox Misuse Check
- IEmailGateway
- ProgramIndex
- host
- ProductsDbContext
- IamModule.MapEndpoints
- VerifyPhoneOtpResponse
- KeyedResiliencePipelines
- EmailOptions
- GetActiveSessionIdsRequest
- Cross-Module Reference Violation
- PersonalDataRedaction
- PolicyEvaluation
- ApiKeyResponse
- JsonApiWarehouseGateway
- ProductImportJobRunner
- IIntegrationEventOutbox.Collect
- ModuleCatalogGenerator.Generate
- ValidationContextExtensions.IsProduction
- BehaviorTracer.Analysis
- BoundedRequestCaptureStream
- Persistence conventions
- SecretProtector
- IReadOnlyList
- Setup.MapProductTemplatesEndpoints
- EffectKind
- Request
- AsNoTracking Coverage Check
- UserRepresentation
- Response
- IEnumerable
- KeycloakOptions
- KeyedResiliencePipelines
- IPrivateObjectStore
- Request
- DefaultIdType
- PaginationRequestValidator
- EntityTypeBuilder
- CachingOptions.cs
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- IReadOnlyList
- Dictionary
- FixedWindow
- Products/v1/Update/Request.cs
- Setup.AddCustomSwagger
- Product
- Setup.AddAuthInfrastructure
- Response
- InventoryDbContext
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
- Endpoint.SendOtp
- StoreId
- Common.Domain
- CaptchaOptions
- AuthorizationOperationFilter.Apply
- Setup.AddCustomSwagger
- IlScanner
- GrantedPermissionReader
- ProductId
- HttpContextTargetingContextAccessor
- PaginationCursor
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- InventoryModule
- KeycloakPermissionRequirement
- Stores/v1/Update/Request.cs
- OptionsSource
- BulkImportOptions
- Request
- ReferenceGenerators.Authorization
- docker-compose.yml (Base Stack)
- IServiceCollection
- ObjectStorageOptions
- NonEffectList
- PushOptions
- IAggregateRoot
- HttpContext
- services
- mm.postgres
- Host.Swagger
- Type
- mm.rabbitmq
- Program.cs
- ProvisionUserRequestHandler
- Setup.MapApiKeysEndpoints
- Options
- IApplicationBuilder
- InterModuleRequestOptions
- JsonSerializerOptions
- WarehouseConnectionResponse
- ProcessedMessage
- Request
- NetGsmSmsGateway
- WebhookDelivery
- Request
- Setup.GuardOutboundAddresses
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- RequestLoggingOptions
- Request
- AuditableEntity
- V1WarehouseConnectionCreatedDomainEvent
- ReadOnlySpan
- Request
- CustomValidator
- StockReservationId
- IInventoryDbContext
- IamModule
- Response
- Notifications.Application/IAssemblyReference.cs
- InventoryDbContext
- Request
- SendRequestBody
- ApplicationUserId
- Endpoint.DownloadExportAsync
- Request
- RequestBody
- FlagsEnumDocumentFilter.CombinedValue
- OutboxOptions.cs
- WorkbookReader.ReadRows
- RabbitMqOptions
- OtpOptions
- DatabaseOptions.cs
- Response
- ModulesOptions.cs
- Request
- StockBulkAdjustJobRunner.SaveBatchAsync
- Request
- Endpoint.VerifyOtp
- Response
- FeatureFlags
- Response
- RequestBody
- StronglyTypedIdHelper.TryDeserialize
- Attribute
- Setup.GuardOutboundAddresses
- StockBulkAdjustJobRunner.ReadSlice
- Endpoint.ListSessions
- RecurringJobDue.Read
- Setup
- KeycloakScopes
- ReCaptchaService
- OutboundAddressRefusedException
- ProductImportJob
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- StockBulkAdjustJob
- Request
- PackageList
- CorsOptions
- IAM.Domain
- AuditableEntityResponse
- AuditLogRetentionService
- Unreachable
- Request
- ResultTelemetryExtensions
- Request
- TokenResponseRepresentation
- ProductTemplateId
- Stores/v1/My/AuditLog/Request.cs
- InventoryOptions
- system_diagnostics
- Request
- IInterModuleRequestClient
- SendForEmail/Request.cs
- Endpoint.SendOtp
- ReservationStatus
- Request
- EmailMessage
- ListImports/Request.cs
- Response
- Request
- Response
- Error
- Request
- Response
- ListBulkAdjustments/Request.cs
- List/Request.cs
- Response
- Response
- PathConditions
- SourceComments.Render
- Request
- WarehouseConnections/v1/My/Search/Request.cs
- StronglyTypedIdBinder.cs
- Request
- BackgroundJobsModule.AddServices
- Request
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- Request
- IModule
- Request
- Response
- Request
- Inventory.Application/IAssemblyReference.cs
- Products/v1/My/Update/Request.cs
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- Request
- Request
- Request
- WarehouseConnectionId
- RequestBody
- ReverseProxyOptions
- Response
- List
- BackgroundJobsOptions
- Request
- Request
- ProductExportJobId
- Response
- Request
- Request
- AlertRecipient
- LogRedaction
- Request
- Request
- system_text_regularexpressions
- Inventory.Endpoints
- IAM.Endpoints
- Products.Endpoints
- Notifications.Infrastructure
- Request
- DevicesOptions
- ProviderStatusSnapshot
- StatusSnapshot
- Request
- Request
- Request
- UtcDateTimeOffsetConverter
- HealthCheckOptions
- Refusals.Note
- Request
- SmsCategory
- Common.Application.Options
- SecretProtectionOptionsValidator
- MovementTypeSnapshot
- fluentvalidation
- Common.Infrastructure.Extensions
- Request
- Request
- Request
- Request
- RowOutcome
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
2. `Common.Application.Options` - 217 edges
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
- `Gotchas` --references--> `FullTextSearchOptions`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Application/Options/FullTextSearchOptions.cs
- `Troubleshooting` --references--> `SecretProtectionOptions`  [INFERRED]
  docs/getting-started.md → src/Common/Common.Application/Options/SecretProtectionOptions.cs
- `Full-Text Search` --references--> `ApplySearchLanguageInterceptor`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Infrastructure/Persistence/Auditing/ApplySearchLanguageInterceptor.cs
- `Your first requests` --references--> `ProductCreatedIntegrationEvent`  [INFERRED]
  docs/getting-started.md → src/Common/Common.IntegrationEvents/Products.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Local Infrastructure Stack** — docker_compose_postgres, docker_compose_rabbitmq, docker_compose_redis, docker_compose_aspire_dashboard [EXTRACTED 1.00]

## Communities (340 total, 76 thin omitted)

### Community 0 - "StockMovement"
Cohesion: 0.08
Nodes (25): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+17 more)

### Community 2 - "KeycloakTokenClient"
Cohesion: 0.12
Nodes (12): DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse, SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, Endpoint, Endpoint (+4 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.07
Nodes (28): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, MethodBody, ScheduledJobDiscovery, TraceRun, Absorbing (+20 more)

### Community 5 - "OutboxMessage"
Cohesion: 0.07
Nodes (23): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+15 more)

### Community 6 - "IReadOnlyCollection"
Cohesion: 0.08
Nodes (5): WarehouseOutcomeUnknownException, WarehouseStockQuantity, Endpoint, HoldEnvelope, WarehouseHttpGateway

### Community 7 - "PaginationRequest"
Cohesion: 0.09
Nodes (22): PaginationRequest, After, IncludeTotal, PageNumber, PageSize, ShouldIncludeTotal, Skip, Take (+14 more)

### Community 8 - "ProductImportJobEnqueuer.EnqueueAsync"
Cohesion: 0.07
Nodes (11): IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore, S3PrivateObjectStore, S3PublicObjectStore (+3 more)

### Community 9 - "InterModuleRequestHandlerDefinition"
Cohesion: 0.17
Nodes (5): ConcurrencyConfiguratorExtensions, RunStockBulkAdjustJobHandlerDefinition, PushStockToWarehouseHandlerDefinition, RunProductExportJobHandlerDefinition, RunProductImportJobHandlerDefinition

### Community 10 - "Task"
Cohesion: 0.03
Nodes (16): IBackgroundJobs, IRecurringBackgroundJobs, CollectionExtensions, FeatureFlagResultExtensions, Result, Result, Error, IsFailure (+8 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.05
Nodes (53): Inventory.Application.StockLevels, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Common.Application.Search, Products.Domain.Products.Errors, IAM.Endpoints.ApiKeys.v1.RotateSecret, Inventory.Endpoints.StockReservations.v1.WebhookCallback, Common.Application.Logging (+45 more)

### Community 12 - "Evaluator"
Cohesion: 0.09
Nodes (13): Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice, ChoiceValue (+5 more)

### Community 14 - "IKeycloakApiKeyStore"
Cohesion: 0.16
Nodes (5): IKeycloakApiKeyStore, UpdateKeycloakApiKey, ApiKeyIdRequest, Id, Endpoint

### Community 15 - "GlobalExceptionHandlingMiddleware"
Cohesion: 0.13
Nodes (5): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RequestTraceId, GlobalExceptionHandlingMiddleware, RateLimitingMiddleware

### Community 16 - "AuditLogEntry"
Cohesion: 0.14
Nodes (9): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, BaseDbContext, AuditLog (+1 more)

### Community 17 - "IDbContext"
Cohesion: 0.07
Nodes (13): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, StockBulkAdjustRequestedIntegrationEvent (+5 more)

### Community 18 - "ValueTask"
Cohesion: 0.10
Nodes (5): ProblemResponse, ResultToAcceptedResponseTransformer, ResultToCreatedResponseTransformer, ResultToResponseTransformer, RequestBodyLimitFilter

### Community 19 - "Common.Domain.StronglyTypedIds"
Cohesion: 0.02
Nodes (35): Common.Domain.Outbound, Inventory.Application.WarehouseConnections, Inventory.Domain.WarehouseConnections.Errors, Common.Domain.StronglyTypedIds, IAM.Infrastructure.Keycloak.Representations, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Common.Infrastructure.Outbound (+27 more)

### Community 20 - "DomainEvent"
Cohesion: 0.05
Nodes (31): AggregateRoot, Events, Id, Version, DomainEvent, CreatedOn, Id, Version (+23 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.11
Nodes (7): RequestResponseBodyLoggingMiddleware, BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.06
Nodes (32): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+24 more)

### Community 24 - "StockLevel"
Cohesion: 0.08
Nodes (16): Inventory.Application.StockLevels.DomainEventHandlers.v1, V1StockLowThresholdRecoveredDomainEventHandlers, StockLowThresholdRecoveredIntegrationEventPublishingHandler, V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent, V1StockLowThresholdRecoveredDomainEvent, V1StockQuantityChangedDomainEventExtensions (+8 more)

### Community 25 - "AlertRecipientsReconciliationJob"
Cohesion: 0.11
Nodes (9): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, ProjectionReconciliationJob, AlertRecipientsReconcileJobRegistrar (+1 more)

### Community 26 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 27 - "Baseline"
Cohesion: 0.06
Nodes (26): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, PlatformTypes, AuditResult, AuditRun, EntryPointAudit (+18 more)

### Community 28 - "Endpoint.RegisterAsync"
Cohesion: 0.17
Nodes (8): UserSignedInIntegrationEvent, BindDeviceSessionRequest, BindDeviceSessionResponse, IKeycloakTokenClient, KeycloakTokens, CreateKeycloakUser, Endpoint, BindDeviceSessionRequestHandler

### Community 29 - "Store.RemoveProduct"
Cohesion: 0.13
Nodes (10): V1ProductImagesRemovedWithProductDomainEventHandlers, ProductImageObjectsOrphanedIntegrationEventPublishingHandler, V1ProductAddedToStoreDomainEvent, ProductSnapshot, V1ProductAddedToStoreDomainEventExtensions, V1ProductImagesRemovedWithProductDomainEvent, V1ProductRemovedFromStoreDomainEvent, ProductSnapshot (+2 more)

### Community 30 - "RouteGroupBuilder"
Cohesion: 0.07
Nodes (16): RouteHandlerBuilderExtensions, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+8 more)

### Community 31 - "RouteGroupBuilder"
Cohesion: 0.06
Nodes (28): RouteHandlerBuilderExtensions, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+20 more)

### Community 32 - "PaginationQueryableExtensions"
Cohesion: 0.11
Nodes (8): PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie, ParameterReplacer

### Community 33 - "RouteGroupBuilder"
Cohesion: 0.08
Nodes (16): LogRedactionExtensions, LogRedactionMetadata, ApiKeySecretResponse, Id, Key, Endpoint, Setup, Endpoint (+8 more)

### Community 34 - "Response"
Cohesion: 0.06
Nodes (30): StoreStatus, Active, Inactive, PendingApproval, Suspended, Endpoint, Response, Address (+22 more)

### Community 35 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 36 - "BackgroundJobsModule"
Cohesion: 0.15
Nodes (7): ICoreModule, BackgroundJobsModule, ActivitySourceNames, MeterNames, Name, StartupPriority, HangfireCustomAuthorizationFilter

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.11
Nodes (17): ErrorRepresentation, Error, ErrorDescription, ErrorMessage, Field, RoleRepresentation, Id, Name (+9 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.05
Nodes (27): Common.Infrastructure.Persistence.Inbox, Inventory.Endpoints.StockLevels.v1.Search, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence, Products.Infrastructure.Persistence.Seeding, Products.Application.Exports, Inventory.Infrastructure.IntegrationEventHandlers, Inventory.Infrastructure.InterModuleRequestHandlers (+19 more)

### Community 39 - "Task"
Cohesion: 0.04
Nodes (17): ICurrentUser, Id, IdAsString, Roles, SessionId, IVariantFeatureManagerExtensions, PersistenceQueryableExtensions, StockLevelRowLock (+9 more)

### Community 40 - "SmsOptions"
Cohesion: 0.10
Nodes (20): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+12 more)

### Community 41 - "Endpoint.SearchAsync"
Cohesion: 0.18
Nodes (9): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, Endpoint, Request, ProductName, PageResponse, ProductsCacheKeys (+1 more)

### Community 42 - "TraceScope"
Cohesion: 0.10
Nodes (8): EffectLog, Subject, PlatformWalk, StateWrites, Subjects, Tracer, TraceScope, TraceStep

### Community 43 - "DefaultIdType"
Cohesion: 0.04
Nodes (33): IInboxStore, StatelessInboxStore, Instance, IEvent, CreatedOn, Id, IntegrationEventConverter, IntegrationEvent (+25 more)

### Community 44 - "SolutionReflection"
Cohesion: 0.13
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 45 - "OutboxOptions"
Cohesion: 0.06
Nodes (25): OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes, MaxBackoffSeconds (+17 more)

### Community 46 - "ReprotectWarehouseSecretsHandler"
Cohesion: 0.16
Nodes (3): ReprotectWarehouseSecretsHandler, WarehouseSecretReprotectSweepJobRegistrar, WarehouseSecretReprotectSweepService

### Community 48 - "IEmailGateway"
Cohesion: 0.23
Nodes (5): IEmailGateway, DummyEmailGateway, NoEmailGateway, Setup, ThrottledEmailGateway

### Community 49 - "ProgramIndex"
Cohesion: 0.06
Nodes (18): MethodResolver, CandidateKind, GatewayLikeInterface, MakerOfMarkedObjects, WayOutTypeUser, OutboundCandidate, Why, OutboundCandidates (+10 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "ProductsDbContext"
Cohesion: 0.13
Nodes (7): EventDispatcher, IntegrationEventOutbox, HasPending, OutboxSaveHelper, NotificationsDbContext, AlertRecipients, DeviceRegistrations

### Community 52 - "IamModule.MapEndpoints"
Cohesion: 0.12
Nodes (9): IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Setup, Setup (+1 more)

### Community 53 - "VerifyPhoneOtpResponse"
Cohesion: 0.23
Nodes (8): OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse, VerifyPhoneOtpResponseExtensions, VerifyPhoneOtpRequestHandler

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.17
Nodes (6): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration, RetryAfterHeaderExtensions

### Community 55 - "EmailOptions"
Cohesion: 0.08
Nodes (24): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+16 more)

### Community 56 - "GetActiveSessionIdsRequest"
Cohesion: 0.30
Nodes (4): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler

### Community 59 - "PolicyEvaluation"
Cohesion: 0.05
Nodes (38): ReferenceGenerators.Authorization, AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry, RouteRef, ScopeEntry (+30 more)

### Community 60 - "ApiKeyResponse"
Cohesion: 0.08
Nodes (19): ApiKeyScope, CreatedKeycloakApiKey, KeycloakApiKey, KeycloakApiKeyPage, NewKeycloakApiKey, ApiKeyMode, Platform, User (+11 more)

### Community 61 - "JsonApiWarehouseGateway"
Cohesion: 0.13
Nodes (11): Connect a store to a warehouse system, Queued work: accept, queue, poll, Your first requests, FormApiWarehouseGateway, HoldResult, JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem (+3 more)

### Community 62 - "ProductImportJobRunner"
Cohesion: 0.12
Nodes (8): IBackgroundUserContext, UserId, BackgroundUserContext, UserId, ProductImportRequestedIntegrationEvent, ProductImportJobRunner, Slice, RunProductImportJobHandler

### Community 63 - "IIntegrationEventOutbox.Collect"
Cohesion: 0.06
Nodes (23): Inventory.Application.StockReservations.DomainEventHandlers.v1, DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockReservationCommittedDomainEventHandlers, StockReservationCommittedIntegrationEventPublishingHandler (+15 more)

### Community 64 - "ModuleCatalogGenerator.Generate"
Cohesion: 0.20
Nodes (7): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant

### Community 65 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.11
Nodes (11): CaptchaOptionsValidator, InventoryOptionsValidator, KeycloakOptionsValidator, OtpOptionsValidator, SignalROptions, RedisConnectionString, RequireRedisBackplaneInProduction, UseRedisBackplane (+3 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.08
Nodes (14): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, NuGetFolder, ProjectCompilation, LoadedProgram, WorkspaceLoader (+6 more)

### Community 67 - "BoundedRequestCaptureStream"
Cohesion: 0.13
Nodes (6): BoundedRequestCaptureStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 69 - "SecretProtector"
Cohesion: 0.12
Nodes (8): SecretGenerator, SecretProtector, Endpoint, Endpoint, Response, Id, WebhookPath, WebhookSecret

### Community 70 - "IReadOnlyList"
Cohesion: 0.05
Nodes (26): JsonbListExtensions, Options, AuditInput, EffectAudit, Observed, Calls, DomainEvents, ErrorKeys (+18 more)

### Community 71 - "Setup.MapProductTemplatesEndpoints"
Cohesion: 0.14
Nodes (8): Endpoint, Endpoint, Endpoint, Endpoint, Response, Brand, Color, Model

### Community 72 - "EffectKind"
Cohesion: 0.10
Nodes (15): OutboundMarks, EffectKind, BulkSql, Calls, Deletes, Inserts, Mutates, Publishes (+7 more)

### Community 73 - "Request"
Cohesion: 0.20
Nodes (10): Request, AttributeItem, Name, Value, Body, Id, RequestBody, Attributes (+2 more)

### Community 75 - "UserRepresentation"
Cohesion: 0.11
Nodes (15): KeycloakUser, KeycloakUserPage, GroupRepresentation, Id, UserRepresentation, Attributes, CreatedTimestamp, Credentials (+7 more)

### Community 76 - "Response"
Cohesion: 0.18
Nodes (10): PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions, Price (+2 more)

### Community 77 - "IEnumerable"
Cohesion: 0.12
Nodes (10): Cascade, Database, None, Tracker, Dependent, Cascades, Holder, PersistenceModel (+2 more)

### Community 78 - "KeycloakOptions"
Cohesion: 0.06
Nodes (34): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+26 more)

### Community 79 - "KeyedResiliencePipelines"
Cohesion: 0.17
Nodes (3): HttpClientKeyedExtensions, KeyedResiliencePipelines, WarehouseResiliencePipelines

### Community 80 - "IPrivateObjectStore"
Cohesion: 0.09
Nodes (13): JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, IPrivateObjectStore, StockBulkAdjustJobHousekeeping, StockJobsHousekeeping (+5 more)

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "DefaultIdType"
Cohesion: 0.03
Nodes (46): IIntegrationEventOutbox, IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration (+38 more)

### Community 83 - "PaginationRequestValidator"
Cohesion: 0.11
Nodes (14): PaginationRequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator (+6 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.15
Nodes (6): JobRowConfiguration, TrigramIndexExtensions, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, ProductExportJobConfiguration, ProductImportJobConfiguration

### Community 85 - "CachingOptions.cs"
Cohesion: 0.15
Nodes (13): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+5 more)

### Community 86 - "ILogger"
Cohesion: 0.03
Nodes (26): DatabaseSeederOrchestrator, SeedingCompletionTracker, CriticalAlertRaisedIntegrationEvent, LoginCompletion, RunStockBulkAdjustJobHandler, StockBulkAdjustJobEnqueuer, StockBulkAdjustJobRunner, StockJobRequeueService (+18 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.08
Nodes (18): ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, ModuleCatalogGenerator, Name, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator (+10 more)

### Community 89 - "IReadOnlyList"
Cohesion: 0.18
Nodes (7): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, AlertRecipientsCursor

### Community 90 - "Dictionary"
Cohesion: 0.14
Nodes (10): TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames, Methods (+2 more)

### Community 91 - "FixedWindow"
Cohesion: 0.27
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 93 - "Setup.AddCustomSwagger"
Cohesion: 0.24
Nodes (4): FlagsEnumSchemaFilter, NullableReferenceSchemaFilter, ProblemDetailsSchemaFilter, StronglyTypedIdSchemaFilter

### Community 94 - "Product"
Cohesion: 0.06
Nodes (33): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, V1ProductDescriptionUpdatedDomainEvent, V1ProductNameUpdatedDomainEvent, Product, Attributes, Description (+25 more)

### Community 95 - "Setup.AddAuthInfrastructure"
Cohesion: 0.13
Nodes (4): ApiKeyBearer, ApiKeyFormat, JwtBearerConfigureOptions, Setup

### Community 96 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 97 - "InventoryDbContext"
Cohesion: 0.09
Nodes (20): StoreDailyStockTotal, CommittedReservations, CommittedUnits, Day, StoreId, StockPushDirtyItem, LastErrorKey, MarkedOn (+12 more)

### Community 98 - "ProductsOptions"
Cohesion: 0.06
Nodes (31): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+23 more)

### Community 99 - "ProductImage"
Cohesion: 0.10
Nodes (16): V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage, ContentType, ObjectKey, ProductId, SizeBytes, ProductImageId (+8 more)

### Community 100 - "Response"
Cohesion: 0.05
Nodes (39): IAM.Endpoints.Users.VersionNeutral.Me.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email, Enabled (+31 more)

### Community 101 - "JobRow"
Cohesion: 0.11
Nodes (13): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+5 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.05
Nodes (15): RequireFeatureFilter, RouteHandlerBuilderExtensions, OpenRedisConnection, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, INotificationDispatcher, INotificationsClient (+7 more)

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.11
Nodes (12): IAM.Endpoints.ApiKeys.v1.ListScopes, Endpoint, Response, Description, Endpoints, Mode, Name, Resource (+4 more)

### Community 105 - "FullTextSearchOptions"
Cohesion: 0.05
Nodes (37): Project Instructions (CLAUDE.md), 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids (+29 more)

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.06
Nodes (19): Notifications.Application.Otp, Common.Endpoints, Common.InterModuleRequests, Products.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Spreadsheets, Notifications.Infrastructure.Devices, Common.Application.Caching, Notifications.Infrastructure.Telemetry (+11 more)

### Community 107 - "Response"
Cohesion: 0.33
Nodes (5): Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 108 - "Endpoint.SendOtp"
Cohesion: 0.17
Nodes (10): OtpDispatchErrors, SendPhoneOtpRequest, SendPhoneOtpResponse, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled, Endpoint (+2 more)

### Community 109 - "StoreId"
Cohesion: 0.06
Nodes (24): V1StoreCreatedDomainEventHandlers, SimulateSomeBusinessHandler, StoreCreatedIntegrationEventPublishingHandler, V1StoreAddressUpdatedDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreCreatedDomainEvent, StoreId, Response (+16 more)

### Community 110 - "Common.Domain"
Cohesion: 0.09
Nodes (8): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1, Common.Domain

### Community 111 - "CaptchaOptions"
Cohesion: 0.09
Nodes (20): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold (+12 more)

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
Cohesion: 0.18
Nodes (4): IKeycloakPermissionClient, GrantedPermissionReader, GrantedPermissionSet, KeycloakPermissionAuthorizationHandler

### Community 116 - "ProductId"
Cohesion: 0.06
Nodes (22): GetProductRequest, GetProductResponse, V1ProductCreatedDomainEvent, V1ProductQuantityDecreasedDomainEvent, V1ProductQuantityIncreasedDomainEvent, V1ProductSkuAssignedDomainEvent, ProductId, Request (+14 more)

### Community 117 - "HttpContextTargetingContextAccessor"
Cohesion: 0.15
Nodes (4): ApiKeyClients, IdAsString, HttpContextTargetingContextAccessor, CallerLogEnricher

### Community 118 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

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

### Community 123 - "InventoryModule"
Cohesion: 0.18
Nodes (9): InventoryModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, Policies, WarehouseWebhookRateLimitingPolicy (+1 more)

### Community 124 - "KeycloakPermissionRequirement"
Cohesion: 0.14
Nodes (4): KeycloakPermission, KeycloakPermissionPolicyProvider, KeycloakPermissionRequirement, Permission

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
Cohesion: 0.27
Nodes (3): ApiOperation, Route, ApiOperations

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.03
Nodes (38): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+30 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.05
Nodes (29): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+21 more)

### Community 134 - "NonEffectList"
Cohesion: 0.22
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "IAggregateRoot"
Cohesion: 0.18
Nodes (9): IAggregateRoot, Events, Id, Version, IAuditableEntity, CreatedBy, CreatedOn, LastModifiedBy (+1 more)

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 141 - "Type"
Cohesion: 0.20
Nodes (7): HostModel, DomainEvents, IntegrationEvents, Methods, Requests, Solution, TypeFacts

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 143 - "Program.cs"
Cohesion: 0.20
Nodes (4): Host, Host.Configurations, Setup, Program

### Community 144 - "ProvisionUserRequestHandler"
Cohesion: 0.20
Nodes (8): ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected, ProvisionUserResponse, ProvisionUserRequestHandler

### Community 145 - "Setup.MapApiKeysEndpoints"
Cohesion: 0.18
Nodes (5): Setup, Endpoint, Endpoint, Endpoint, Endpoint

### Community 146 - "Options"
Cohesion: 0.22
Nodes (6): ReferenceGenerators, Options, ConfigurationsDirectory, OpenApiFile, OptionsDirectory, RealmFile

### Community 147 - "IApplicationBuilder"
Cohesion: 0.07
Nodes (14): RequestBodyLimitMiddleware, Setup, AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard, SecurityHeadersMiddleware, Setup, Setup (+6 more)

### Community 148 - "InterModuleRequestOptions"
Cohesion: 0.12
Nodes (10): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestOptionsValidator, InterModuleRequestHandlerDefinition (+2 more)

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "WarehouseConnectionResponse"
Cohesion: 0.09
Nodes (15): Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Response, WebhookPath (+7 more)

### Community 151 - "ProcessedMessage"
Cohesion: 0.16
Nodes (6): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, ProjectionUpsertExtensions, ProcessedMessageConfiguration

### Community 152 - "Request"
Cohesion: 0.22
Nodes (6): Endpoint, Endpoint, Request, ClientRequestId, File, ProductTemplateId

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.07
Nodes (20): ISmsGateway, OtpTemplateConfiguration, DummySmsGateway, NetGsmSmsGateway, SendMessageBody, Msg, No, SendRequestBody (+12 more)

### Community 154 - "WebhookDelivery"
Cohesion: 0.23
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 155 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator, RequestValidator

### Community 156 - "Setup.GuardOutboundAddresses"
Cohesion: 0.36
Nodes (4): IHostAddressResolver, SystemHostAddressResolver, OutboundConnectGuard, Setup

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.16
Nodes (9): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable (+1 more)

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "RequestLoggingOptions"
Cohesion: 0.12
Nodes (9): RequestLoggingOptions, ExcludedPathPrefixes, LogQueryString, LogRequestBody, LogResponseBody, RequestBodyLogLimitBytes, ResponseBodyLogLimitBytes, RequestLoggingOptionsValidator (+1 more)

### Community 160 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 161 - "AuditableEntity"
Cohesion: 0.22
Nodes (8): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version

### Community 162 - "V1WarehouseConnectionCreatedDomainEvent"
Cohesion: 0.14
Nodes (11): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, WarehouseProvider, Dummy (+3 more)

### Community 164 - "Request"
Cohesion: 0.15
Nodes (11): ProviderStatusResolution, Mapped, Unrecognized, Request, DeliveryId, OccurredOn, ProviderReference, ReservationId (+3 more)

### Community 165 - "CustomValidator"
Cohesion: 0.04
Nodes (29): AlertRecipientsOptionsValidator, AuditLogOptionsValidator, BulkImportOptionsValidator, JobHousekeepingOptionsValidator, ObservabilityOptionsValidator, ResxLocalizationOptionsValidator, SecurityHeadersOptions, Headers (+21 more)

### Community 166 - "StockReservationId"
Cohesion: 0.04
Nodes (43): ServiceAccountTokenCache, AccessToken, ExpiresAt, V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderEventTimeRecordedDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent (+35 more)

### Community 167 - "IInventoryDbContext"
Cohesion: 0.05
Nodes (31): AuditLogDto, PaginationResponse, HasNext, HasPrevious, HasTotal, NextPageNumber, PreviousPageNumber, TotalPages (+23 more)

### Community 168 - "IamModule"
Cohesion: 0.29
Nodes (6): IamModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority

### Community 169 - "Response"
Cohesion: 0.29
Nodes (6): Endpoint, Response, Description, Name, Price, Quantity

### Community 171 - "InventoryDbContext"
Cohesion: 0.11
Nodes (14): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+6 more)

### Community 172 - "Request"
Cohesion: 0.22
Nodes (8): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken, RequestValidator

### Community 173 - "SendRequestBody"
Cohesion: 0.15
Nodes (13): SendAttachment, Content, Name, SendContact, Email, Name, SendRequestBody, Attachments (+5 more)

### Community 174 - "ApplicationUserId"
Cohesion: 0.05
Nodes (22): CacheKeys, For, ApplicationUserId, IsEmpty, Value, ActorNames, CurrentUser, BackgroundUserIdAsString (+14 more)

### Community 175 - "Endpoint.DownloadExportAsync"
Cohesion: 0.26
Nodes (7): Endpoint, FileDownload, FileReference, FileRow, Request, Id, RequestValidator

### Community 176 - "Request"
Cohesion: 0.22
Nodes (9): Request, MaxPrice, MaxQuantity, MinPrice, MinQuantity, Name, OwnerId, SearchTerm (+1 more)

### Community 177 - "RequestBody"
Cohesion: 0.13
Nodes (14): Request, Body, RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence (+6 more)

### Community 179 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 180 - "WorkbookReader.ReadRows"
Cohesion: 0.15
Nodes (3): StringExtensions, CsvWriter, FormulaGuard

### Community 181 - "RabbitMqOptions"
Cohesion: 0.14
Nodes (13): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+5 more)

### Community 182 - "OtpOptions"
Cohesion: 0.12
Nodes (13): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+5 more)

### Community 183 - "DatabaseOptions.cs"
Cohesion: 0.50
Nodes (3): DatabaseOptions, ConnectionString, DatabaseOptionsValidator

### Community 184 - "Response"
Cohesion: 0.23
Nodes (6): Common.InterModuleRequests.Inventory, IInterModuleRequestHandler, InterModuleRequestHandler, GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 185 - "ModulesOptions.cs"
Cohesion: 0.50
Nodes (3): ModulesOptions, EnabledModules, ModulesOptionsValidator

### Community 186 - "Request"
Cohesion: 0.22
Nodes (8): Request, Description, Name, Price, ProductTemplateId, Quantity, Sku, RequestValidator

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.23
Nodes (7): StockBulkAdjustRowError, AdjustmentRow, RowParser, BatchSummary, RowResult, Adjusted, SheetRow

### Community 188 - "Request"
Cohesion: 0.33
Nodes (5): Request, Body, Id, RequestBodyValidator, RequestValidator

### Community 189 - "Endpoint.VerifyOtp"
Cohesion: 0.10
Nodes (14): IssueVerificationTokenRequest, IssueVerificationTokenResponse, VerifyEmailOtpRequest, VerifyEmailOtpResponse, EmailNormalization, VerifyEmailOtpResponseExtensions, Endpoint, Response (+6 more)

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
Cohesion: 0.08
Nodes (20): Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator, RequestValidator (+12 more)

### Community 195 - "Attribute"
Cohesion: 0.07
Nodes (23): Common.Domain.DataProtection, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute (+15 more)

### Community 196 - "Setup.GuardOutboundAddresses"
Cohesion: 0.26
Nodes (3): AnyAddress, IOutboundAddressRule, PublicAddressesOnly

### Community 198 - "Endpoint.ListSessions"
Cohesion: 0.13
Nodes (14): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, Endpoint, Response, ClientId, DeviceName (+6 more)

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.12
Nodes (8): Setup, ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 205 - "ProductImportJob"
Cohesion: 0.05
Nodes (43): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+35 more)

### Community 210 - "StockBulkAdjustJob"
Cohesion: 0.11
Nodes (12): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+4 more)

### Community 211 - "Request"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 212 - "PackageList"
Cohesion: 0.38
Nodes (3): PackageList, Empty, Unclassified

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 215 - "AuditableEntityResponse"
Cohesion: 0.06
Nodes (32): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, Endpoint, Response (+24 more)

### Community 216 - "AuditLogRetentionService"
Cohesion: 0.17
Nodes (7): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogRetentionJobRegistrar, AuditLogRetentionService

### Community 217 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 218 - "Request"
Cohesion: 0.05
Nodes (27): RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, Request, CaptchaToken, PhoneNumber, RequestValidator, Request (+19 more)

### Community 220 - "Request"
Cohesion: 0.29
Nodes (6): WarehouseConnectionStatus, Active, Deactivated, Request, Status, StoreId

### Community 221 - "TokenResponseRepresentation"
Cohesion: 0.33
Nodes (6): TokenResponseRepresentation, AccessToken, ExpiresIn, RefreshExpiresIn, RefreshToken, SessionState

### Community 222 - "ProductTemplateId"
Cohesion: 0.08
Nodes (21): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, ProductTemplate, Brand, Color, IsActive, Model (+13 more)

### Community 223 - "Stores/v1/My/AuditLog/Request.cs"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.My.AuditLog, Request, RequestValidator

### Community 224 - "InventoryOptions"
Cohesion: 0.03
Nodes (43): ResultToResponseTransformer, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays (+35 more)

### Community 225 - "system_diagnostics"
Cohesion: 0.05
Nodes (10): IAM.Infrastructure.Auth.ApiKeys, BackgroundJobs.Telemetry, Products.Endpoints.Products.v1.Import, BackgroundJobs, IAM.Infrastructure.Auth, Inventory.Endpoints.StockLevels.v1.BulkAdjust, Products.Endpoints.Products.v1.Export, AccessTokenReader (+2 more)

### Community 226 - "Request"
Cohesion: 0.25
Nodes (7): Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 227 - "IInterModuleRequestClient"
Cohesion: 0.26
Nodes (7): IInterModuleRequest, IInterModuleRequestClient, DeprovisionUserRequest, DeprovisionUserResponse, ProvisionUserRequest, DeprovisionUserRequestHandler, Endpoint

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "Endpoint.SendOtp"
Cohesion: 0.15
Nodes (12): ResxLocalizationOptions, DefaultCulture, SupportedCultures, EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled (+4 more)

### Community 231 - "ReservationStatus"
Cohesion: 0.10
Nodes (13): V1StockReservationProviderStatusMirroredDomainEventExtensions, ProviderStatusMap, ReservationStatus, Active, Committed, Expired, Released, RequiresReconciliation (+5 more)

### Community 232 - "Request"
Cohesion: 0.29
Nodes (7): Request, MaxPrice, MaxQuantity, MinPrice, MinQuantity, Name, SearchTerm

### Community 233 - "EmailMessage"
Cohesion: 0.06
Nodes (15): OtpCacheEntry, EmailNotSentIntegrationEvent, EmailRequestedIntegrationEvent, EmailSentIntegrationEvent, StoredEmailAttachment, EmailAttachment, EmailMessage, Attachments (+7 more)

### Community 234 - "ListImports/Request.cs"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Products.v1.ListImports, Request, RequestValidator

### Community 235 - "Response"
Cohesion: 0.17
Nodes (10): Endpoint, PackageDimensionsResponse, Response, Attributes, Description, Name, PackageDimensions, Price (+2 more)

### Community 236 - "Request"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg, WidthCm (+2 more)

### Community 237 - "Response"
Cohesion: 0.13
Nodes (15): ProductExportJob, FileName, ObjectKey, StoreId, Response, FailureKey, FileName, FinishedOn (+7 more)

### Community 238 - "Error"
Cohesion: 0.05
Nodes (30): Inventory.Domain.StockLevels.Errors, Error, Key, ParameterName, StatusCode, SubErrors, Value, IResult (+22 more)

### Community 239 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 240 - "Response"
Cohesion: 0.18
Nodes (10): Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId, ProviderReference, ProviderStatus, Quantity (+2 more)

### Community 241 - "ListBulkAdjustments/Request.cs"
Cohesion: 0.50
Nodes (3): Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, Request, RequestValidator

### Community 242 - "List/Request.cs"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.ApiKeys.v1.List, Request, RequestValidator

### Community 243 - "Response"
Cohesion: 0.40
Nodes (4): Response, CommittedReservations, CommittedUnits, Day

### Community 244 - "Response"
Cohesion: 0.33
Nodes (5): Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 245 - "PathConditions"
Cohesion: 0.14
Nodes (4): ConditionText, ErrorKeys, PathCondition, PathConditions

### Community 247 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 248 - "WarehouseConnections/v1/My/Search/Request.cs"
Cohesion: 0.50
Nodes (3): Inventory.Endpoints.WarehouseConnections.v1.My.Search, Request, RequestValidator

### Community 250 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 252 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 260 - "Request"
Cohesion: 0.50
Nodes (3): Request, StoreId, RequestValidator

### Community 261 - "IModule"
Cohesion: 0.12
Nodes (17): IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, NotificationsModule, ActivitySourceNames (+9 more)

### Community 262 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 263 - "Response"
Cohesion: 0.33
Nodes (5): Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 264 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 266 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 269 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 270 - "Request"
Cohesion: 0.40
Nodes (5): Request, Brand, Color, Model, SearchTerm

### Community 271 - "Request"
Cohesion: 0.50
Nodes (3): Request, RefreshToken, RequestValidator

### Community 272 - "WarehouseConnectionId"
Cohesion: 0.07
Nodes (17): ICoalescableIntegrationEvent, CoalesceKey, StockPushDueIntegrationEvent, CoalesceKey, IWarehouseGateway, IWarehouseGatewayFactory, WarehouseConnectionId, Endpoint (+9 more)

### Community 273 - "RequestBody"
Cohesion: 0.22
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 276 - "List"
Cohesion: 0.06
Nodes (30): UpdateKeycloakUser, KeycloakAdminClient, KeycloakPaths, CredentialRepresentation, Temporary, Type, Value, ClientRepresentation (+22 more)

### Community 277 - "BackgroundJobsOptions"
Cohesion: 0.25
Nodes (7): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, BackgroundJobsOptionsValidator

### Community 278 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 279 - "Request"
Cohesion: 0.25
Nodes (7): Request, Body, Id, RequestBody, ProviderReference, RequestBodyValidator, RequestValidator

### Community 280 - "ProductExportJobId"
Cohesion: 0.25
Nodes (4): ProductExportJobId, Request, Id, RequestValidator

### Community 282 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 283 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 284 - "AlertRecipient"
Cohesion: 0.18
Nodes (9): AuditableEntityConfiguration, WarehouseConnectionConfiguration, AlertRecipient, Email, LastSeenOn, UserId, AlertRecipientConfiguration, ProductConfiguration (+1 more)

### Community 286 - "LogRedaction"
Cohesion: 0.29
Nodes (5): LogRedaction, None, QueryString, RequestBody, ResponseBody

### Community 287 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 294 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 296 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 297 - "ProviderStatusSnapshot"
Cohesion: 0.29
Nodes (7): ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 298 - "StatusSnapshot"
Cohesion: 0.18
Nodes (9): V1StockReservationReadOnlyResolvedDomainEvent, StatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown (+1 more)

### Community 299 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, ExpiresAt, Name, Scopes, RequestValidator

### Community 301 - "Request"
Cohesion: 0.29
Nodes (6): Request, ApiCredential, BaseUrl, Provider, StoreId, RequestValidator

### Community 302 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 306 - "HealthCheckOptions"
Cohesion: 0.33
Nodes (5): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, HealthCheckOptionsValidator

### Community 314 - "Request"
Cohesion: 0.40
Nodes (4): Request, File, Id, RequestValidator

### Community 315 - "SmsCategory"
Cohesion: 0.40
Nodes (4): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional

### Community 316 - "Common.Application.Options"
Cohesion: 0.04
Nodes (49): Inventory.Domain.WebhookDeliveries, Notifications.Application.Sms, Common.Application.Persistence.Inbox, Notifications.Infrastructure.Email, Products.Infrastructure.Imports, Inventory.Application.Persistence, Inventory.Application.ProductSummaries, Inventory.Application.IntegrationEventHandlers (+41 more)

### Community 317 - "SecretProtectionOptionsValidator"
Cohesion: 0.24
Nodes (6): Getting started, Troubleshooting, SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator

### Community 319 - "MovementTypeSnapshot"
Cohesion: 0.50
Nodes (4): MovementTypeSnapshot, Adjusted, Received, ReservationCommitted

### Community 323 - "fluentvalidation"
Cohesion: 0.02
Nodes (92): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Products.v1.My.SetAttributes, Inventory.Endpoints.StockReservations.v1.ReconcileRelease, IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Inventory.Endpoints.StockReservations.v1.Commit, Products.Endpoints.Stores.v1.Suspend (+84 more)

### Community 327 - "Common.Infrastructure.Extensions"
Cohesion: 0.04
Nodes (23): Common.Infrastructure.Modules, IAM.Endpoints.Captcha.VersionNeutral, Notifications.Application.Push, Products.Endpoints.Stores, Common.Endpoints.Versioning, Common.Infrastructure.RateLimiting, Notifications.Infrastructure.Push, Products.Infrastructure.RateLimiting (+15 more)

### Community 328 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 332 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 339 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 340 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 341 - "RowOutcome"
Cohesion: 0.67
Nodes (3): RowOutcome, Adjusted, Rejected

## Knowledge Gaps
- **1419 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1414 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2128 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **76 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `Host.Infrastructure`, `Common.Domain.ResultMonad`, `Common.Domain.StronglyTypedIds`, `CustomRateLimitingOptions`, `ResiliencyOptions`, `microsoft_entityframeworkcore`, `IamModule.MapEndpoints`, `CachingOptions.cs`, `FixedWindow`, `ProductsOptions`, `Common.InterModuleRequests.Contracts`, `PushOptions`, `Host.Swagger`, `Program.cs`, `CustomValidator`, `OutboxOptions.cs`, `DatabaseOptions.cs`, `Attribute`, `Request`, `system_diagnostics`, `BackgroundJobsOptions`, `system_text_regularexpressions`, `DevicesOptions`, `Setup.Observability.cs`, `fluentvalidation`, `Common.Infrastructure.Extensions`?**
  _High betweenness centrality (0.051) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1419 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockMovement` be split into smaller, more focused modules?**
  _Cohesion score 0.07862903225806452 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUserId` connect `ApplicationUserId` to `StockMovement`, `KeycloakTokenClient`, `ProductImportJobEnqueuer.EnqueueAsync`, `IKeycloakApiKeyStore`, `IDbContext`, `DomainEvent`, `DeviceRegistration`, `Endpoint.RegisterAsync`, `Response`, `Task`, `DefaultIdType`, `GetActiveSessionIdsRequest`, `ApiKeyResponse`, `ProductImportJobRunner`, `UserRepresentation`, `DefaultIdType`, `EntityTypeBuilder`, `ILogger`, `IReadOnlyList`, `Product`, `ProductsOptions`, `Response`, `JobRow`, `NotificationsTelemetry`, `StoreId`, `IAggregateRoot`, `ProvisionUserRequestHandler`, `JsonSerializerOptions`, `AuditableEntity`, `IInventoryDbContext`, `InventoryDbContext`, `Request`, `StronglyTypedIdHelper.TryDeserialize`, `Endpoint.ListSessions`, `ProductImportJob`, `AuditableEntityResponse`, `ProductTemplateId`, `IInterModuleRequestClient`, `Error`, `List`, `Request`, `AlertRecipient`, `Request`?**
  _High betweenness centrality (0.046) - this node is a cross-community bridge._
- **Should `Host.Infrastructure` be split into smaller, more focused modules?**
  _Cohesion score 0.1038961038961039 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Task` to `KeycloakTokenClient`, `IReadOnlyCollection`, `ProductImportJobEnqueuer.EnqueueAsync`, `IKeycloakApiKeyStore`, `IDbContext`, `DomainEvent`, `StockLevel`, `Endpoint.RegisterAsync`, `Store.RemoveProduct`, `Task`, `Endpoint.SearchAsync`, `DefaultIdType`, `VerifyPhoneOtpResponse`, `JsonApiWarehouseGateway`, `ProductImportJobRunner`, `IIntegrationEventOutbox.Collect`, `Persistence conventions`, `SecretProtector`, `ILogger`, `Product`, `ProductImage`, `Endpoint.SendOtp`, `CaptchaOptions`, `GrantedPermissionReader`, `Request`, `NetGsmSmsGateway`, `StockReservationId`, `IInventoryDbContext`, `ApplicationUserId`, `Endpoint.DownloadExportAsync`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `Endpoint.VerifyOtp`, `StockBulkAdjustJobRunner.ReadSlice`, `Endpoint.ListSessions`, `ReCaptchaService`, `ProductImportJob`, `ResultTelemetryExtensions`, `ProductTemplateId`, `IInterModuleRequestClient`, `Endpoint.SendOtp`, `EmailMessage`, `Error`, `WarehouseConnectionId`, `List`, `StatusSnapshot`, `Refusals.Note`?**
  _High betweenness centrality (0.043) - this node is a cross-community bridge._
- **Should `KeycloakTokenClient` be split into smaller, more focused modules?**
  _Cohesion score 0.11827956989247312 - nodes in this community are weakly interconnected._