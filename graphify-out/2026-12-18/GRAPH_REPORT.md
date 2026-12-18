# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-18)

## Corpus Check
- 984 files · ~214,571 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7616 nodes · 23087 edges · 315 communities (245 shown, 70 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 2032 edges (avg confidence: 0.83)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `3c99c699`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevel
- DateTimeOffset
- Common.Application.Options
- IReadOnlyList
- IModule
- StockReservationId
- system_diagnostics
- IPrivateObjectStore
- Product
- Result
- Common.Domain.ResultMonad
- Evaluator
- Product
- Response
- BrevoEmailGateway
- AuditableEntity
- OtpOptions
- ResultToResponseTransformer.cs
- OutboxProcessor
- FullTextSearchOptions
- BoundedRequestCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- DomainEvent
- InventoryOptions
- ProductImportJobId
- Baseline
- Endpoint.PageMovementsAsync
- GrantedPermissionReader
- Error
- IDbContext
- Response
- AuditableEntityResponse
- OutboxMessage
- BackgroundJobsOptions
- ApplicationUserId
- microsoft_entityframeworkcore
- ObservabilityOptions
- KeycloakPermissionPolicyProvider
- IntegrationEvent
- Tracer
- PersistenceQueryableExtensions.TagWith
- IReadOnlyList
- OutboxModule
- ProcessedMessage
- Outbox Misuse Check
- Request
- ProgramIndex
- host
- Response
- CaptchaOptions
- Setup.AddNotificationsSignalR
- RedisFixedWindowRateLimiter
- AlertRecipientsReconciliationJob
- DeviceRegistryReconciliationService
- Cross-Module Reference Violation
- system_text_json
- ProductImportJobRunner.SaveBatchAsync
- Dictionary
- InventoryDbContext
- IReadOnlyList
- DefaultIdType
- PolicyEvaluation
- EmailOptions
- BehaviorTracer.Analysis
- Setup.MapStockLevelsEndpoints
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- RequestBody
- SecretProtectionOptionsValidator
- EffectKind
- JsonApiWarehouseGateway
- AsNoTracking Coverage Check
- IIntegrationEventOutbox
- Endpoint.ReserveSeriesAsync
- NotificationsTelemetry
- KeycloakOptions
- BaseDbContext
- BoundedCaptureStream
- Request
- DefaultIdType
- PaginationRequest
- EntityTypeBuilder
- microsoft_extensions_logging
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- BackgroundJobsModule.AddServices
- Dictionary
- AssignStoreOwnerRoleOnStoreApprovedHandler
- Products/v1/Update/Request.cs
- MigrationGuard.EnsureNoMigrationsPending
- ReservationStatus
- RequestLoggingOptions
- Guid
- InterModuleRequestHandler
- Response
- Request
- EffectKind
- ResiliencyOptions
- NotificationsTelemetry
- StockBulkAdjustJobRunner
- Endpoint.EndpointsByScope
- Response
- Common.InterModuleRequests.Contracts
- RouteGroupBuilder
- SolutionReflection
- IKeycloakApiKeyStore
- Common.Domain
- KeycloakAdminClient.CreateAsync
- Seeder
- RequestResponseBodyLoggingMiddleware
- Receive/Request.cs
- KeyedResiliencePipelines
- AlertRecipientsReconciliationJob
- CurrentUser
- NotificationPayload
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- IamModule.MapEndpoints
- Commit/Request.cs
- ProductsOptions
- OptionsSource
- WebhookDelivery
- JobStatus
- IlScanner
- docker-compose.yml (Base Stack)
- IServiceCollection
- ObjectStorageOptions
- OpenApiOptions
- PushOptions
- IAuditableEntity
- HttpContext
- services
- mm.postgres
- Setup.MapProductTemplatesEndpoints
- IEnumerable
- mm.rabbitmq
- Program.cs
- OutboxOptions
- Response
- List
- IApplicationBuilder
- Response
- JsonSerializerOptions
- FirebasePushGateway.cs
- ReadOnlySpan
- README (Boilerplate Overview)
- NetGsmSmsGateway
- Response
- NotificationsDbContext
- ValidationContextExtensions.IsProduction
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- Setup.AddAuthInfrastructure
- JwtBearerConfigureOptions
- Stores/v1/Update/Request.cs
- Setup.AddCustomSwagger
- SmsOtpDispatchOutcome
- FixedWindow
- CustomValidator
- NotificationsHub
- Task
- IEnumerable
- Response
- Notifications.Application/IAssemblyReference.cs
- ProjectionReconciliationJob
- Store
- StronglyTypedIdHelper.TryDeserialize
- ProductImportJob
- Request
- FormApiWarehouseGateway
- KeycloakTokenClient
- Endpoint.ListSessions
- AuditLogOptions
- SmsOptions
- RabbitMqOptions
- StoreAccessReconciliationJob
- ProductsDbContext
- ChunkEncodingFreeS3Client
- V1StoreCreatedDomainEvent
- StockBulkAdjustJobRunner.SaveBatchAsync
- Request
- ProductTemplateId
- ProductsOptions
- ChangeLowStockThreshold/Request.cs
- Response
- Response
- Keycloak realm as code
- PersonalDataRedaction.cs
- Response
- SetAttributes/Request.cs
- ResiliencyOptions
- Pagination and search
- BackgroundJobsModule
- KeycloakScopes
- ReCaptchaService
- CachingOptions.cs
- SourceComments.Render
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- PaginationResponse
- Endpoint.EndpointsByScope
- ResolveReadOnly/Request.cs
- CorsOptions
- SendRequestBody
- Response
- ApiKeyResponse
- SecretProtector
- system_globalization
- BulkAdjust/Request.cs
- NonEffectList
- ReleaseReconcileOutcome
- SmsMessage
- Observed
- IServiceProvider
- StockLevelId
- Split-Deployment PoC
- Platform building blocks
- SendForEmail/Request.cs
- ProductTemplates/v1/Create/Request.cs
- Key decisions
- ProjectionUpsertOutcome
- SearchLanguageResolver
- Approve/Request.cs
- ApplicationUserId
- ProductImportJobRunner.ReadSlice
- KeyedResilienceProfileValidator
- Endpoint.MapEndpoint
- Request
- ReCaptchaService.cs
- IAM.Domain.ApiKeys
- ProductTemplates/v1/Deactivate/Request.cs
- Response
- LogRedaction
- Activate/Request.cs
- DevicesOptions
- Common.Application.DTOs
- RecurringJobDue.Read
- IAM.Domain
- StronglyTypedIdBinder.cs
- Versioning/Setup.cs
- TimeProvider
- ModulesOptions.cs
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- RegistrationOptions.cs
- SecurityHeadersOptions.cs
- Refresh/Request.cs
- Request
- Request
- Inventory.Application/IAssemblyReference.cs
- BulkImportOptions
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- RouteHandlerBuilderExtensions.RequireScope
- PaginationCursor
- Response
- ApiKeySecretResponse
- ProviderSnapshot
- ReverseProxyOptions
- Request
- WebhookRoute.cs
- WarehouseAddressRefusedException
- Response
- FormulaGuard
- ProvisionUserRequestHandler
- Request
- Response
- Response
- Request
- Request
- Response
- Request
- Request
- Infrastructure/Setup.cs
- fluentvalidation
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
1. `Result` - 347 edges
2. `Common.Application.Options` - 216 edges
3. `Common.Domain.ResultMonad` - 198 edges
4. `ApplicationUserId` - 138 edges
5. `Common.Application.Auth` - 127 edges
6. `CustomValidator` - 126 edges
7. `Common.Application.Extensions` - 115 edges
8. `Common.Domain.StronglyTypedIds` - 111 edges
9. `Common.Application.Validation` - 109 edges
10. `IInventoryDbContext` - 108 edges

## Surprising Connections (you probably didn't know these)
- `Authorization` --references--> `ICurrentUser`  [INFERRED]
  docs/platform.md → src/Common/Common.Application/Auth/ICurrentUser.cs
- `Queued work: accept, queue, poll` --references--> `ObjectStorageOptions`  [INFERRED]
  docs/getting-started.md → src/Common/Common.Application/Options/ObjectStorageOptions.cs
- `Adding a module or a feature` --references--> `IModule`  [INFERRED]
  docs/modules.md → src/Common/Common.Infrastructure/Modules/IModule.cs
- `Concurrent safety` --references--> `OutboxProcessor`  [INFERRED]
  docs/split-deployment-poc.md → src/Modules/Outbox/Outbox/OutboxProcessor.cs
- `Persistence conventions` --references--> `TimeProviderExtensions`  [INFERRED]
  docs/platform.md → src/Common/Common.Application/Extensions/TimeProviderExtensions.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Local Infrastructure Stack** — docker_compose_postgres, docker_compose_rabbitmq, docker_compose_redis, docker_compose_aspire_dashboard [EXTRACTED 1.00]

## Communities (315 total, 70 thin omitted)

### Community 0 - "StockLevel"
Cohesion: 0.08
Nodes (26): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+18 more)

### Community 1 - "DateTimeOffset"
Cohesion: 0.03
Nodes (23): IBackgroundJobs, OtpCacheEntry, DbContextExtensions, PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item (+15 more)

### Community 2 - "Common.Application.Options"
Cohesion: 0.03
Nodes (58): Common.Infrastructure.Modules, IAM.Endpoints.Captcha.VersionNeutral, Notifications.Application.Sms, IAM.Infrastructure.Auth.ApiKeys, Notifications.Infrastructure.Devices, Inventory.Endpoints, Products.Endpoints.Stores, IAM.Infrastructure.Keycloak.Representations (+50 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.08
Nodes (26): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, MethodBody, ScheduledJobDiscovery, Run, Effects (+18 more)

### Community 5 - "IModule"
Cohesion: 0.09
Nodes (18): IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, StringExtensions, NotificationsModule (+10 more)

### Community 6 - "StockReservationId"
Cohesion: 0.07
Nodes (12): IWarehouseGateway, IWarehouseGatewayFactory, WarehouseStockQuantity, StockReservationId, Endpoint, Request, Id, DummyWarehouseGateway (+4 more)

### Community 7 - "system_diagnostics"
Cohesion: 0.08
Nodes (6): BackgroundJobs.Telemetry, Products.Endpoints.Products.v1.Import, BackgroundJobs, Products.Endpoints.Products.v1.Export, LoginMethods, SessionRevokedReasons

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.04
Nodes (17): Object storage, IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore (+9 more)

### Community 9 - "Product"
Cohesion: 0.04
Nodes (35): Products.Endpoints.Stores.v1.AddProduct, V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, V1ProductCreatedDomainEvent, V1ProductDescriptionUpdatedDomainEvent, V1ProductNameUpdatedDomainEvent, V1ProductPriceDecreasedDomainEvent (+27 more)

### Community 10 - "Result"
Cohesion: 0.04
Nodes (17): IRecurringBackgroundJobs, CollectionExtensions, FeatureFlagResultExtensions, Result, Result, Error, IsFailure, Value (+9 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.05
Nodes (49): Inventory.Application.StockLevels, Inventory.Application.StockReservations, Common.Application.Search, Products.Domain.Products.Errors, IAM.Endpoints.ApiKeys.v1.RotateSecret, Inventory.Endpoints.StockReservations.v1.WebhookCallback, Common.Application.Logging, Common.Application.AuditLog (+41 more)

### Community 12 - "Evaluator"
Cohesion: 0.11
Nodes (9): Evaluator, Frame, Locals, ThisType, Variables, ConstantValue, ObjectValue, UnknownValue (+1 more)

### Community 13 - "Product"
Cohesion: 0.08
Nodes (18): Products.Endpoints.Products.v1.AddImage, ProductImageObjectsOrphanedIntegrationEvent, V1ProductImageRemovedDomainEventHandlers, RemovedImageObjectOrphanedIntegrationEventPublishingHandler, V1ProductImagesRemovedWithProductDomainEventHandlers, ProductImageObjectsOrphanedIntegrationEventPublishingHandler, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent (+10 more)

### Community 14 - "Response"
Cohesion: 0.05
Nodes (40): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email (+32 more)

### Community 15 - "BrevoEmailGateway"
Cohesion: 0.13
Nodes (7): Setup, BrevoEmailGateway, SendErrorBody, Code, Message, SendResponseBody, MessageId

### Community 16 - "AuditableEntity"
Cohesion: 0.10
Nodes (18): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version (+10 more)

### Community 17 - "OtpOptions"
Cohesion: 0.05
Nodes (30): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+22 more)

### Community 18 - "ResultToResponseTransformer.cs"
Cohesion: 0.10
Nodes (7): Common.Application.EndpointFilters, ProblemResponse, ResultToCreatedResponseTransformer, ResultToResponseTransformer, ResultToResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter

### Community 19 - "OutboxProcessor"
Cohesion: 0.18
Nodes (5): OutboxProcessor, PublishOutcome, Failed, Published, Skipped

### Community 20 - "FullTextSearchOptions"
Cohesion: 0.17
Nodes (12): Full-Text Search, Gotchas, Non-goals, The problem, What the options control, and what they do not, FullTextSearchOptions, CultureToConfig, DefaultConfig (+4 more)

### Community 21 - "BoundedRequestCaptureStream"
Cohesion: 0.13
Nodes (6): BoundedRequestCaptureStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (11): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+3 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.05
Nodes (47): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+39 more)

### Community 24 - "DomainEvent"
Cohesion: 0.07
Nodes (23): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+15 more)

### Community 25 - "InventoryOptions"
Cohesion: 0.05
Nodes (37): BackgroundJobs, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays (+29 more)

### Community 26 - "ProductImportJobId"
Cohesion: 0.20
Nodes (3): ProductImportRequestedIntegrationEvent, ProductImportJobId, ProductImportJobEnqueuer

### Community 27 - "Baseline"
Cohesion: 0.07
Nodes (24): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, AuditResult, AuditRun, EntryPointAudit, EntryPointCoverage (+16 more)

### Community 28 - "Endpoint.PageMovementsAsync"
Cohesion: 0.20
Nodes (6): ActorNames, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, UserDisplayCacheEntry

### Community 29 - "GrantedPermissionReader"
Cohesion: 0.16
Nodes (5): IKeycloakPermissionClient, GrantedPermissionReader, GrantedPermissionSet, AccessTokenReader, KeycloakPermissionAuthorizationHandler

### Community 30 - "Error"
Cohesion: 0.06
Nodes (29): Inventory.Domain.StockLevels.Errors, Error, Key, ParameterName, StatusCode, SubErrors, Value, IResult (+21 more)

### Community 32 - "IDbContext"
Cohesion: 0.12
Nodes (8): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, ConstraintViolationExtensions

### Community 33 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 34 - "AuditableEntityResponse"
Cohesion: 0.03
Nodes (60): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, StoreStatus, Active (+52 more)

### Community 35 - "OutboxMessage"
Cohesion: 0.05
Nodes (28): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+20 more)

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.14
Nodes (8): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, BackgroundJobsOptionsValidator, HangfireCustomAuthorizationFilter

### Community 37 - "ApplicationUserId"
Cohesion: 0.04
Nodes (51): CacheKeys, For, ApplicationUserId, IsEmpty, Value, BackgroundUserContext, UserId, Id (+43 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.04
Nodes (36): Common.Infrastructure.Persistence.Inbox, Inventory.Domain.WebhookDeliveries, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence, Products.Infrastructure.Persistence.Seeding, Products.Application.Exports, Inventory.Infrastructure.IntegrationEventHandlers, Inventory.Infrastructure.InterModuleRequestHandlers (+28 more)

### Community 39 - "ObservabilityOptions"
Cohesion: 0.06
Nodes (22): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl (+14 more)

### Community 40 - "KeycloakPermissionPolicyProvider"
Cohesion: 0.24
Nodes (3): KeycloakPermission, KeycloakPermissionRequirement, Permission

### Community 41 - "IntegrationEvent"
Cohesion: 0.17
Nodes (7): IntegrationEventOutbox, HasPending, IntegrationEvent, CreatedOn, Id, ProductChangedIntegrationEvent, ProductExportRequestedIntegrationEvent

### Community 42 - "Tracer"
Cohesion: 0.16
Nodes (4): MethodResolver, Tracer, Scope, Condition

### Community 43 - "PersistenceQueryableExtensions.TagWith"
Cohesion: 0.06
Nodes (29): ISearchLanguageResolver, UniversalConfig, SearchProductsByTermRequest, SearchProductsByTermResponse, IInventoryDbContext, ProductSummaries, StockBulkAdjustJobs, StockLevels (+21 more)

### Community 44 - "IReadOnlyList"
Cohesion: 0.07
Nodes (21): ApiOperation, Route, ApiOperations, AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry (+13 more)

### Community 45 - "OutboxModule"
Cohesion: 0.08
Nodes (12): IDatabaseSeeder, Priority, InboxCleanupJob, OutboxCleanupJob, OutboxMetricsJob, OutboxModule, ActivitySourceNames, MeterNames (+4 more)

### Community 46 - "ProcessedMessage"
Cohesion: 0.18
Nodes (6): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, ProjectionUpsertExtensions, ProcessedMessageConfiguration

### Community 48 - "Request"
Cohesion: 0.15
Nodes (11): ProviderStatusResolution, Mapped, Unrecognized, Request, DeliveryId, OccurredOn, ProviderReference, ReservationId (+3 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.13
Nodes (6): HandlerEntry, Implementation, ProgramIndex, AllHandlers, Bodies, HubMethods

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "Response"
Cohesion: 0.20
Nodes (10): Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn, StartedOn (+2 more)

### Community 52 - "CaptchaOptions"
Cohesion: 0.15
Nodes (13): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+5 more)

### Community 53 - "Setup.AddNotificationsSignalR"
Cohesion: 0.13
Nodes (5): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup, Setup, SubjectUserIdProvider

### Community 54 - "RedisFixedWindowRateLimiter"
Cohesion: 0.17
Nodes (6): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration, RetryAfterHeaderExtensions

### Community 55 - "AlertRecipientsReconciliationJob"
Cohesion: 0.18
Nodes (7): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, AlertRecipientsCursor

### Community 56 - "DeviceRegistryReconciliationService"
Cohesion: 0.17
Nodes (6): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler, DeviceRegistryReconcileJobRegistrar, DeviceRegistryReconciliationService

### Community 58 - "system_text_json"
Cohesion: 0.04
Nodes (32): Common.Application.JsonConverters, Common.Domain.DataProtection, PersonalDataRedaction, Constants, RouteParametersValidator, Constants, Request, Body (+24 more)

### Community 59 - "ProductImportJobRunner.SaveBatchAsync"
Cohesion: 0.15
Nodes (14): ProductImportRowError, BatchSummary, RowOutcome, Created, Rejected, Unchanged, Updated, RowResult (+6 more)

### Community 60 - "Dictionary"
Cohesion: 0.11
Nodes (17): KeycloakApiKeyPage, ClientRepresentation, Attributes, ClientId, Enabled, Id, Name, Other (+9 more)

### Community 61 - "InventoryDbContext"
Cohesion: 0.07
Nodes (25): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+17 more)

### Community 62 - "IReadOnlyList"
Cohesion: 0.06
Nodes (20): Options, AuditInput, EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint, Card, CardEffect (+12 more)

### Community 63 - "DefaultIdType"
Cohesion: 0.03
Nodes (44): Dirty set and lease, Transactional outbox and inbox, ICoalescableIntegrationEvent, CoalesceKey, StockBulkAdjustRequestedIntegrationEvent, StockPushDueIntegrationEvent, CoalesceKey, StockPushInitialMarkRequestedIntegrationEvent (+36 more)

### Community 64 - "PolicyEvaluation"
Cohesion: 0.09
Nodes (22): ReferenceGenerators.Authorization, AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name, Holders (+14 more)

### Community 65 - "EmailOptions"
Cohesion: 0.10
Nodes (21): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+13 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.10
Nodes (13): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ProjectCompilation, LoadedProgram, WorkspaceLoader, EachItem (+5 more)

### Community 67 - "Setup.MapStockLevelsEndpoints"
Cohesion: 0.08
Nodes (14): Inventory.Endpoints.StockLevels.v1.DailyTotals, Setup, Endpoint, Endpoint, Response, CommittedReservations, CommittedUnits, Day (+6 more)

### Community 68 - "Persistence conventions"
Cohesion: 0.08
Nodes (12): Persistence conventions, ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm (+4 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.29
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "RequestBody"
Cohesion: 0.06
Nodes (32): Inventory.Endpoints.StockLevels.v1.Adjust, Products.Endpoints.Products.v1.My.Update, Request, Body, Id, RequestBody, Quantity, Reason (+24 more)

### Community 71 - "SecretProtectionOptionsValidator"
Cohesion: 0.19
Nodes (9): Connect a store to a warehouse system, Getting started, Queued work: accept, queue, poll, Troubleshooting, Your first requests, SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys (+1 more)

### Community 72 - "EffectKind"
Cohesion: 0.11
Nodes (11): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, CandidateKind, GatewayLikeInterface, HttpClientUser, MakerOfListedObjects (+3 more)

### Community 73 - "JsonApiWarehouseGateway"
Cohesion: 0.22
Nodes (6): JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 75 - "IIntegrationEventOutbox"
Cohesion: 0.08
Nodes (22): DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, IIntegrationEventOutbox, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers, StockLowThresholdRecoveredIntegrationEventPublishingHandler, MarkStockPushDirtyOnStockQuantityChangedHandler (+14 more)

### Community 76 - "Endpoint.ReserveSeriesAsync"
Cohesion: 0.19
Nodes (5): GetProductRequest, GetProductResponse, V1StockReservationReservedDomainEvent, Endpoint, GetProductRequestHandler

### Community 77 - "NotificationsTelemetry"
Cohesion: 0.12
Nodes (7): SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, IPushGateway, SendSecurityAlertRequestHandler, FirebasePushGateway

### Community 78 - "KeycloakOptions"
Cohesion: 0.10
Nodes (21): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+13 more)

### Community 79 - "BaseDbContext"
Cohesion: 0.15
Nodes (9): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, BaseDbContext, AuditLog (+1 more)

### Community 80 - "BoundedCaptureStream"
Cohesion: 0.15
Nodes (6): BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "DefaultIdType"
Cohesion: 0.08
Nodes (31): Inventory, Projections and reconciliation, IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration (+23 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.02
Nodes (85): Products.Endpoints.Products.v1.ListImports, Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, IAM.Endpoints.ApiKeys.v1.List, Inventory.Endpoints.WarehouseConnections.v1.My.Search, PaginationRequest, After, IncludeTotal (+77 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.15
Nodes (10): AuditableEntityConfiguration, JobRowConfiguration, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StoreDailyStockTotalConfiguration, DeviceRegistrationConfiguration, ProductConfiguration, ProductExportJobConfiguration (+2 more)

### Community 85 - "microsoft_extensions_logging"
Cohesion: 0.05
Nodes (32): Inventory.Application.WarehouseConnections, Products.Infrastructure.Spreadsheets, Common.Application.Persistence.Inbox, Inventory.Domain.WarehouseConnections.Errors, Products.Infrastructure.Imports, Inventory.Application.Persistence, Inventory.Application.ProductSummaries, Inventory.Application.IntegrationEventHandlers (+24 more)

### Community 86 - "ILogger"
Cohesion: 0.03
Nodes (16): EventDispatcher, AuditLogRetentionJobRegistrar, AuditLogRetentionService, DatabaseSeederOrchestrator, OutboxSaveHelper, SeedingCompletionTracker, ProductSummariesReconciliationJobRegistrar, StockReservationExpirySweepJobRegistrar (+8 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.06
Nodes (23): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator, Name (+15 more)

### Community 90 - "Dictionary"
Cohesion: 0.09
Nodes (19): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, SmsTemplatesOptions, Otp (+11 more)

### Community 91 - "AssignStoreOwnerRoleOnStoreApprovedHandler"
Cohesion: 0.17
Nodes (9): Adding a module or a feature, How modules fit together, IAM, Modules, Outbox, StatelessInboxStore, Instance, StoreApprovedIntegrationEvent (+1 more)

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 93 - "MigrationGuard.EnsureNoMigrationsPending"
Cohesion: 0.39
Nodes (3): AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard

### Community 94 - "ReservationStatus"
Cohesion: 0.04
Nodes (44): V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent, ProviderStatusSnapshot, Active, Committed, Expired, Released (+36 more)

### Community 95 - "RequestLoggingOptions"
Cohesion: 0.18
Nodes (9): RequestLoggingOptions, ExcludedPathPrefixes, LogQueryString, LogRequestBody, LogResponseBody, RequestBodyLogLimitBytes, ResponseBodyLogLimitBytes, RequestLoggingOptionsValidator (+1 more)

### Community 96 - "Guid"
Cohesion: 0.18
Nodes (5): ProductExportJobId, CsvWriter, ProductExportJobRunner, ExportPageRequest, ExportRow

### Community 97 - "InterModuleRequestHandler"
Cohesion: 0.42
Nodes (3): GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 98 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 99 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 100 - "EffectKind"
Cohesion: 0.14
Nodes (14): EffectKind, BulkSql, Calls, Deletes, Inserts, Mutates, Publishes, Raises (+6 more)

### Community 101 - "ResiliencyOptions"
Cohesion: 0.20
Nodes (10): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+2 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.10
Nodes (8): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, NotificationsTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 103 - "StockBulkAdjustJobRunner"
Cohesion: 0.13
Nodes (14): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+6 more)

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.18
Nodes (11): IAM.Endpoints.ApiKeys.v1.ListScopes, Response, Description, Endpoints, Mode, Name, Resource, ScopeEndpoint (+3 more)

### Community 105 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.07
Nodes (17): Notifications.Application.Otp, Common.Endpoints, Products.Infrastructure.InterModuleRequestHandlers, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Common.Application.Caching, IAM.Endpoints.Otp, Notifications.Application.Persistence (+9 more)

### Community 107 - "RouteGroupBuilder"
Cohesion: 0.07
Nodes (26): LogRedactionExtensions, LogRedactionMetadata, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+18 more)

### Community 108 - "SolutionReflection"
Cohesion: 0.13
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 109 - "IKeycloakApiKeyStore"
Cohesion: 0.11
Nodes (7): IKeycloakApiKeyStore, NewKeycloakApiKey, UpdateKeycloakApiKey, ApiKeyIdRequest, Id, ScopeGrant, Endpoint

### Community 110 - "Common.Domain"
Cohesion: 0.08
Nodes (11): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Inventory.Application.StockReservations.DomainEventHandlers.v1, Common.Domain.Aggregates, Products.Domain.Stores.DomainEvents.v1 (+3 more)

### Community 111 - "KeycloakAdminClient.CreateAsync"
Cohesion: 0.16
Nodes (4): CreatedKeycloakApiKey, ApiKeyFormat, ServiceAccountRepresentation, Id

### Community 112 - "Seeder"
Cohesion: 0.18
Nodes (5): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, Endpoint, Seeder

### Community 114 - "Receive/Request.cs"
Cohesion: 0.21
Nodes (9): Inventory.Endpoints.StockLevels.v1.Receive, Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator (+1 more)

### Community 115 - "KeyedResiliencePipelines"
Cohesion: 0.16
Nodes (3): HttpClientKeyedExtensions, KeyedResiliencePipelines, WarehouseResiliencePipelines

### Community 116 - "AlertRecipientsReconciliationJob"
Cohesion: 0.08
Nodes (23): Notifications, Localization, AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName (+15 more)

### Community 117 - "CurrentUser"
Cohesion: 0.14
Nodes (9): ApiKeyClients, CurrentUser, BackgroundUserIdAsString, IdAsString, IsAuthenticated, Principal, Roles, SessionId (+1 more)

### Community 118 - "NotificationPayload"
Cohesion: 0.17
Nodes (5): INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage, SignalRNotificationDispatcher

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

### Community 123 - "IamModule.MapEndpoints"
Cohesion: 0.12
Nodes (9): IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Setup, Endpoint (+1 more)

### Community 124 - "Commit/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockReservations.v1.Commit, Request, Body, Id, RequestBody, ProviderReference, RequestBodyValidator, RequestValidator

### Community 125 - "ProductsOptions"
Cohesion: 0.28
Nodes (6): GetProductsPageRequest, GetProductsPageResponse, ProductPageItem, ProductSummariesReconciliationCursor, ProductSummariesReconciliationJob, GetProductsPageRequestHandler

### Community 126 - "OptionsSource"
Cohesion: 0.06
Nodes (18): ConfigurationFiles, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry, SectionEntry, SettingEntry (+10 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "JobStatus"
Cohesion: 0.33
Nodes (5): JobStatus, Failed, Queued, Running, Succeeded

### Community 129 - "IlScanner"
Cohesion: 0.18
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.04
Nodes (29): DatabaseOptions, ConnectionString, Setup, IInboxCleanupTarget, ModuleName, Setup, Setup, Setup (+21 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.07
Nodes (26): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+18 more)

### Community 134 - "OpenApiOptions"
Cohesion: 0.20
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "IAuditableEntity"
Cohesion: 0.25
Nodes (5): IAuditableEntity, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn

### Community 137 - "HttpContext"
Cohesion: 0.07
Nodes (11): Rate limiting and resilience, ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RequestBodyLimitMiddleware, HttpContextExtensions, RateLimitPartitions, EnrichLogsWithUserInfoMiddleware, GlobalExceptionHandlingMiddleware (+3 more)

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "Setup.MapProductTemplatesEndpoints"
Cohesion: 0.11
Nodes (13): Setup, Endpoint, Endpoint, Endpoint, Response, Brand, Color, Model (+5 more)

### Community 141 - "IEnumerable"
Cohesion: 0.09
Nodes (18): InterModuleRequestHandlerDefinition, RequestType, CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog (+10 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "OutboxOptions"
Cohesion: 0.07
Nodes (31): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptions, BaseBackoffSeconds (+23 more)

### Community 145 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 146 - "List"
Cohesion: 0.25
Nodes (6): ApiKeyScope, ClientRoleRepresentation, Attributes, Description, Id, Name

### Community 147 - "IApplicationBuilder"
Cohesion: 0.15
Nodes (4): Setup, Setup, Setup, Setup

### Community 148 - "Response"
Cohesion: 0.06
Nodes (23): Inventory.Endpoints.StockReservations.v1.ReserveSeries, Inventory.Endpoints.StockReservations.v1.Reserve, Setup, Endpoint, Response, HasPendingReleaseAttempt, Id, IsReadOnly (+15 more)

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "FirebasePushGateway.cs"
Cohesion: 0.21
Nodes (3): Notifications.Application.Push, Notifications.Infrastructure.Push, Notifications.Infrastructure.Push.Firebase

### Community 151 - "ReadOnlySpan"
Cohesion: 0.26
Nodes (3): ImageSignature, HmacSignatureVerifier, WarehouseAddressPolicy

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.12
Nodes (14): NetGsmSmsGateway, SendMessageBody, Msg, No, SendRequestBody, AppName, Encoding, IysFilter (+6 more)

### Community 154 - "Response"
Cohesion: 0.20
Nodes (9): PackageDimensionsResponse, Response, Attributes, Description, Name, PackageDimensions, Price, Quantity (+1 more)

### Community 155 - "NotificationsDbContext"
Cohesion: 0.20
Nodes (8): AlertRecipient, Email, LastSeenOn, UserId, AlertRecipientConfiguration, NotificationsDbContext, AlertRecipients, DeviceRegistrations

### Community 156 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.07
Nodes (18): CaptchaOptionsValidator, EmailOptionsValidator, EmailTemplate, HtmlBody, Subject, TextBody, EmailTemplatesOptions, Otp (+10 more)

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.16
Nodes (9): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable (+1 more)

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 161 - "Stores/v1/Update/Request.cs"
Cohesion: 0.19
Nodes (10): Products.Endpoints.Stores.v1.Update, Request, Body, Id, RequestBody, Address, Description, Name (+2 more)

### Community 162 - "Setup.AddCustomSwagger"
Cohesion: 0.05
Nodes (11): Host.Swagger, AuthorizationOperationFilter, ConfigureSwaggerOptions, DefaultResponsesOperationFilter, FlagsEnumDocumentFilter, FlagsEnumSchemaFilter, NullableReferenceSchemaFilter, ProblemDetailsSchemaFilter (+3 more)

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "FixedWindow"
Cohesion: 0.27
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (78): Products.Endpoints.Products.v1.My.SetPackageDimensions, AlertRecipientsOptionsValidator, BulkImportOptionsValidator, DatabaseOptionsValidator, HealthCheckOptionsValidator, InterModuleRequestOptionsValidator, JobHousekeepingOptionsValidator, ObservabilityOptionsValidator (+70 more)

### Community 167 - "Task"
Cohesion: 0.04
Nodes (17): ICurrentUser, Id, IdAsString, Roles, SessionId, IVariantFeatureManagerExtensions, IInboxStore, PersistenceQueryableExtensions (+9 more)

### Community 168 - "IEnumerable"
Cohesion: 0.23
Nodes (3): ConditionText, PathCondition, PathConditions

### Community 169 - "Response"
Cohesion: 0.17
Nodes (10): PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions, Price (+2 more)

### Community 172 - "Store"
Cohesion: 0.06
Nodes (27): Products, V1ProductAddedToStoreDomainEvent, ProductSnapshot, V1ProductAddedToStoreDomainEventExtensions, V1ProductImagesRemovedWithProductDomainEvent, V1ProductRemovedFromStoreDomainEvent, ProductSnapshot, V1ProductRemovedFromStoreDomainEventExtensions (+19 more)

### Community 174 - "ProductImportJob"
Cohesion: 0.15
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 175 - "Request"
Cohesion: 0.17
Nodes (12): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken (+4 more)

### Community 176 - "FormApiWarehouseGateway"
Cohesion: 0.36
Nodes (3): FormApiWarehouseGateway, HoldEnvelope, HoldResult

### Community 177 - "KeycloakTokenClient"
Cohesion: 0.07
Nodes (22): IKeycloakTokenClient, IServiceAccountTokenProvider, KeycloakTokens, HttpContentJsonExtensions, KeycloakPaths, KeycloakPermissionClient, KeycloakTokenClient, DecisionRepresentation (+14 more)

### Community 178 - "Endpoint.ListSessions"
Cohesion: 0.36
Nodes (4): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, GetDeviceSessionsRequestHandler

### Community 179 - "AuditLogOptions"
Cohesion: 0.29
Nodes (6): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator

### Community 180 - "SmsOptions"
Cohesion: 0.10
Nodes (21): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+13 more)

### Community 181 - "RabbitMqOptions"
Cohesion: 0.14
Nodes (13): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+5 more)

### Community 182 - "StoreAccessReconciliationJob"
Cohesion: 0.28
Nodes (6): GetStoresPageRequest, GetStoresPageResponse, StorePageItem, StoreAccessReconciliationCursor, StoreAccessReconciliationJob, GetStoresPageRequestHandler

### Community 183 - "ProductsDbContext"
Cohesion: 0.09
Nodes (13): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+5 more)

### Community 184 - "ChunkEncodingFreeS3Client"
Cohesion: 0.16
Nodes (3): ChunkEncodingFreeS3Client, DisableChunkEncodingHandler, Setup

### Community 186 - "V1StoreCreatedDomainEvent"
Cohesion: 0.29
Nodes (5): StoreCreatedIntegrationEvent, V1StoreCreatedDomainEventHandlers, SimulateSomeBusinessHandler, StoreCreatedIntegrationEventPublishingHandler, V1StoreCreatedDomainEvent

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.14
Nodes (11): StockBulkAdjustRowError, AdjustmentRow, RowParser, BatchSummary, RowOutcome, Adjusted, Rejected, RowResult (+3 more)

### Community 188 - "Request"
Cohesion: 0.22
Nodes (6): Endpoint, Endpoint, Request, ClientRequestId, File, ProductTemplateId

### Community 189 - "ProductTemplateId"
Cohesion: 0.14
Nodes (11): Products.Endpoints.ProductTemplates.v1.Create, ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId (+3 more)

### Community 190 - "ProductsOptions"
Cohesion: 0.09
Nodes (18): ConcurrencyConfiguratorExtensions, ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit (+10 more)

### Community 191 - "ChangeLowStockThreshold/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 192 - "Response"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.Create, Response, Id

### Community 193 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 194 - "Keycloak realm as code"
Cohesion: 0.20
Nodes (10): API keys, Editing the realm, Identity audit trail, Keycloak realm as code, Model, Production, Realms that already exist, Secrets (+2 more)

### Community 195 - "PersonalDataRedaction.cs"
Cohesion: 0.18
Nodes (7): PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute

### Community 196 - "Response"
Cohesion: 0.29
Nodes (7): Response, Address, CreatedOn, Description, Id, Name, OwnerId

### Community 197 - "SetAttributes/Request.cs"
Cohesion: 0.19
Nodes (11): Products.Endpoints.Products.v1.My.SetAttributes, Request, AttributeItem, Name, Value, Body, Id, RequestBody (+3 more)

### Community 198 - "ResiliencyOptions"
Cohesion: 0.18
Nodes (11): ResiliencyOptions, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, Keyed, MaxRetryAttempts (+3 more)

### Community 199 - "Pagination and search"
Cohesion: 0.42
Nodes (3): Pagination and search, LikePattern, TrigramIndexExtensions

### Community 200 - "BackgroundJobsModule"
Cohesion: 0.22
Nodes (8): Cross-process call path, How it works, ICoreModule, BackgroundJobsModule, ActivitySourceNames, MeterNames, Name, StartupPriority

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.09
Nodes (12): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, Response, ClientKey, DummyCaptchaService, NoCaptchaService, ReCaptchaService, ReCaptchaResponse, ChallengeTs (+4 more)

### Community 203 - "CachingOptions.cs"
Cohesion: 0.15
Nodes (13): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+5 more)

### Community 210 - "PaginationResponse"
Cohesion: 0.12
Nodes (13): AuditLogDto, PaginationResponse, HasNext, HasPrevious, HasTotal, NextPageNumber, PreviousPageNumber, TotalPages (+5 more)

### Community 212 - "ResolveReadOnly/Request.cs"
Cohesion: 0.21
Nodes (9): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Request, Body, Id, RequestBody, ProviderReference, TargetStatus, RequestBodyValidator (+1 more)

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 214 - "SendRequestBody"
Cohesion: 0.22
Nodes (9): SendContact, Email, Name, SendRequestBody, HtmlContent, Sender, Subject, TextContent (+1 more)

### Community 215 - "Response"
Cohesion: 0.17
Nodes (10): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Endpoint, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent (+2 more)

### Community 216 - "ApiKeyResponse"
Cohesion: 0.12
Nodes (15): KeycloakApiKey, ApiKeyMode, Platform, User, ApiKeyResponse, ActsForUserId, CreatedAt, CreatedBy (+7 more)

### Community 217 - "SecretProtector"
Cohesion: 0.09
Nodes (13): Secret protection, Webhooks, SecretGenerator, SecretProtector, Endpoint, RouteParameters, ConnectionId, WebhookRoute (+5 more)

### Community 218 - "system_globalization"
Cohesion: 0.03
Nodes (57): IAM.Domain.Users, IAM.Endpoints.Otp.VersionNeutral.SendForLogin, Common.Domain.Extensions, Notifications.Infrastructure.Devices.UpdateCurrentPushToken, IAM.Endpoints.Tokens.VersionNeutral.Sessions.Revoke, Common.Domain.Devices, IAM.Endpoints.Otp.VersionNeutral.SendForRegistration, IAM.Endpoints.Common.Validations (+49 more)

### Community 219 - "BulkAdjust/Request.cs"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 220 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 221 - "ReleaseReconcileOutcome"
Cohesion: 0.25
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 222 - "SmsMessage"
Cohesion: 0.29
Nodes (5): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional, SmsMessage

### Community 223 - "Observed"
Cohesion: 0.10
Nodes (11): SecretSettingNames, SecretNames, EffectAudit, Observed, Calls, DomainEvents, ErrorKeys, IntegrationEvents (+3 more)

### Community 224 - "IServiceProvider"
Cohesion: 0.06
Nodes (10): ResultToAcceptedResponseTransformer, RecurringJobDueGauge, StockJobRequeueJobRegistrar, StockJobsHousekeepingRegistrar, StockPushSweepJobRegistrar, StockReleaseReconcileSweepJobRegistrar, WarehouseSecretReprotectSweepJobRegistrar, WebhookDeliveryRetentionJobRegistrar (+2 more)

### Community 225 - "StockLevelId"
Cohesion: 0.08
Nodes (25): V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent, V1StockLowThresholdRecoveredDomainEvent, V1StockQuantityChangedDomainEvent, MovementTypeSnapshot, Adjusted, Received (+17 more)

### Community 226 - "Split-Deployment PoC"
Cohesion: 0.33
Nodes (6): Concurrent safety, Files added by this PoC, How to run, Split-Deployment PoC, What this proves, What to check

### Community 227 - "Platform building blocks"
Cohesion: 0.08
Nodes (19): Authorization, Caching, Feature flags, Inter-module requests, Job rows, Options and configuration, Platform building blocks, Results and errors (+11 more)

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "ProductTemplates/v1/Create/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 230 - "Key decisions"
Cohesion: 0.17
Nodes (11): 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids, 8. Which entities get which layers (+3 more)

### Community 231 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 233 - "Approve/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "ApplicationUserId"
Cohesion: 0.05
Nodes (37): UserSignedInIntegrationEvent, IInterModuleRequest, IInterModuleRequestClient, IInterModuleRequestHandler, InterModuleRequestHandler, DeprovisionUserRequest, DeprovisionUserResponse, BindDeviceSessionRequest (+29 more)

### Community 237 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.AddProduct, Endpoint, Response, Id

### Community 238 - "Request"
Cohesion: 0.29
Nodes (6): Request, ApiCredential, BaseUrl, Provider, StoreId, RequestValidator

### Community 240 - "IAM.Domain.ApiKeys"
Cohesion: 0.40
Nodes (3): IAM.Endpoints.ApiKeys, IAM.Domain.ApiKeys, ApiKeyConstants

### Community 241 - "ProductTemplates/v1/Deactivate/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 242 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 243 - "LogRedaction"
Cohesion: 0.33
Nodes (6): Observability, LogRedaction, None, QueryString, RequestBody, ResponseBody

### Community 244 - "Activate/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 245 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 246 - "Common.Application.DTOs"
Cohesion: 0.08
Nodes (13): Products.Endpoints.Stores.v1.GetApplication, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Endpoints.Products.v1.My.Get, Products.Endpoints.ProductTemplates.v1.Search, Products.Endpoints.Products.v1.Search, Common.Application.DTOs, Products.Endpoints.Stores.v1.Get (+5 more)

### Community 251 - "TimeProvider"
Cohesion: 0.13
Nodes (14): JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, ServiceAccountTokenProvider, Setup, StockJobRequeueService (+6 more)

### Community 252 - "ModulesOptions.cs"
Cohesion: 0.50
Nodes (3): ModulesOptions, EnabledModules, ModulesOptionsValidator

### Community 260 - "RegistrationOptions.cs"
Cohesion: 0.50
Nodes (3): RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator

### Community 261 - "SecurityHeadersOptions.cs"
Cohesion: 0.50
Nodes (3): SecurityHeadersOptions, Headers, SecurityHeadersOptionsValidator

### Community 262 - "Refresh/Request.cs"
Cohesion: 0.50
Nodes (3): Request, RefreshToken, RequestValidator

### Community 263 - "Request"
Cohesion: 0.40
Nodes (4): Request, Id, ImageId, RequestValidator

### Community 264 - "Request"
Cohesion: 0.40
Nodes (4): Request, Id, ProductId, RequestValidator

### Community 266 - "BulkImportOptions"
Cohesion: 0.18
Nodes (7): BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, RequestBodyLimitMetadata, MaxBodyBytes

### Community 269 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.05
Nodes (32): RouteHandlerBuilderExtensions, RouteHandlerBuilderExtensions, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+24 more)

### Community 270 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

### Community 271 - "Response"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.My.Create, Response, Id

### Community 272 - "ApiKeySecretResponse"
Cohesion: 0.50
Nodes (3): ApiKeySecretResponse, Id, Key

### Community 273 - "ProviderSnapshot"
Cohesion: 0.50
Nodes (4): ProviderSnapshot, Dummy, FormApi, JsonApi

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 283 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 288 - "ProvisionUserRequestHandler"
Cohesion: 0.18
Nodes (10): ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected, ProvisionUserRequest, ProvisionUserResponse (+2 more)

### Community 289 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 293 - "Response"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Response, EmailVerificationToken, IsRegistered

### Community 294 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 299 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, ExpiresAt, Name, Scopes, RequestValidator

### Community 300 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 304 - "Response"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, Response, IsRegistered

### Community 309 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 310 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 316 - "Infrastructure/Setup.cs"
Cohesion: 0.03
Nodes (12): Common.Endpoints.Webhooks, Common.InterModuleRequests, Common.Infrastructure.Localization, Common.Infrastructure.Storage, Common.Infrastructure.Auth.Services, IAM.Infrastructure.Auth, Notifications.Infrastructure.Hubs, Notifications.Application.Hubs (+4 more)

### Community 323 - "fluentvalidation"
Cohesion: 0.05
Nodes (31): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Inventory.Endpoints.StockLevels.v1.Search, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Inventory.Endpoints.StockReservations.v1.My.Search, Products.Endpoints.Products.v1.My.AuditLog (+23 more)

## Knowledge Gaps
- **1393 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1388 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2099 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **70 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `RegistrationOptions.cs`, `SecurityHeadersOptions.cs`, `OpenApiOptions`, `PushOptions`, `system_diagnostics`, `Common.Domain.ResultMonad`, `OutboxOptions`, `ReverseProxyOptions`, `FirebasePushGateway.cs`, `ValidationContextExtensions.IsProduction`, `Setup.AddCustomSwagger`, `FixedWindow`, `microsoft_entityframeworkcore`, `ObservabilityOptions`, `AuditLogOptions`, `RabbitMqOptions`, `Setup.Logger.cs`, `Infrastructure/Setup.cs`, `fluentvalidation`, `PersonalDataRedaction.cs`, `CachingOptions.cs`, `microsoft_extensions_logging`, `CorsOptions`, `system_globalization`, `Observed`, `Common.InterModuleRequests.Contracts`, `ReCaptchaService.cs`, `DevicesOptions`, `IamModule.MapEndpoints`, `ModulesOptions.cs`?**
  _High betweenness centrality (0.055) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1393 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevel` be split into smaller, more focused modules?**
  _Cohesion score 0.07575757575757576 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `DateTimeOffset`, `StockReservationId`, `IPrivateObjectStore`, `Product`, `Product`, `BrevoEmailGateway`, `OtpOptions`, `DomainEvent`, `NetGsmSmsGateway`, `ProductImportJobId`, `GrantedPermissionReader`, `Error`, `ProvisionUserRequestHandler`, `IDbContext`, `SmsOtpDispatchOutcome`, `ApplicationUserId`, `Task`, `PersistenceQueryableExtensions.TagWith`, `Store`, `KeycloakTokenClient`, `Endpoint.ListSessions`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `Request`, `ProductTemplateId`, `ProductImportJobRunner.SaveBatchAsync`, `DefaultIdType`, `Persistence conventions`, `ReCaptchaService`, `Endpoint.ReserveSeriesAsync`, `PaginationResponse`, `SecretProtector`, `ReservationStatus`, `StockLevelId`, `InterModuleRequestHandler`, `StockBulkAdjustJobRunner`, `ApplicationUserId`, `ProductImportJobRunner.ReadSlice`, `IKeycloakApiKeyStore`, `KeycloakAdminClient.CreateAsync`, `NotificationPayload`?**
  _High betweenness centrality (0.037) - this node is a cross-community bridge._
- **Should `DateTimeOffset` be split into smaller, more focused modules?**
  _Cohesion score 0.03291371623393653 - nodes in this community are weakly interconnected._
- **Why does `ProductId` connect `Product` to `Request`, `IPrivateObjectStore`, `Request`, `Product`, `Request`, `JsonSerializerOptions`, `Response`, `AuditableEntityResponse`, `CustomValidator`, `microsoft_entityframeworkcore`, `Task`, `Response`, `Store`, `StronglyTypedIdHelper.TryDeserialize`, `DefaultIdType`, `Persistence conventions`, `SetAttributes/Request.cs`, `RequestBody`, `Endpoint.ReserveSeriesAsync`, `DefaultIdType`, `PaginationResponse`, `PaginationRequest`, `EntityTypeBuilder`, `Products/v1/Update/Request.cs`, `Guid`, `Endpoint.MapEndpoint`, `ProductsOptions`?**
  _High betweenness centrality (0.024) - this node is a cross-community bridge._
- **Should `Common.Application.Options` be split into smaller, more focused modules?**
  _Cohesion score 0.025932218546007333 - nodes in this community are weakly interconnected._