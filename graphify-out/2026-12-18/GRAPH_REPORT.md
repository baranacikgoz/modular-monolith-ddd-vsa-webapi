# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-18)

## Corpus Check
- 986 files · ~219,274 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7714 nodes · 23600 edges · 320 communities (243 shown, 77 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 2086 edges (avg confidence: 0.83)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `b6f5dc7b`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevel
- StockReservation
- microsoft_extensions_logging
- IReadOnlyList
- IntegrationEvent
- IReadOnlyCollection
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
- WebhookCallback/Endpoint.cs
- IInterModuleRequestClient
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- DomainEvent
- IServiceProvider
- InventoryOptions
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
- AdminRepresentations.cs
- microsoft_entityframeworkcore
- ApiKeyResponse
- SmsOptions
- ObservabilityOptions
- Tracer
- IInventoryDbContext
- IReadOnlyList
- OutboxOptions
- AuditableEntity
- Outbox Misuse Check
- EmailOptions
- ProgramIndex
- host
- Response
- IamModule.MapEndpoints
- Setup.AddNotificationsSignalR
- KeyedResiliencePipelines
- OtpOptions
- KeycloakAdminClient.GetUserSessionsAsync
- Cross-Module Reference Violation
- system_text_json_serialization
- ProductImportJobRunner.SaveBatchAsync
- ApplicationUserId
- InventoryDbContext
- Unreachable
- DomainEventHandlerBase
- PolicyEvaluation
- EmailOptions
- BehaviorTracer.Analysis
- Response
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- RequestBody
- NotifyRoleOnCriticalAlertRaisedHandler
- EffectKind
- SetAttributes/Request.cs
- AsNoTracking Coverage Check
- InterModuleRequestOptions
- ProductId
- IEnumerable
- KeycloakOptions
- BaseDbContext
- IReceiveEndpointConfigurator
- Request
- IOptions
- PaginationRequest
- EntityTypeBuilder
- Inventory.Application.Gateway
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- KeycloakUser
- Dictionary
- NotificationPayload
- Products/v1/Update/Request.cs
- VerifyPhoneOtpResponse
- AlertRecipientsReconciliationJob
- Setup.AddAuthInfrastructure
- ProductsOptions
- NotificationsTelemetry
- Response
- Response
- DateOnly
- JobStatus
- NotificationsTelemetry
- Newness
- Endpoint.EndpointsByScope
- Response
- Common.InterModuleRequests.Contracts
- RouteGroupBuilder
- SolutionReflection
- Seeder
- Common.Domain
- CaptchaOptions
- AuthorizationOperationFilter.Apply
- Setup.AddCustomSwagger
- IlScanner
- GrantedPermissionReader
- FullTextSearchOptions
- CurrentUser
- Setup.AddCustomSwagger
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- Setup.MapOtpEndpoints
- Response
- Stores/v1/Update/Request.cs
- OptionsSource
- WebhookDelivery
- IReadOnlyList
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
- AuditLogEntryConfiguration
- Type
- mm.rabbitmq
- Program.cs
- OutboxOptions.cs
- Response
- Response
- IApplicationBuilder
- ChunkEncodingFreeS3Client
- JsonSerializerOptions
- Common.Application.Options
- WarehouseConnectionId
- PersonalDataRedaction
- NetGsmSmsGateway
- Reserve/Request.cs
- ProductImportJobRunner.ReadSlice
- SecretProtectionOptionsValidator
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- Keycloak realm as code
- Setup.AddAuthInfrastructure
- Connect a store to a warehouse system
- Host.Swagger
- SmsOtpDispatchOutcome
- RealmAuthorization
- CustomValidator
- ReservationStatus
- Task
- IntegrationEventConverter
- AuditableEntityResponse
- Notifications.Application/IAssemblyReference.cs
- ProcessedMessage
- Product
- StronglyTypedIdHelper.TryDeserialize
- RequestBody
- FirebasePushGateway
- Response
- TokenResponseRepresentation
- FlagsEnumDocumentFilter.CombinedValue
- Endpoint.SendOtp
- Response
- RabbitMqOptions
- ProductSummariesReconciliationJob
- JobRow
- Request
- Response
- IssueVerificationTokenRequestHandler
- StockBulkAdjustJobRunner.SaveBatchAsync
- DisableChunkEncodingHandler
- ProviderStatusSnapshot
- Response
- ReserveSeries/Request.cs
- Request
- Response
- modules.md
- Attribute
- Setup.MapStoresEndpoints
- Request
- KeyedResiliencePipelines
- Pagination and search
- Setup
- KeycloakScopes
- ReCaptchaService
- Versioning/Setup.cs
- ConstraintViolationExtensions.SaveChangesDetectingConflictAsync
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- ResultToResponseTransformer
- Endpoint.EndpointsByScope
- ModulesOptions.cs
- CorsOptions
- AuditLogOptions
- Response
- SecurityHeadersOptions.cs
- SearchLanguageResolver
- IResxLocalizer
- Request
- ApiKeyFormat
- ReleaseReconcileOutcome
- ProductTemplateId
- Observed
- BackgroundJobsModule.AddServices
- BulkImportOptions
- Request
- FeatureFlags
- SendForEmail/Request.cs
- InterModuleRequestHandler
- Key decisions
- ProjectionUpsertOutcome
- RouteParameters
- Approve/Request.cs
- IInterModuleRequestClient
- Request
- Request
- ObjectStorageRetryMode
- IAM.Application.Captcha.Services
- DevicesOptions
- Response
- Request
- SyntaxNode
- IAM.Domain
- StronglyTypedIdBinder.cs
- SendEmailOtpRequestHandler.HandleAsync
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
- StockBulkAdjustJob
- Inventory.Application/IAssemblyReference.cs
- Request
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- RouteHandlerBuilderExtensions.RequireScope
- PaginationQueryableExtensions
- Response
- ReverseProxyOptions
- Request
- Request
- Request
- Response
- FormulaGuard
- Request
- Request
- ProvisionUserRequestHandler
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
- OutboxModule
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

## Communities (320 total, 77 thin omitted)

### Community 0 - "StockLevel"
Cohesion: 0.08
Nodes (25): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+17 more)

### Community 1 - "StockReservation"
Cohesion: 0.04
Nodes (39): V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent, V1StockReservationReadOnlyResolvedDomainEvent, StatusSnapshot, Active, Committed, Expired (+31 more)

### Community 2 - "microsoft_extensions_logging"
Cohesion: 0.05
Nodes (39): Inventory.Domain.WebhookDeliveries, Inventory.Application.WarehouseConnections, Inventory.Infrastructure.IntegrationEventHandlers, Common.Application.Persistence.Inbox, Inventory.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Imports, Inventory.Application.Persistence, Inventory.Domain.StockCounters (+31 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.09
Nodes (20): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, MethodBody, ScheduledJobDiscovery, CardWriter, BehaviorCard (+12 more)

### Community 5 - "IntegrationEvent"
Cohesion: 0.06
Nodes (25): IAM, Transactional outbox and inbox, StatelessInboxStore, Instance, EventDispatcher, IntegrationEventOutbox, HasPending, BaseDbContext (+17 more)

### Community 6 - "IReadOnlyCollection"
Cohesion: 0.04
Nodes (21): HttpClientKeyedExtensions, IWarehouseGateway, IWarehouseGatewayFactory, WarehouseStockQuantity, Endpoint, DummyWarehouseGateway, FormApiWarehouseGateway, HoldEnvelope (+13 more)

### Community 7 - "system_diagnostics"
Cohesion: 0.06
Nodes (7): BackgroundJobs.Telemetry, Products.Endpoints.Products.v1.Import, BackgroundJobs, Inventory.Endpoints.StockLevels.v1.BulkAdjust, Products.Endpoints.Products.v1.Export, LoginMethods, SessionRevokedReasons

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.04
Nodes (18): Object storage, IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore (+10 more)

### Community 9 - "ProductAttribute"
Cohesion: 0.29
Nodes (3): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, ProductAttribute

### Community 10 - "Result"
Cohesion: 0.03
Nodes (15): IBackgroundJobs, FeatureFlagResultExtensions, Result, Result, Error, IsFailure, Value, Error (+7 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (38): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Endpoints.StockLevels.v1.Search, Inventory.Application.StockReservations, Common.Application.Search, Products.Endpoints.Stores, Products.Domain.Products.Errors, IAM.Endpoints.ApiKeys.v1.RotateSecret (+30 more)

### Community 12 - "Evaluator"
Cohesion: 0.10
Nodes (12): Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice, ChoiceValue (+4 more)

### Community 13 - "ProductImage"
Cohesion: 0.10
Nodes (14): V1ProductImageRemovedDomainEventHandlers, RemovedImageObjectOrphanedIntegrationEventPublishingHandler, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage, ContentType, ObjectKey, ProductId (+6 more)

### Community 14 - "Response"
Cohesion: 0.17
Nodes (11): IAM.Endpoints.Users.VersionNeutral.Search, Response, BirthDate, CreatedOn, Email, Enabled, FirstName, Id (+3 more)

### Community 15 - "BrevoEmailGateway"
Cohesion: 0.12
Nodes (15): BrevoEmailGateway, SendContact, Email, Name, SendErrorBody, Code, Message, SendRequestBody (+7 more)

### Community 16 - "InventoryDbContext"
Cohesion: 0.09
Nodes (22): StoreDailyStockTotal, CommittedReservations, CommittedUnits, Day, StoreId, StockPushDirtyItem, LastErrorKey, MarkedOn (+14 more)

### Community 17 - "IOtpService"
Cohesion: 0.16
Nodes (7): IOtpService, OtpVerificationOutcome, InvalidOtp, Success, TooManyAttempts, OtpServiceBase, RedisOtpService

### Community 18 - "ValueTask"
Cohesion: 0.10
Nodes (6): Common.Application.EndpointFilters, ProblemResponse, ResultToAcceptedResponseTransformer, ResultToCreatedResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter

### Community 19 - "WebhookCallback/Endpoint.cs"
Cohesion: 0.05
Nodes (14): Common.Endpoints.Webhooks, Notifications.Application.Sms, Products.Infrastructure.Spreadsheets, Notifications.Infrastructure.Email, Notifications.Infrastructure.Sms, Notifications.Infrastructure.Email.Brevo, Inventory.Endpoints.StockReservations.v1.WebhookCallback, Products.Infrastructure.Caching (+6 more)

### Community 20 - "IInterModuleRequestClient"
Cohesion: 0.10
Nodes (20): CollectionExtensions, ActorNames, IInterModuleRequestClient, GetUsersRequest, GetUsersResponse, UserSummary, SearchProductsByTermRequest, SearchProductsByTermResponse (+12 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.04
Nodes (29): Observability, LogRedaction, None, QueryString, RequestBody, ResponseBody, RequestLoggingOptions, ExcludedPathPrefixes (+21 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.04
Nodes (60): Adding a module or a feature, CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify (+52 more)

### Community 24 - "DomainEvent"
Cohesion: 0.05
Nodes (38): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+30 more)

### Community 25 - "IServiceProvider"
Cohesion: 0.05
Nodes (14): IRecurringBackgroundJobs, ResultToResponseTransformer, AuditLogRetentionJobRegistrar, RecurringBackgroundJobsService, RecurringJobDueGauge, StockJobRequeueJobRegistrar, StockJobsHousekeepingRegistrar, StockPushSweepJobRegistrar (+6 more)

### Community 26 - "InventoryOptions"
Cohesion: 0.05
Nodes (34): InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays, MaxOccurrencesPerSeries (+26 more)

### Community 27 - "Baseline"
Cohesion: 0.06
Nodes (25): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, PlatformTypes, AuditResult, AuditRun, EntryPointAudit (+17 more)

### Community 28 - "ProductImportJob"
Cohesion: 0.15
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 29 - "StoreAccessReconciliationJob"
Cohesion: 0.17
Nodes (7): GetStoresPageRequest, GetStoresPageResponse, StorePageItem, StoreAccessReconciliationCursor, StoreAccessReconciliationJob, StoreAccessReconciliationJobRegistrar, GetStoresPageRequestHandler

### Community 30 - "Error"
Cohesion: 0.05
Nodes (31): Inventory.Domain.StockLevels.Errors, Error, Key, ParameterName, StatusCode, SubErrors, Value, IResult (+23 more)

### Community 31 - "EntryPoints.Of"
Cohesion: 0.11
Nodes (7): SecretSettingNames, SecretNames, EntryNames, EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint

### Community 32 - "IDbContext"
Cohesion: 0.07
Nodes (10): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, ServiceAccountTokenCache (+2 more)

### Community 33 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 34 - "Response"
Cohesion: 0.06
Nodes (28): StoreStatus, Active, Inactive, PendingApproval, Suspended, Endpoint, Response, Address (+20 more)

### Community 35 - "OutboxMessage"
Cohesion: 0.06
Nodes (24): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+16 more)

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.11
Nodes (13): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, ICoreModule, BackgroundJobsModule (+5 more)

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.10
Nodes (19): ErrorRepresentation, Error, ErrorDescription, ErrorMessage, Field, GroupRepresentation, Id, RoleRepresentation (+11 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.06
Nodes (22): Common.Infrastructure.Persistence.Inbox, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence, Products.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Persistence.Seeding, Products.Application.Exports, Common.Application.Persistence, Inventory.Infrastructure.Persistence.EntityConfigurations (+14 more)

### Community 39 - "ApiKeyResponse"
Cohesion: 0.12
Nodes (14): ApiKeyResponse, ActsForUserId, CreatedAt, CreatedBy, ExpiresAt, Id, LastUsedAt, Mode (+6 more)

### Community 40 - "SmsOptions"
Cohesion: 0.09
Nodes (23): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+15 more)

### Community 41 - "ObservabilityOptions"
Cohesion: 0.08
Nodes (17): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+9 more)

### Community 42 - "Tracer"
Cohesion: 0.10
Nodes (11): Subject, Tracer, Run, Effects, Stack, Suppressed, Visits, Scope (+3 more)

### Community 43 - "IInventoryDbContext"
Cohesion: 0.06
Nodes (24): Dirty set and lease, IInventoryDbContext, ProductSummaries, StockBulkAdjustJobs, StockLevels, StockMovements, StockPushDirtyItems, StockReservations (+16 more)

### Community 44 - "IReadOnlyList"
Cohesion: 0.13
Nodes (12): ApiOperation, Route, ApiOperations, AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry (+4 more)

### Community 45 - "OutboxOptions"
Cohesion: 0.06
Nodes (27): How modules fit together, Modules, Outbox, OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup (+19 more)

### Community 46 - "AuditableEntity"
Cohesion: 0.12
Nodes (13): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version (+5 more)

### Community 48 - "EmailOptions"
Cohesion: 0.09
Nodes (23): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+15 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.11
Nodes (9): ErrorKeys, HandlerEntry, Implementation, ProgramIndex, AllHandlers, Bodies, Errors, HubMethods (+1 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "Response"
Cohesion: 0.20
Nodes (10): Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn, StartedOn (+2 more)

### Community 52 - "IamModule.MapEndpoints"
Cohesion: 0.15
Nodes (5): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, Response, ClientKey, Setup, Endpoint

### Community 53 - "Setup.AddNotificationsSignalR"
Cohesion: 0.15
Nodes (5): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup, Setup, SubjectUserIdProvider

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.17
Nodes (6): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration, RetryAfterHeaderExtensions

### Community 55 - "OtpOptions"
Cohesion: 0.14
Nodes (12): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+4 more)

### Community 56 - "KeycloakAdminClient.GetUserSessionsAsync"
Cohesion: 0.38
Nodes (4): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler

### Community 58 - "system_text_json_serialization"
Cohesion: 0.13
Nodes (9): Common.Application.JsonConverters, Constants, Request, Address, Description, Name, OwnerId, RequestValidator (+1 more)

### Community 59 - "ProductImportJobRunner.SaveBatchAsync"
Cohesion: 0.20
Nodes (9): ProductImportRowError, BatchSummary, RowResult, Created, Unchanged, Updated, ProductRow, RowParser (+1 more)

### Community 60 - "ApplicationUserId"
Cohesion: 0.03
Nodes (63): ApplicationUserId, IsEmpty, Value, Id, ApiKeyScope, CreatedKeycloakApiKey, IKeycloakApiKeyStore, KeycloakApiKey (+55 more)

### Community 61 - "InventoryDbContext"
Cohesion: 0.10
Nodes (14): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+6 more)

### Community 62 - "Unreachable"
Cohesion: 0.29
Nodes (4): Unreachable, Count, Entry, Listed

### Community 63 - "DomainEventHandlerBase"
Cohesion: 0.05
Nodes (27): DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, StoreAccessChangedIntegrationEvent, V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers, StockLowThresholdRecoveredIntegrationEventPublishingHandler (+19 more)

### Community 64 - "PolicyEvaluation"
Cohesion: 0.09
Nodes (22): ReferenceGenerators.Authorization, AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name, Holders (+14 more)

### Community 65 - "EmailOptions"
Cohesion: 0.05
Nodes (25): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+17 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.09
Nodes (13): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ProjectCompilation, LoadedProgram, WorkspaceLoader, EachItem (+5 more)

### Community 67 - "Response"
Cohesion: 0.29
Nodes (7): Response, Id, LowStockThreshold, ProductId, ProductName, QuantityOnHand, StoreId

### Community 68 - "Persistence conventions"
Cohesion: 0.08
Nodes (11): Persistence conventions, ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+3 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.13
Nodes (6): WarehouseAddressPolicy, Setup, WarehouseAddressRefusedException, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "RequestBody"
Cohesion: 0.05
Nodes (33): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator (+25 more)

### Community 71 - "NotifyRoleOnCriticalAlertRaisedHandler"
Cohesion: 0.07
Nodes (25): Notifications, Authorization, Caching, Localization, Options and configuration, Platform building blocks, Results and errors, AlertRecipientsOptions (+17 more)

### Community 72 - "EffectKind"
Cohesion: 0.07
Nodes (25): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, CandidateKind, GatewayLikeInterface, HttpClientUser, MakerOfListedObjects (+17 more)

### Community 73 - "SetAttributes/Request.cs"
Cohesion: 0.19
Nodes (11): Products.Endpoints.Products.v1.My.SetAttributes, Request, AttributeItem, Name, Value, Body, Id, RequestBody (+3 more)

### Community 75 - "InterModuleRequestOptions"
Cohesion: 0.12
Nodes (11): Inter-module requests, InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestHandlerDefinition (+3 more)

### Community 76 - "ProductId"
Cohesion: 0.08
Nodes (11): GetProductRequest, GetProductResponse, V1ProductCreatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, ProductCreatedIntegrationEventPublishingHandler, V1ProductCreatedDomainEvent, V1ProductSkuAssignedDomainEvent, ProductId (+3 more)

### Community 77 - "IEnumerable"
Cohesion: 0.15
Nodes (5): Dependent, Holder, PersistenceModel, RowChange, RowChanges

### Community 78 - "KeycloakOptions"
Cohesion: 0.10
Nodes (21): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+13 more)

### Community 79 - "BaseDbContext"
Cohesion: 0.22
Nodes (6): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "IOptions"
Cohesion: 0.04
Nodes (47): Inventory, Projections and reconciliation, IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration (+39 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.02
Nodes (80): Products.Endpoints.Products.v1.ListImports, Products.Endpoints.Stores.v1.My.AuditLog, IAM.Endpoints.ApiKeys.v1.List, Inventory.Endpoints.WarehouseConnections.v1.My.Search, PaginationRequest, After, IncludeTotal, PageNumber (+72 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.14
Nodes (10): AuditableEntityConfiguration, JobRowConfiguration, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StockReservationConfiguration, WarehouseConnectionConfiguration, ProductConfiguration, ProductExportJobConfiguration (+2 more)

### Community 85 - "Inventory.Application.Gateway"
Cohesion: 0.14
Nodes (3): Inventory.Domain.WarehouseConnections.Errors, Inventory.Infrastructure.Gateway, Inventory.Application.Gateway

### Community 86 - "ILogger"
Cohesion: 0.04
Nodes (16): AuditLogRetentionService, DatabaseSeederOrchestrator, SeedingCompletionTracker, GlobalExceptionHandlingMiddleware, LoginCompletion, KeycloakPermissionClient, RegistrationCompletion, StockBulkAdjustJobRunner (+8 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.07
Nodes (18): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator, Name (+10 more)

### Community 89 - "KeycloakUser"
Cohesion: 0.13
Nodes (9): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, KeycloakUser, KeycloakUserPage, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot (+1 more)

### Community 90 - "Dictionary"
Cohesion: 0.13
Nodes (10): TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames, Methods (+2 more)

### Community 91 - "NotificationPayload"
Cohesion: 0.11
Nodes (10): SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage (+2 more)

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 93 - "VerifyPhoneOtpResponse"
Cohesion: 0.21
Nodes (8): OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse, VerifyPhoneOtpResponseExtensions, VerifyPhoneOtpRequestHandler

### Community 94 - "AlertRecipientsReconciliationJob"
Cohesion: 0.18
Nodes (5): ProjectionReconciliationOptions, MaxPages, PageSize, ProjectionReconciliationJob, AlertRecipientsReconciliationJob

### Community 96 - "ProductsOptions"
Cohesion: 0.10
Nodes (18): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+10 more)

### Community 98 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 99 - "Response"
Cohesion: 0.17
Nodes (11): IAM.Endpoints.Users.VersionNeutral.Get, Response, BirthDate, CreatedOn, Email, Enabled, FirstName, Id (+3 more)

### Community 101 - "JobStatus"
Cohesion: 0.21
Nodes (8): JobStatus, Failed, Queued, Running, Succeeded, Endpoint, FileReference, FileRow

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.15
Nodes (7): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, OutboxTelemetry, ProductsTelemetry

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
Cohesion: 0.05
Nodes (30): Notifications.Application.Otp, Common.Endpoints, IAM.Infrastructure.Keycloak.Representations, Common.Application.Caching, Common.Application.FeatureManagement, IAM.Endpoints.Otp, Notifications.Application.Persistence, Notifications.Infrastructure.Telemetry (+22 more)

### Community 107 - "RouteGroupBuilder"
Cohesion: 0.06
Nodes (32): LogRedactionExtensions, LogRedactionMetadata, ApiKeySecretResponse, Id, Key, Endpoint, Endpoint, Endpoint (+24 more)

### Community 108 - "SolutionReflection"
Cohesion: 0.13
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 109 - "Seeder"
Cohesion: 0.20
Nodes (4): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, Seeder

### Community 110 - "Common.Domain"
Cohesion: 0.05
Nodes (27): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Inventory.Application.StockReservations.DomainEventHandlers.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1 (+19 more)

### Community 111 - "CaptchaOptions"
Cohesion: 0.14
Nodes (14): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+6 more)

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.23
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "Setup.AddCustomSwagger"
Cohesion: 0.14
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 116 - "FullTextSearchOptions"
Cohesion: 0.20
Nodes (11): Full-Text Search, Gotchas, Non-goals, The problem, What the options control, and what they do not, FullTextSearchOptions, CultureToConfig, DefaultConfig (+3 more)

### Community 117 - "CurrentUser"
Cohesion: 0.11
Nodes (9): ApiKeyClients, CurrentUser, BackgroundUserIdAsString, IdAsString, IsAuthenticated, Principal, Roles, SessionId (+1 more)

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

### Community 123 - "Setup.MapOtpEndpoints"
Cohesion: 0.14
Nodes (10): IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Endpoint, Endpoint (+2 more)

### Community 124 - "Response"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Products.v1.AddImage, Response, Id, Url

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.19
Nodes (10): Products.Endpoints.Stores.v1.Update, Request, Body, Id, RequestBody, Address, Description, Name (+2 more)

### Community 126 - "OptionsSource"
Cohesion: 0.06
Nodes (20): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+12 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "IReadOnlyList"
Cohesion: 0.07
Nodes (18): GrantedPermission, RequestBody, ExpiresAt, Name, Scopes, GrantedPermissionSet, CsvWriter, Options (+10 more)

### Community 129 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.18
Nodes (3): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RateLimitingMiddleware

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.03
Nodes (34): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, Setup, BackgroundUserContext, UserId, Setup (+26 more)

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
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator, RequestValidator

### Community 137 - "HttpContext"
Cohesion: 0.11
Nodes (13): Rate limiting and resilience, CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator (+5 more)

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "AuditLogEntryConfiguration"
Cohesion: 0.29
Nodes (3): AuditableEntityConfiguration, AuditLogEntryConfiguration, OutboxMessageConfig

### Community 141 - "Type"
Cohesion: 0.08
Nodes (21): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant, ModuleCatalogGenerator (+13 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 145 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 146 - "Response"
Cohesion: 0.18
Nodes (11): Response, BirthDate, CreatedOn, Email, FirstName, Id, LastName, Permissions (+3 more)

### Community 147 - "IApplicationBuilder"
Cohesion: 0.08
Nodes (15): IDatabaseSeeder, Priority, RequestBodyLimitMiddleware, Setup, SecurityHeadersMiddleware, Setup, NotificationsModule, ActivitySourceNames (+7 more)

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "Common.Application.Options"
Cohesion: 0.02
Nodes (54): Common.Infrastructure.Modules, IAM.Infrastructure.Auth.ApiKeys, Common.InterModuleRequests, Notifications.Infrastructure.Devices, Notifications.Application.Push, Inventory.Endpoints, Common.Endpoints.Versioning, Host (+46 more)

### Community 151 - "WarehouseConnectionId"
Cohesion: 0.07
Nodes (23): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, V1WarehouseConnectionCredentialsReplacedDomainEvent, V1WarehouseConnectionDeactivatedDomainEvent (+15 more)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.10
Nodes (18): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional, NetGsmSmsGateway, SendMessageBody, Msg, No (+10 more)

### Community 154 - "Reserve/Request.cs"
Cohesion: 0.24
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 156 - "SecretProtectionOptionsValidator"
Cohesion: 0.33
Nodes (4): SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.20
Nodes (8): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "Keycloak realm as code"
Cohesion: 0.20
Nodes (10): API keys, Editing the realm, Identity audit trail, Keycloak realm as code, Model, Production, Realms that already exist, Secrets (+2 more)

### Community 160 - "Setup.AddAuthInfrastructure"
Cohesion: 0.13
Nodes (5): IKeycloakPermissionClient, KeycloakPermissionAuthorizationHandler, KeycloakPermissionPolicyProvider, KeycloakPermissionRequirement, Permission

### Community 161 - "Connect a store to a warehouse system"
Cohesion: 0.33
Nodes (5): Connect a store to a warehouse system, Getting started, Queued work: accept, queue, poll, Troubleshooting, Your first requests

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "RealmAuthorization"
Cohesion: 0.12
Nodes (14): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord, RealmAuthorization (+6 more)

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (51): AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, FullTextSearchOptionsValidator, HealthCheckOptionsValidator, InterModuleRequestOptionsValidator, JobHousekeepingOptionsValidator, ObjectStorageOptionsValidator (+43 more)

### Community 166 - "ReservationStatus"
Cohesion: 0.11
Nodes (14): Webhooks, ProviderStatusMap, ProviderStatusResolution, Mapped, Unrecognized, ReservationStatusTransitions, WarehouseWebhookIntake, WebhookDeliveryOutcome (+6 more)

### Community 167 - "Task"
Cohesion: 0.03
Nodes (28): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, IVariantFeatureManagerExtensions, PaginationResponse (+20 more)

### Community 169 - "AuditableEntityResponse"
Cohesion: 0.05
Nodes (36): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, PackageDimensionsResponse, Response (+28 more)

### Community 171 - "ProcessedMessage"
Cohesion: 0.14
Nodes (8): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, ProjectionUpsertExtensions, InboxStore, ModuleName, ProcessedMessageConfiguration

### Community 172 - "Product"
Cohesion: 0.05
Nodes (41): Products, V1ProductDescriptionUpdatedDomainEvent, Product, Attributes, Description, Images, Language, Name (+33 more)

### Community 174 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 175 - "FirebasePushGateway"
Cohesion: 0.12
Nodes (4): ApiKeyTokenExchanger, IPushGateway, DummyPushGateway, FirebasePushGateway

### Community 176 - "Response"
Cohesion: 0.07
Nodes (21): Inventory.Endpoints.StockReservations.v1.ReserveSeries, Inventory.Endpoints.StockReservations.v1.Reserve, Setup, Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId (+13 more)

### Community 177 - "TokenResponseRepresentation"
Cohesion: 0.17
Nodes (11): DecisionRepresentation, Result, PermissionRepresentation, ResourceName, Scopes, TokenResponseRepresentation, AccessToken, ExpiresIn (+3 more)

### Community 179 - "Endpoint.SendOtp"
Cohesion: 0.08
Nodes (9): CacheKeys, For, OtpCacheEntry, SendPhoneOtpRequest, SendPhoneOtpResponse, ICaptchaService, DummyCaptchaService, SmsMessage (+1 more)

### Community 180 - "Response"
Cohesion: 0.20
Nodes (9): PackageDimensionsResponse, Response, Attributes, Description, Name, PackageDimensions, Price, Quantity (+1 more)

### Community 181 - "RabbitMqOptions"
Cohesion: 0.17
Nodes (12): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+4 more)

### Community 182 - "ProductSummariesReconciliationJob"
Cohesion: 0.17
Nodes (7): GetProductsPageRequest, GetProductsPageResponse, ProductPageItem, ProductSummariesReconciliationCursor, ProductSummariesReconciliationJob, ProductSummariesReconciliationJobRegistrar, GetProductsPageRequestHandler

### Community 183 - "JobRow"
Cohesion: 0.09
Nodes (13): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+5 more)

### Community 184 - "Request"
Cohesion: 0.22
Nodes (8): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken, RequestValidator

### Community 185 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 186 - "IssueVerificationTokenRequestHandler"
Cohesion: 0.43
Nodes (3): IssueVerificationTokenRequest, IssueVerificationTokenResponse, IssueVerificationTokenRequestHandler

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.13
Nodes (12): StockBulkAdjustRowError, AdjustmentRow, RowParser, BatchSummary, RowOutcome, Adjusted, Rejected, RowResult (+4 more)

### Community 189 - "ProviderStatusSnapshot"
Cohesion: 0.29
Nodes (7): ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 190 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 191 - "ReserveSeries/Request.cs"
Cohesion: 0.43
Nodes (4): Request, Body, RequestBodyValidator, RequestValidator

### Community 192 - "Request"
Cohesion: 0.29
Nodes (6): Request, ApiCredential, BaseUrl, Provider, StoreId, RequestValidator

### Community 193 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 195 - "Attribute"
Cohesion: 0.16
Nodes (8): Common.Domain.DataProtection, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute

### Community 196 - "Setup.MapStoresEndpoints"
Cohesion: 0.05
Nodes (26): Products.Endpoints.Stores.v1.Create, Products.Endpoints.Stores.v1.My.AddProduct, Products.Endpoints.Stores.v1.My.Create, Products.Endpoints.Stores.v1.AddProduct, Endpoint, Response, Id, Endpoint (+18 more)

### Community 197 - "Request"
Cohesion: 0.33
Nodes (6): Request, Body, Id, RequestBody, Quantity, Reason

### Community 198 - "KeyedResiliencePipelines"
Cohesion: 0.05
Nodes (27): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+19 more)

### Community 199 - "Pagination and search"
Cohesion: 0.42
Nodes (3): Pagination and search, LikePattern, TrigramIndexExtensions

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.09
Nodes (9): CachedCaptchaService, NoCaptchaService, ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score (+1 more)

### Community 212 - "ModulesOptions.cs"
Cohesion: 0.50
Nodes (3): ModulesOptions, EnabledModules, ModulesOptionsValidator

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 214 - "AuditLogOptions"
Cohesion: 0.29
Nodes (6): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator

### Community 215 - "Response"
Cohesion: 0.20
Nodes (9): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent, LastAccessAt (+1 more)

### Community 216 - "SecurityHeadersOptions.cs"
Cohesion: 0.50
Nodes (3): SecurityHeadersOptions, Headers, SecurityHeadersOptionsValidator

### Community 218 - "IResxLocalizer"
Cohesion: 0.04
Nodes (43): Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, CommonValidations, Request, CaptchaToken, PhoneNumber (+35 more)

### Community 219 - "Request"
Cohesion: 0.10
Nodes (15): Request, ClientRequestId, File, Reason, RequestValidator, Request, File, Id (+7 more)

### Community 221 - "ReleaseReconcileOutcome"
Cohesion: 0.25
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 222 - "ProductTemplateId"
Cohesion: 0.07
Nodes (25): Products.Endpoints.ProductTemplates.v1.Create, ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId (+17 more)

### Community 223 - "Observed"
Cohesion: 0.15
Nodes (10): EffectAudit, Observed, Calls, DomainEvents, ErrorKeys, IntegrationEvents, Rows, ObservedRow (+2 more)

### Community 224 - "BackgroundJobsModule.AddServices"
Cohesion: 0.13
Nodes (3): JobMetricsFilter, RecurringJobDue, SkipOverlappingRecurringJobFilter

### Community 225 - "BulkImportOptions"
Cohesion: 0.50
Nodes (4): BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize

### Community 226 - "Request"
Cohesion: 0.50
Nodes (4): Request, From, StoreId, To

### Community 227 - "FeatureFlags"
Cohesion: 0.29
Nodes (6): Feature flags, FeatureFlags, Checkout, IAM, Notifications, Products

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "InterModuleRequestHandler"
Cohesion: 0.13
Nodes (9): IInterModuleRequestHandler, InterModuleRequestHandler, GetStockLevelRequest, GetStockLevelResponse, DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, GetStockLevelRequestHandler (+1 more)

### Community 230 - "Key decisions"
Cohesion: 0.17
Nodes (11): 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids, 8. Which entities get which layers (+3 more)

### Community 231 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 232 - "RouteParameters"
Cohesion: 0.50
Nodes (3): RouteParameters, ConnectionId, RouteParametersValidator

### Community 233 - "Approve/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "IInterModuleRequestClient"
Cohesion: 0.05
Nodes (27): IInterModuleRequest, DeprovisionUserRequest, DeprovisionUserResponse, BindDeviceSessionRequest, BindDeviceSessionResponse, DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse, VerifyEmailOtpRequest (+19 more)

### Community 235 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 236 - "Request"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg (+3 more)

### Community 237 - "ObjectStorageRetryMode"
Cohesion: 0.67
Nodes (3): ObjectStorageRetryMode, Adaptive, Standard

### Community 238 - "IAM.Application.Captcha.Services"
Cohesion: 0.29
Nodes (4): IAM.Domain.Captcha, IAM.Infrastructure.Captcha.Services, IAM.Application.Captcha.Services, IAM.Infrastructure.Captcha

### Community 241 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 242 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 243 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 245 - "SyntaxNode"
Cohesion: 0.12
Nodes (4): ConditionText, PathCondition, PathConditions, SourceComments

### Community 250 - "SendEmailOtpRequestHandler.HandleAsync"
Cohesion: 0.17
Nodes (8): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled, SendEmailOtpRequest, SendEmailOtpResponse, SendEmailOtpRequestHandler

### Community 251 - "TimeProvider"
Cohesion: 0.08
Nodes (25): BackgroundJobs, Job rows, IBackgroundUserContext, UserId, IIntegrationEventOutbox, JobHousekeepingJob, JobHousekeepingOptions, PageSize (+17 more)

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

### Community 264 - "StockBulkAdjustJob"
Cohesion: 0.17
Nodes (12): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+4 more)

### Community 266 - "Request"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 269 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.04
Nodes (42): RouteHandlerBuilderExtensions, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Setup (+34 more)

### Community 270 - "PaginationQueryableExtensions"
Cohesion: 0.08
Nodes (11): PaginationCursor, Payload, TaggedValue, PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item (+3 more)

### Community 273 - "Response"
Cohesion: 0.33
Nodes (5): Inventory.Endpoints.StockLevels.v1.DailyTotals, Response, CommittedReservations, CommittedUnits, Day

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 277 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 280 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 283 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 285 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 286 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 288 - "ProvisionUserRequestHandler"
Cohesion: 0.12
Nodes (12): Secret protection, SecretGenerator, SecretProtector, ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered (+4 more)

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

### Community 311 - "OutboxModule"
Cohesion: 0.14
Nodes (8): AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard, OutboxModule, ActivitySourceNames, MeterNames, Name, StartupPriority

### Community 316 - "Common.Domain.StronglyTypedIds"
Cohesion: 0.03
Nodes (27): Products.Endpoints.Stores.v1.GetApplication, Common.Domain.StronglyTypedIds, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Products.Endpoints.Products.v1.My.Get, Common.Application.Persistence.Projections (+19 more)

### Community 323 - "fluentvalidation"
Cohesion: 0.05
Nodes (40): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Inventory.Endpoints.StockReservations.v1.Commit, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Inventory.Endpoints.StockLevels.v1.Receive (+32 more)

## Knowledge Gaps
- **1396 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1391 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2098 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **77 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ApplicationUserId` connect `ApplicationUserId` to `StockLevel`, `IServiceCollection`, `IntegrationEvent`, `IPrivateObjectStore`, `Response`, `Response`, `IInterModuleRequestClient`, `JsonSerializerOptions`, `DeviceRegistration`, `DomainEvent`, `StoreAccessReconciliationJob`, `Error`, `ProvisionUserRequestHandler`, `IDbContext`, `Response`, `Task`, `ApiKeyResponse`, `AuditableEntityResponse`, `IInventoryDbContext`, `Product`, `AuditableEntity`, `JobRow`, `KeycloakAdminClient.GetUserSessionsAsync`, `Response`, `system_text_json_serialization`, `InventoryDbContext`, `Response`, `DomainEventHandlerBase`, `Setup.MapStoresEndpoints`, `NotifyRoleOnCriticalAlertRaisedHandler`, `IOptions`, `PaginationRequest`, `EntityTypeBuilder`, `ILogger`, `KeycloakUser`, `NotificationPayload`, `Response`, `InterModuleRequestHandler`, `IInterModuleRequestClient`, `Seeder`, `CurrentUser`, `TimeProvider`?**
  _High betweenness centrality (0.053) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1396 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevel` be split into smaller, more focused modules?**
  _Cohesion score 0.07862903225806452 - nodes in this community are weakly interconnected._
- **Why does `Common.Application.Options` connect `Common.Application.Options` to `microsoft_extensions_logging`, `IServiceCollection`, `DatabaseOptions.cs`, `PushOptions`, `system_diagnostics`, `HttpContext`, `Common.Domain.ResultMonad`, `OutboxOptions.cs`, `ReverseProxyOptions`, `WebhookCallback/Endpoint.cs`, `Baseline`, `SecretProtectionOptionsValidator`, `EntryPoints.Of`, `Host.Swagger`, `CustomValidator`, `microsoft_entityframeworkcore`, `Common.Domain.StronglyTypedIds`, `EmailOptions`, `fluentvalidation`, `Attribute`, `ModulesOptions.cs`, `CorsOptions`, `AuditLogOptions`, `Inventory.Application.Gateway`, `SecurityHeadersOptions.cs`, `IResxLocalizer`, `Common.InterModuleRequests.Contracts`, `IAM.Application.Captcha.Services`, `DevicesOptions`, `Setup.MapOtpEndpoints`?**
  _High betweenness centrality (0.049) - this node is a cross-community bridge._
- **Should `StockReservation` be split into smaller, more focused modules?**
  _Cohesion score 0.041403508771929824 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `StockReservation`, `IReadOnlyCollection`, `IPrivateObjectStore`, `ProductAttribute`, `ProductImage`, `BrevoEmailGateway`, `IInterModuleRequestClient`, `WarehouseConnectionId`, `DomainEvent`, `NetGsmSmsGateway`, `ProductImportJobRunner.ReadSlice`, `Error`, `SmsOtpDispatchOutcome`, `ReservationStatus`, `Task`, `Refusals.Note`, `IInventoryDbContext`, `Product`, `Endpoint.SendOtp`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `ApplicationUserId`, `ProductImportJobRunner.SaveBatchAsync`, `DomainEventHandlerBase`, `Persistence conventions`, `ReCaptchaService`, `ProductId`, `ConstraintViolationExtensions.SaveChangesDetectingConflictAsync`, `NotificationPayload`, `Request`, `VerifyPhoneOtpResponse`, `ProductTemplateId`, `InterModuleRequestHandler`, `JobStatus`, `IInterModuleRequestClient`, `Common.Domain`, `GrantedPermissionReader`, `SendEmailOtpRequestHandler.HandleAsync`?**
  _High betweenness centrality (0.042) - this node is a cross-community bridge._
- **Should `microsoft_extensions_logging` be split into smaller, more focused modules?**
  _Cohesion score 0.04758096761295482 - nodes in this community are weakly interconnected._