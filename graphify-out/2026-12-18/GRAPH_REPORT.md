# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-18)

## Corpus Check
- 986 files · ~219,032 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7712 nodes · 23601 edges · 341 communities (264 shown, 77 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 2081 edges (avg confidence: 0.83)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `9ccb98d8`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevel
- StockReservation
- microsoft_extensions_logging
- IReadOnlyList
- Persistence conventions
- WarehouseConnectionId
- system_diagnostics
- IPrivateObjectStore
- ProductAttribute
- Result
- Common.Domain.ResultMonad
- Evaluator
- ProductImage
- Response
- BrevoEmailGateway
- InventoryDbContext
- IOtpService
- ValueTask
- system_text
- FullTextSearchOptions
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- DomainEvent
- InventoryOptions
- IModule
- Baseline
- ProductImportJob
- StoreAccessReconciliationJob
- Error
- EntryPoints.Of
- IDbContext
- Response
- Response
- OutboxMessage
- BackgroundJobsOptions
- ApplicationUserId
- microsoft_entityframeworkcore
- ClientRepresentation
- SmsOptions
- Result
- Tracer
- IInventoryDbContext
- IReadOnlyList
- OutboxOptions
- AuditableEntity
- Outbox Misuse Check
- Request
- ProgramIndex
- host
- Response
- system_reflection
- Setup.AddNotificationsSignalR
- KeyedResiliencePipelines
- AlertRecipientsReconciliationJob
- KeycloakAdminClient.GetUserSessionsAsync
- Cross-Module Reference Violation
- Request
- ProductImportJobRunner.SaveBatchAsync
- List
- InventoryDbContext
- Unreachable
- DefaultIdType
- RolePolicyKind.Passing
- EmailOptions
- BehaviorTracer.Analysis
- Response
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- RequestBody
- NotifyRoleOnCriticalAlertRaisedHandler
- EffectKind
- JsonApiWarehouseGateway
- AsNoTracking Coverage Check
- InterModuleRequestOptions
- ProductId
- IEnumerable
- KeycloakOptions
- BaseDbContext
- IAuditableEntity
- Request
- IOptions
- PaginationRequest
- EntityTypeBuilder
- system_net
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- IReadOnlyList
- Dictionary
- NotificationPayload
- Products/v1/Update/Request.cs
- PolicyEvaluation
- ProjectionReconciliationOptions
- JwtBearerConfigureOptions
- ProductExportJobId
- NotificationsTelemetry
- Response
- StockLevel
- ValidatorRules.Chain
- ScenarioAudit.Audits
- NotificationsTelemetry
- Newness
- Endpoint.EndpointsByScope
- Response
- Common.InterModuleRequests.Contracts
- RouteGroupBuilder
- SolutionReflection
- ApplicationUserId
- Common.Domain
- OtpOptions
- AuthorizationOperationFilter.Apply
- Setup.AddCustomSwagger
- IlScanner
- WarehouseHttpGateway
- AuditRun.Run
- CurrentUser
- Setup.AddCustomSwagger
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- IamModule.MapEndpoints
- Uri
- Stores/v1/Update/Request.cs
- OptionsSource
- WebhookDelivery
- RecordFile
- RateLimitingMiddleware.WriteTooManyRequestsToResponse
- docker-compose.yml (Base Stack)
- IServiceCollection
- ObjectStorageOptions
- NonEffectList
- PushOptions
- Receive/Request.cs
- HttpContext
- services
- mm.postgres
- HttpClient
- Type
- mm.rabbitmq
- Program.cs
- OutboxOptions.cs
- Response
- GeneratedRegex
- IApplicationBuilder
- Card
- JsonSerializerOptions
- Common.Application.Options
- WarehouseProvider
- README (Boilerplate Overview)
- NetGsmSmsGateway
- Reserve/Request.cs
- ProductImportJobRunner
- SecretProtectionOptionsValidator
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- Commit/Request.cs
- Setup.AddAuthInfrastructure
- ReadOnlySpan
- Host.Swagger
- SmsOtpDispatchOutcome
- RealmAuthorization
- CustomValidator
- ReservationStatus
- Task
- SourceComments.Render
- AuditableEntityResponse
- Notifications.Application/IAssemblyReference.cs
- ProcessedMessage
- Product
- StronglyTypedIdHelper.TryDeserialize
- RequestBody
- FirebasePushGateway
- Response
- KeycloakTokenClient
- FlagsEnumDocumentFilter.CombinedValue
- Endpoint.SendOtp
- FixedWindow
- RabbitMqOptions
- StoreAccessReconciliationJob
- JobRow
- ChunkEncodingFreeS3Client
- Infrastructure/Setup.cs
- Response
- StockBulkAdjustJobRunner.SaveBatchAsync
- IDecisionStrategy
- Response
- Response
- ChangeLowStockThreshold/Request.cs
- ResultToResponseTransformer.cs
- Response
- Keycloak realm as code
- NullListElementRefusal.cs
- StoreId
- LogRedaction
- ResiliencyOptions
- Pagination and search
- Setup
- KeycloakScopes
- ReCaptchaResponse
- CachingOptions.cs
- Setup.MapApiKeysEndpoints
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- RouteHandlerBuilderExtensions.TransformResultToNoContentResponse
- Endpoint.EndpointsByScope
- ResolveReadOnly/Request.cs
- CorsOptions
- AuditLogRetentionService
- Response
- IKeycloakApiKeyStore
- SecretProtector
- IResxLocalizer
- BulkAdjust/Request.cs
- EntryPointAudit.Of
- ReleaseReconcileOutcome
- ProductTemplateId
- Observed
- BackgroundJobsTelemetry
- PaginationCursor
- DisableChunkEncodingHandler
- FeatureFlags
- SendForEmail/Request.cs
- Endpoint.ListSessions
- Key decisions
- ProjectionUpsertOutcome
- SearchLanguageResolver
- Approve/Request.cs
- IInterModuleRequestClient
- WarehouseAddressRefusedException
- Request
- Endpoint.MapEndpoint
- IAM.Application.Captcha.Services
- ReferenceGenerators.Authorization
- Endpoint.MapEndpoint
- DevicesOptions
- Response
- Request
- HealthCheckOptions
- SyntaxNode
- ResxLocalizationOptions
- Request
- IAM.Domain
- StronglyTypedIdBinder.cs
- EmailOtpDispatchOutcome
- TimeProvider
- Request
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- Request
- Response
- DatabaseOptions.cs
- IamModule
- StockBulkAdjustJobRunner
- Inventory.Application/IAssemblyReference.cs
- Request
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- RouteHandlerBuilderExtensions.RequireScope
- PaginationQueryableExtensions
- Response
- NotificationsHub.OnConnectedAsync
- Response
- ReverseProxyOptions
- Request
- Request
- Request
- Rate limiting and resilience
- StockLevel.Create
- Request
- Request
- Your first requests
- Response
- Imports/WorkbookReader.cs
- Request
- Request
- Refresh/Request.cs
- ProvisionUserRequestHandler
- ApiKeyExchangeStatus
- SmsCategory
- Request
- Request
- My/Create/Request.cs
- Response
- RowOutcome
- Request
- Refusals.Note
- Request
- Request
- Request
- Request
- Request
- Request
- Response
- Request
- ObjectStorageRetryMode
- ProvisionUserResponseExtensions.ToResult
- Request
- StockLevelErrors.cs
- IResult
- IAutoMigrateMarker.cs
- DeviceSessionConstants.cs
- StockReservations/Constants.cs
- ProductTemplates/Constants.cs
- Common.Domain.StronglyTypedIds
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
3. `Common.Domain.ResultMonad` - 199 edges
4. `ApplicationUserId` - 138 edges
5. `Common.Application.Auth` - 127 edges
6. `CustomValidator` - 125 edges
7. `Common.Application.Extensions` - 115 edges
8. `Common.Domain.StronglyTypedIds` - 111 edges
9. `Common.Application.Validation` - 108 edges
10. `IInventoryDbContext` - 108 edges

## Surprising Connections (you probably didn't know these)
- `Authorization` --references--> `ICurrentUser`  [INFERRED]
  docs/platform.md → src/Common/Common.Application/Auth/ICurrentUser.cs
- `Queued work: accept, queue, poll` --references--> `ObjectStorageOptions`  [INFERRED]
  docs/getting-started.md → src/Common/Common.Application/Options/ObjectStorageOptions.cs
- `Troubleshooting` --references--> `SecretProtectionOptions`  [INFERRED]
  docs/getting-started.md → src/Common/Common.Application/Options/SecretProtectionOptions.cs
- `Persistence conventions` --references--> `TimeProviderExtensions`  [INFERRED]
  docs/platform.md → src/Common/Common.Application/Extensions/TimeProviderExtensions.cs
- `Feature flags` --references--> `FeatureFlags`  [INFERRED]
  docs/platform.md → src/Common/Common.Application/FeatureManagement/FeatureFlags.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Local Infrastructure Stack** — docker_compose_postgres, docker_compose_rabbitmq, docker_compose_redis, docker_compose_aspire_dashboard [EXTRACTED 1.00]

## Communities (341 total, 77 thin omitted)

### Community 0 - "StockLevel"
Cohesion: 0.08
Nodes (25): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+17 more)

### Community 1 - "StockReservation"
Cohesion: 0.05
Nodes (29): V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent, ProviderStatusSnapshot, Active, Committed, Expired, Released (+21 more)

### Community 2 - "microsoft_extensions_logging"
Cohesion: 0.05
Nodes (38): Inventory.Domain.WebhookDeliveries, Inventory.Application.WarehouseConnections, Common.Endpoints, Inventory.Infrastructure.IntegrationEventHandlers, Common.Application.Persistence.Inbox, Inventory.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Imports, Inventory.Application.Persistence (+30 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.08
Nodes (26): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, ScheduledJobDiscovery, Run, Effects, Stack (+18 more)

### Community 5 - "Persistence conventions"
Cohesion: 0.09
Nodes (13): Persistence conventions, IDatabaseSeeder, Priority, EventDispatcher, IntegrationEventOutbox, HasPending, BaseDbContext, AuditLog (+5 more)

### Community 6 - "WarehouseConnectionId"
Cohesion: 0.05
Nodes (21): Dirty set and lease, IWarehouseGateway, IWarehouseGatewayFactory, WarehouseStockQuantity, StockLevelId, WarehouseConnectionId, Endpoint, RouteParameters (+13 more)

### Community 7 - "system_diagnostics"
Cohesion: 0.05
Nodes (10): IAM.Infrastructure.Auth.ApiKeys, BackgroundJobs.Telemetry, Products.Endpoints.Products.v1.Import, Common.Application.FeatureManagement, BackgroundJobs, IAM.Infrastructure.Auth, Inventory.Endpoints.StockLevels.v1.BulkAdjust, Products.Endpoints.Products.v1.Export (+2 more)

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.05
Nodes (19): Object storage, IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore (+11 more)

### Community 9 - "ProductAttribute"
Cohesion: 0.25
Nodes (4): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, ProductAttribute

### Community 10 - "Result"
Cohesion: 0.04
Nodes (11): IBackgroundJobs, CollectionExtensions, FeatureFlagResultExtensions, Result, Error, IsFailure, Success, AsyncExtensions (+3 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (40): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Endpoints.StockLevels.v1.Search, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Common.Application.Search, Products.Endpoints.Stores, Products.Domain.Products.Errors (+32 more)

### Community 12 - "Evaluator"
Cohesion: 0.10
Nodes (13): Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice, ChoiceValue (+5 more)

### Community 13 - "ProductImage"
Cohesion: 0.14
Nodes (12): V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage, ContentType, ObjectKey, ProductId, SizeBytes, ProductImageId (+4 more)

### Community 14 - "Response"
Cohesion: 0.05
Nodes (40): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email (+32 more)

### Community 15 - "BrevoEmailGateway"
Cohesion: 0.09
Nodes (19): IEmailGateway, BrevoEmailGateway, SendContact, Email, Name, SendErrorBody, Code, Message (+11 more)

### Community 16 - "InventoryDbContext"
Cohesion: 0.09
Nodes (22): StoreDailyStockTotal, CommittedReservations, CommittedUnits, Day, StoreId, StockPushDirtyItem, LastErrorKey, MarkedOn (+14 more)

### Community 17 - "IOtpService"
Cohesion: 0.12
Nodes (7): NamespacedConnectionMultiplexer, Setup, IOtpService, OtpCodeGenerator, OtpService, OtpServiceBase, RedisOtpService

### Community 19 - "system_text"
Cohesion: 0.09
Nodes (6): Products.Infrastructure.InterModuleRequestHandlers, Notifications.Infrastructure.Email, Products.Infrastructure.Caching, Notifications.Application.Email, Common.InterModuleRequests.Products, Products.Infrastructure.Exports

### Community 20 - "FullTextSearchOptions"
Cohesion: 0.20
Nodes (11): Full-Text Search, Gotchas, Non-goals, The problem, What the options control, and what they do not, FullTextSearchOptions, CultureToConfig, DefaultConfig (+3 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.06
Nodes (12): BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length, Position, BoundedRequestCaptureStream, CanRead (+4 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.06
Nodes (34): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+26 more)

### Community 24 - "DomainEvent"
Cohesion: 0.04
Nodes (35): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+27 more)

### Community 25 - "InventoryOptions"
Cohesion: 0.03
Nodes (52): IRecurringBackgroundJobs, ResultToAcceptedResponseTransformer, ResultToCreatedResponseTransformer, ResultToResponseTransformer, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit (+44 more)

### Community 26 - "IModule"
Cohesion: 0.09
Nodes (23): Adding a module or a feature, IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, InventoryModule (+15 more)

### Community 27 - "Baseline"
Cohesion: 0.15
Nodes (13): PlatformTypes, Findings, Baseline, Count, Document, Lines, Path, Section (+5 more)

### Community 28 - "ProductImportJob"
Cohesion: 0.10
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 29 - "StoreAccessReconciliationJob"
Cohesion: 0.14
Nodes (10): Authorization, Caching, Options and configuration, Platform building blocks, Projections and reconciliation, Results and errors, StockReservationQueries, Setup (+2 more)

### Community 30 - "Error"
Cohesion: 0.08
Nodes (24): Error, Key, ParameterName, StatusCode, SubErrors, Value, CaptchaErrors, ApiKeyErrors (+16 more)

### Community 31 - "EntryPoints.Of"
Cohesion: 0.23
Nodes (4): EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint

### Community 32 - "IDbContext"
Cohesion: 0.06
Nodes (11): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, ServiceAccountTokenCache (+3 more)

### Community 33 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 34 - "Response"
Cohesion: 0.06
Nodes (28): StoreStatus, Active, Inactive, PendingApproval, Suspended, Endpoint, Response, Address (+20 more)

### Community 35 - "OutboxMessage"
Cohesion: 0.05
Nodes (25): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+17 more)

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.11
Nodes (13): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, ICoreModule, BackgroundJobsModule (+5 more)

### Community 37 - "ApplicationUserId"
Cohesion: 0.07
Nodes (29): CredentialRepresentation, Temporary, Type, Value, ErrorRepresentation, Error, ErrorDescription, ErrorMessage (+21 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.06
Nodes (27): Common.Infrastructure.Persistence.Inbox, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence, Products.Infrastructure.Persistence.Seeding, Products.Application.Exports, Common.Application.Persistence, Outbox, Common.Infrastructure.Persistence.Outbox (+19 more)

### Community 39 - "ClientRepresentation"
Cohesion: 0.05
Nodes (36): ApiKeyScope, KeycloakApiKey, KeycloakApiKeyPage, NewKeycloakApiKey, ApiKeyMode, Platform, User, ApiKeyResponse (+28 more)

### Community 40 - "SmsOptions"
Cohesion: 0.10
Nodes (20): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+12 more)

### Community 41 - "Result"
Cohesion: 0.17
Nodes (4): Result, Error, IsFailure, Value

### Community 42 - "Tracer"
Cohesion: 0.12
Nodes (3): Subject, Tracer, Scope

### Community 43 - "IInventoryDbContext"
Cohesion: 0.04
Nodes (39): PaginationResponse, HasNext, HasPrevious, HasTotal, NextPageNumber, PreviousPageNumber, TotalPages, ISearchLanguageResolver (+31 more)

### Community 44 - "IReadOnlyList"
Cohesion: 0.18
Nodes (9): AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry, RouteRef, ScopeEntry, AuthorizationMatrixGenerator (+1 more)

### Community 45 - "OutboxOptions"
Cohesion: 0.06
Nodes (25): Outbox, OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes (+17 more)

### Community 46 - "AuditableEntity"
Cohesion: 0.12
Nodes (13): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version (+5 more)

### Community 48 - "Request"
Cohesion: 0.29
Nodes (7): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord

### Community 49 - "ProgramIndex"
Cohesion: 0.08
Nodes (15): CandidateKind, GatewayLikeInterface, HttpClientUser, MakerOfListedObjects, OutboundCandidate, Why, OutboundCandidates, HandlerEntry (+7 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "Response"
Cohesion: 0.20
Nodes (10): Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn, StartedOn (+2 more)

### Community 52 - "system_reflection"
Cohesion: 0.16
Nodes (4): ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, ReferenceRun

### Community 53 - "Setup.AddNotificationsSignalR"
Cohesion: 0.22
Nodes (3): OpenRedisConnection, Setup, SubjectUserIdProvider

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.12
Nodes (6): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration, KeyedResiliencePipelines

### Community 55 - "AlertRecipientsReconciliationJob"
Cohesion: 0.35
Nodes (4): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, AlertRecipientsCursor

### Community 56 - "KeycloakAdminClient.GetUserSessionsAsync"
Cohesion: 0.16
Nodes (10): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, KeycloakUserSession, GetActiveSessionIdsRequestHandler, UserSessionRepresentation, Id, IpAddress (+2 more)

### Community 58 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 59 - "ProductImportJobRunner.SaveBatchAsync"
Cohesion: 0.20
Nodes (9): ProductImportRowError, BatchSummary, RowResult, Created, Unchanged, Updated, ProductRow, RowParser (+1 more)

### Community 60 - "List"
Cohesion: 0.08
Nodes (10): CreatedKeycloakApiKey, UpdateKeycloakUser, ApiKeyFormat, KeycloakAdminClient, KeycloakPaths, ClientRoleRepresentation, Attributes, Description (+2 more)

### Community 61 - "InventoryDbContext"
Cohesion: 0.11
Nodes (14): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+6 more)

### Community 62 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 63 - "DefaultIdType"
Cohesion: 0.03
Nodes (76): How modules fit together, IAM, Inventory, Modules, Notifications, Transactional outbox and inbox, DomainEventHandlerBase, IIntegrationEventOutbox (+68 more)

### Community 64 - "RolePolicyKind.Passing"
Cohesion: 0.18
Nodes (10): AggregatePolicyKind, Type, ClientPolicyKind, Type, IPolicyKind, Type, RolePolicyKind, RoleEntryJson (+2 more)

### Community 65 - "EmailOptions"
Cohesion: 0.04
Nodes (35): CaptchaOptionsValidator, EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts (+27 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.09
Nodes (13): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ProjectCompilation, LoadedProgram, WorkspaceLoader, EachItem (+5 more)

### Community 67 - "Response"
Cohesion: 0.29
Nodes (7): Response, Id, LowStockThreshold, ProductId, ProductName, QuantityOnHand, StoreId

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.25
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "RequestBody"
Cohesion: 0.05
Nodes (35): Inventory.Endpoints.StockLevels.v1.Adjust, Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator (+27 more)

### Community 71 - "NotifyRoleOnCriticalAlertRaisedHandler"
Cohesion: 0.14
Nodes (9): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, CriticalAlertRaisedIntegrationEvent, AlertRecipientsReconcileJobRegistrar (+1 more)

### Community 72 - "EffectKind"
Cohesion: 0.10
Nodes (18): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, EffectKind, BulkSql, Calls, Deletes (+10 more)

### Community 73 - "JsonApiWarehouseGateway"
Cohesion: 0.13
Nodes (8): FormApiWarehouseGateway, HoldResult, JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 75 - "InterModuleRequestOptions"
Cohesion: 0.12
Nodes (11): Inter-module requests, InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestHandlerDefinition (+3 more)

### Community 76 - "ProductId"
Cohesion: 0.07
Nodes (14): GetProductRequest, GetProductResponse, V1ProductDescriptionUpdatedDomainEvent, V1ProductNameUpdatedDomainEvent, V1ProductPriceDecreasedDomainEvent, V1ProductPriceIncreasedDomainEvent, V1ProductQuantityDecreasedDomainEvent, V1ProductQuantityIncreasedDomainEvent (+6 more)

### Community 77 - "IEnumerable"
Cohesion: 0.15
Nodes (5): Dependent, Holder, PersistenceModel, RowChange, RowChanges

### Community 78 - "KeycloakOptions"
Cohesion: 0.07
Nodes (27): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+19 more)

### Community 79 - "BaseDbContext"
Cohesion: 0.17
Nodes (7): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, AuditLogEntryConfiguration

### Community 80 - "IAuditableEntity"
Cohesion: 0.25
Nodes (5): IAuditableEntity, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "IOptions"
Cohesion: 0.04
Nodes (40): ConcurrencyConfiguratorExtensions, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration, MemoryCacheSizeLimit, Redis (+32 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.03
Nodes (78): Products.Endpoints.Products.v1.ListImports, Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.WarehouseConnections.v1.My.Search, PaginationRequest, After, IncludeTotal, PageNumber, PageSize (+70 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.15
Nodes (10): AuditableEntityConfiguration, JobRowConfiguration, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StockReservationConfiguration, WarehouseConnectionConfiguration, ProductConfiguration, ProductExportJobConfiguration (+2 more)

### Community 85 - "system_net"
Cohesion: 0.07
Nodes (6): Inventory.Domain.WarehouseConnections.Errors, Common.Infrastructure.Storage, Inventory.Infrastructure.Gateway, Common.Infrastructure.Resiliency, Common.Application.Storage, Inventory.Application.Gateway

### Community 86 - "ILogger"
Cohesion: 0.03
Nodes (20): ProjectionReconciliationJob, DatabaseSeederOrchestrator, SeedingCompletionTracker, GlobalExceptionHandlingMiddleware, LoginCompletion, ReCaptchaService, KeycloakPermissionClient, StockBulkAdjustJobRunner (+12 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.07
Nodes (18): ReferenceGenerators, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator, Name, GeneratedReference, IReferenceGenerator, Name (+10 more)

### Community 89 - "IReadOnlyList"
Cohesion: 0.09
Nodes (15): GrantedPermission, KeycloakUser, KeycloakUserPage, RequestBody, ExpiresAt, Name, Scopes, GetUsersInRolePageRequestHandler (+7 more)

### Community 90 - "Dictionary"
Cohesion: 0.14
Nodes (10): TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames, Methods (+2 more)

### Community 91 - "NotificationPayload"
Cohesion: 0.11
Nodes (10): SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage (+2 more)

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 93 - "PolicyEvaluation"
Cohesion: 0.25
Nodes (5): Holders, PolicyEvaluation, Problems, Roles, RealmPolicy

### Community 94 - "ProjectionReconciliationOptions"
Cohesion: 0.40
Nodes (4): ProjectionReconciliationOptions, MaxPages, PageSize, ProjectionReconciliationOptionsValidator

### Community 95 - "JwtBearerConfigureOptions"
Cohesion: 0.18
Nodes (3): ProblemDetailsServiceExtensions, ApiKeyBearer, JwtBearerConfigureOptions

### Community 98 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 99 - "StockLevel"
Cohesion: 0.16
Nodes (8): V1StockQuantityChangedDomainEventExtensions, StockLevel, LastMovementSequence, LowStockThreshold, Movements, ProductId, QuantityOnHand, StockLevelConfiguration

### Community 100 - "ValidatorRules.Chain"
Cohesion: 0.27
Nodes (5): PathRule, RuleSubject, ChildPrefix, Each, ValidatorRules

### Community 101 - "ScenarioAudit.Audits"
Cohesion: 0.19
Nodes (5): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, StaleScenarioAudit

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.24
Nodes (5): RequireFeatureFilter, RouteHandlerBuilderExtensions, IamTelemetry, InventoryTelemetry, ProductsTelemetry

### Community 103 - "Newness"
Cohesion: 0.21
Nodes (3): MethodResolver, Newness, Asked

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.18
Nodes (11): IAM.Endpoints.ApiKeys.v1.ListScopes, Response, Description, Endpoints, Mode, Name, Resource, ScopeEndpoint (+3 more)

### Community 105 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.06
Nodes (29): Notifications.Application.Otp, IAM.Infrastructure.Keycloak.Representations, Common.Application.Caching, IAM.Endpoints.Otp, Notifications.Application.Persistence, Notifications.Infrastructure.Telemetry, Common.InterModuleRequests.IAM, Common.InterModuleRequests.Contracts (+21 more)

### Community 107 - "RouteGroupBuilder"
Cohesion: 0.08
Nodes (22): LogRedactionExtensions, LogRedactionMetadata, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+14 more)

### Community 108 - "SolutionReflection"
Cohesion: 0.10
Nodes (13): HostModel, DomainEvents, IntegrationEvents, Methods, Requests, Solution, ModuleInfo, SolutionReflection (+5 more)

### Community 109 - "ApplicationUserId"
Cohesion: 0.10
Nodes (11): ApplicationUserId, IsEmpty, Value, BackgroundUserContext, UserId, Id, GetSeedUserIdsRequest, GetSeedUserIdsResponse (+3 more)

### Community 110 - "Common.Domain"
Cohesion: 0.07
Nodes (12): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Inventory.Application.StockReservations.DomainEventHandlers.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1 (+4 more)

### Community 111 - "OtpOptions"
Cohesion: 0.05
Nodes (34): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold (+26 more)

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.23
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "Setup.AddCustomSwagger"
Cohesion: 0.14
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 114 - "IlScanner"
Cohesion: 0.19
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 116 - "AuditRun.Run"
Cohesion: 0.15
Nodes (5): CsvWriter, AuditInput, AuditResult, AuditRun, Report

### Community 117 - "CurrentUser"
Cohesion: 0.07
Nodes (15): ApiKeyClients, CacheKeys, For, CurrentUser, BackgroundUserIdAsString, IdAsString, IsAuthenticated, Principal (+7 more)

### Community 118 - "Setup.AddCustomSwagger"
Cohesion: 0.24
Nodes (4): FlagsEnumSchemaFilter, NullableReferenceSchemaFilter, ProblemDetailsSchemaFilter, StronglyTypedIdSchemaFilter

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
Cohesion: 0.08
Nodes (14): IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Setup, Endpoint (+6 more)

### Community 124 - "Uri"
Cohesion: 0.20
Nodes (4): Products.Endpoints.Products.v1.AddImage, Response, Id, Url

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.20
Nodes (9): Request, Body, Id, RequestBody, Address, Description, Name, RequestBodyValidator (+1 more)

### Community 126 - "OptionsSource"
Cohesion: 0.07
Nodes (15): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+7 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "RecordFile"
Cohesion: 0.31
Nodes (4): RecordedScenario, RecordFile, RecordFiles, Document

### Community 129 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.16
Nodes (5): ProblemDetailsExtensions, RetryAfterHeaderExtensions, RateLimitingMiddleware, CreateStoreRateLimitingPolicy, OnRejected

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.03
Nodes (46): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+38 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.09
Nodes (22): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+14 more)

### Community 134 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "Receive/Request.cs"
Cohesion: 0.21
Nodes (9): Inventory.Endpoints.StockLevels.v1.Receive, Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator (+1 more)

### Community 137 - "HttpContext"
Cohesion: 0.17
Nodes (5): RequestBodyLimitMetadata, MaxBodyBytes, HttpContextExtensions, RateLimitPartitions, SecurityHeadersMiddleware

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "HttpClient"
Cohesion: 0.22
Nodes (4): Setup, IServiceAccountTokenProvider, ServiceAccountTokenProvider, Setup

### Community 141 - "Type"
Cohesion: 0.14
Nodes (8): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant, TypeFacts

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 145 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 146 - "GeneratedRegex"
Cohesion: 0.19
Nodes (5): SecretSettingNames, ModuleCatalogGenerator, Name, SecretNames, EntryNames

### Community 147 - "IApplicationBuilder"
Cohesion: 0.11
Nodes (6): Setup, MigrationGuard, EnrichLogsWithUserInfoMiddleware, Setup, Setup, Setup

### Community 148 - "Card"
Cohesion: 0.33
Nodes (4): Card, CardRoute, CardsFile, Document

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "Common.Application.Options"
Cohesion: 0.03
Nodes (43): Common.Infrastructure.Modules, Notifications.Application.Sms, Notifications.Infrastructure.Devices, Notifications.Application.Push, Inventory.Endpoints, Common.Endpoints.Versioning, Common.Application.BackgroundJobs, Common.Infrastructure.RateLimiting (+35 more)

### Community 151 - "WarehouseProvider"
Cohesion: 0.16
Nodes (10): WarehouseProvider, Dummy, FormApi, JsonApi, Request, ApiCredential, BaseUrl, Provider (+2 more)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.12
Nodes (14): NetGsmSmsGateway, SendMessageBody, Msg, No, SendRequestBody, AppName, Encoding, IysFilter (+6 more)

### Community 154 - "Reserve/Request.cs"
Cohesion: 0.24
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 155 - "ProductImportJobRunner"
Cohesion: 0.21
Nodes (3): ProductImportJobId, ProductImportJobRunner, Slice

### Community 156 - "SecretProtectionOptionsValidator"
Cohesion: 0.33
Nodes (4): SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.21
Nodes (4): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyTokenExchanger

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "Commit/Request.cs"
Cohesion: 0.25
Nodes (7): Request, Body, Id, RequestBody, ProviderReference, RequestBodyValidator, RequestValidator

### Community 160 - "Setup.AddAuthInfrastructure"
Cohesion: 0.15
Nodes (4): KeycloakPermissionPolicyProvider, KeycloakPermissionRequirement, Permission, Setup

### Community 161 - "ReadOnlySpan"
Cohesion: 0.26
Nodes (3): ImageSignature, HmacSignatureVerifier, WarehouseAddressPolicy

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "RealmAuthorization"
Cohesion: 0.21
Nodes (7): RealmAuthorization, DecisionStrategy, Policies, Resources, Roles, RealmResource, RealmRole

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (61): AlertRecipientsOptionsValidator, AuditLogOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, FullTextSearchOptionsValidator, InterModuleRequestOptionsValidator, JobHousekeepingOptionsValidator, ModulesOptions (+53 more)

### Community 166 - "ReservationStatus"
Cohesion: 0.05
Nodes (34): Webhooks, RequestBodyLimitMiddleware, V1StockReservationReadOnlyResolvedDomainEvent, StatusSnapshot, Active, Committed, Expired, Released (+26 more)

### Community 167 - "Task"
Cohesion: 0.03
Nodes (20): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, IVariantFeatureManagerExtensions, PersistenceQueryableExtensions (+12 more)

### Community 169 - "AuditableEntityResponse"
Cohesion: 0.06
Nodes (33): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, PackageDimensionsResponse, Response (+25 more)

### Community 171 - "ProcessedMessage"
Cohesion: 0.18
Nodes (6): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, ProjectionUpsertExtensions, ProcessedMessageConfiguration

### Community 172 - "Product"
Cohesion: 0.06
Nodes (42): Products, ProductExportJob, FileName, ObjectKey, StoreId, Product, Attributes, Description (+34 more)

### Community 174 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 175 - "FirebasePushGateway"
Cohesion: 0.18
Nodes (3): IPushGateway, DummyPushGateway, FirebasePushGateway

### Community 176 - "Response"
Cohesion: 0.06
Nodes (22): Inventory.Endpoints.StockReservations.v1.ReserveSeries, Inventory.Endpoints.StockReservations.v1.Reserve, Setup, Endpoint, Response, HasPendingReleaseAttempt, Id, IsReadOnly (+14 more)

### Community 177 - "KeycloakTokenClient"
Cohesion: 0.10
Nodes (14): KeycloakTokens, HttpContentJsonExtensions, KeycloakTokenClient, DecisionRepresentation, Result, TokenErrorRepresentation, Error, ErrorDescription (+6 more)

### Community 179 - "Endpoint.SendOtp"
Cohesion: 0.07
Nodes (13): OtpCacheEntry, SendEmailOtpRequest, SendEmailOtpResponse, SendPhoneOtpRequest, SendPhoneOtpResponse, EmailMessage, OtpVerificationOutcome, InvalidOtp (+5 more)

### Community 180 - "FixedWindow"
Cohesion: 0.27
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 181 - "RabbitMqOptions"
Cohesion: 0.14
Nodes (13): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+5 more)

### Community 182 - "StoreAccessReconciliationJob"
Cohesion: 0.08
Nodes (25): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+17 more)

### Community 183 - "JobRow"
Cohesion: 0.11
Nodes (13): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+5 more)

### Community 185 - "Infrastructure/Setup.cs"
Cohesion: 0.05
Nodes (8): Common.InterModuleRequests, Host, Common.Infrastructure.Localization, Host.Middlewares, Common.Infrastructure.Auth, Host.Infrastructure, IAssemblyReference, Program

### Community 186 - "Response"
Cohesion: 0.17
Nodes (10): PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions, Price (+2 more)

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.14
Nodes (11): StockBulkAdjustRowError, AdjustmentRow, RowParser, BatchSummary, RowOutcome, Adjusted, Rejected, RowResult (+3 more)

### Community 188 - "IDecisionStrategy"
Cohesion: 0.29
Nodes (6): AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name

### Community 189 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 190 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 191 - "ChangeLowStockThreshold/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 192 - "ResultToResponseTransformer.cs"
Cohesion: 0.25
Nodes (3): Common.Application.EndpointFilters, ProblemResponse, StringLocalizerExtensions

### Community 193 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 194 - "Keycloak realm as code"
Cohesion: 0.20
Nodes (10): API keys, Editing the realm, Identity audit trail, Keycloak realm as code, Model, Production, Realms that already exist, Secrets (+2 more)

### Community 195 - "NullListElementRefusal.cs"
Cohesion: 0.09
Nodes (10): Common.Domain.DataProtection, NullListElementRefusal, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute (+2 more)

### Community 196 - "StoreId"
Cohesion: 0.06
Nodes (22): Products.Endpoints.Stores.v1.Create, V1StoreCreatedDomainEventHandlers, SimulateSomeBusinessHandler, StoreCreatedIntegrationEventPublishingHandler, V1StoreAddressUpdatedDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreCreatedDomainEvent, V1StoreDeactivatedDomainEvent (+14 more)

### Community 197 - "LogRedaction"
Cohesion: 0.25
Nodes (6): Observability, LogRedaction, None, QueryString, RequestBody, ResponseBody

### Community 198 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 199 - "Pagination and search"
Cohesion: 0.42
Nodes (3): Pagination and search, LikePattern, TrigramIndexExtensions

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaResponse"
Cohesion: 0.19
Nodes (7): RecurringJobDue, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 203 - "CachingOptions.cs"
Cohesion: 0.15
Nodes (13): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+5 more)

### Community 205 - "Setup.MapApiKeysEndpoints"
Cohesion: 0.12
Nodes (9): ApiKeySecretResponse, Id, Key, Setup, Endpoint, Endpoint, Endpoint, Endpoint (+1 more)

### Community 210 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.08
Nodes (14): ResultToResponseTransformer, RouteHandlerBuilderExtensions, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+6 more)

### Community 212 - "ResolveReadOnly/Request.cs"
Cohesion: 0.31
Nodes (6): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Request, Body, Id, RequestBodyValidator, RequestValidator

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 214 - "AuditLogRetentionService"
Cohesion: 0.17
Nodes (7): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogRetentionJobRegistrar, AuditLogRetentionService

### Community 215 - "Response"
Cohesion: 0.17
Nodes (10): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Endpoint, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent (+2 more)

### Community 216 - "IKeycloakApiKeyStore"
Cohesion: 0.16
Nodes (5): IKeycloakApiKeyStore, UpdateKeycloakApiKey, ApiKeyIdRequest, Id, Endpoint

### Community 217 - "SecretProtector"
Cohesion: 0.11
Nodes (10): Secret protection, SecretGenerator, SecretProtector, Endpoint, WebhookRoute, Endpoint, Response, Id (+2 more)

### Community 218 - "IResxLocalizer"
Cohesion: 0.03
Nodes (55): IAM.Endpoints.Otp.VersionNeutral.SendForLogin, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, IAM.Endpoints.ApiKeys.v1.List, RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, Request, RequestValidator (+47 more)

### Community 219 - "BulkAdjust/Request.cs"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 220 - "EntryPointAudit.Of"
Cohesion: 0.43
Nodes (4): EntryPointAudit, EntryPointCoverage, ModuleCount, Unrecorded

### Community 221 - "ReleaseReconcileOutcome"
Cohesion: 0.20
Nodes (8): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Endpoint, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 222 - "ProductTemplateId"
Cohesion: 0.09
Nodes (18): Products.Endpoints.ProductTemplates.v1.Create, ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId (+10 more)

### Community 223 - "Observed"
Cohesion: 0.15
Nodes (10): EffectAudit, Observed, Calls, DomainEvents, ErrorKeys, IntegrationEvents, Rows, ObservedRow (+2 more)

### Community 225 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

### Community 227 - "FeatureFlags"
Cohesion: 0.29
Nodes (6): Feature flags, FeatureFlags, Checkout, IAM, Notifications, Products

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.33
Nodes (5): IAM.Endpoints.Otp.VersionNeutral.SendForEmail, Request, CaptchaToken, Email, RequestValidator

### Community 229 - "Endpoint.ListSessions"
Cohesion: 0.38
Nodes (4): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, GetDeviceSessionsRequestHandler

### Community 230 - "Key decisions"
Cohesion: 0.17
Nodes (11): 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids, 8. Which entities get which layers (+3 more)

### Community 231 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 233 - "Approve/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "IInterModuleRequestClient"
Cohesion: 0.05
Nodes (36): IInterModuleRequest, IInterModuleRequestClient, IInterModuleRequestHandler, InterModuleRequestHandler, DeprovisionUserRequest, DeprovisionUserResponse, GetStockLevelRequest, GetStockLevelResponse (+28 more)

### Community 236 - "Request"
Cohesion: 0.25
Nodes (8): Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg, WidthCm

### Community 237 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.AddProduct, Endpoint, Response, Id

### Community 238 - "IAM.Application.Captcha.Services"
Cohesion: 0.36
Nodes (3): IAM.Domain.Captcha, IAM.Infrastructure.Captcha.Services, IAM.Application.Captcha.Services

### Community 239 - "ReferenceGenerators.Authorization"
Cohesion: 0.25
Nodes (4): ReferenceGenerators.Authorization, ApiOperation, Route, ApiOperations

### Community 240 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.AddProduct, Endpoint, Response, Id

### Community 241 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 242 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 243 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 244 - "HealthCheckOptions"
Cohesion: 0.33
Nodes (5): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, HealthCheckOptionsValidator

### Community 245 - "SyntaxNode"
Cohesion: 0.13
Nodes (5): ConditionText, ErrorKeys, PathCondition, PathConditions, MethodBody

### Community 246 - "ResxLocalizationOptions"
Cohesion: 0.33
Nodes (5): Localization, ResxLocalizationOptions, DefaultCulture, SupportedCultures, ResxLocalizationOptionsValidator

### Community 247 - "Request"
Cohesion: 0.22
Nodes (8): Request, Description, Name, Price, ProductTemplateId, Quantity, Sku, RequestValidator

### Community 250 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 251 - "TimeProvider"
Cohesion: 0.09
Nodes (23): BackgroundJobs, Job rows, IBackgroundUserContext, UserId, JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours (+15 more)

### Community 252 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 260 - "Request"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 261 - "Response"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Response, EmailVerificationToken, IsRegistered

### Community 262 - "DatabaseOptions.cs"
Cohesion: 0.50
Nodes (3): DatabaseOptions, ConnectionString, DatabaseOptionsValidator

### Community 263 - "IamModule"
Cohesion: 0.29
Nodes (6): IamModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority

### Community 264 - "StockBulkAdjustJobRunner"
Cohesion: 0.12
Nodes (14): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+6 more)

### Community 266 - "Request"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 269 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.05
Nodes (35): RouteHandlerBuilderExtensions, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, Endpoint, Setup (+27 more)

### Community 270 - "PaginationQueryableExtensions"
Cohesion: 0.11
Nodes (8): PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie, ParameterReplacer

### Community 271 - "Response"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.Create, Endpoint, Response, Id

### Community 273 - "Response"
Cohesion: 0.33
Nodes (5): Inventory.Endpoints.StockLevels.v1.DailyTotals, Response, CommittedReservations, CommittedUnits, Day

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 276 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 277 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 280 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 281 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 282 - "Your first requests"
Cohesion: 0.40
Nodes (5): Connect a store to a warehouse system, Getting started, Queued work: accept, queue, poll, Troubleshooting, Your first requests

### Community 283 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 284 - "Imports/WorkbookReader.cs"
Cohesion: 0.16
Nodes (4): Products.Infrastructure.Spreadsheets, StringExtensions, WorkbookReader, FormulaGuard

### Community 285 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 286 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 287 - "Refresh/Request.cs"
Cohesion: 0.50
Nodes (3): Request, RefreshToken, RequestValidator

### Community 288 - "ProvisionUserRequestHandler"
Cohesion: 0.21
Nodes (9): ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected, ProvisionUserRequest, ProvisionUserResponse (+1 more)

### Community 289 - "ApiKeyExchangeStatus"
Cohesion: 0.40
Nodes (5): ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable

### Community 290 - "SmsCategory"
Cohesion: 0.40
Nodes (4): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional

### Community 291 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 292 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 294 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 295 - "RowOutcome"
Cohesion: 0.40
Nodes (5): RowOutcome, Created, Rejected, Unchanged, Updated

### Community 296 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 298 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 299 - "Request"
Cohesion: 0.40
Nodes (4): Request, Body, Id, RequestValidator

### Community 300 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 301 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 302 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 303 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 304 - "Response"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, Response, IsRegistered

### Community 305 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 306 - "ObjectStorageRetryMode"
Cohesion: 0.67
Nodes (3): ObjectStorageRetryMode, Adaptive, Standard

### Community 308 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 316 - "Common.Domain.StronglyTypedIds"
Cohesion: 0.03
Nodes (26): Products.Endpoints.Stores.v1.GetApplication, Common.Domain.StronglyTypedIds, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Products.Endpoints.Products.v1.My.Get, Notifications.Infrastructure.Email.Brevo (+18 more)

### Community 323 - "fluentvalidation"
Cohesion: 0.05
Nodes (43): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Products.v1.My.SetAttributes, Inventory.Endpoints.StockReservations.v1.Commit, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Inventory.Endpoints.StockReservations.v1.My.Search (+35 more)

## Knowledge Gaps
- **1396 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1391 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2097 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **77 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `microsoft_extensions_logging`, `DatabaseOptions.cs`, `PushOptions`, `system_diagnostics`, `Common.Domain.ResultMonad`, `OutboxOptions.cs`, `ReverseProxyOptions`, `system_text`, `SecretProtectionOptionsValidator`, `Host.Swagger`, `CustomValidator`, `microsoft_entityframeworkcore`, `FixedWindow`, `RabbitMqOptions`, `system_reflection`, `Infrastructure/Setup.cs`, `Common.Domain.StronglyTypedIds`, `EmailOptions`, `NullListElementRefusal.cs`, `fluentvalidation`, `Setup.AddWarehouseGatewayInfrastructure`, `ResiliencyOptions`, `CachingOptions.cs`, `CorsOptions`, `system_net`, `IResxLocalizer`, `ProjectionReconciliationOptions`, `Common.InterModuleRequests.Contracts`, `IAM.Application.Captcha.Services`, `DevicesOptions`, `HealthCheckOptions`, `ResxLocalizationOptions`, `IamModule.MapEndpoints`?**
  _High betweenness centrality (0.053) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1396 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevel` be split into smaller, more focused modules?**
  _Cohesion score 0.08172043010752689 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUserId` connect `ApplicationUserId` to `StockLevel`, `IPrivateObjectStore`, `Response`, `NotificationsHub.OnConnectedAsync`, `JsonSerializerOptions`, `DeviceRegistration`, `DomainEvent`, `ProductImportJob`, `ApiKeyTokenExchanger`, `StoreAccessReconciliationJob`, `ProvisionUserRequestHandler`, `Response`, `CustomValidator`, `Task`, `ClientRepresentation`, `AuditableEntityResponse`, `IInventoryDbContext`, `Product`, `AuditableEntity`, `KeycloakTokenClient`, `ProvisionUserResponseExtensions.ToResult`, `StoreAccessReconciliationJob`, `JobRow`, `KeycloakAdminClient.GetUserSessionsAsync`, `AlertRecipientsReconciliationJob`, `Request`, `List`, `InventoryDbContext`, `Response`, `DefaultIdType`, `Response`, `StoreId`, `KeycloakOptions`, `IAuditableEntity`, `PaginationRequest`, `EntityTypeBuilder`, `ILogger`, `IKeycloakApiKeyStore`, `IReadOnlyList`, `NotificationPayload`, `ProductExportJobId`, `Endpoint.ListSessions`, `IInterModuleRequestClient`, `CurrentUser`, `TimeProvider`?**
  _High betweenness centrality (0.042) - this node is a cross-community bridge._
- **Should `StockReservation` be split into smaller, more focused modules?**
  _Cohesion score 0.05454545454545454 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `StockReservation`, `WarehouseConnectionId`, `IPrivateObjectStore`, `StockBulkAdjustJobRunner`, `ProductAttribute`, `ProductImage`, `BrevoEmailGateway`, `DomainEvent`, `NetGsmSmsGateway`, `ProductImportJobRunner`, `Error`, `IDbContext`, `SmsOtpDispatchOutcome`, `ReservationStatus`, `Task`, `Result`, `Refusals.Note`, `IInventoryDbContext`, `Product`, `KeycloakTokenClient`, `Endpoint.SendOtp`, `ProvisionUserResponseExtensions.ToResult`, `IResult`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `List`, `ProductImportJobRunner.SaveBatchAsync`, `Persistence conventions`, `StoreId`, `ILogger`, `IKeycloakApiKeyStore`, `SecretProtector`, `NotificationPayload`, `ProductTemplateId`, `ProductExportJobId`, `StockLevel`, `IInterModuleRequestClient`, `ApplicationUserId`, `OtpOptions`, `WarehouseHttpGateway`, `EmailOtpDispatchOutcome`?**
  _High betweenness centrality (0.038) - this node is a cross-community bridge._
- **Should `microsoft_extensions_logging` be split into smaller, more focused modules?**
  _Cohesion score 0.050118735158105235 - nodes in this community are weakly interconnected._