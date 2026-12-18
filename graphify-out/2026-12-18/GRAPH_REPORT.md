# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-18)

## Corpus Check
- 984 files · ~202,569 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7686 nodes · 23328 edges · 324 communities (242 shown, 82 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 1845 edges (avg confidence: 0.81)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `458b6e95`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevel
- StockReservationId
- microsoft_extensions_logging
- IReadOnlyList
- BaseDbContext
- JsonApiWarehouseGateway
- system_diagnostics
- IPrivateObjectStore
- Response
- Result
- Common.Domain.ResultMonad
- Evaluator
- ProductImage
- IServiceProvider
- KeycloakAdminClient.SendAsync
- AuditableEntity
- Endpoint.SearchAsync
- ValueTask
- Common.Domain.StronglyTypedIds
- ApplicationUserId
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- DomainEvent
- IOptions
- ResiliencyOptions
- Baseline
- HashSet
- ProductsOptions
- BoundedRequestCaptureStream
- EntryPoints.Of
- Task
- Response
- Response
- IDbContext
- BackgroundJobsOptions
- AdminRepresentations.cs
- microsoft_entityframeworkcore
- ApiKeyResponse
- SmsOptions
- StockBulkAdjustJobRunner
- Tracer
- DefaultIdType
- IReadOnlyList
- OutboxOptions
- WarehouseHttpGateway
- Outbox Misuse Check
- BrevoEmailGateway
- ProgramIndex
- host
- CurrentUser
- IamModule.MapEndpoints
- Setup.AddKeycloakInfrastructure
- KeyedResiliencePipelines
- OtpOptions
- KeycloakAdminClient.GetUserSessionsAsync
- Cross-Module Reference Violation
- Request
- RowResult
- KeycloakAdminClient
- InventoryDbContext
- Unreachable
- IIntegrationEventOutbox
- PolicyEvaluation
- ValidationContextExtensions.IsProduction
- BehaviorTracer.Analysis
- Result
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- Request
- PaginationResponse
- EffectKind
- SetAttributes/Request.cs
- AsNoTracking Coverage Check
- ProductsCacheKeys
- ProductId
- IEnumerable
- KeycloakOptions
- BaseDbContext
- PushStockToWarehouseHandler
- Request
- DefaultIdType
- PaginationRequest
- EntityTypeBuilder
- Common.Application.Storage
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- AlertRecipientsReconciliationJob.FetchPageAsync
- Dictionary
- NotificationPayload
- Products/v1/Update/Request.cs
- Setup.AddNotificationsSignalR
- AlertRecipientsReconciliationJob
- JwtBearerConfigureOptions
- ProductExportJobRunner
- KeycloakPermissionRequirement
- Store.RemoveProduct
- Response
- Response
- JobStatus
- NotificationsTelemetry
- Newness
- Endpoint.EndpointsByScope
- Response
- Common.InterModuleRequests.Contracts
- LogRedactionExtensions.RedactRequestBodyInLogs
- RecordFile
- Seeder
- Common.Domain
- CaptchaOptions
- AuthorizationOperationFilter.Apply
- OpenApiOptions
- IlScanner
- GrantedPermissionReader
- FullTextSearchOptions
- ObservabilityOptions
- Setup.AddCustomSwagger
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- Dictionary
- GeneratedRegex
- Stores/v1/Update/Request.cs
- OptionsSource
- WebhookDelivery
- Observed
- RateLimitingMiddleware.WriteTooManyRequestsToResponse
- docker-compose.yml (Base Stack)
- IServiceCollection
- ObjectStorageOptions
- NonEffectList
- PushOptions
- RequestBody
- HttpContext
- services
- mm.postgres
- Host.Swagger
- Type
- mm.rabbitmq
- Program.cs
- RouteHandlerBuilderExtensions.TransformResultToNoContentResponse
- Response
- ConfigureSwaggerOptions
- IApplicationBuilder
- ChunkEncodingFreeS3Client
- JsonSerializerOptions
- Common.Infrastructure.Extensions
- WarehouseConnectionId
- DatabaseSeederOrchestrator
- NetGsmSmsGateway
- Reserve/Request.cs
- Setup.AddModuleDbContext
- Your first requests
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- Keycloak realm as code
- Setup.AddAuthInfrastructure
- FixedWindow
- V1WarehouseConnectionCreatedDomainEvent
- SmsOtpDispatchOutcome
- Request
- CustomValidator
- DateTimeOffset
- Task
- IntegrationEventConverter
- Uri
- Notifications.Application/IAssemblyReference.cs
- SourceComments.Render
- StoreId
- PaginationCursor
- RequestBody
- Request
- RouteGroupBuilder
- FirebasePushGateway
- FlagsEnumDocumentFilter.CombinedValue
- OutboxOptions.cs
- SheetRow
- RabbitMqOptions
- ResolveReadOnly/Request.cs
- ProductImportJob
- Request
- ReleaseReconcileOutcome
- Response
- StockBulkAdjustJob
- DisableChunkEncodingHandler
- NotificationGroupName
- ReserveSeries/Request.cs
- FeatureFlags
- Request
- Response
- ProjectionReconciliationOptions
- Attribute
- Response
- EmailOtpDispatchOutcome
- KeyedResiliencePipelines
- JsonbListExtensions.HasJsonbList
- Setup
- KeycloakScopes
- ReCaptchaService
- WarehouseAddressRefusedException
- ProductImportJobRunner
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- BulkImportOptions
- Endpoint.EndpointsByScope
- ModulesOptions.cs
- CorsOptions
- AuditLogOptions
- Response
- SecurityHeadersOptions.cs
- SearchLanguageResolver
- IResxLocalizer
- Request
- DatabaseOptions.cs
- OtpVerificationOutcome
- ProductTemplateId
- RowOutcome
- Response
- Refusals.Note
- Endpoint.MapEndpoint
- SecretProtector
- SendForEmail/Request.cs
- InterModuleRequestHandler
- Key decisions
- ProjectionUpsertOutcome
- HealthCheckOptions
- Approve/Request.cs
- IKeycloakAdminClient
- ApiKeySecretResponse
- Request
- ObjectStorageRetryMode
- Error
- Endpoint.MapEndpoint
- Endpoint.MapEndpoint
- DevicesOptions
- Response
- Request
- CachingOptions.cs
- SyntaxNode
- Request
- Request
- IAM.Domain
- StronglyTypedIdBinder.cs
- SendEmailOtpRequestHandler.HandleAsync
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
- Endpoint.MapEndpoint
- StockLevelErrors.cs
- Inventory.Application/IAssemblyReference.cs
- Products/v1/My/Update/Request.cs
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- Response
- PaginationQueryableExtensions
- Inventory.Endpoints
- IResult
- ICoalescableIntegrationEvent
- ReverseProxyOptions
- Request
- DeviceSessionConstants.cs
- Request
- StockReservations/Constants.cs
- ProductTemplates/Constants.cs
- WarehouseOutcomeUnknownException
- Response
- FormulaGuard
- Request
- Request
- Response
- Request
- Response
- Request
- Request
- Request
- Request
- Request
- Request
- Request
- Request
- Request
- system_text
- ReadOnlySpan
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
- `Queued work: accept, queue, poll` --references--> `ObjectStorageOptions`  [INFERRED]
  docs/getting-started.md → src/Common/Common.Application/Options/ObjectStorageOptions.cs
- `Troubleshooting` --references--> `SecretProtectionOptions`  [INFERRED]
  docs/getting-started.md → src/Common/Common.Application/Options/SecretProtectionOptions.cs
- `5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor` --references--> `FullTextSearchOptions`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Application/Options/FullTextSearchOptions.cs
- `Gotchas` --references--> `FullTextSearchOptions`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Application/Options/FullTextSearchOptions.cs
- `Full-Text Search` --references--> `ApplySearchLanguageInterceptor`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Infrastructure/Persistence/Auditing/ApplySearchLanguageInterceptor.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Local Infrastructure Stack** — docker_compose_postgres, docker_compose_rabbitmq, docker_compose_redis, docker_compose_aspire_dashboard [EXTRACTED 1.00]

## Communities (324 total, 82 thin omitted)

### Community 0 - "StockLevel"
Cohesion: 0.08
Nodes (26): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+18 more)

### Community 1 - "StockReservationId"
Cohesion: 0.03
Nodes (56): V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent, ProviderStatusSnapshot, Active, Committed, Expired (+48 more)

### Community 2 - "microsoft_extensions_logging"
Cohesion: 0.04
Nodes (50): Inventory.Domain.WebhookDeliveries, Inventory.Application.WarehouseConnections, Inventory.Infrastructure.IntegrationEventHandlers, Common.Application.Persistence.Inbox, Inventory.Infrastructure.InterModuleRequestHandlers, Inventory.Application.Persistence, Inventory.Domain.StockCounters, Inventory.Application.ProductSummaries (+42 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.06
Nodes (27): ConditionText, Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, ScheduledJobDiscovery, Run, Effects (+19 more)

### Community 5 - "BaseDbContext"
Cohesion: 0.10
Nodes (10): ProjectionUpsertExtensions, EventDispatcher, IntegrationEventOutbox, HasPending, BaseDbContext, AuditLog, OutboxSaveHelper, NotificationsDbContext (+2 more)

### Community 6 - "JsonApiWarehouseGateway"
Cohesion: 0.13
Nodes (10): Connect a store to a warehouse system, FormApiWarehouseGateway, HoldEnvelope, HoldResult, JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody (+2 more)

### Community 7 - "system_diagnostics"
Cohesion: 0.05
Nodes (8): IAM.Infrastructure.Auth.ApiKeys, BackgroundJobs.Telemetry, Products.Endpoints.Products.v1.Import, BackgroundJobs, IAM.Infrastructure.Auth, Inventory.Endpoints.StockLevels.v1.BulkAdjust, LoginMethods, SessionRevokedReasons

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.05
Nodes (14): IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore, S3PrivateObjectStore (+6 more)

### Community 9 - "Response"
Cohesion: 0.20
Nodes (9): PackageDimensionsResponse, Response, Attributes, Description, Name, PackageDimensions, Price, Quantity (+1 more)

### Community 10 - "Result"
Cohesion: 0.04
Nodes (18): FeatureFlagResultExtensions, Result, Error, IsFailure, Success, SyncExtensions, ResultTelemetryExtensions, IKeycloakApiKeyStore (+10 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.05
Nodes (47): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Endpoints.StockLevels.v1.Search, Products.Infrastructure.Persistence, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Products.Infrastructure.InterModuleRequestHandlers, Common.Application.Search (+39 more)

### Community 12 - "Evaluator"
Cohesion: 0.10
Nodes (13): Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice, ChoiceValue (+5 more)

### Community 13 - "ProductImage"
Cohesion: 0.07
Nodes (15): StronglyTypedIdHelper, V1ProductImageRemovedDomainEventHandlers, RemovedImageObjectOrphanedIntegrationEventPublishingHandler, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage, ContentType, ObjectKey (+7 more)

### Community 14 - "IServiceProvider"
Cohesion: 0.05
Nodes (13): ResultToAcceptedResponseTransformer, AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard, RecurringJobDue, RecurringJobDueGauge, StockJobsHousekeepingRegistrar, StockReleaseReconcileSweepJobRegistrar (+5 more)

### Community 15 - "KeycloakAdminClient.SendAsync"
Cohesion: 0.08
Nodes (16): KeycloakUser, KeycloakUserPage, KeycloakUserSession, UpdateKeycloakUser, KeycloakPaths, UserRepresentation, Attributes, CreatedTimestamp (+8 more)

### Community 16 - "AuditableEntity"
Cohesion: 0.10
Nodes (18): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version (+10 more)

### Community 17 - "Endpoint.SearchAsync"
Cohesion: 0.24
Nodes (8): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, Endpoint, Request, ProductName, PageResponse, SearchProductsByTermRequestHandler

### Community 18 - "ValueTask"
Cohesion: 0.09
Nodes (7): Common.Application.EndpointFilters, ProblemResponse, ResultToCreatedResponseTransformer, ResultToResponseTransformer, ResultToResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter

### Community 19 - "Common.Domain.StronglyTypedIds"
Cohesion: 0.03
Nodes (31): Products.Endpoints.Stores.v1.GetApplication, Common.InterModuleRequests, Inventory.Domain.WarehouseConnections.Errors, Common.Domain.StronglyTypedIds, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors (+23 more)

### Community 20 - "ApplicationUserId"
Cohesion: 0.05
Nodes (20): CollectionExtensions, ApplicationUserId, IsEmpty, Value, GetUsersRequest, GetUsersResponse, UserSummary, Endpoint (+12 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.09
Nodes (7): RequestResponseBodyLoggingMiddleware, BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.05
Nodes (47): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+39 more)

### Community 24 - "DomainEvent"
Cohesion: 0.07
Nodes (25): V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent, V1StockLowThresholdRecoveredDomainEvent, V1StockQuantityChangedDomainEvent, MovementTypeSnapshot, Adjusted, Received (+17 more)

### Community 25 - "IOptions"
Cohesion: 0.03
Nodes (65): Inventory.Endpoints.StockLevels.v1.DailyTotals, JobHousekeepingJob, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId (+57 more)

### Community 26 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 27 - "Baseline"
Cohesion: 0.08
Nodes (19): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, AuditResult, AuditRun, Findings, Baseline (+11 more)

### Community 28 - "HashSet"
Cohesion: 0.16
Nodes (9): GrantedPermission, PermissionRepresentation, ResourceName, Scopes, PathRule, RuleSubject, ChildPrefix, Each (+1 more)

### Community 29 - "ProductsOptions"
Cohesion: 0.07
Nodes (26): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+18 more)

### Community 30 - "BoundedRequestCaptureStream"
Cohesion: 0.12
Nodes (6): BoundedRequestCaptureStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 31 - "EntryPoints.Of"
Cohesion: 0.12
Nodes (10): AuditInput, EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint, Card, CardEffect, CardRoute (+2 more)

### Community 32 - "Task"
Cohesion: 0.04
Nodes (8): IBackgroundJobs, IRecurringBackgroundJobs, OtpCacheEntry, IVariantFeatureManagerExtensions, AsyncExtensions, BackgroundJobsService, RecurringBackgroundJobsService, ProductsSearchCacheExtensions

### Community 33 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 34 - "Response"
Cohesion: 0.04
Nodes (58): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, StoreStatus, Active (+50 more)

### Community 35 - "IDbContext"
Cohesion: 0.11
Nodes (11): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, INotificationsDbContext (+3 more)

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.07
Nodes (21): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, RequestLoggingOptions, ExcludedPathPrefixes (+13 more)

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.10
Nodes (19): CredentialRepresentation, Temporary, Type, Value, ErrorRepresentation, Error, ErrorDescription, ErrorMessage (+11 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.06
Nodes (19): Common.Infrastructure.Persistence.Inbox, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence.Seeding, Common.Application.Persistence, Common.Infrastructure.Persistence.Outbox, Inventory.Infrastructure.Persistence.EntityConfigurations, Notifications.Application.Persistence, Notifications.Domain.Devices (+11 more)

### Community 39 - "ApiKeyResponse"
Cohesion: 0.11
Nodes (16): ApiKeyScope, KeycloakApiKey, ApiKeyMode, Platform, User, ApiKeyResponse, ActsForUserId, CreatedAt (+8 more)

### Community 40 - "SmsOptions"
Cohesion: 0.10
Nodes (21): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+13 more)

### Community 41 - "StockBulkAdjustJobRunner"
Cohesion: 0.21
Nodes (5): StockBulkAdjustRequestedIntegrationEvent, StockBulkAdjustJobId, RunStockBulkAdjustJobHandler, StockBulkAdjustJobRunner, Slice

### Community 42 - "Tracer"
Cohesion: 0.12
Nodes (3): Subject, Tracer, Scope

### Community 43 - "DefaultIdType"
Cohesion: 0.05
Nodes (20): StockPushDueIntegrationEvent, CoalesceKey, IWarehouseGateway, IWarehouseGatewayFactory, WarehouseStockQuantity, WarehouseConnectionId, Endpoint, RouteParameters (+12 more)

### Community 44 - "IReadOnlyList"
Cohesion: 0.10
Nodes (17): RequestBody, ExpiresAt, Name, Scopes, Options, ApiOperation, Route, ApiOperations (+9 more)

### Community 45 - "OutboxOptions"
Cohesion: 0.03
Nodes (49): OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes, MaxBackoffSeconds (+41 more)

### Community 48 - "BrevoEmailGateway"
Cohesion: 0.05
Nodes (37): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+29 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.10
Nodes (10): ErrorKeys, HandlerEntry, Implementation, MethodBody, ProgramIndex, AllHandlers, Bodies, Errors (+2 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "CurrentUser"
Cohesion: 0.10
Nodes (14): ApiKeyClients, IBackgroundUserContext, UserId, BackgroundUserContext, UserId, CurrentUser, BackgroundUserIdAsString, Id (+6 more)

### Community 52 - "IamModule.MapEndpoints"
Cohesion: 0.15
Nodes (5): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, Response, ClientKey, Setup, Endpoint

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.22
Nodes (5): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration

### Community 55 - "OtpOptions"
Cohesion: 0.08
Nodes (18): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+10 more)

### Community 56 - "KeycloakAdminClient.GetUserSessionsAsync"
Cohesion: 0.25
Nodes (5): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler, DeviceRegistryReconciliationService

### Community 58 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 59 - "RowResult"
Cohesion: 0.25
Nodes (7): ProductImportRowError, BatchSummary, RowResult, Created, Unchanged, Updated, ProductRow

### Community 60 - "KeycloakAdminClient"
Cohesion: 0.08
Nodes (21): CreatedKeycloakApiKey, KeycloakApiKeyPage, ApiKeyFormat, KeycloakAdminClient, ClientRepresentation, Attributes, ClientId, Enabled (+13 more)

### Community 61 - "InventoryDbContext"
Cohesion: 0.06
Nodes (31): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+23 more)

### Community 62 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 63 - "IIntegrationEventOutbox"
Cohesion: 0.04
Nodes (33): Inventory.Application.StockReservations.DomainEventHandlers.v1, DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, IIntegrationEventOutbox, StoreAccessChangedIntegrationEvent, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers (+25 more)

### Community 64 - "PolicyEvaluation"
Cohesion: 0.08
Nodes (22): ReferenceGenerators.Authorization, AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name, Holders (+14 more)

### Community 65 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.06
Nodes (21): CaptchaOptionsValidator, EmailOptionsValidator, EmailTemplate, HtmlBody, Subject, TextBody, EmailTemplatesOptions, Otp (+13 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.10
Nodes (13): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ProjectCompilation, LoadedProgram, WorkspaceLoader, EachItem (+5 more)

### Community 67 - "Result"
Cohesion: 0.17
Nodes (4): Result, Error, IsFailure, Value

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.29
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 71 - "PaginationResponse"
Cohesion: 0.09
Nodes (20): PaginationResponse, HasNext, HasPrevious, HasTotal, NextPageNumber, PreviousPageNumber, TotalPages, Endpoint (+12 more)

### Community 72 - "EffectKind"
Cohesion: 0.07
Nodes (25): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, CandidateKind, GatewayLikeInterface, HttpClientUser, MakerOfListedObjects (+17 more)

### Community 73 - "SetAttributes/Request.cs"
Cohesion: 0.19
Nodes (11): Products.Endpoints.Products.v1.My.SetAttributes, Request, AttributeItem, Name, Value, Body, Id, RequestBody (+3 more)

### Community 76 - "ProductId"
Cohesion: 0.05
Nodes (29): GetProductRequest, GetProductResponse, V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, V1ProductDescriptionUpdatedDomainEvent, V1ProductNameUpdatedDomainEvent, V1ProductPriceDecreasedDomainEvent (+21 more)

### Community 77 - "IEnumerable"
Cohesion: 0.17
Nodes (5): Dependent, Holder, PersistenceModel, RowChange, RowChanges

### Community 78 - "KeycloakOptions"
Cohesion: 0.10
Nodes (21): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+13 more)

### Community 79 - "BaseDbContext"
Cohesion: 0.17
Nodes (7): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, AuditLogEntryConfiguration

### Community 80 - "PushStockToWarehouseHandler"
Cohesion: 0.08
Nodes (15): ConcurrencyConfiguratorExtensions, InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestHandlerDefinition (+7 more)

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "DefaultIdType"
Cohesion: 0.04
Nodes (51): IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration, MemoryCacheSizeLimit (+43 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.03
Nodes (79): Products.Endpoints.Products.v1.ListImports, Inventory.Endpoints.StockReservations.v1.My.Search, Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.WarehouseConnections.v1.Search, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, PaginationRequest, After, IncludeTotal (+71 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.11
Nodes (13): AuditableEntityConfiguration, JobRowConfiguration, TrigramIndexExtensions, ProcessedMessageConfiguration, StronglyTypedIdValueConverter, ProductSummaryConfiguration, StockBulkAdjustJobConfiguration, StockLevelConfiguration (+5 more)

### Community 85 - "Common.Application.Storage"
Cohesion: 0.20
Nodes (3): Common.Infrastructure.Storage, Common.Infrastructure.Resiliency, Common.Application.Storage

### Community 86 - "ILogger"
Cohesion: 0.04
Nodes (17): ActorNames, AuditLogRetentionJobRegistrar, AuditLogRetentionService, GlobalExceptionHandlingMiddleware, LoginCompletion, KeycloakPermissionClient, RegistrationCompletion, ProductSummariesReconciliationJobRegistrar (+9 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.06
Nodes (24): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, AuthorizationMatrixGenerator, Name, BusinessGlossary, GlossaryEntry (+16 more)

### Community 89 - "AlertRecipientsReconciliationJob.FetchPageAsync"
Cohesion: 0.18
Nodes (7): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, AlertRecipientsCursor

### Community 90 - "Dictionary"
Cohesion: 0.12
Nodes (11): StaleScenarioAudit, TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames (+3 more)

### Community 91 - "NotificationPayload"
Cohesion: 0.16
Nodes (9): SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, INotificationDispatcher, INotificationsClient, NotificationPayload, SignalRNotificationDispatcher (+1 more)

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 93 - "Setup.AddNotificationsSignalR"
Cohesion: 0.13
Nodes (5): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup, Setup, SubjectUserIdProvider

### Community 94 - "AlertRecipientsReconciliationJob"
Cohesion: 0.11
Nodes (9): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, ProjectionReconciliationJob, AlertRecipientsReconcileJobRegistrar (+1 more)

### Community 95 - "JwtBearerConfigureOptions"
Cohesion: 0.17
Nodes (3): ProblemDetailsServiceExtensions, ApiKeyBearer, JwtBearerConfigureOptions

### Community 96 - "ProductExportJobRunner"
Cohesion: 0.26
Nodes (4): ProductExportJobId, ProductExportJobRunner, ExportPageRequest, ExportRow

### Community 97 - "KeycloakPermissionRequirement"
Cohesion: 0.24
Nodes (3): KeycloakPermission, KeycloakPermissionRequirement, Permission

### Community 98 - "Store.RemoveProduct"
Cohesion: 0.16
Nodes (8): V1ProductAddedToStoreDomainEvent, ProductSnapshot, V1ProductAddedToStoreDomainEventExtensions, V1ProductImagesRemovedWithProductDomainEvent, V1ProductRemovedFromStoreDomainEvent, ProductSnapshot, V1ProductRemovedFromStoreDomainEventExtensions, V1StoreEmptiedDomainEvent

### Community 99 - "Response"
Cohesion: 0.18
Nodes (10): PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions, Price (+2 more)

### Community 100 - "Response"
Cohesion: 0.06
Nodes (35): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email (+27 more)

### Community 101 - "JobStatus"
Cohesion: 0.21
Nodes (9): JobStatus, Failed, Queued, Running, Succeeded, Endpoint, FileDownload, FileReference (+1 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.10
Nodes (8): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, NotificationsTelemetry, OutboxTelemetry, ProductsTelemetry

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
Nodes (27): Common.Endpoints, IAM.Infrastructure.Keycloak.Representations, Common.Application.FeatureManagement, IAM.Endpoints.Otp, IAM.Domain.Captcha, Common.InterModuleRequests.IAM, Common.InterModuleRequests.Contracts, IAM.Infrastructure.Captcha.Services (+19 more)

### Community 107 - "LogRedactionExtensions.RedactRequestBodyInLogs"
Cohesion: 0.05
Nodes (32): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, LogRedactionExtensions, LogRedactionMetadata, IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme (+24 more)

### Community 108 - "RecordFile"
Cohesion: 0.18
Nodes (8): EntryPointAudit, EntryPointCoverage, ModuleCount, Unrecorded, RecordedScenario, RecordFile, RecordFiles, Document

### Community 109 - "Seeder"
Cohesion: 0.16
Nodes (4): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, Seeder

### Community 110 - "Common.Domain"
Cohesion: 0.09
Nodes (8): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1, Common.Domain

### Community 111 - "CaptchaOptions"
Cohesion: 0.14
Nodes (14): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+6 more)

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.29
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "OpenApiOptions"
Cohesion: 0.25
Nodes (8): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title

### Community 114 - "IlScanner"
Cohesion: 0.18
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 115 - "GrantedPermissionReader"
Cohesion: 0.14
Nodes (6): CacheKeys, For, IKeycloakPermissionClient, GrantedPermissionReader, GrantedPermissionSet, KeycloakPermissionAuthorizationHandler

### Community 116 - "FullTextSearchOptions"
Cohesion: 0.20
Nodes (11): Full-Text Search, Gotchas, Non-goals, The problem, What the options control, and what they do not, FullTextSearchOptions, CultureToConfig, DefaultConfig (+3 more)

### Community 117 - "ObservabilityOptions"
Cohesion: 0.07
Nodes (18): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+10 more)

### Community 118 - "Setup.AddCustomSwagger"
Cohesion: 0.26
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

### Community 123 - "Dictionary"
Cohesion: 0.12
Nodes (12): RoleSummaryRepresentation, ClientRole, Composite, Name, ProtocolMapperRepresentation, Config, Id, Name (+4 more)

### Community 124 - "GeneratedRegex"
Cohesion: 0.18
Nodes (3): SecretSettingNames, SecretNames, EntryNames

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.19
Nodes (10): Products.Endpoints.Stores.v1.Update, Request, Body, Id, RequestBody, Address, Description, Name (+2 more)

### Community 126 - "OptionsSource"
Cohesion: 0.08
Nodes (13): ConfigurationFiles, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry, SectionEntry, SettingEntry (+5 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "Observed"
Cohesion: 0.16
Nodes (9): EffectAudit, Observed, Calls, DomainEvents, ErrorKeys, IntegrationEvents, Rows, ObservedRow (+1 more)

### Community 129 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.22
Nodes (3): ProblemDetailsExtensions, RetryAfterHeaderExtensions, RateLimitingMiddleware

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.04
Nodes (21): Setup, Setup, Setup, Setup, Setup, Setup, Setup, Setup (+13 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.09
Nodes (22): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+14 more)

### Community 134 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "RequestBody"
Cohesion: 0.06
Nodes (31): Inventory.Endpoints.StockLevels.v1.Receive, Inventory.Endpoints.StockLevels.v1.Adjust, Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Request, Body, Id, RequestBody, Quantity (+23 more)

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 141 - "Type"
Cohesion: 0.07
Nodes (23): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant, ModuleCatalogGenerator (+15 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.06
Nodes (24): Inventory.Endpoints.StockReservations.v1.Reserve, Endpoint, Endpoint, Endpoint, Setup, Endpoint, Response, HasPendingReleaseAttempt (+16 more)

### Community 145 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 147 - "IApplicationBuilder"
Cohesion: 0.10
Nodes (8): LogRedaction, None, QueryString, RequestBody, ResponseBody, RequestBodyLimitMiddleware, Setup, SecurityHeadersMiddleware

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "Common.Infrastructure.Extensions"
Cohesion: 0.04
Nodes (29): Common.Infrastructure.Modules, Products.Endpoints.Stores, Common.Endpoints.Versioning, Host, Common.Infrastructure.RateLimiting, Products.Infrastructure.RateLimiting, Products.Endpoints.ProductTemplates, IAM.Endpoints (+21 more)

### Community 151 - "WarehouseConnectionId"
Cohesion: 0.06
Nodes (29): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+21 more)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.06
Nodes (21): Setup, ISmsGateway, OtpTemplateConfiguration, DummySmsGateway, NetGsmSmsGateway, SendMessageBody, Msg, No (+13 more)

### Community 154 - "Reserve/Request.cs"
Cohesion: 0.24
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 155 - "Setup.AddModuleDbContext"
Cohesion: 0.10
Nodes (10): IDatabaseSeeder, Priority, ApplyAuditingInterceptor, ApplySearchLanguageInterceptor, Setup, Setup, Setup, ProductsDatabaseSeeder (+2 more)

### Community 156 - "Your first requests"
Cohesion: 0.22
Nodes (6): Project Instructions (CLAUDE.md), Getting started, Queued work: accept, queue, poll, Troubleshooting, Your first requests, README (Boilerplate Overview)

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.16
Nodes (9): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable (+1 more)

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "Keycloak realm as code"
Cohesion: 0.20
Nodes (10): API keys, Editing the realm, Identity audit trail, Keycloak realm as code, Model, Production, Realms that already exist, Secrets (+2 more)

### Community 161 - "FixedWindow"
Cohesion: 0.27
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 162 - "V1WarehouseConnectionCreatedDomainEvent"
Cohesion: 0.16
Nodes (10): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, WarehouseProvider, Dummy (+2 more)

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "Request"
Cohesion: 0.12
Nodes (14): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord, RealmAuthorization (+6 more)

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (59): AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, FullTextSearchOptionsValidator, HealthCheckOptionsValidator, InterModuleRequestOptionsValidator, JobHousekeepingOptionsValidator, ObjectStorageOptionsValidator (+51 more)

### Community 166 - "DateTimeOffset"
Cohesion: 0.06
Nodes (13): IInboxStore, ServiceAccountTokenCache, AccessToken, ExpiresAt, Endpoint, WarehouseWebhookIntake, WebhookDeliveryOutcome, Applied (+5 more)

### Community 167 - "Task"
Cohesion: 0.03
Nodes (34): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, ISearchLanguageResolver, UniversalConfig (+26 more)

### Community 169 - "Uri"
Cohesion: 0.21
Nodes (4): Products.Endpoints.Products.v1.AddImage, Response, Id, Url

### Community 172 - "StoreId"
Cohesion: 0.06
Nodes (21): V1StoreCreatedDomainEventHandlers, SimulateSomeBusinessHandler, StoreCreatedIntegrationEventPublishingHandler, V1StoreAddressUpdatedDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreCreatedDomainEvent, V1StoreDescriptionUpdatedDomainEvent, V1StoreNameUpdatedDomainEvent (+13 more)

### Community 173 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

### Community 174 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 175 - "Request"
Cohesion: 0.40
Nodes (5): Request, Body, Id, RequestBody, ProviderReference

### Community 176 - "RouteGroupBuilder"
Cohesion: 0.04
Nodes (46): RouteHandlerBuilderExtensions, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+38 more)

### Community 177 - "FirebasePushGateway"
Cohesion: 0.18
Nodes (3): IPushGateway, FirebasePushGateway, NoPushGateway

### Community 179 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 180 - "SheetRow"
Cohesion: 0.29
Nodes (3): RowParser, SheetRow, WorkbookReader

### Community 181 - "RabbitMqOptions"
Cohesion: 0.17
Nodes (12): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+4 more)

### Community 182 - "ResolveReadOnly/Request.cs"
Cohesion: 0.31
Nodes (6): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Request, Body, Id, RequestBodyValidator, RequestValidator

### Community 183 - "ProductImportJob"
Cohesion: 0.04
Nodes (41): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+33 more)

### Community 184 - "Request"
Cohesion: 0.22
Nodes (8): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken, RequestValidator

### Community 185 - "ReleaseReconcileOutcome"
Cohesion: 0.25
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 186 - "Response"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Response, EmailVerificationToken, IsRegistered

### Community 187 - "StockBulkAdjustJob"
Cohesion: 0.09
Nodes (23): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+15 more)

### Community 190 - "ReserveSeries/Request.cs"
Cohesion: 0.43
Nodes (4): Request, Body, RequestBodyValidator, RequestValidator

### Community 191 - "FeatureFlags"
Cohesion: 0.33
Nodes (5): FeatureFlags, Checkout, IAM, Notifications, Products

### Community 192 - "Request"
Cohesion: 0.29
Nodes (6): Request, ApiCredential, BaseUrl, Provider, StoreId, RequestValidator

### Community 193 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 194 - "ProjectionReconciliationOptions"
Cohesion: 0.40
Nodes (4): ProjectionReconciliationOptions, MaxPages, PageSize, ProjectionReconciliationOptionsValidator

### Community 195 - "Attribute"
Cohesion: 0.10
Nodes (10): Common.Domain.DataProtection, NullListElementRefusal, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute (+2 more)

### Community 196 - "Response"
Cohesion: 0.29
Nodes (7): Response, Address, CreatedOn, Description, Id, Name, OwnerId

### Community 197 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.11
Nodes (8): NoCaptchaService, ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 205 - "ProductImportJobRunner"
Cohesion: 0.21
Nodes (3): ProductImportJobId, ProductImportJobRunner, Slice

### Community 210 - "BulkImportOptions"
Cohesion: 0.09
Nodes (14): RouteHandlerBuilderExtensions, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, RequestBodyLimitMetadata, MaxBodyBytes (+6 more)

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
Cohesion: 0.03
Nodes (57): IAM.Endpoints.ApiKeys.v1.List, Inventory.Endpoints.WarehouseConnections.v1.My.Search, RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, Request, RequestValidator, CommonValidations (+49 more)

### Community 219 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 220 - "DatabaseOptions.cs"
Cohesion: 0.50
Nodes (3): DatabaseOptions, ConnectionString, DatabaseOptionsValidator

### Community 221 - "OtpVerificationOutcome"
Cohesion: 0.40
Nodes (4): OtpVerificationOutcome, InvalidOtp, Success, TooManyAttempts

### Community 222 - "ProductTemplateId"
Cohesion: 0.07
Nodes (25): Products.Endpoints.ProductTemplates.v1.Create, ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId (+17 more)

### Community 223 - "RowOutcome"
Cohesion: 0.40
Nodes (5): RowOutcome, Created, Rejected, Unchanged, Updated

### Community 224 - "Response"
Cohesion: 0.50
Nodes (3): Inventory.Endpoints.StockReservations.v1.ReserveSeries, Response, Ids

### Community 226 - "Endpoint.MapEndpoint"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.My.AddProduct, Response, Id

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

### Community 232 - "HealthCheckOptions"
Cohesion: 0.50
Nodes (4): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds

### Community 233 - "Approve/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "IKeycloakAdminClient"
Cohesion: 0.03
Nodes (54): UserSignedInIntegrationEvent, IInterModuleRequest, IInterModuleRequestClient, DeprovisionUserRequest, DeprovisionUserResponse, ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable (+46 more)

### Community 235 - "ApiKeySecretResponse"
Cohesion: 0.50
Nodes (3): ApiKeySecretResponse, Id, Key

### Community 236 - "Request"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg (+3 more)

### Community 237 - "ObjectStorageRetryMode"
Cohesion: 0.67
Nodes (3): ObjectStorageRetryMode, Adaptive, Standard

### Community 238 - "Error"
Cohesion: 0.07
Nodes (25): Error, Key, ParameterName, StatusCode, SubErrors, Value, CaptchaErrors, ApiKeyErrors (+17 more)

### Community 239 - "Endpoint.MapEndpoint"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.My.Create, Response, Id

### Community 240 - "Endpoint.MapEndpoint"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.AddProduct, Response, Id

### Community 241 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 242 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 243 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 244 - "CachingOptions.cs"
Cohesion: 0.15
Nodes (13): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+5 more)

### Community 246 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 247 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 250 - "SendEmailOtpRequestHandler.HandleAsync"
Cohesion: 0.11
Nodes (14): ResxLocalizationOptions, DefaultCulture, SupportedCultures, SendEmailOtpRequest, SendEmailOtpResponse, SendPhoneOtpRequest, SendPhoneOtpResponse, SmsCategory (+6 more)

### Community 252 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 260 - "Request"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 261 - "IModule"
Cohesion: 0.09
Nodes (18): IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, StringExtensions, NotificationsModule (+10 more)

### Community 262 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 263 - "Endpoint.MapEndpoint"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.Create, Response, Id

### Community 266 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 269 - "Response"
Cohesion: 0.12
Nodes (15): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+7 more)

### Community 270 - "PaginationQueryableExtensions"
Cohesion: 0.10
Nodes (8): PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie, ParameterReplacer

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 277 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 283 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 284 - "FormulaGuard"
Cohesion: 0.20
Nodes (3): StringExtensions, CsvWriter, FormulaGuard

### Community 285 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 286 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 291 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 294 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 296 - "Request"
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

### Community 304 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 305 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 309 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 313 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 316 - "system_text"
Cohesion: 0.04
Nodes (22): Notifications.Application.Otp, Notifications.Application.Sms, Products.Infrastructure.Spreadsheets, Notifications.Infrastructure.Devices, Notifications.Application.Push, Notifications.Infrastructure.Email, Common.Application.Caching, Notifications.Infrastructure.Push (+14 more)

### Community 317 - "ReadOnlySpan"
Cohesion: 0.26
Nodes (3): ImageSignature, HmacSignatureVerifier, WarehouseAddressPolicy

### Community 323 - "fluentvalidation"
Cohesion: 0.05
Nodes (36): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Inventory.Endpoints.StockReservations.v1.Commit, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, IAM.Domain.Users, IAM.Endpoints.Otp.VersionNeutral.SendForLogin (+28 more)

## Knowledge Gaps
- **1397 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1392 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2097 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **82 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `microsoft_extensions_logging` to `IServiceCollection`, `PushOptions`, `system_diagnostics`, `Common.Domain.ResultMonad`, `Host.Swagger`, `ReverseProxyOptions`, `Common.Domain.StronglyTypedIds`, `Common.Infrastructure.Extensions`, `ResiliencyOptions`, `Baseline`, `FixedWindow`, `CustomValidator`, `microsoft_entityframeworkcore`, `SmsOptions`, `OutboxOptions.cs`, `system_text`, `ValidationContextExtensions.IsProduction`, `ProjectionReconciliationOptions`, `fluentvalidation`, `Attribute`, `ModulesOptions.cs`, `CorsOptions`, `AuditLogOptions`, `Common.Application.Storage`, `SecurityHeadersOptions.cs`, `IResxLocalizer`, `DatabaseOptions.cs`, `Common.InterModuleRequests.Contracts`, `LogRedactionExtensions.RedactRequestBodyInLogs`, `DevicesOptions`, `CachingOptions.cs`, `GeneratedRegex`?**
  _High betweenness centrality (0.053) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1397 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevel` be split into smaller, more focused modules?**
  _Cohesion score 0.07575757575757576 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `StockReservationId`, `JsonApiWarehouseGateway`, `IPrivateObjectStore`, `ProductImage`, `PaginationQueryableExtensions`, `KeycloakAdminClient.SendAsync`, `IResult`, `Endpoint.SearchAsync`, `ApplicationUserId`, `WarehouseConnectionId`, `DomainEvent`, `IOptions`, `NetGsmSmsGateway`, `Task`, `SmsOtpDispatchOutcome`, `IDbContext`, `DateTimeOffset`, `Task`, `StockBulkAdjustJobRunner`, `DefaultIdType`, `StoreId`, `WarehouseHttpGateway`, `BrevoEmailGateway`, `SheetRow`, `StockBulkAdjustJob`, `KeycloakAdminClient`, `IIntegrationEventOutbox`, `Result`, `Persistence conventions`, `EmailOtpDispatchOutcome`, `ReCaptchaService`, `ProductId`, `ProductImportJobRunner`, `ProductTemplateId`, `Refusals.Note`, `Store.RemoveProduct`, `InterModuleRequestHandler`, `JobStatus`, `IKeycloakAdminClient`, `Error`?**
  _High betweenness centrality (0.050) - this node is a cross-community bridge._
- **Should `StockReservationId` be split into smaller, more focused modules?**
  _Cohesion score 0.031559015358720806 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUserId` connect `ApplicationUserId` to `StockLevel`, `IPrivateObjectStore`, `Result`, `KeycloakAdminClient.SendAsync`, `AuditableEntity`, `JsonSerializerOptions`, `DeviceRegistration`, `ProductsOptions`, `Task`, `Response`, `DateTimeOffset`, `Task`, `ApiKeyResponse`, `StoreId`, `CurrentUser`, `ProductImportJob`, `KeycloakAdminClient.GetUserSessionsAsync`, `Request`, `KeycloakAdminClient`, `NotificationGroupName`, `InventoryDbContext`, `IIntegrationEventOutbox`, `Response`, `DefaultIdType`, `PaginationRequest`, `EntityTypeBuilder`, `ILogger`, `AlertRecipientsReconciliationJob.FetchPageAsync`, `NotificationPayload`, `Response`, `InterModuleRequestHandler`, `IKeycloakAdminClient`, `Seeder`, `GrantedPermissionReader`?**
  _High betweenness centrality (0.039) - this node is a cross-community bridge._
- **Should `microsoft_extensions_logging` be split into smaller, more focused modules?**
  _Cohesion score 0.038726538370159186 - nodes in this community are weakly interconnected._