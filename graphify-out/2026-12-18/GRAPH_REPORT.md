# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-18)

## Corpus Check
- 980 files · ~213,208 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7592 nodes · 23032 edges · 341 communities (257 shown, 84 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 2024 edges (avg confidence: 0.83)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `25342e9f`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevel
- DateTimeOffset
- Common.Application.Options
- IReadOnlyList
- ObservabilityOptions
- StockReservationId
- microsoft_extensions_logging
- IPrivateObjectStore
- ProductAttribute
- Result
- Common.Domain.ResultMonad
- Evaluator
- ProductId
- Response
- BrevoEmailGateway
- AuditableEntity
- OtpOptions
- ResultToResponseTransformer.cs
- Common.Application.Jobs
- FullTextSearchOptions
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- DomainEvent
- InventoryOptions
- ProductImportJobRunner
- Baseline
- Endpoint.PageMovementsAsync
- GrantedPermissionReader
- Error
- EntryPoints.Of
- IDbContext
- Response
- AuditableEntityResponse
- OutboxMessage
- BackgroundJobsOptions
- KeycloakAdminClient.SendAsync
- microsoft_entityframeworkcore
- ObservabilityOptions
- KeycloakPermissionPolicyProvider
- Result
- Tracer
- Endpoint.SearchAsync
- IReadOnlyList
- OutboxOptions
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
- IInterModuleRequest
- Cross-Module Reference Violation
- Request
- ProductImportJobRunner.SaveBatchAsync
- KeycloakAdminClient
- InventoryDbContext
- IReadOnlyList
- Inventory
- PolicyEvaluation
- EmailOptions
- BehaviorTracer.Analysis
- Response
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- RequestBody
- Your first requests
- EffectKind
- JsonApiWarehouseGateway
- AsNoTracking Coverage Check
- InterModuleRequestOptions
- StockReservation.Reserve
- FirebasePushGateway
- KeycloakOptions
- BaseDbContext
- Setup.AddModuleDbContext
- Request
- IOptions
- PaginationRequest
- EntityTypeBuilder
- Inventory.Domain.WarehouseConnections
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- KeycloakAdminClient.UpdateUserAsync
- Dictionary
- InventoryModule.AddServices
- Products/v1/Update/Request.cs
- IAutoMigrateMarker.cs
- ReservationStatus
- RequestLoggingOptions
- StoreId
- InterModuleRequestHandler
- Response
- Request
- SetPackageDimensions/Request.cs
- Uri
- NotificationsTelemetry
- StockBulkAdjustJobRunner
- Endpoint.EndpointsByScope
- Response
- Common.InterModuleRequests.Contracts
- RouteGroupBuilder
- SolutionReflection
- IKeycloakApiKeyStore
- Common.Domain
- ProtocolMapperRepresentation
- AuthorizationOperationFilter.Apply
- Setup.AddCustomSwagger
- Receive/Request.cs
- KeyedResiliencePipelines
- ResxLocalizationOptions
- CurrentUser
- CancellationToken
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- IamModule.MapEndpoints
- Commit/Request.cs
- ProductsOptions
- OptionsSource
- WebhookDelivery
- ReservationStatusTransitions
- RateLimitingMiddleware.WriteTooManyRequestsToResponse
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
- OutboxOptions.cs
- Response
- List
- IApplicationBuilder
- Response
- JsonSerializerOptions
- NotificationsModule.cs
- WarehouseAddressPolicy
- README (Boilerplate Overview)
- NetGsmSmsGateway
- Reserve/Request.cs
- ApplicationUserId
- SmsOptions
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- DomainEventConverter
- JwtBearerConfigureOptions
- Stores/v1/Update/Request.cs
- Host.Swagger
- SmsOtpDispatchOutcome
- FixedWindow
- CustomValidator
- NotificationsHub
- Result
- IEnumerable
- AuditableEntityResponse
- Notifications.Application/IAssemblyReference.cs
- AlertRecipientsReconciliationJob
- Store
- StronglyTypedIdHelper.TryDeserialize
- RequestBody
- Request
- Dictionary
- KeycloakPermissionClient.ListPermissionsAsync
- FlagsEnumDocumentFilter.CombinedValue
- AuditLogOptions
- Request
- RabbitMqOptions
- ProductsOptions
- ProductsDbContext
- ChunkEncodingFreeS3Client
- Response
- StockBulkAdjustJobRunner.SaveBatchAsync
- Request
- ProductTemplateId
- IReceiveEndpointConfigurator
- ChangeLowStockThreshold/Request.cs
- Response
- Response
- Keycloak realm as code
- PersonalDataRedaction.cs
- Response
- SetAttributes/Request.cs
- ResiliencyOptions
- Pagination and search
- Setup
- KeycloakScopes
- ReCaptchaService
- CachingOptions.cs
- Setup.AddPersistence
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- RouteHandlerBuilderExtensions.TransformResultToNoContentResponse
- Endpoint.EndpointsByScope
- ResolveReadOnly/Request.cs
- CorsOptions
- KeycloakAdminClient.GetUserSessionsAsync
- Response
- ApiKeyResponse
- SecretProtector
- IResxLocalizer
- BulkAdjust/Request.cs
- NonEffectList
- ReleaseReconcileOutcome
- SmsMessage
- Observed
- IServiceProvider
- StockLevelId
- DisableChunkEncodingHandler
- Platform building blocks
- SendForEmail/Request.cs
- ProductTemplates/v1/Create/Request.cs
- Key decisions
- ProjectionUpsertOutcome
- SearchLanguageResolver
- Approve/Request.cs
- ApplicationUserId
- ProviderStatusSnapshot
- StatusSnapshot
- Endpoint.MapEndpoint
- Request
- ResultTelemetryExtensions
- Endpoint.MapEndpoint
- ProductTemplates/v1/Deactivate/Request.cs
- Response
- Persistence conventions
- Activate/Request.cs
- DevicesOptions
- Setup.AddResilientHttpClient
- StockReservation.MirrorProviderStatus
- IAM.Domain
- StronglyTypedIdBinder.cs
- EmailOtpDispatchOutcome
- TimeProvider
- ModulesOptions.cs
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- StockReservation.ResolveReadOnly
- ConstraintViolationExtensions.SaveChangesDetectingConflictAsync
- DatabaseOptions.cs
- WarehouseOutcomeUnknownException
- WorkbookReader.ReadRows
- Inventory.Application/IAssemblyReference.cs
- GlobalExceptionHandlingMiddleware
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- RouteGroupBuilder
- PaginationQueryableExtensions
- Response
- Request
- WarehouseConnectionId
- ReverseProxyOptions
- Request
- Response
- Tokens/VersionNeutral/Setup.cs
- WarehouseAddressRefusedException
- Users/VersionNeutral/Setup.cs
- HealthCheckOptions
- Request
- Request
- Response
- FormulaGuard
- Request
- RouteParameters
- Request
- ProvisionUserRequestHandler
- Request
- Request
- Request
- Request
- Response
- Response
- Request
- Request
- Request
- Request
- Request
- Request
- Request
- StockLevelErrors.cs
- IAM.Endpoints
- Response
- Products.Endpoints
- ObjectStorageRetryMode
- IResult
- KeycloakPaths
- Request
- Request
- RequestBody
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
3. `Common.Domain.ResultMonad` - 198 edges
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

## Communities (341 total, 84 thin omitted)

### Community 0 - "StockLevel"
Cohesion: 0.07
Nodes (27): V1StockQuantityChangedDomainEventExtensions, StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId (+19 more)

### Community 1 - "DateTimeOffset"
Cohesion: 0.05
Nodes (29): ServiceAccountTokenCache, AccessToken, ExpiresAt, V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderEventTimeRecordedDomainEvent, V1StockReservationProviderStatusUnrecognizedDomainEvent, V1StockReservationReleaseAttemptConfirmedDomainEvent (+21 more)

### Community 2 - "Common.Application.Options"
Cohesion: 0.03
Nodes (41): Common.Infrastructure.Modules, Notifications.Application.Otp, Notifications.Application.Sms, IAM.Infrastructure.Auth.ApiKeys, Inventory.Infrastructure.IntegrationEventHandlers, Common.Application.Persistence.Inbox, Common.Endpoints.Versioning, Notifications.Infrastructure.Email (+33 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.10
Nodes (19): DiscoveredEntries, EntryDiscovery, EntryPoint, MethodBody, ScheduledJobDiscovery, CardWriter, BehaviorCard, BehaviorCardsDocument (+11 more)

### Community 5 - "ObservabilityOptions"
Cohesion: 0.07
Nodes (24): Adding a module or a feature, ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink (+16 more)

### Community 6 - "StockReservationId"
Cohesion: 0.05
Nodes (14): Dirty set and lease, IWarehouseGateway, WarehouseStockQuantity, StockReservationId, DummyWarehouseGateway, DummyWarehouseState, HoldEnvelope, WarehouseHttpGateway (+6 more)

### Community 7 - "microsoft_extensions_logging"
Cohesion: 0.03
Nodes (27): Common.Infrastructure.Persistence.Inbox, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence.Seeding, Inventory.Endpoints, Notifications.Infrastructure.Alerts, Common.Application.Persistence, Outbox, Common.Application.BackgroundJobs (+19 more)

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.05
Nodes (16): Object storage, IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore (+8 more)

### Community 9 - "ProductAttribute"
Cohesion: 0.25
Nodes (4): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, ProductAttribute

### Community 10 - "Result"
Cohesion: 0.04
Nodes (7): IBackgroundJobs, FeatureFlagResultExtensions, AsyncExtensions, SyncExtensions, BackgroundJobsService, StockCounterWriter, ProductsSearchCacheExtensions

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (47): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Products.Infrastructure.Persistence, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Common.Application.Search, Products.Application.Exports, Products.Endpoints.Stores (+39 more)

### Community 12 - "Evaluator"
Cohesion: 0.11
Nodes (9): Evaluator, Frame, Locals, ThisType, Variables, ConstantValue, ObjectValue, UnknownValue (+1 more)

### Community 13 - "ProductId"
Cohesion: 0.08
Nodes (17): GetProductRequest, GetProductResponse, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, V1ProductSkuAssignedDomainEvent, ProductId, ProductImage, ContentType (+9 more)

### Community 14 - "Response"
Cohesion: 0.05
Nodes (39): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email (+31 more)

### Community 15 - "BrevoEmailGateway"
Cohesion: 0.10
Nodes (17): IEmailGateway, BrevoEmailGateway, SendContact, Email, Name, SendErrorBody, Code, Message (+9 more)

### Community 16 - "AuditableEntity"
Cohesion: 0.10
Nodes (18): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version (+10 more)

### Community 17 - "OtpOptions"
Cohesion: 0.05
Nodes (29): CacheKeys, For, OtpCacheEntry, OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length (+21 more)

### Community 18 - "ResultToResponseTransformer.cs"
Cohesion: 0.11
Nodes (5): Common.Application.EndpointFilters, ProblemResponse, ResultToAcceptedResponseTransformer, ResultToCreatedResponseTransformer, StringLocalizerExtensions

### Community 19 - "Common.Application.Jobs"
Cohesion: 0.08
Nodes (12): Products.Infrastructure.Spreadsheets, Products.Infrastructure.Imports, Products.Endpoints.Products.v1.Import, Products.Application.Imports, Common.Application.Jobs, Common.Infrastructure.Storage, Inventory.Application.BulkAdjustments, Inventory.Endpoints.StockLevels.v1.BulkAdjust (+4 more)

### Community 20 - "FullTextSearchOptions"
Cohesion: 0.20
Nodes (11): Full-Text Search, Gotchas, Non-goals, The problem, What the options control, and what they do not, FullTextSearchOptions, CultureToConfig, DefaultConfig (+3 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.05
Nodes (15): ImageSignature, HmacSignatureVerifier, RequestResponseBodyLoggingMiddleware, BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length (+7 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.08
Nodes (20): AlertRecipient, Email, LastSeenOn, UserId, DeviceRegistration, ClientId, DeviceId, DeviceName (+12 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.04
Nodes (53): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+45 more)

### Community 24 - "DomainEvent"
Cohesion: 0.06
Nodes (25): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+17 more)

### Community 25 - "InventoryOptions"
Cohesion: 0.05
Nodes (34): InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays, MaxOccurrencesPerSeries (+26 more)

### Community 26 - "ProductImportJobRunner"
Cohesion: 0.12
Nodes (9): Job rows, IBackgroundUserContext, UserId, BackgroundUserContext, UserId, ProductImportRequestedIntegrationEvent, ProductImportJobId, ProductImportJobRunner (+1 more)

### Community 27 - "Baseline"
Cohesion: 0.07
Nodes (21): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, Conventions, AuditResult, AuditRun, Findings (+13 more)

### Community 28 - "Endpoint.PageMovementsAsync"
Cohesion: 0.16
Nodes (9): CollectionExtensions, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, UserDisplayCacheEntry, Endpoint, Response (+1 more)

### Community 29 - "GrantedPermissionReader"
Cohesion: 0.15
Nodes (4): IKeycloakPermissionClient, GrantedPermissionReader, AccessTokenReader, KeycloakPermissionAuthorizationHandler

### Community 30 - "Error"
Cohesion: 0.07
Nodes (25): Error, Key, ParameterName, StatusCode, SubErrors, Value, CaptchaErrors, ApiKeyErrors (+17 more)

### Community 31 - "EntryPoints.Of"
Cohesion: 0.12
Nodes (6): SecretSettingNames, SecretNames, EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint

### Community 32 - "IDbContext"
Cohesion: 0.15
Nodes (7): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database

### Community 33 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 34 - "AuditableEntityResponse"
Cohesion: 0.05
Nodes (36): StoreStatus, Active, Inactive, PendingApproval, Suspended, Endpoint, Response, Address (+28 more)

### Community 35 - "OutboxMessage"
Cohesion: 0.06
Nodes (24): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+16 more)

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.11
Nodes (13): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, ICoreModule, BackgroundJobsModule (+5 more)

### Community 37 - "KeycloakAdminClient.SendAsync"
Cohesion: 0.09
Nodes (17): KeycloakUser, KeycloakUserPage, CredentialRepresentation, Temporary, Type, Value, UserRepresentation, Attributes (+9 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.09
Nodes (12): Products.Infrastructure.InterModuleRequestHandlers, Inventory.Infrastructure.Persistence.EntityConfigurations, Notifications.Domain.Devices, Inventory.Infrastructure.StockCounters, Common.Application.Persistence.Outbox, Common.Infrastructure.EventBus, Notifications.Domain.Alerts, Common.Infrastructure.Persistence.EntityConfigurations (+4 more)

### Community 40 - "KeycloakPermissionPolicyProvider"
Cohesion: 0.14
Nodes (4): KeycloakPermission, KeycloakPermissionPolicyProvider, KeycloakPermissionRequirement, Permission

### Community 41 - "Result"
Cohesion: 0.17
Nodes (4): Result, Error, IsFailure, Value

### Community 42 - "Tracer"
Cohesion: 0.12
Nodes (10): MethodResolver, Tracer, Run, Effects, Stack, Suppressed, Visits, Scope (+2 more)

### Community 43 - "Endpoint.SearchAsync"
Cohesion: 0.29
Nodes (6): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, Request, ProductName, SearchProductsByTermRequestHandler

### Community 44 - "IReadOnlyList"
Cohesion: 0.12
Nodes (12): ApiOperation, Route, ApiOperations, AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry (+4 more)

### Community 45 - "OutboxOptions"
Cohesion: 0.05
Nodes (33): How modules fit together, Modules, Notifications, Outbox, OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds (+25 more)

### Community 46 - "ProcessedMessage"
Cohesion: 0.16
Nodes (6): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, ProjectionUpsertExtensions, ProcessedMessageConfiguration

### Community 48 - "Request"
Cohesion: 0.29
Nodes (7): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord

### Community 49 - "ProgramIndex"
Cohesion: 0.13
Nodes (6): HandlerEntry, Implementation, ProgramIndex, AllHandlers, Bodies, HubMethods

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "Response"
Cohesion: 0.11
Nodes (17): ProductExportJob, FileName, ObjectKey, StoreId, ProductExportJobId, Response, FailureKey, FileName (+9 more)

### Community 52 - "CaptchaOptions"
Cohesion: 0.15
Nodes (13): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+5 more)

### Community 53 - "Setup.AddNotificationsSignalR"
Cohesion: 0.11
Nodes (6): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup, Setup, Setup, SubjectUserIdProvider

### Community 54 - "RedisFixedWindowRateLimiter"
Cohesion: 0.17
Nodes (6): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration, RetryAfterHeaderExtensions

### Community 55 - "AlertRecipientsReconciliationJob"
Cohesion: 0.18
Nodes (7): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, AlertRecipientsCursor

### Community 56 - "IInterModuleRequest"
Cohesion: 0.09
Nodes (18): IInterModuleRequest, GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, SecurityAlertType (+10 more)

### Community 58 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 59 - "ProductImportJobRunner.SaveBatchAsync"
Cohesion: 0.09
Nodes (27): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+19 more)

### Community 60 - "KeycloakAdminClient"
Cohesion: 0.12
Nodes (11): CreatedKeycloakApiKey, IServiceAccountTokenProvider, KeycloakAdminClient, ClientRepresentation, Attributes, ClientId, Enabled, Id (+3 more)

### Community 61 - "InventoryDbContext"
Cohesion: 0.07
Nodes (25): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+17 more)

### Community 62 - "IReadOnlyList"
Cohesion: 0.08
Nodes (17): RequestBody, ExpiresAt, Name, Scopes, GrantedPermissionSet, Options, AuditInput, Card (+9 more)

### Community 63 - "Inventory"
Cohesion: 0.03
Nodes (65): Inventory, Transactional outbox and inbox, DomainEventHandlerBase, IIntegrationEventOutbox, IntegrationEventOutbox, HasPending, ICoalescableIntegrationEvent, CoalesceKey (+57 more)

### Community 64 - "PolicyEvaluation"
Cohesion: 0.07
Nodes (29): ReferenceGenerators.Authorization, AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name, Holders (+21 more)

### Community 65 - "EmailOptions"
Cohesion: 0.09
Nodes (24): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+16 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.10
Nodes (13): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ProjectCompilation, LoadedProgram, WorkspaceLoader, EachItem (+5 more)

### Community 67 - "Response"
Cohesion: 0.22
Nodes (6): Inventory.Endpoints.StockLevels.v1.DailyTotals, Response, CommittedReservations, CommittedUnits, Day, Endpoint

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.29
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "RequestBody"
Cohesion: 0.06
Nodes (29): Inventory.Endpoints.StockLevels.v1.Adjust, Products.Endpoints.Products.v1.My.Update, Request, Body, Id, RequestBody, Quantity, Reason (+21 more)

### Community 71 - "Your first requests"
Cohesion: 0.40
Nodes (5): Connect a store to a warehouse system, Getting started, Queued work: accept, queue, poll, Troubleshooting, Your first requests

### Community 72 - "EffectKind"
Cohesion: 0.07
Nodes (25): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, CandidateKind, GatewayLikeInterface, HttpClientUser, MakerOfListedObjects (+17 more)

### Community 73 - "JsonApiWarehouseGateway"
Cohesion: 0.14
Nodes (8): FormApiWarehouseGateway, HoldResult, JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 75 - "InterModuleRequestOptions"
Cohesion: 0.12
Nodes (11): Inter-module requests, InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestHandlerDefinition (+3 more)

### Community 77 - "FirebasePushGateway"
Cohesion: 0.18
Nodes (4): IPushGateway, DummyPushGateway, FirebasePushGateway, Setup

### Community 78 - "KeycloakOptions"
Cohesion: 0.10
Nodes (21): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+13 more)

### Community 79 - "BaseDbContext"
Cohesion: 0.15
Nodes (9): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, BaseDbContext, AuditLog (+1 more)

### Community 80 - "Setup.AddModuleDbContext"
Cohesion: 0.14
Nodes (10): IInboxCleanupTarget, ModuleName, ApplyAuditingInterceptor, ApplySearchLanguageInterceptor, Setup, Setup, Setup, InboxStore (+2 more)

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "IOptions"
Cohesion: 0.04
Nodes (40): IAM, Projections and reconciliation, IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration (+32 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.02
Nodes (83): Products.Endpoints.Products.v1.ListImports, Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, Inventory.Endpoints.WarehouseConnections.v1.My.Search, PaginationRequest, After, IncludeTotal, PageNumber (+75 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.14
Nodes (9): AuditableEntityConfiguration, JobRowConfiguration, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StockReservationConfiguration, WarehouseConnectionConfiguration, ProductConfiguration, ProductImportJobConfiguration (+1 more)

### Community 85 - "Inventory.Domain.WarehouseConnections"
Cohesion: 0.04
Nodes (25): Inventory.Domain.WebhookDeliveries, Inventory.Endpoints.StockLevels.v1.Search, Inventory.Application.WarehouseConnections, Inventory.Endpoints.StockReservations.v1.ReserveSeries, Inventory.Domain.WarehouseConnections.Errors, Inventory.Infrastructure.InterModuleRequestHandlers, Inventory.Domain.StockCounters, Inventory.Application.ProductSummaries (+17 more)

### Community 86 - "ILogger"
Cohesion: 0.03
Nodes (25): ActorNames, EventDispatcher, AuditLogRetentionJobRegistrar, AuditLogRetentionService, DatabaseSeederOrchestrator, MigrationGuard, OutboxSaveHelper, SeedingCompletionTracker (+17 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.06
Nodes (23): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator, Name (+15 more)

### Community 89 - "KeycloakAdminClient.UpdateUserAsync"
Cohesion: 0.13
Nodes (11): UpdateKeycloakUser, ErrorRepresentation, Error, ErrorDescription, ErrorMessage, Field, GroupRepresentation, Id (+3 more)

### Community 90 - "Dictionary"
Cohesion: 0.12
Nodes (11): StaleScenarioAudit, TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames (+3 more)

### Community 91 - "InventoryModule.AddServices"
Cohesion: 0.13
Nodes (7): Setup, Setup, Setup, Setup, Setup, Setup, Setup

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 94 - "ReservationStatus"
Cohesion: 0.22
Nodes (7): ReservationStatus, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 95 - "RequestLoggingOptions"
Cohesion: 0.21
Nodes (8): RequestLoggingOptions, ExcludedPathPrefixes, LogQueryString, LogRequestBody, LogResponseBody, RequestBodyLogLimitBytes, ResponseBodyLogLimitBytes, RequestLoggingPathPostConfigure

### Community 96 - "StoreId"
Cohesion: 0.09
Nodes (10): V1StoreAddressUpdatedDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreDeactivatedDomainEvent, V1StoreDeactivatedWithStockOnHandDomainEvent, StoreId, Request, Id, ProductId (+2 more)

### Community 97 - "InterModuleRequestHandler"
Cohesion: 0.11
Nodes (13): IInterModuleRequestHandler, InterModuleRequestHandler, GetStockLevelRequest, GetStockLevelResponse, OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts (+5 more)

### Community 98 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 99 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 100 - "SetPackageDimensions/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg (+3 more)

### Community 101 - "Uri"
Cohesion: 0.20
Nodes (4): Products.Endpoints.Products.v1.AddImage, Response, Id, Url

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.09
Nodes (8): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, NotificationsTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 103 - "StockBulkAdjustJobRunner"
Cohesion: 0.18
Nodes (4): StockBulkAdjustRequestedIntegrationEvent, StockBulkAdjustJobId, StockBulkAdjustJobRunner, Slice

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.18
Nodes (11): IAM.Endpoints.ApiKeys.v1.ListScopes, Response, Description, Endpoints, Mode, Name, Resource, ScopeEndpoint (+3 more)

### Community 105 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.05
Nodes (29): Common.Endpoints, IAM.Infrastructure.Keycloak.Representations, Common.Application.FeatureManagement, IAM.Endpoints.Otp, Notifications.Application.Persistence, IAM.Domain.Captcha, Common.InterModuleRequests.IAM, Common.InterModuleRequests.Contracts (+21 more)

### Community 107 - "RouteGroupBuilder"
Cohesion: 0.06
Nodes (31): LogRedactionExtensions, LogRedactionMetadata, ApiKeySecretResponse, Id, Key, Endpoint, Endpoint, Endpoint (+23 more)

### Community 108 - "SolutionReflection"
Cohesion: 0.13
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 109 - "IKeycloakApiKeyStore"
Cohesion: 0.13
Nodes (9): IKeycloakApiKeyStore, KeycloakApiKey, KeycloakApiKeyPage, NewKeycloakApiKey, UpdateKeycloakApiKey, ApiKeyIdRequest, Id, ScopeGrant (+1 more)

### Community 110 - "Common.Domain"
Cohesion: 0.07
Nodes (12): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Inventory.Application.StockReservations.DomainEventHandlers.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1 (+4 more)

### Community 111 - "ProtocolMapperRepresentation"
Cohesion: 0.18
Nodes (10): EventRepresentation, Time, ProtocolMapperRepresentation, Config, Id, Name, Protocol, ProtocolMapper (+2 more)

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.23
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "Setup.AddCustomSwagger"
Cohesion: 0.24
Nodes (4): FlagsEnumSchemaFilter, NullableReferenceSchemaFilter, ProblemDetailsSchemaFilter, StronglyTypedIdSchemaFilter

### Community 114 - "Receive/Request.cs"
Cohesion: 0.21
Nodes (9): Inventory.Endpoints.StockLevels.v1.Receive, Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator (+1 more)

### Community 115 - "KeyedResiliencePipelines"
Cohesion: 0.16
Nodes (3): HttpClientKeyedExtensions, KeyedResiliencePipelines, WarehouseResiliencePipelines

### Community 116 - "ResxLocalizationOptions"
Cohesion: 0.33
Nodes (5): Localization, ResxLocalizationOptions, DefaultCulture, SupportedCultures, ResxLocalizationOptionsValidator

### Community 117 - "CurrentUser"
Cohesion: 0.13
Nodes (10): ApiKeyClients, CurrentUser, BackgroundUserIdAsString, Id, IdAsString, IsAuthenticated, Principal, Roles (+2 more)

### Community 118 - "CancellationToken"
Cohesion: 0.03
Nodes (12): IVariantFeatureManagerExtensions, GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, RowParser, SheetRow, INotificationDispatcher, INotificationsClient (+4 more)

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
Nodes (14): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Response (+6 more)

### Community 124 - "Commit/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockReservations.v1.Commit, Request, Body, Id, RequestBody, ProviderReference, RequestBodyValidator, RequestValidator

### Community 125 - "ProductsOptions"
Cohesion: 0.20
Nodes (9): ProjectionReconciliationOptions, MaxPages, PageSize, GetProductsPageRequest, GetProductsPageResponse, ProductPageItem, ProductSummariesReconciliationCursor, ProductSummariesReconciliationJob (+1 more)

### Community 126 - "OptionsSource"
Cohesion: 0.06
Nodes (20): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+12 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "ReservationStatusTransitions"
Cohesion: 0.20
Nodes (5): ProviderStatusMap, ProviderStatusResolution, Mapped, Unrecognized, ReservationStatusTransitions

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.07
Nodes (14): Setup, Setup, Setup, Setup, Setup, Setup, Setup, Setup (+6 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.09
Nodes (22): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+14 more)

### Community 134 - "OpenApiOptions"
Cohesion: 0.14
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "IAuditableEntity"
Cohesion: 0.25
Nodes (5): IAuditableEntity, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn

### Community 137 - "HttpContext"
Cohesion: 0.31
Nodes (3): Rate limiting and resilience, HttpContextExtensions, RateLimitPartitions

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "Setup.MapProductTemplatesEndpoints"
Cohesion: 0.11
Nodes (11): Products.Endpoints.ProductTemplates.v1.Create, Endpoint, Response, Id, Endpoint, Endpoint, Endpoint, Response (+3 more)

### Community 141 - "IEnumerable"
Cohesion: 0.07
Nodes (19): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant, ModuleCatalogGenerator (+11 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 145 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 146 - "List"
Cohesion: 0.16
Nodes (9): ApiKeyScope, ApiKeyMode, Platform, User, ClientRoleRepresentation, Attributes, Description, Id (+1 more)

### Community 147 - "IApplicationBuilder"
Cohesion: 0.12
Nodes (7): Setup, NotificationsModule, ActivitySourceNames, MeterNames, Name, StartupPriority, Setup

### Community 148 - "Response"
Cohesion: 0.20
Nodes (10): Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId, ProviderReference, ProviderStatus, Quantity (+2 more)

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "NotificationsModule.cs"
Cohesion: 0.07
Nodes (11): Notifications.Infrastructure.Devices, Notifications.Application.Push, Notifications.Infrastructure.Push, Notifications.Infrastructure.Telemetry, Notifications.Infrastructure.Persistence, Notifications.Infrastructure.Hubs, Notifications.Application.Hubs, Notifications.Infrastructure.Push.Firebase (+3 more)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.11
Nodes (14): NetGsmSmsGateway, SendMessageBody, Msg, No, SendRequestBody, AppName, Encoding, IysFilter (+6 more)

### Community 154 - "Reserve/Request.cs"
Cohesion: 0.24
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 155 - "ApplicationUserId"
Cohesion: 0.08
Nodes (6): ApplicationUserId, IsEmpty, Value, StockBulkAdjustJobEnqueuer, ProvisionUserResponseExtensions, ProductExportJobEnqueuer

### Community 156 - "SmsOptions"
Cohesion: 0.05
Nodes (35): CaptchaOptionsValidator, InventoryOptionsValidator, KeycloakOptionsValidator, OtpOptionsValidator, SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator (+27 more)

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.14
Nodes (9): ApiKeyFormat, ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled (+1 more)

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "DomainEventConverter"
Cohesion: 0.22
Nodes (3): DomainEventConverter, IntegrationEventConverter, UtcDateTimeOffsetConverter

### Community 160 - "JwtBearerConfigureOptions"
Cohesion: 0.21
Nodes (3): ProblemDetailsServiceExtensions, ApiKeyBearer, JwtBearerConfigureOptions

### Community 161 - "Stores/v1/Update/Request.cs"
Cohesion: 0.19
Nodes (10): Products.Endpoints.Stores.v1.Update, Request, Body, Id, RequestBody, Address, Description, Name (+2 more)

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "FixedWindow"
Cohesion: 0.27
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (56): AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, FullTextSearchOptionsValidator, HealthCheckOptionsValidator, InterModuleRequestOptionsValidator, JobHousekeepingOptionsValidator, ObjectStorageOptionsValidator (+48 more)

### Community 167 - "Result"
Cohesion: 0.03
Nodes (52): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, PaginationResponse, HasNext (+44 more)

### Community 168 - "IEnumerable"
Cohesion: 0.14
Nodes (4): ConditionText, PathCondition, PathConditions, SourceComments

### Community 169 - "AuditableEntityResponse"
Cohesion: 0.04
Nodes (41): Products.Endpoints.Products.v1.Search, Products.Endpoints.Products.v1.My.Search, AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn (+33 more)

### Community 171 - "AlertRecipientsReconciliationJob"
Cohesion: 0.11
Nodes (9): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, ProjectionReconciliationJob, AlertRecipientsReconcileJobRegistrar (+1 more)

### Community 172 - "Store"
Cohesion: 0.06
Nodes (37): Products, Product, Attributes, Description, Images, Language, Name, PackageDimensions (+29 more)

### Community 174 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 175 - "Request"
Cohesion: 0.17
Nodes (12): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken (+4 more)

### Community 176 - "Dictionary"
Cohesion: 0.28
Nodes (4): RoleSummaryRepresentation, ClientRole, Composite, Name

### Community 177 - "KeycloakPermissionClient.ListPermissionsAsync"
Cohesion: 0.16
Nodes (10): GrantedPermission, KeycloakPermissionClient, DecisionRepresentation, Result, PermissionRepresentation, ResourceName, Scopes, TokenErrorRepresentation (+2 more)

### Community 179 - "AuditLogOptions"
Cohesion: 0.29
Nodes (6): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator

### Community 180 - "Request"
Cohesion: 0.22
Nodes (8): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken, RequestValidator

### Community 181 - "RabbitMqOptions"
Cohesion: 0.17
Nodes (12): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+4 more)

### Community 182 - "ProductsOptions"
Cohesion: 0.10
Nodes (20): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+12 more)

### Community 183 - "ProductsDbContext"
Cohesion: 0.06
Nodes (24): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+16 more)

### Community 186 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.20
Nodes (8): StockBulkAdjustRowError, AdjustmentRow, BatchSummary, RowOutcome, Adjusted, Rejected, RowResult, Adjusted

### Community 188 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 189 - "ProductTemplateId"
Cohesion: 0.08
Nodes (22): ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId, RequestBody (+14 more)

### Community 191 - "ChangeLowStockThreshold/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 192 - "Response"
Cohesion: 0.40
Nodes (3): Products.Endpoints.Stores.v1.Create, Response, Id

### Community 193 - "Response"
Cohesion: 0.11
Nodes (16): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+8 more)

### Community 194 - "Keycloak realm as code"
Cohesion: 0.20
Nodes (10): API keys, Editing the realm, Identity audit trail, Keycloak realm as code, Model, Production, Realms that already exist, Secrets (+2 more)

### Community 195 - "PersonalDataRedaction.cs"
Cohesion: 0.11
Nodes (9): Common.Domain.DataProtection, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute (+1 more)

### Community 196 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, CreatedOn, Description, Id, Name, OwnerId

### Community 197 - "SetAttributes/Request.cs"
Cohesion: 0.29
Nodes (8): Request, AttributeItem, Name, Value, Body, Id, RequestBody, Attributes

### Community 198 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 199 - "Pagination and search"
Cohesion: 0.42
Nodes (3): Pagination and search, LikePattern, TrigramIndexExtensions

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.14
Nodes (8): ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success, WarehouseGatewayFactory

### Community 203 - "CachingOptions.cs"
Cohesion: 0.15
Nodes (13): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+5 more)

### Community 205 - "Setup.AddPersistence"
Cohesion: 0.29
Nodes (5): IDatabaseSeeder, Priority, ProductsDatabaseSeeder, Priority, Setup

### Community 210 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.11
Nodes (11): ResultToResponseTransformer, RouteHandlerBuilderExtensions, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+3 more)

### Community 212 - "ResolveReadOnly/Request.cs"
Cohesion: 0.31
Nodes (6): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Request, Body, Id, RequestBodyValidator, RequestValidator

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 214 - "KeycloakAdminClient.GetUserSessionsAsync"
Cohesion: 0.29
Nodes (6): KeycloakUserSession, UserSessionRepresentation, Id, IpAddress, LastAccess, Start

### Community 215 - "Response"
Cohesion: 0.17
Nodes (10): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Endpoint, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent (+2 more)

### Community 216 - "ApiKeyResponse"
Cohesion: 0.10
Nodes (16): ApiKeyResponse, ActsForUserId, CreatedAt, CreatedBy, ExpiresAt, Id, LastUsedAt, Mode (+8 more)

### Community 217 - "SecretProtector"
Cohesion: 0.12
Nodes (5): SecretProtector, WarehouseSecretsReprotectRequestedIntegrationEvent, ReprotectWarehouseSecretsHandler, WarehouseSecretReprotectSweepJobRegistrar, WarehouseSecretReprotectSweepService

### Community 218 - "IResxLocalizer"
Cohesion: 0.04
Nodes (40): IAM.Endpoints.ApiKeys.v1.List, RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, Request, RequestValidator, CommonValidations, Request (+32 more)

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
Cohesion: 0.40
Nodes (4): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional

### Community 223 - "Observed"
Cohesion: 0.09
Nodes (17): EffectAudit, EntryPointAudit, EntryPointCoverage, ModuleCount, Unrecorded, Observed, Calls, DomainEvents (+9 more)

### Community 224 - "IServiceProvider"
Cohesion: 0.04
Nodes (16): BackgroundJobs, IRecurringBackgroundJobs, ResultToResponseTransformer, JobMetricsFilter, RecurringBackgroundJobsService, RecurringJobDue, RecurringJobDueGauge, SkipOverlappingRecurringJobFilter (+8 more)

### Community 225 - "StockLevelId"
Cohesion: 0.09
Nodes (17): V1StockLevelCreatedDomainEvent, StockLevel, LastMovementSequence, LowStockThreshold, Movements, ProductId, QuantityOnHand, StockLevelId (+9 more)

### Community 227 - "Platform building blocks"
Cohesion: 0.09
Nodes (21): Authorization, Caching, Feature flags, Observability, Options and configuration, Platform building blocks, Results and errors, Secret protection (+13 more)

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
Cohesion: 0.04
Nodes (36): IInterModuleRequestClient, DeprovisionUserRequest, DeprovisionUserResponse, BindDeviceSessionRequest, BindDeviceSessionResponse, DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse, IssueVerificationTokenRequest (+28 more)

### Community 235 - "ProviderStatusSnapshot"
Cohesion: 0.29
Nodes (7): ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 236 - "StatusSnapshot"
Cohesion: 0.29
Nodes (7): StatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 237 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.AddProduct, Endpoint, Response, Id

### Community 238 - "Request"
Cohesion: 0.29
Nodes (6): Request, ApiCredential, BaseUrl, Provider, StoreId, RequestValidator

### Community 240 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.AddProduct, Endpoint, Response, Id

### Community 241 - "ProductTemplates/v1/Deactivate/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 242 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 244 - "Activate/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 245 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 250 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 251 - "TimeProvider"
Cohesion: 0.11
Nodes (13): JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, ServiceAccountTokenProvider, StockBulkAdjustJobHousekeeping, ProductImportJobEnqueuer (+5 more)

### Community 252 - "ModulesOptions.cs"
Cohesion: 0.50
Nodes (3): ModulesOptions, EnabledModules, ModulesOptionsValidator

### Community 262 - "DatabaseOptions.cs"
Cohesion: 0.50
Nodes (3): DatabaseOptions, ConnectionString, DatabaseOptionsValidator

### Community 266 - "GlobalExceptionHandlingMiddleware"
Cohesion: 0.12
Nodes (6): RequestBodyLimitMetadata, MaxBodyBytes, RequestBodyLimitMiddleware, EnrichLogsWithUserInfoMiddleware, GlobalExceptionHandlingMiddleware, SecurityHeadersMiddleware

### Community 269 - "RouteGroupBuilder"
Cohesion: 0.04
Nodes (39): RouteHandlerBuilderExtensions, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, Endpoint, Endpoint (+31 more)

### Community 270 - "PaginationQueryableExtensions"
Cohesion: 0.08
Nodes (11): PaginationCursor, Payload, TaggedValue, PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item (+3 more)

### Community 271 - "Response"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.Create, Endpoint, Response, Id

### Community 272 - "Request"
Cohesion: 0.40
Nodes (4): Request, File, Id, RequestValidator

### Community 273 - "WarehouseConnectionId"
Cohesion: 0.07
Nodes (22): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, V1WarehouseConnectionCredentialsReplacedDomainEvent, V1WarehouseConnectionDeactivatedDomainEvent (+14 more)

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 276 - "Response"
Cohesion: 0.50
Nodes (3): Inventory.Endpoints.StockReservations.v1.Reserve, Response, Id

### Community 277 - "Tokens/VersionNeutral/Setup.cs"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.Tokens.VersionNeutral, Endpoint, Setup

### Community 279 - "Users/VersionNeutral/Setup.cs"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.Users.VersionNeutral, Endpoint, Setup

### Community 280 - "HealthCheckOptions"
Cohesion: 0.50
Nodes (4): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds

### Community 281 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 282 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 283 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 284 - "FormulaGuard"
Cohesion: 0.21
Nodes (3): StringExtensions, WorkbookReader, FormulaGuard

### Community 285 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 286 - "RouteParameters"
Cohesion: 0.50
Nodes (3): RouteParameters, ConnectionId, RouteParametersValidator

### Community 287 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 288 - "ProvisionUserRequestHandler"
Cohesion: 0.21
Nodes (9): ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected, ProvisionUserRequest, ProvisionUserResponse (+1 more)

### Community 289 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 290 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 291 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 292 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 293 - "Response"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Response, EmailVerificationToken, IsRegistered

### Community 294 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 295 - "Request"
Cohesion: 0.50
Nodes (3): Request, StoreId, RequestValidator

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

### Community 304 - "Response"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, Response, IsRegistered

### Community 306 - "ObjectStorageRetryMode"
Cohesion: 0.67
Nodes (3): ObjectStorageRetryMode, Adaptive, Standard

### Community 309 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 310 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 311 - "RequestBody"
Cohesion: 0.67
Nodes (3): RequestBody, ProviderReference, TargetStatus

### Community 316 - "Common.Domain.StronglyTypedIds"
Cohesion: 0.03
Nodes (28): Products.Endpoints.Stores.v1.GetApplication, Common.InterModuleRequests, Common.Domain.StronglyTypedIds, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Common.Infrastructure.Localization (+20 more)

### Community 323 - "fluentvalidation"
Cohesion: 0.05
Nodes (38): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Products.v1.My.SetAttributes, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Inventory.Endpoints.StockReservations.v1.My.Search, IAM.Domain.Users (+30 more)

## Knowledge Gaps
- **1392 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1387 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2092 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **84 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `DatabaseOptions.cs`, `microsoft_extensions_logging`, `PushOptions`, `Common.Domain.ResultMonad`, `OutboxOptions.cs`, `ReverseProxyOptions`, `Common.Application.Jobs`, `Tokens/VersionNeutral/Setup.cs`, `NotificationsModule.cs`, `Users/VersionNeutral/Setup.cs`, `SmsOptions`, `EntryPoints.Of`, `Host.Swagger`, `FixedWindow`, `CustomValidator`, `microsoft_entityframeworkcore`, `ObservabilityOptions`, `AuditLogOptions`, `Setup.Logger.cs`, `Common.Domain.StronglyTypedIds`, `EmailOptions`, `fluentvalidation`, `PersonalDataRedaction.cs`, `ResiliencyOptions`, `CachingOptions.cs`, `CorsOptions`, `Inventory.Domain.WarehouseConnections`, `IResxLocalizer`, `Common.InterModuleRequests.Contracts`, `ResxLocalizationOptions`, `DevicesOptions`, `IamModule.MapEndpoints`, `ModulesOptions.cs`?**
  _High betweenness centrality (0.058) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1392 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevel` be split into smaller, more focused modules?**
  _Cohesion score 0.06825396825396825 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `DateTimeOffset`, `StockReservation.ResolveReadOnly`, `ConstraintViolationExtensions.SaveChangesDetectingConflictAsync`, `StockReservationId`, `IPrivateObjectStore`, `ProductAttribute`, `Result`, `ProductId`, `BrevoEmailGateway`, `WarehouseConnectionId`, `OtpOptions`, `DomainEvent`, `NetGsmSmsGateway`, `ProductImportJobRunner`, `ApplicationUserId`, `Endpoint.PageMovementsAsync`, `GrantedPermissionReader`, `Error`, `SmsOtpDispatchOutcome`, `KeycloakAdminClient.SendAsync`, `Result`, `Endpoint.SearchAsync`, `Store`, `IResult`, `ProductImportJobRunner.SaveBatchAsync`, `KeycloakAdminClient`, `ProductTemplateId`, `Persistence conventions`, `JsonApiWarehouseGateway`, `ReCaptchaService`, `KeycloakAdminClient.UpdateUserAsync`, `StoreId`, `InterModuleRequestHandler`, `StockLevelId`, `StockBulkAdjustJobRunner`, `ApplicationUserId`, `IKeycloakApiKeyStore`, `ResultTelemetryExtensions`, `CancellationToken`, `StockReservation.MirrorProviderStatus`, `EmailOtpDispatchOutcome`?**
  _High betweenness centrality (0.036) - this node is a cross-community bridge._
- **Should `DateTimeOffset` be split into smaller, more focused modules?**
  _Cohesion score 0.0468215994531784 - nodes in this community are weakly interconnected._
- **Why does `CustomValidator` connect `CustomValidator` to `DatabaseOptions.cs`, `PushOptions`, `OutboxOptions.cs`, `Request`, `ReverseProxyOptions`, `Request`, `Request`, `Request`, `Reserve/Request.cs`, `SmsOptions`, `Request`, `RouteParameters`, `Request`, `Stores/v1/My/Update/Request.cs`, `Request`, `Request`, `Request`, `FixedWindow`, `Request`, `Stores/v1/Update/Request.cs`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `AuditLogOptions`, `Request`, `Request`, `Request`, `Request`, `Request`, `ChangeLowStockThreshold/Request.cs`, `EmailOptions`, `fluentvalidation`, `ResiliencyOptions`, `RequestBody`, `CachingOptions.cs`, `Request`, `PaginationRequest`, `ResolveReadOnly/Request.cs`, `CorsOptions`, `IResxLocalizer`, `BulkAdjust/Request.cs`, `Products/v1/Update/Request.cs`, `Request`, `SendForEmail/Request.cs`, `SetPackageDimensions/Request.cs`, `ProductTemplates/v1/Create/Request.cs`, `Approve/Request.cs`, `Request`, `Commit/Request.cs`, `ProductTemplates/v1/Deactivate/Request.cs`, `Receive/Request.cs`, `ResxLocalizationOptions`, `DevicesOptions`, `Activate/Request.cs`, `IamModule.MapEndpoints`, `ModulesOptions.cs`?**
  _High betweenness centrality (0.029) - this node is a cross-community bridge._
- **Should `Common.Application.Options` be split into smaller, more focused modules?**
  _Cohesion score 0.03421931176168464 - nodes in this community are weakly interconnected._