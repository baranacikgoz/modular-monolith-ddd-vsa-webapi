# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-19)

## Corpus Check
- 984 files · ~203,099 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7698 nodes · 23372 edges · 328 communities (252 shown, 76 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 1848 edges (avg confidence: 0.81)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `429e7143`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- EntryPoints.Of
- Request
- Inventory.Application.Persistence
- IReadOnlyList
- OutboxMessage
- JsonApiWarehouseGateway
- RouteHandlerBuilderExtensions.TransformResultTo
- IPrivateObjectStore
- Response
- Task
- Common.Domain.ResultMonad
- Evaluator
- system_text
- WarehouseSecretReprotectSweepService
- KeycloakTokenClient
- AuditLogEntry
- Endpoint.SearchAsync
- ValueTask
- S3ObjectStoreCore.cs
- ApiKeyResponse
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- StockLevel
- InventoryOptions
- ResiliencyOptions
- Baseline
- IInterModuleRequestClient
- ProductSummariesReconciliationJob
- RouteGroupBuilder
- Setup.MapStockLevelsEndpoints
- PaginationQueryableExtensions
- RouteHandlerBuilderExtensions.TransformResultToNoContentResponse
- AuditableEntityResponse
- IDbContext
- BackgroundJobsOptions
- AdminRepresentations.cs
- microsoft_entityframeworkcore
- Setup.MapApiKeysEndpoints
- SmsOptions
- StockBulkAdjustJobRunner
- Tracer
- DefaultIdType
- ICaptchaService
- OutboxOptions
- Task
- Outbox Misuse Check
- BrevoEmailGateway
- ProgramIndex
- host
- ApplicationUserId
- IamModule.MapEndpoints
- SolutionReflection
- KeyedResiliencePipelines
- OtpOptions
- DeviceRegistryReconciliationService
- Cross-Module Reference Violation
- system_text_json_serialization
- RowResult
- List
- AuditableEntity
- Unreachable
- IIntegrationEventOutbox.Collect
- PolicyEvaluation
- ValidationContextExtensions.IsProduction
- BehaviorTracer.Analysis
- AuthorizationMatrixGenerator.Generate
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- Result
- Common.Application.DTOs
- EffectKind
- SetAttributes/Request.cs
- AsNoTracking Coverage Check
- ProductsCacheKeys
- Product
- IEnumerable
- KeycloakOptions
- StockMovement
- IReceiveEndpointConfigurator
- Request
- IOptions
- PaginationRequest
- EntityTypeBuilder
- InventoryDbContext
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- AlertRecipientsReconciliationJob.FetchPageAsync
- Dictionary
- DatabaseSeederOrchestrator
- Products/v1/Update/Request.cs
- Setup.AddNotificationsSignalR
- AlertRecipientsReconcileJobRegistrar
- Setup.AddAuthInfrastructure
- ProductExportJobRunner
- IKeycloakAdminClient
- StoreAccessReconciliationJob
- ProductId
- Response
- JobRow
- NotificationsTelemetry
- Newness
- Endpoint.EndpointsByScope
- Reserve/Request.cs
- Common.InterModuleRequests.Contracts
- Response
- WarehouseHttpGateway
- Store
- Common.Domain
- CaptchaOptions
- AuthorizationOperationFilter.Apply
- OpenApiOptions
- IlScanner
- GrantedPermissionReader
- ObservabilityOptions
- Setup.AddCustomSwagger
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- StockBulkAdjustJob
- SecretSettingNames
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
- RequestBody
- HttpContext
- services
- mm.postgres
- Host.Swagger
- Type
- mm.rabbitmq
- Program.cs
- OutboxSaveHelper.SaveWithOutboxAsync
- Setup.MapProductTemplatesEndpoints
- Response
- IApplicationBuilder
- InterModuleRequestOptions
- JsonSerializerOptions
- Store.RemoveProduct
- WarehouseConnectionId
- ProductsOptions
- NetGsmSmsGateway
- ProcessedMessage
- IAuditableEntity
- Endpoint.EndpointsByScope
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- RecordFile
- Request
- Seeder
- V1WarehouseConnectionCreatedDomainEvent
- SmsOtpDispatchOutcome
- Request
- CustomValidator
- DateTimeOffset
- Task
- Endpoint.GetStockLevelSafelyAsync
- Request
- Notifications.Application/IAssemblyReference.cs
- ProductSummary
- StoreId
- PaginationCursor
- ICollection
- RateLimitingMiddleware.WriteTooManyRequestsToResponse
- Response
- StatusSnapshot
- FlagsEnumDocumentFilter.CombinedValue
- OutboxOptions.cs
- WorkbookReader.ReadRows
- RabbitMqOptions
- RequestBody
- ProductImportJob
- EmailOptions.cs
- ReleaseReconcileOutcome
- INotificationsDbContext
- StockBulkAdjustJobRunner.SaveBatchAsync
- JobStatus
- StronglyTypedIdHelper.TryDeserialize
- ProviderStatusSnapshot
- FeatureFlags
- Request
- Response
- ServiceAccountTokenCache
- Attribute
- Uri
- EmailOtpDispatchOutcome
- KeyedResiliencePipelines
- IReadOnlyList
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
- Request
- ReservationStatus
- CorsOptions
- AuditLogOptions
- VerifyPhoneOtpResponse
- Request
- Request
- IResxLocalizer
- Request
- Commit/Request.cs
- Response
- ProductTemplateId
- RowOutcome
- IInventoryDbContext
- Refusals.Note
- ChangeLowStockThreshold/Request.cs
- SecretProtector
- SendForEmail/Request.cs
- Endpoint.ListSessions
- FullTextSearchOptions
- ProjectionUpsertOutcome
- Request
- Approve/Request.cs
- Endpoint.RegisterAsync
- ProjectionReconciliationJob
- Request
- ProviderStatusResolution
- Error
- HttpClient
- Response
- DevicesOptions
- SourceComments.Render
- FirebasePushGateway
- Response
- PathConditions
- Request
- Request
- IAM.Domain
- PersonalDataRedaction
- AlertRecipient
- BackgroundJobsModule.AddServices
- Request
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- KeycloakPaths
- IModule
- Request
- Response
- StockReservation.ResolveReadOnly
- Inventory.Application/IAssemblyReference.cs
- Products/v1/My/Update/Request.cs
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- Response
- Response
- Endpoint.MapEndpoint
- DatabaseOptions.cs
- SecurityHeadersOptions.cs
- ReverseProxyOptions
- Request
- ApiKeyFormat
- Common.InterModuleRequests/Setup.cs
- Request
- Request
- V1StockReservationProviderStatusMirroredDomainEventExtensions.ToMirroredSnapshot
- Common.Infrastructure.Extensions
- ConstraintViolationExtensions.SaveChangesDetectingConflictAsync
- IResult
- ProductId
- Request
- Request
- Request
- WorkbookReader.ReadRows
- Request
- Request
- WarehouseConnectionResponse
- Setup
- Request
- IAutoMigrateMarker.cs
- RowOutcome
- Request
- Request
- Request
- Request
- Request
- Common.Application.Options
- WarehouseAddressPolicy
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
- `Gotchas` --references--> `FullTextSearchOptions`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Application/Options/FullTextSearchOptions.cs
- `Full-Text Search` --references--> `ApplySearchLanguageInterceptor`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Infrastructure/Persistence/Auditing/ApplySearchLanguageInterceptor.cs
- `Your first requests` --references--> `ProductCreatedIntegrationEvent`  [INFERRED]
  docs/getting-started.md → src/Common/Common.IntegrationEvents/Products.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Local Infrastructure Stack** — docker_compose_postgres, docker_compose_rabbitmq, docker_compose_redis, docker_compose_aspire_dashboard [EXTRACTED 1.00]

## Communities (328 total, 76 thin omitted)

### Community 0 - "EntryPoints.Of"
Cohesion: 0.14
Nodes (8): EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint, Card, CardRoute, CardsFile, Document

### Community 1 - "Request"
Cohesion: 0.29
Nodes (7): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord

### Community 2 - "Inventory.Application.Persistence"
Cohesion: 0.03
Nodes (61): Inventory.Domain.WebhookDeliveries, Inventory.Application.WarehouseConnections, Inventory.Infrastructure.IntegrationEventHandlers, Common.Application.Persistence.Inbox, Inventory.Endpoints.StockReservations.v1.ReserveSeries, Inventory.Infrastructure.InterModuleRequestHandlers, Inventory.Endpoints, Products.Infrastructure.Imports (+53 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.07
Nodes (26): DiscoveredEntries, EntryDiscovery, EntryPoint, ScheduledJobDiscovery, Run, Absorbing, Effects, Stack (+18 more)

### Community 5 - "OutboxMessage"
Cohesion: 0.05
Nodes (25): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+17 more)

### Community 6 - "JsonApiWarehouseGateway"
Cohesion: 0.15
Nodes (8): FormApiWarehouseGateway, HoldResult, JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 7 - "RouteHandlerBuilderExtensions.TransformResultTo"
Cohesion: 0.08
Nodes (20): RouteHandlerBuilderExtensions, PaginationResponse, HasNext, HasPrevious, HasTotal, NextPageNumber, PreviousPageNumber, TotalPages (+12 more)

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.04
Nodes (29): JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, IPrivateObjectStore, IPublicObjectStore, ObjectListItem (+21 more)

### Community 9 - "Response"
Cohesion: 0.18
Nodes (10): Products.Endpoints.Products.v1.My.Get, PackageDimensionsResponse, Response, Attributes, Description, Name, PackageDimensions, Price (+2 more)

### Community 10 - "Task"
Cohesion: 0.04
Nodes (10): IBackgroundJobs, FeatureFlagResultExtensions, Result, Error, IsFailure, Success, AsyncExtensions, SyncExtensions (+2 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (45): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Application.StockReservations, Common.Application.Search, Products.Endpoints.Stores, Products.Domain.Products.Errors, IAM.Endpoints.ApiKeys.v1.RotateSecret, Common.Application.Logging (+37 more)

### Community 12 - "Evaluator"
Cohesion: 0.10
Nodes (13): Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice, ChoiceValue (+5 more)

### Community 13 - "system_text"
Cohesion: 0.16
Nodes (4): Common.Endpoints.Webhooks, Products.Infrastructure.Spreadsheets, Products.Infrastructure.Caching, ProductsSearchCacheExtensions

### Community 14 - "WarehouseSecretReprotectSweepService"
Cohesion: 0.22
Nodes (3): WarehouseSecretsReprotectRequestedIntegrationEvent, WarehouseSecretReprotectSweepJobRegistrar, WarehouseSecretReprotectSweepService

### Community 15 - "KeycloakTokenClient"
Cohesion: 0.08
Nodes (20): IKeycloakPermissionClient, KeycloakTokens, GrantedPermission, HttpContentJsonExtensions, KeycloakPermissionClient, KeycloakTokenClient, DecisionRepresentation, Result (+12 more)

### Community 16 - "AuditLogEntry"
Cohesion: 0.09
Nodes (17): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, IntegrationEventOutbox, HasPending (+9 more)

### Community 17 - "Endpoint.SearchAsync"
Cohesion: 0.31
Nodes (6): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, Request, ProductName, SearchProductsByTermRequestHandler

### Community 18 - "ValueTask"
Cohesion: 0.09
Nodes (7): Common.Application.EndpointFilters, ProblemResponse, ResultToCreatedResponseTransformer, ResultToResponseTransformer, ResultToResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter

### Community 20 - "ApiKeyResponse"
Cohesion: 0.10
Nodes (17): ApiKeyScope, KeycloakApiKey, KeycloakApiKeyPage, ApiKeyMode, Platform, User, ApiKeyResponse, ActsForUserId (+9 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.04
Nodes (28): LogRedaction, None, QueryString, RequestBody, ResponseBody, RequestLoggingOptions, ExcludedPathPrefixes, LogQueryString (+20 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.05
Nodes (47): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+39 more)

### Community 24 - "StockLevel"
Cohesion: 0.06
Nodes (21): V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler, StockLowThresholdRecoveredIntegrationEventPublishingHandler, V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent, V1StockLowThresholdRecoveredDomainEvent, V1StockQuantityChangedDomainEvent (+13 more)

### Community 25 - "InventoryOptions"
Cohesion: 0.03
Nodes (45): IRecurringBackgroundJobs, ResultToAcceptedResponseTransformer, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId (+37 more)

### Community 26 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 27 - "Baseline"
Cohesion: 0.07
Nodes (22): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, AuditInput, AuditResult, AuditRun, Findings (+14 more)

### Community 28 - "IInterModuleRequestClient"
Cohesion: 0.09
Nodes (18): IInterModuleRequest, IInterModuleRequestClient, DeprovisionUserRequest, DeprovisionUserResponse, ProvisionUserRequest, IssueVerificationTokenRequest, IssueVerificationTokenResponse, VerifyEmailOtpRequest (+10 more)

### Community 29 - "ProductSummariesReconciliationJob"
Cohesion: 0.17
Nodes (7): GetProductsPageRequest, GetProductsPageResponse, ProductPageItem, ProductSummariesReconciliationCursor, ProductSummariesReconciliationJob, ProductSummariesReconciliationJobRegistrar, GetProductsPageRequestHandler

### Community 30 - "RouteGroupBuilder"
Cohesion: 0.06
Nodes (29): RouteHandlerBuilderExtensions, Endpoint, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+21 more)

### Community 31 - "Setup.MapStockLevelsEndpoints"
Cohesion: 0.06
Nodes (21): Inventory.Endpoints.StockLevels.v1.Search, Inventory.Endpoints.StockLevels.v1.DailyTotals, Setup, Endpoint, Endpoint, Response, CommittedReservations, CommittedUnits (+13 more)

### Community 32 - "PaginationQueryableExtensions"
Cohesion: 0.12
Nodes (8): PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie, ParameterReplacer

### Community 33 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.06
Nodes (24): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, IAM.Endpoints.Tokens.VersionNeutral.Create, LogRedactionExtensions, LogRedactionMetadata, Setup, Response, AccessToken, AccessTokenExpiresAt (+16 more)

### Community 34 - "AuditableEntityResponse"
Cohesion: 0.04
Nodes (57): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, StoreStatus, Active (+49 more)

### Community 35 - "IDbContext"
Cohesion: 0.16
Nodes (7): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.11
Nodes (13): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, ICoreModule, BackgroundJobsModule (+5 more)

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.06
Nodes (30): KeycloakUserSession, CredentialRepresentation, Temporary, Type, Value, GroupRepresentation, Id, RoleRepresentation (+22 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.05
Nodes (21): Common.Infrastructure.Persistence.Inbox, Products.Infrastructure.Persistence, Products.Application.Exports, Common.Application.Persistence, Products.Endpoints.Products.v1.Import, Products.Application.Imports, Inventory.Infrastructure.Persistence.EntityConfigurations, Notifications.Domain.Devices (+13 more)

### Community 39 - "Setup.MapApiKeysEndpoints"
Cohesion: 0.13
Nodes (8): ApiKeySecretResponse, Id, Key, Setup, Endpoint, Endpoint, Endpoint, Endpoint

### Community 40 - "SmsOptions"
Cohesion: 0.08
Nodes (26): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+18 more)

### Community 41 - "StockBulkAdjustJobRunner"
Cohesion: 0.20
Nodes (5): StockBulkAdjustRequestedIntegrationEvent, StockBulkAdjustJobId, RunStockBulkAdjustJobHandler, StockBulkAdjustJobRunner, Slice

### Community 42 - "Tracer"
Cohesion: 0.12
Nodes (3): Subject, Tracer, Scope

### Community 43 - "DefaultIdType"
Cohesion: 0.05
Nodes (28): ICoalescableIntegrationEvent, CoalesceKey, StockPushDueIntegrationEvent, CoalesceKey, IWarehouseGateway, IWarehouseGatewayFactory, WarehouseStockQuantity, StockLevelId (+20 more)

### Community 44 - "ICaptchaService"
Cohesion: 0.09
Nodes (17): CacheKeys, For, SendEmailOtpRequest, SendEmailOtpResponse, SendPhoneOtpRequest, SendPhoneOtpResponse, ICaptchaService, Endpoint (+9 more)

### Community 45 - "OutboxOptions"
Cohesion: 0.05
Nodes (27): OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes, MaxBackoffSeconds (+19 more)

### Community 46 - "Task"
Cohesion: 0.03
Nodes (22): OtpCacheEntry, IVariantFeatureManagerExtensions, IInboxStore, IKeycloakApiKeyStore, NewKeycloakApiKey, UpdateKeycloakApiKey, ApiKeyIdRequest, Id (+14 more)

### Community 48 - "BrevoEmailGateway"
Cohesion: 0.06
Nodes (33): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+25 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.06
Nodes (18): Conventions, ErrorKeys, CandidateKind, GatewayLikeInterface, HttpClientUser, MakerOfListedObjects, OutboundCandidate, Why (+10 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "ApplicationUserId"
Cohesion: 0.08
Nodes (15): IBackgroundUserContext, UserId, ApplicationUserId, IsEmpty, Value, BackgroundUserContext, UserId, Id (+7 more)

### Community 52 - "IamModule.MapEndpoints"
Cohesion: 0.11
Nodes (10): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Response (+2 more)

### Community 53 - "SolutionReflection"
Cohesion: 0.13
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.22
Nodes (5): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration

### Community 55 - "OtpOptions"
Cohesion: 0.10
Nodes (15): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+7 more)

### Community 56 - "DeviceRegistryReconciliationService"
Cohesion: 0.25
Nodes (5): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler, DeviceRegistryReconciliationService

### Community 58 - "system_text_json_serialization"
Cohesion: 0.07
Nodes (17): Common.Application.JsonConverters, Constants, RequestValidator, RouteParametersValidator, Constants, Request, Body, Id (+9 more)

### Community 59 - "RowResult"
Cohesion: 0.20
Nodes (9): ProductImportRowError, BatchSummary, RowResult, Created, Unchanged, Updated, ProductRow, RowParser (+1 more)

### Community 60 - "List"
Cohesion: 0.07
Nodes (25): CreatedKeycloakApiKey, KeycloakAdminClient, ClientRepresentation, Attributes, ClientId, Enabled, Id, Name (+17 more)

### Community 61 - "AuditableEntity"
Cohesion: 0.10
Nodes (18): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version (+10 more)

### Community 62 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 63 - "IIntegrationEventOutbox.Collect"
Cohesion: 0.08
Nodes (17): DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, StoreAccessChangedIntegrationEvent, V1StoreAccessDomainEventHandlers, StoreApprovedAccessPublishingHandler, StoreCreatedAccessPublishingHandler, StoreDeactivatedAccessPublishingHandler (+9 more)

### Community 64 - "PolicyEvaluation"
Cohesion: 0.09
Nodes (22): ReferenceGenerators.Authorization, AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name, Holders (+14 more)

### Community 65 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.05
Nodes (28): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+20 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.09
Nodes (14): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ConditionText, ProjectCompilation, LoadedProgram, WorkspaceLoader (+6 more)

### Community 67 - "AuthorizationMatrixGenerator.Generate"
Cohesion: 0.08
Nodes (19): ApiOperation, Route, ApiOperations, AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry (+11 more)

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.24
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "Result"
Cohesion: 0.17
Nodes (4): Result, Error, IsFailure, Value

### Community 71 - "Common.Application.DTOs"
Cohesion: 0.10
Nodes (10): Products.Endpoints.Stores.v1.GetApplication, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Endpoints.ProductTemplates.v1.Search, Products.Endpoints.Products.v1.Search, Common.Application.DTOs, Products.Endpoints.Stores.v1.Get, Products.Endpoints.Products.v1.My.Search (+2 more)

### Community 72 - "EffectKind"
Cohesion: 0.10
Nodes (18): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, EffectKind, BulkSql, Calls, Deletes (+10 more)

### Community 73 - "SetAttributes/Request.cs"
Cohesion: 0.19
Nodes (11): Products.Endpoints.Products.v1.My.SetAttributes, Request, AttributeItem, Name, Value, Body, Id, RequestBody (+3 more)

### Community 76 - "Product"
Cohesion: 0.07
Nodes (22): V1ProductNameUpdatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, V1ProductDescriptionUpdatedDomainEvent, V1ProductNameUpdatedDomainEvent, Product (+14 more)

### Community 77 - "IEnumerable"
Cohesion: 0.13
Nodes (10): Cascade, Database, None, Tracker, Dependent, Cascades, Holder, PersistenceModel (+2 more)

### Community 78 - "KeycloakOptions"
Cohesion: 0.10
Nodes (21): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+13 more)

### Community 79 - "StockMovement"
Cohesion: 0.08
Nodes (26): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+18 more)

### Community 80 - "IReceiveEndpointConfigurator"
Cohesion: 0.14
Nodes (6): ConcurrencyConfiguratorExtensions, InterModuleRequestHandlerDefinition, RequestType, RunStockBulkAdjustJobHandlerDefinition, PushStockToWarehouseHandlerDefinition, RunProductExportJobHandlerDefinition

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "IOptions"
Cohesion: 0.04
Nodes (46): IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration, MemoryCacheSizeLimit (+38 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.03
Nodes (70): Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.WarehouseConnections.v1.My.Search, PaginationRequest, After, IncludeTotal, PageNumber, PageSize, ShouldIncludeTotal (+62 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.13
Nodes (11): AuditableEntityConfiguration, JobRowConfiguration, TrigramIndexExtensions, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StockReservationConfiguration, StoreAccessConfiguration, ProductConfiguration (+3 more)

### Community 85 - "InventoryDbContext"
Cohesion: 0.08
Nodes (22): StoreAccess, IsActive, OwnerId, StoreId, StoreDailyStockTotal, CommittedReservations, CommittedUnits, Day (+14 more)

### Community 86 - "ILogger"
Cohesion: 0.05
Nodes (14): AuditLogRetentionJobRegistrar, AuditLogRetentionService, MigrationGuard, CriticalAlertRaisedIntegrationEvent, GlobalExceptionHandlingMiddleware, LoginCompletion, NoCaptchaService, MarkStoreStockForPushHandler (+6 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.06
Nodes (23): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator, Name (+15 more)

### Community 89 - "AlertRecipientsReconciliationJob.FetchPageAsync"
Cohesion: 0.26
Nodes (5): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, AlertRecipientsCursor, AlertRecipientsReconciliationJob

### Community 90 - "Dictionary"
Cohesion: 0.14
Nodes (10): TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames, Methods (+2 more)

### Community 91 - "DatabaseSeederOrchestrator"
Cohesion: 0.12
Nodes (6): IDatabaseSeeder, Priority, DatabaseSeederOrchestrator, SeedingCompletionTracker, ProductsDatabaseSeeder, Priority

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 93 - "Setup.AddNotificationsSignalR"
Cohesion: 0.13
Nodes (5): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup, Setup, SubjectUserIdProvider

### Community 94 - "AlertRecipientsReconcileJobRegistrar"
Cohesion: 0.22
Nodes (7): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, AlertRecipientsReconcileJobRegistrar

### Community 95 - "Setup.AddAuthInfrastructure"
Cohesion: 0.11
Nodes (6): AccessTokenReader, KeycloakPermissionAuthorizationHandler, KeycloakPermissionPolicyProvider, KeycloakPermissionRequirement, Permission, Setup

### Community 96 - "ProductExportJobRunner"
Cohesion: 0.18
Nodes (5): ProductExportJobId, ProductExportJobEnqueuer, ProductExportJobRunner, ExportPageRequest, ExportRow

### Community 97 - "IKeycloakAdminClient"
Cohesion: 0.17
Nodes (9): DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse, IKeycloakAdminClient, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+1 more)

### Community 98 - "StoreAccessReconciliationJob"
Cohesion: 0.17
Nodes (7): GetStoresPageRequest, GetStoresPageResponse, StorePageItem, StoreAccessReconciliationCursor, StoreAccessReconciliationJob, StoreAccessReconciliationJobRegistrar, GetStoresPageRequestHandler

### Community 99 - "ProductId"
Cohesion: 0.06
Nodes (24): Products.Endpoints.Stores.v1.My.AddProduct, Products.Endpoints.Stores.v1.AddProduct, GetProductRequest, GetProductResponse, V1ProductCreatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, ProductCreatedIntegrationEventPublishingHandler, V1ProductCreatedDomainEvent (+16 more)

### Community 100 - "Response"
Cohesion: 0.05
Nodes (39): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email (+31 more)

### Community 101 - "JobRow"
Cohesion: 0.09
Nodes (13): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+5 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.10
Nodes (8): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, NotificationsTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 103 - "Newness"
Cohesion: 0.21
Nodes (3): MethodResolver, Newness, Asked

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.18
Nodes (11): IAM.Endpoints.ApiKeys.v1.ListScopes, Response, Description, Endpoints, Mode, Name, Resource, ScopeEndpoint (+3 more)

### Community 105 - "Reserve/Request.cs"
Cohesion: 0.24
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.03
Nodes (32): Common.Endpoints, IAM.Infrastructure.Auth.ApiKeys, Products.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Persistence.Seeding, Common.Domain.StronglyTypedIds, IAM.Infrastructure.Keycloak.Representations, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors (+24 more)

### Community 107 - "Response"
Cohesion: 0.25
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 109 - "Store"
Cohesion: 0.13
Nodes (12): V1StoreDescriptionUpdatedDomainEvent, V1StoreNameUpdatedDomainEvent, V2StoreAddressUpdatedDomainEvent, Store, Address, Description, Language, Name (+4 more)

### Community 110 - "Common.Domain"
Cohesion: 0.06
Nodes (12): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.WarehouseConnections.Errors, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Common.Application.Persistence.Outbox, Common.InterModuleRequests.Inventory (+4 more)

### Community 111 - "CaptchaOptions"
Cohesion: 0.12
Nodes (15): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+7 more)

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.23
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "OpenApiOptions"
Cohesion: 0.14
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 114 - "IlScanner"
Cohesion: 0.18
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 115 - "GrantedPermissionReader"
Cohesion: 0.14
Nodes (11): ApiKeyClients, CurrentUser, BackgroundUserIdAsString, IdAsString, IsAuthenticated, Principal, Roles, SessionId (+3 more)

### Community 117 - "ObservabilityOptions"
Cohesion: 0.07
Nodes (18): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+10 more)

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

### Community 123 - "StockBulkAdjustJob"
Cohesion: 0.17
Nodes (12): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+4 more)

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
Cohesion: 0.15
Nodes (10): EffectAudit, Observed, Calls, DomainEvents, ErrorKeys, IntegrationEvents, Rows, ObservedRow (+2 more)

### Community 129 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.18
Nodes (3): ProblemDetailsServiceExtensions, ApiKeyBearer, JwtBearerConfigureOptions

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.06
Nodes (16): Setup, Setup, Setup, Setup, Setup, Setup, Setup, Setup (+8 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.05
Nodes (28): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+20 more)

### Community 134 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "RequestBody"
Cohesion: 0.09
Nodes (19): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Inventory.Endpoints.StockLevels.v1.Adjust, Request, Body, Id, RequestBody, Quantity, Reason (+11 more)

### Community 137 - "HttpContext"
Cohesion: 0.17
Nodes (9): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator, HttpContextExtensions (+1 more)

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 141 - "Type"
Cohesion: 0.10
Nodes (16): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant, ModuleCatalogGenerator (+8 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "OutboxSaveHelper.SaveWithOutboxAsync"
Cohesion: 0.14
Nodes (6): ProjectionUpsertExtensions, IEvent, CreatedOn, Id, EventDispatcher, OutboxSaveHelper

### Community 145 - "Setup.MapProductTemplatesEndpoints"
Cohesion: 0.10
Nodes (13): Products.Endpoints.ProductTemplates.v1.Get, Endpoint, Endpoint, Endpoint, Response, Brand, Color, Model (+5 more)

### Community 146 - "Response"
Cohesion: 0.20
Nodes (10): Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn, StartedOn (+2 more)

### Community 147 - "IApplicationBuilder"
Cohesion: 0.12
Nodes (6): RequestBodyLimitMiddleware, Setup, SecurityHeadersMiddleware, Setup, Setup, Setup

### Community 148 - "InterModuleRequestOptions"
Cohesion: 0.20
Nodes (7): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, MassTransitInterModuleRequestClient

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "Store.RemoveProduct"
Cohesion: 0.16
Nodes (8): V1ProductAddedToStoreDomainEvent, ProductSnapshot, V1ProductAddedToStoreDomainEventExtensions, V1ProductImagesRemovedWithProductDomainEvent, V1ProductRemovedFromStoreDomainEvent, ProductSnapshot, V1ProductRemovedFromStoreDomainEventExtensions, V1StoreEmptiedDomainEvent

### Community 151 - "WarehouseConnectionId"
Cohesion: 0.06
Nodes (24): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+16 more)

### Community 152 - "ProductsOptions"
Cohesion: 0.12
Nodes (15): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+7 more)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.11
Nodes (14): NetGsmSmsGateway, SendMessageBody, Msg, No, SendRequestBody, AppName, Encoding, IysFilter (+6 more)

### Community 154 - "ProcessedMessage"
Cohesion: 0.19
Nodes (7): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, InboxStore, ModuleName, ProcessedMessageConfiguration

### Community 155 - "IAuditableEntity"
Cohesion: 0.14
Nodes (8): IAuditableEntity, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, ApplyAuditingInterceptor, ApplySearchLanguageInterceptor, Setup

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.15
Nodes (9): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable (+1 more)

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "RecordFile"
Cohesion: 0.18
Nodes (8): EntryPointAudit, EntryPointCoverage, ModuleCount, Unrecorded, RecordedScenario, RecordFile, RecordFiles, Document

### Community 160 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 161 - "Seeder"
Cohesion: 0.23
Nodes (4): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, Seeder

### Community 162 - "V1WarehouseConnectionCreatedDomainEvent"
Cohesion: 0.13
Nodes (11): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, WarehouseProvider, Dummy (+3 more)

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "Request"
Cohesion: 0.21
Nodes (9): Inventory.Endpoints.StockLevels.v1.Receive, Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator (+1 more)

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (70): AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, FullTextSearchOptionsValidator, HealthCheckOptionsValidator, InterModuleRequestOptionsValidator, JobHousekeepingOptionsValidator, ModulesOptions (+62 more)

### Community 166 - "DateTimeOffset"
Cohesion: 0.05
Nodes (35): V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent, V1StockReservationReleaseAttemptAbandonedDomainEvent, V1StockReservationReleaseAttemptConfirmedDomainEvent, V1StockReservationReleaseAttemptStartedDomainEvent, V1StockReservationReleasedDomainEvent (+27 more)

### Community 167 - "Task"
Cohesion: 0.05
Nodes (22): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, CollectionExtensions, ISearchLanguageResolver (+14 more)

### Community 168 - "Endpoint.GetStockLevelSafelyAsync"
Cohesion: 0.24
Nodes (5): IInterModuleRequestHandler, InterModuleRequestHandler, GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 169 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 171 - "ProductSummary"
Cohesion: 0.16
Nodes (8): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, ProductSummaryConfiguration, ProductSummaries

### Community 172 - "StoreId"
Cohesion: 0.05
Nodes (25): Products.Endpoints.Stores.v1.Create, Products.Endpoints.Stores.v1.My.Create, V1StoreCreatedDomainEventHandlers, SimulateSomeBusinessHandler, StoreCreatedIntegrationEventPublishingHandler, V1StoreAddressUpdatedDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreCreatedDomainEvent (+17 more)

### Community 173 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

### Community 174 - "ICollection"
Cohesion: 0.11
Nodes (16): ActorNames, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, UserDisplayCacheEntry, RequestBody, FirstDeadline (+8 more)

### Community 175 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.21
Nodes (3): ProblemDetailsExtensions, RetryAfterHeaderExtensions, RateLimitingMiddleware

### Community 176 - "Response"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Response, EmailVerificationToken, IsRegistered

### Community 177 - "StatusSnapshot"
Cohesion: 0.29
Nodes (7): StatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 179 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 180 - "WorkbookReader.ReadRows"
Cohesion: 0.12
Nodes (4): StringExtensions, CsvWriter, WorkbookReader, FormulaGuard

### Community 181 - "RabbitMqOptions"
Cohesion: 0.17
Nodes (12): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+4 more)

### Community 182 - "RequestBody"
Cohesion: 0.67
Nodes (3): RequestBody, ProviderReference, TargetStatus

### Community 183 - "ProductImportJob"
Cohesion: 0.13
Nodes (14): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+6 more)

### Community 184 - "EmailOptions.cs"
Cohesion: 0.17
Nodes (11): EmailOptionsValidator, EmailProvider, Brevo, Dummy, None, EmailTemplate, HtmlBody, Subject (+3 more)

### Community 185 - "ReleaseReconcileOutcome"
Cohesion: 0.25
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 186 - "INotificationsDbContext"
Cohesion: 0.17
Nodes (11): ResxLocalizationOptions, DefaultCulture, SupportedCultures, SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, INotificationsDbContext (+3 more)

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.23
Nodes (7): StockBulkAdjustRowError, AdjustmentRow, RowParser, BatchSummary, RowResult, Adjusted, SheetRow

### Community 188 - "JobStatus"
Cohesion: 0.33
Nodes (5): JobStatus, Failed, Queued, Running, Succeeded

### Community 190 - "ProviderStatusSnapshot"
Cohesion: 0.29
Nodes (7): ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 191 - "FeatureFlags"
Cohesion: 0.33
Nodes (5): FeatureFlags, Checkout, IAM, Notifications, Products

### Community 192 - "Request"
Cohesion: 0.29
Nodes (6): Request, ApiCredential, BaseUrl, Provider, StoreId, RequestValidator

### Community 193 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 194 - "ServiceAccountTokenCache"
Cohesion: 0.21
Nodes (5): IServiceAccountTokenProvider, ServiceAccountTokenCache, AccessToken, ExpiresAt, ServiceAccountTokenProvider

### Community 195 - "Attribute"
Cohesion: 0.16
Nodes (8): Common.Domain.DataProtection, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute

### Community 196 - "Uri"
Cohesion: 0.23
Nodes (4): Products.Endpoints.Products.v1.AddImage, Response, Id, Url

### Community 197 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 199 - "IReadOnlyList"
Cohesion: 0.09
Nodes (12): KeycloakUser, KeycloakUserPage, RequestBody, ExpiresAt, Name, Scopes, GetUsersInRolePageRequestHandler, RoleMember (+4 more)

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.13
Nodes (7): ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 205 - "ProductImportJobRunner"
Cohesion: 0.19
Nodes (3): ProductImportJobId, ProductImportJobRunner, Slice

### Community 210 - "BulkImportOptions"
Cohesion: 0.20
Nodes (7): BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, RequestBodyLimitMetadata, MaxBodyBytes

### Community 211 - "Request"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 212 - "ReservationStatus"
Cohesion: 0.20
Nodes (8): ReservationStatus, Active, Committed, Expired, Released, RequiresReconciliation, Unknown, ReservationStatusTransitions

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 214 - "AuditLogOptions"
Cohesion: 0.29
Nodes (6): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator

### Community 215 - "VerifyPhoneOtpResponse"
Cohesion: 0.23
Nodes (8): OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse, VerifyPhoneOtpResponseExtensions, VerifyPhoneOtpRequestHandler

### Community 216 - "Request"
Cohesion: 0.17
Nodes (12): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken (+4 more)

### Community 217 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 218 - "IResxLocalizer"
Cohesion: 0.04
Nodes (34): Products.Endpoints.Products.v1.ListImports, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, IAM.Endpoints.ApiKeys.v1.List, RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, Request, RequestValidator (+26 more)

### Community 219 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 220 - "Commit/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockReservations.v1.Commit, Request, Body, Id, RequestBody, ProviderReference, RequestBodyValidator, RequestValidator

### Community 221 - "Response"
Cohesion: 0.18
Nodes (9): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent, LastAccessAt (+1 more)

### Community 222 - "ProductTemplateId"
Cohesion: 0.07
Nodes (25): Products.Endpoints.ProductTemplates.v1.Create, ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId (+17 more)

### Community 223 - "RowOutcome"
Cohesion: 0.40
Nodes (5): RowOutcome, Created, Rejected, Unchanged, Updated

### Community 224 - "IInventoryDbContext"
Cohesion: 0.06
Nodes (24): IIntegrationEventOutbox, IInventoryDbContext, ProductSummaries, StockBulkAdjustJobs, StockLevels, StockMovements, StockPushDirtyItems, StockReservations (+16 more)

### Community 226 - "ChangeLowStockThreshold/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 227 - "SecretProtector"
Cohesion: 0.11
Nodes (8): SecretGenerator, SecretProtector, Endpoint, Endpoint, Response, Id, WebhookPath, WebhookSecret

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "Endpoint.ListSessions"
Cohesion: 0.33
Nodes (5): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, Endpoint, GetDeviceSessionsRequestHandler

### Community 230 - "FullTextSearchOptions"
Cohesion: 0.05
Nodes (38): Project Instructions (CLAUDE.md), 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids (+30 more)

### Community 231 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 232 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 233 - "Approve/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "Endpoint.RegisterAsync"
Cohesion: 0.11
Nodes (16): UserSignedInIntegrationEvent, ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected, ProvisionUserResponse (+8 more)

### Community 236 - "Request"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg (+3 more)

### Community 237 - "ProviderStatusResolution"
Cohesion: 0.22
Nodes (4): ProviderStatusMap, ProviderStatusResolution, Mapped, Unrecognized

### Community 238 - "Error"
Cohesion: 0.06
Nodes (27): Inventory.Domain.StockLevels.Errors, Error, Key, ParameterName, StatusCode, SubErrors, Value, ApiKeyErrors (+19 more)

### Community 240 - "Response"
Cohesion: 0.20
Nodes (10): Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId, ProviderReference, ProviderStatus, Quantity (+2 more)

### Community 241 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 244 - "Response"
Cohesion: 0.25
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 246 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 247 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 249 - "PersonalDataRedaction"
Cohesion: 0.14
Nodes (3): NullListElementRefusal, StronglyTypedIdBinder, PersonalDataRedaction

### Community 250 - "AlertRecipient"
Cohesion: 0.29
Nodes (5): AlertRecipient, Email, LastSeenOn, UserId, AlertRecipientConfiguration

### Community 252 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 261 - "IModule"
Cohesion: 0.08
Nodes (18): IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, StringExtensions, NotificationsModule (+10 more)

### Community 262 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 263 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 266 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 269 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 270 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 271 - "Endpoint.MapEndpoint"
Cohesion: 0.40
Nodes (3): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, Response, IsRegistered

### Community 272 - "DatabaseOptions.cs"
Cohesion: 0.50
Nodes (3): DatabaseOptions, ConnectionString, DatabaseOptionsValidator

### Community 273 - "SecurityHeadersOptions.cs"
Cohesion: 0.50
Nodes (3): SecurityHeadersOptions, Headers, SecurityHeadersOptionsValidator

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 278 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 279 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 281 - "Common.Infrastructure.Extensions"
Cohesion: 0.07
Nodes (21): Common.Endpoints.Versioning, Common.Infrastructure.RateLimiting, Products.Infrastructure.RateLimiting, Products.Endpoints.Products, IAM.Endpoints, Common.Infrastructure.Extensions, IAM.Endpoints.Otp.VersionNeutral, Products.Endpoints (+13 more)

### Community 284 - "ProductId"
Cohesion: 0.09
Nodes (16): V1ProductImageRemovedDomainEventHandlers, RemovedImageObjectOrphanedIntegrationEventPublishingHandler, V1ProductImagesRemovedWithProductDomainEventHandlers, ProductImageObjectsOrphanedIntegrationEventPublishingHandler, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage, ContentType (+8 more)

### Community 285 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 286 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 287 - "Request"
Cohesion: 0.67
Nodes (3): Request, ProductId, Status

### Community 289 - "Request"
Cohesion: 0.40
Nodes (4): Request, File, Id, RequestValidator

### Community 291 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 294 - "WarehouseConnectionResponse"
Cohesion: 0.18
Nodes (8): Endpoint, Endpoint, Endpoint, WarehouseConnectionResponse, BaseUrl, Provider, Status, StoreId

### Community 295 - "Setup"
Cohesion: 0.10
Nodes (6): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, Setup, ModuleRegistry

### Community 296 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 298 - "RowOutcome"
Cohesion: 0.67
Nodes (3): RowOutcome, Adjusted, Rejected

### Community 299 - "Request"
Cohesion: 0.40
Nodes (4): Request, Body, Id, RequestValidator

### Community 301 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 302 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 304 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 309 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 316 - "Common.Application.Options"
Cohesion: 0.03
Nodes (52): Common.Infrastructure.Modules, Notifications.Application.Otp, Common.Infrastructure.Persistence, Notifications.Application.Sms, Notifications.Infrastructure.Devices, Notifications.Application.Push, Notifications.Infrastructure.Email, Notifications.Infrastructure.Alerts (+44 more)

### Community 317 - "WarehouseAddressPolicy"
Cohesion: 0.29
Nodes (4): Connect a store to a warehouse system, Queued work: accept, queue, poll, Your first requests, WarehouseAddressPolicy

### Community 323 - "fluentvalidation"
Cohesion: 0.05
Nodes (37): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Inventory.Endpoints.StockReservations.v1.My.Search, IAM.Domain.Users, IAM.Endpoints.Otp.VersionNeutral.SendForLogin (+29 more)

## Knowledge Gaps
- **1402 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1397 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2102 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **76 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `Inventory.Application.Persistence`, `Common.Domain.ResultMonad`, `system_text`, `S3ObjectStoreCore.cs`, `ResiliencyOptions`, `Baseline`, `microsoft_entityframeworkcore`, `IamModule.MapEndpoints`, `ValidationContextExtensions.IsProduction`, `Setup.AddWarehouseGatewayInfrastructure`, `Common.InterModuleRequests.Contracts`, `Setup.Logger.cs`, `SecretSettingNames`, `PushOptions`, `HttpContext`, `Host.Swagger`, `CustomValidator`, `OutboxOptions.cs`, `EmailOptions.cs`, `Attribute`, `CorsOptions`, `AuditLogOptions`, `IResxLocalizer`, `DevicesOptions`, `DatabaseOptions.cs`, `SecurityHeadersOptions.cs`, `ReverseProxyOptions`, `Common.Infrastructure.Extensions`, `Setup`, `fluentvalidation`?**
  _High betweenness centrality (0.050) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1402 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `EntryPoints.Of` be split into smaller, more focused modules?**
  _Cohesion score 0.14 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Task` to `IPrivateObjectStore`, `KeycloakTokenClient`, `Endpoint.SearchAsync`, `StockLevel`, `IInterModuleRequestClient`, `IDbContext`, `StockBulkAdjustJobRunner`, `DefaultIdType`, `ICaptchaService`, `Task`, `BrevoEmailGateway`, `ApplicationUserId`, `IamModule.MapEndpoints`, `RowResult`, `List`, `IIntegrationEventOutbox.Collect`, `Persistence conventions`, `Result`, `Product`, `ProductExportJobRunner`, `IKeycloakAdminClient`, `WarehouseHttpGateway`, `Store`, `GrantedPermissionReader`, `Store.RemoveProduct`, `WarehouseConnectionId`, `NetGsmSmsGateway`, `SmsOtpDispatchOutcome`, `DateTimeOffset`, `Task`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `EmailOtpDispatchOutcome`, `ReCaptchaService`, `ProductImportJobRunner`, `VerifyPhoneOtpResponse`, `ProductTemplateId`, `IInventoryDbContext`, `Refusals.Note`, `SecretProtector`, `Endpoint.ListSessions`, `Endpoint.RegisterAsync`, `Error`, `StockReservation.ResolveReadOnly`, `IResult`, `ProductId`?**
  _High betweenness centrality (0.050) - this node is a cross-community bridge._
- **Should `Inventory.Application.Persistence` be split into smaller, more focused modules?**
  _Cohesion score 0.03259321323837453 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUserId` connect `ApplicationUserId` to `IPrivateObjectStore`, `KeycloakTokenClient`, `ApiKeyResponse`, `DeviceRegistration`, `IInterModuleRequestClient`, `AuditableEntityResponse`, `AdminRepresentations.cs`, `Task`, `DeviceRegistryReconciliationService`, `system_text_json_serialization`, `List`, `AuditableEntity`, `IIntegrationEventOutbox.Collect`, `StockMovement`, `IOptions`, `PaginationRequest`, `EntityTypeBuilder`, `InventoryDbContext`, `ILogger`, `AlertRecipientsReconciliationJob.FetchPageAsync`, `ProductExportJobRunner`, `IKeycloakAdminClient`, `StoreAccessReconciliationJob`, `Response`, `JobRow`, `Store`, `GrantedPermissionReader`, `JsonSerializerOptions`, `IAuditableEntity`, `ApiKeyTokenExchanger`, `Seeder`, `DateTimeOffset`, `Task`, `StoreId`, `ICollection`, `ProductImportJob`, `INotificationsDbContext`, `IReadOnlyList`, `Request`, `IInventoryDbContext`, `Endpoint.ListSessions`, `Endpoint.RegisterAsync`, `Error`, `AlertRecipient`?**
  _High betweenness centrality (0.039) - this node is a cross-community bridge._
- **Should `IReadOnlyList` be split into smaller, more focused modules?**
  _Cohesion score 0.07265306122448979 - nodes in this community are weakly interconnected._