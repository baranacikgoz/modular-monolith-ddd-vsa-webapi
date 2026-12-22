# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-19)

## Corpus Check
- 988 files · ~203,519 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7710 nodes · 23429 edges · 371 communities (287 shown, 84 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 1894 edges (avg confidence: 0.82)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `50200f99`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- EntryPoints.Of
- system_diagnostics
- system_text_json
- IReadOnlyList
- OutboxMessage
- JsonApiWarehouseGateway
- Response
- IPrivateObjectStore
- List
- Task
- Common.Domain.ResultMonad
- Evaluator
- ReservationStatus
- WarehouseSecretReprotectSweepService
- KeycloakTokenClient
- AuditLogEntry
- IInventoryDbContext
- ValueTask
- microsoft_extensions_logging
- ApiKeyResponse
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- StockLevel
- IServiceProvider
- ResiliencyOptions
- RecordFile
- IInterModuleRequestClient
- Baseline
- RouteHandlerBuilderExtensions.TransformResultToNoContentResponse
- Setup.MapStockLevelsEndpoints
- PaginationQueryableExtensions
- RouteHandlerBuilderExtensions.TransformResultTo
- AuditableEntityResponse
- IDbContext
- BackgroundJobsOptions
- UserRepresentation
- microsoft_entityframeworkcore
- PaginationRequestValidator
- SmsOptions
- StockBulkAdjustJobRunner
- TraceScope
- DefaultIdType
- SolutionReflection
- OutboxOptions
- NotificationPayload
- Outbox Misuse Check
- BrevoEmailGateway
- ProgramIndex
- host
- ApplicationUserId
- IamModule.MapEndpoints
- TimeProvider
- KeyedResiliencePipelines
- EmailOptions
- DeviceRegistryReconciliationService
- Cross-Module Reference Violation
- PersonalDataRedaction
- RowResult
- CancellationToken
- AuditableEntity
- Unreachable
- DomainEventHandlerBase
- PolicyEvaluation
- ValidationContextExtensions.IsProduction
- BehaviorTracer.Analysis
- RealmAuthorization
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- Result
- Setup.MapProductTemplatesEndpoints
- EffectKind
- SetAttributes/Request.cs
- AsNoTracking Coverage Check
- ProductsCacheKeys
- Response
- IEnumerable
- KeycloakOptions
- StockMovement
- IReceiveEndpointConfigurator
- Request
- IOptions
- PaginationRequest
- EntityTypeBuilder
- Store.RemoveProduct
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- AlertRecipientsReconciliationJob.FetchPageAsync
- Dictionary
- DatabaseSeederOrchestrator
- Products/v1/Update/Request.cs
- Setup.AddNotificationsSignalR
- DefaultIdType
- Setup.AddAuthInfrastructure
- Request
- ResultTelemetryExtensions
- ProductsOptions
- ProductId
- Response
- JobRow
- NotificationsTelemetry
- Newness
- Endpoint.EndpointsByScope
- ProductImage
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
- Response
- Setup
- ClientRepresentation
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- StockBulkAdjustJob
- KeycloakPermissionRequirement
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
- ResolveReadOnly/Request.cs
- HttpContext
- services
- mm.postgres
- Host.Swagger
- Type
- mm.rabbitmq
- Program.cs
- KeycloakAdminClient.CreateUserAsync
- WarehouseHttpGateway
- ProductsDbContext
- IApplicationBuilder
- InterModuleRequestOptions
- JsonSerializerOptions
- SecretProtectionOptionsValidator
- WarehouseConnectionId
- AuthorizationMatrixGenerator.Generate
- NetGsmSmsGateway
- ProcessedMessage
- Setup.AddModuleDbContext
- PolicyEvaluation.PolicyEvaluation
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- OpenApiOptions
- Request
- ProductImportJobRunner
- V1WarehouseConnectionCreatedDomainEvent
- ProductImportJob
- ProjectCompilation
- CustomValidator
- DateTimeOffset
- CancellationToken
- Endpoint.GetStockLevelSafelyAsync
- Request
- Notifications.Application/IAssemblyReference.cs
- InventoryDbContext
- Response
- PaginationCursor
- IInterModuleRequest
- RateLimitingMiddleware.WriteTooManyRequestsToResponse
- Response
- RequestBody
- FlagsEnumDocumentFilter.CombinedValue
- OutboxOptions.cs
- StringExtensions
- RabbitMqOptions
- Endpoint.DownloadExportAsync
- ProvisionUserResponseExtensions.cs
- Response
- Dictionary
- SendPhoneOtpRequestHandler.HandleAsync
- StockBulkAdjustJobRunner.SaveBatchAsync
- JobStatus
- InterModuleRequestHandler
- Response
- FeatureFlags
- Response
- Response
- FormApiWarehouseGateway
- Attribute
- Uri
- INotificationsDbContext
- KeyedResiliencePipelines
- AuditLogRetentionService
- Setup
- KeycloakScopes
- ReCaptchaService
- WarehouseAddressRefusedException
- ProductImportJobRunner.SaveBatchAsync
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- Response
- Request
- RequestBody
- CorsOptions
- OutboxSaveHelper.SaveWithOutboxAsync
- VerifyPhoneOtpResponse
- Response
- StronglyTypedIdHelper.TryDeserialize
- IResxLocalizer
- Request
- Request
- Response
- ProductTemplateId
- NotificationsDbContext
- InventoryOptions
- Refusals.Note
- RequestBody
- SecretProtector
- SendForEmail/Request.cs
- Endpoint.ListSessions
- FullTextSearchOptions
- ProjectionUpsertOutcome
- DomainEventConverter
- Approve/Request.cs
- ProvisionUserRequestHandler
- RouteHandlerBuilderExtensions.RequireScope
- Request
- ProjectionReconciliationJob
- Error
- Request
- Response
- DevicesOptions
- Request
- FirebasePushGateway
- Response
- PathConditions
- RowParser.Parse
- Request
- Request
- StronglyTypedIdBinder.cs
- KeycloakPermissionClient.ListPermissionsAsync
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
- Notifications.Infrastructure
- Inventory.Application/IAssemblyReference.cs
- Products/v1/My/Update/Request.cs
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- Response
- Response
- Endpoint.MapEndpoint
- ICoalescableIntegrationEvent
- RequestBody
- ReverseProxyOptions
- Request
- KeycloakAdminClient
- IDecisionStrategy
- JsonElement
- Redis
- Request
- WebhookDeliveryRetentionJobRegistrar
- ProductImportJobId
- Request
- ReferenceGenerators.Authorization
- Request
- ResultToResponseTransformer.cs
- WorkbookReader.ReadRows
- SecretSettingNames
- KeycloakPermissionClient
- ProviderStatusSnapshot
- Request
- Request
- Request
- HealthCheckOptions
- Request
- MigrationGuard.EnsureNoMigrationsPending
- Stores/v1/AuditLog/Request.cs
- Request
- CurrentUser.cs
- ICaptchaService.GetClientKey
- Request
- ListImports/Request.cs
- StockBulkAdjustJobId
- Common.InterModuleRequests/Setup.cs
- Stores/v1/My/AuditLog/Request.cs
- ListBulkAdjustments/Request.cs
- List/Request.cs
- WarehouseConnections/v1/My/Search/Request.cs
- JsonbListExtensions.HasJsonbList
- Request
- Request
- WarehouseOutcomeUnknownException
- Request
- CsvWriter
- Common.Application.Options
- WarehouseAddressPolicy
- RowOutcome
- Response
- Response
- ApiKeySecretResponse
- fluentvalidation
- Request
- Request
- Request
- WebhookRoute.cs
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
- Request
- StockLevelErrors.cs
- Inventory.Endpoints
- IAM.Endpoints
- Products.Endpoints
- IResult
- KeycloakPaths
- OtpErrors.cs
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
2. `Common.Application.Options` - 215 edges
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

## Communities (371 total, 84 thin omitted)

### Community 0 - "EntryPoints.Of"
Cohesion: 0.13
Nodes (9): EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint, Card, CardEffect, CardRoute, CardsFile (+1 more)

### Community 1 - "system_diagnostics"
Cohesion: 0.08
Nodes (7): BackgroundJobs.Telemetry, Products.Endpoints.Products.v1.Import, BackgroundJobs, Inventory.Endpoints.StockLevels.v1.BulkAdjust, Products.Endpoints.Products.v1.Export, LoginMethods, SessionRevokedReasons

### Community 2 - "system_text_json"
Cohesion: 0.03
Nodes (25): Products.Infrastructure.Spreadsheets, Inventory.Domain.WarehouseConnections.Errors, IAM.Infrastructure.Keycloak.Representations, Notifications.Infrastructure.Email.Brevo, Common.Infrastructure.Storage, Inventory.Infrastructure.Gateway, IAM.Domain.Captcha, IAM.Infrastructure.Captcha.Services (+17 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.07
Nodes (28): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, MethodBody, ScheduledJobDiscovery, TraceRun, Absorbing (+20 more)

### Community 5 - "OutboxMessage"
Cohesion: 0.06
Nodes (24): Common.Application.Persistence.Outbox, IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage (+16 more)

### Community 6 - "JsonApiWarehouseGateway"
Cohesion: 0.21
Nodes (6): JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 7 - "Response"
Cohesion: 0.29
Nodes (6): Endpoint, Response, Description, Name, Price, Quantity

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.05
Nodes (12): IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore, S3PrivateObjectStore, S3PublicObjectStore (+4 more)

### Community 9 - "List"
Cohesion: 0.12
Nodes (7): KeycloakUser, KeycloakUserPage, KeycloakUserSession, RoleSummaryRepresentation, ClientRole, Composite, Name

### Community 10 - "Task"
Cohesion: 0.04
Nodes (8): IBackgroundJobs, IRecurringBackgroundJobs, OtpCacheEntry, FeatureFlagResultExtensions, AsyncExtensions, SyncExtensions, BackgroundJobsService, RecurringBackgroundJobsService

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.05
Nodes (58): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Application.WarehouseConnections, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Common.Application.Search, Products.Endpoints.Stores, Products.Domain.Products.Errors (+50 more)

### Community 12 - "Evaluator"
Cohesion: 0.10
Nodes (12): Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice, ChoiceValue (+4 more)

### Community 13 - "ReservationStatus"
Cohesion: 0.05
Nodes (30): V1StockReservationProviderStatusMirroredDomainEventExtensions, V1StockReservationReadOnlyResolvedDomainEvent, StatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation (+22 more)

### Community 14 - "WarehouseSecretReprotectSweepService"
Cohesion: 0.16
Nodes (4): WarehouseSecretsReprotectRequestedIntegrationEvent, ReprotectWarehouseSecretsHandler, WarehouseSecretReprotectSweepJobRegistrar, WarehouseSecretReprotectSweepService

### Community 15 - "KeycloakTokenClient"
Cohesion: 0.14
Nodes (9): KeycloakTokens, KeycloakTokenClient, TokenResponseRepresentation, AccessToken, ExpiresIn, RefreshExpiresIn, RefreshToken, SessionState (+1 more)

### Community 16 - "AuditLogEntry"
Cohesion: 0.15
Nodes (9): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, BaseDbContext, AuditLog (+1 more)

### Community 17 - "IInventoryDbContext"
Cohesion: 0.06
Nodes (26): CollectionExtensions, SearchProductsByTermRequest, SearchProductsByTermResponse, IInventoryDbContext, ProductSummaries, StockBulkAdjustJobs, StockLevels, StockMovements (+18 more)

### Community 18 - "ValueTask"
Cohesion: 0.13
Nodes (4): ResultToCreatedResponseTransformer, ResultToResponseTransformer, ResultToResponseTransformer, RequestBodyLimitFilter

### Community 19 - "microsoft_extensions_logging"
Cohesion: 0.07
Nodes (27): Products.Application.Exports, Common.Application.Persistence.Inbox, Products.Infrastructure.Imports, Inventory.Application.Persistence, Inventory.Application.IntegrationEventHandlers, Notifications.Infrastructure.Alerts, Common.IntegrationEvents, Common.Application.Persistence.Projections (+19 more)

### Community 20 - "ApiKeyResponse"
Cohesion: 0.11
Nodes (15): ApiKeyScope, ApiKeyMode, Platform, User, ApiKeyResponse, ActsForUserId, CreatedAt, CreatedBy (+7 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.04
Nodes (29): LogRedaction, None, QueryString, RequestBody, ResponseBody, RequestLoggingOptions, ExcludedPathPrefixes, LogQueryString (+21 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.05
Nodes (47): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+39 more)

### Community 24 - "StockLevel"
Cohesion: 0.09
Nodes (18): V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent, V1StockLowThresholdRecoveredDomainEvent, V1StockQuantityChangedDomainEvent, MovementTypeSnapshot, Adjusted, Received (+10 more)

### Community 25 - "IServiceProvider"
Cohesion: 0.06
Nodes (14): ResultToAcceptedResponseTransformer, AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, RecurringJobDue (+6 more)

### Community 26 - "ResiliencyOptions"
Cohesion: 0.08
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 27 - "RecordFile"
Cohesion: 0.07
Nodes (18): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, AuditInput, AuditResult, AuditRun, EntryPointAudit (+10 more)

### Community 28 - "IInterModuleRequestClient"
Cohesion: 0.12
Nodes (16): UserSignedInIntegrationEvent, IInterModuleRequestClient, BindDeviceSessionRequest, BindDeviceSessionResponse, DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse, ICaptchaService, IKeycloakTokenClient (+8 more)

### Community 29 - "Baseline"
Cohesion: 0.14
Nodes (12): Findings, Baseline, Count, Document, Lines, Path, Section, TracerGaps (+4 more)

### Community 30 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.05
Nodes (22): RouteHandlerBuilderExtensions, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, RequestBodyLimitMetadata, MaxBodyBytes (+14 more)

### Community 31 - "Setup.MapStockLevelsEndpoints"
Cohesion: 0.08
Nodes (13): Setup, Endpoint, Endpoint, Response, CommittedReservations, CommittedUnits, Day, Endpoint (+5 more)

### Community 32 - "PaginationQueryableExtensions"
Cohesion: 0.12
Nodes (8): PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie, ParameterReplacer

### Community 33 - "RouteHandlerBuilderExtensions.TransformResultTo"
Cohesion: 0.08
Nodes (17): LogRedactionExtensions, LogRedactionMetadata, Setup, Endpoint, Endpoint, Endpoint, Setup, Endpoint (+9 more)

### Community 34 - "AuditableEntityResponse"
Cohesion: 0.04
Nodes (50): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, WarehouseConnectionResponse, BaseUrl (+42 more)

### Community 35 - "IDbContext"
Cohesion: 0.10
Nodes (9): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, ProjectionUpsertExtensions (+1 more)

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.10
Nodes (14): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, BackgroundJobsOptionsValidator, ICoreModule (+6 more)

### Community 37 - "UserRepresentation"
Cohesion: 0.08
Nodes (25): CredentialRepresentation, Temporary, Type, Value, GroupRepresentation, Id, RoleRepresentation, Id (+17 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.03
Nodes (47): Common.Infrastructure.Persistence.Inbox, Inventory.Domain.WebhookDeliveries, Inventory.Endpoints.StockLevels.v1.Search, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence, IAM.Endpoints.Users.VersionNeutral.Search, Products.Infrastructure.Persistence.Seeding, Inventory.Infrastructure.IntegrationEventHandlers (+39 more)

### Community 39 - "PaginationRequestValidator"
Cohesion: 0.12
Nodes (12): PaginationRequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator (+4 more)

### Community 40 - "SmsOptions"
Cohesion: 0.06
Nodes (28): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+20 more)

### Community 41 - "StockBulkAdjustJobRunner"
Cohesion: 0.30
Nodes (5): StockBulkAdjustJobRunner, RowOutcome, Adjusted, Rejected, Slice

### Community 42 - "TraceScope"
Cohesion: 0.08
Nodes (10): EffectLog, Subject, MethodResolver, PlatformWalk, StateWrites, Subjects, Tracer, TraceScope (+2 more)

### Community 43 - "DefaultIdType"
Cohesion: 0.06
Nodes (18): IWarehouseGateway, IWarehouseGatewayFactory, WarehouseStockQuantity, Endpoint, Request, Id, DummyWarehouseGateway, WarehouseGatewayFactory (+10 more)

### Community 44 - "SolutionReflection"
Cohesion: 0.13
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 45 - "OutboxOptions"
Cohesion: 0.05
Nodes (27): OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes, MaxBackoffSeconds (+19 more)

### Community 46 - "NotificationPayload"
Cohesion: 0.17
Nodes (5): INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage, SignalRNotificationDispatcher

### Community 48 - "BrevoEmailGateway"
Cohesion: 0.12
Nodes (15): BrevoEmailGateway, SendContact, Email, Name, SendErrorBody, Code, Message, SendRequestBody (+7 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.11
Nodes (9): ErrorKeys, HandlerEntry, Implementation, ProgramIndex, AllHandlers, Bodies, Errors, HubMethods (+1 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "ApplicationUserId"
Cohesion: 0.05
Nodes (33): IBackgroundUserContext, UserId, ApplicationUserId, IsEmpty, Value, BackgroundUserContext, UserId, CurrentUser (+25 more)

### Community 52 - "IamModule.MapEndpoints"
Cohesion: 0.15
Nodes (7): IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Endpoint

### Community 53 - "TimeProvider"
Cohesion: 0.08
Nodes (17): JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, IPrivateObjectStore, Endpoint, StockBulkAdjustJobHousekeeping (+9 more)

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.22
Nodes (5): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration

### Community 55 - "EmailOptions"
Cohesion: 0.09
Nodes (23): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+15 more)

### Community 56 - "DeviceRegistryReconciliationService"
Cohesion: 0.25
Nodes (5): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler, DeviceRegistryReconciliationService

### Community 59 - "RowResult"
Cohesion: 0.38
Nodes (5): RowResult, Created, Unchanged, Updated, ProductRow

### Community 60 - "CancellationToken"
Cohesion: 0.03
Nodes (11): IVariantFeatureManagerExtensions, IInboxStore, IKeycloakApiKeyStore, NewKeycloakApiKey, UpdateKeycloakApiKey, ApiKeyIdRequest, Id, Endpoint (+3 more)

### Community 61 - "AuditableEntity"
Cohesion: 0.10
Nodes (18): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version (+10 more)

### Community 62 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 63 - "DomainEventHandlerBase"
Cohesion: 0.06
Nodes (24): Inventory.Application.StockReservations.DomainEventHandlers.v1, Inventory.Application.StockLevels.DomainEventHandlers.v1, DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers (+16 more)

### Community 64 - "PolicyEvaluation"
Cohesion: 0.24
Nodes (4): Holders, PolicyEvaluation, Problems, Roles

### Community 65 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.10
Nodes (12): CaptchaOptionsValidator, EmailOptionsValidator, InventoryOptionsValidator, KeycloakOptionsValidator, OtpOptionsValidator, SignalROptions, RedisConnectionString, RequireRedisBackplaneInProduction (+4 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.12
Nodes (9): BehaviorTracer.Analysis, BehaviorTracer.Model, ReferenceGenerators.Settings, EachItem, ChildPrefix, Each, SingleValue, ChildPrefix (+1 more)

### Community 67 - "RealmAuthorization"
Cohesion: 0.23
Nodes (8): RealmAuthorization, DecisionStrategy, Policies, Resources, Roles, RealmPolicy, RealmResource, RealmRole

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.29
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "Result"
Cohesion: 0.20
Nodes (4): Result, Error, IsFailure, Value

### Community 71 - "Setup.MapProductTemplatesEndpoints"
Cohesion: 0.10
Nodes (13): Products.Endpoints.ProductTemplates.v1.Get, Endpoint, Endpoint, Endpoint, Response, Brand, Color, Model (+5 more)

### Community 72 - "EffectKind"
Cohesion: 0.07
Nodes (25): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, CandidateKind, GatewayLikeInterface, HttpClientUser, MakerOfListedObjects (+17 more)

### Community 73 - "SetAttributes/Request.cs"
Cohesion: 0.20
Nodes (10): Request, AttributeItem, Name, Value, Body, Id, RequestBody, Attributes (+2 more)

### Community 76 - "Response"
Cohesion: 0.13
Nodes (12): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, ProductAttribute, Response, Attributes, Description, Name (+4 more)

### Community 77 - "IEnumerable"
Cohesion: 0.12
Nodes (10): Cascade, Database, None, Tracker, Dependent, Cascades, Holder, PersistenceModel (+2 more)

### Community 78 - "KeycloakOptions"
Cohesion: 0.10
Nodes (21): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+13 more)

### Community 79 - "StockMovement"
Cohesion: 0.08
Nodes (26): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+18 more)

### Community 80 - "IReceiveEndpointConfigurator"
Cohesion: 0.14
Nodes (6): ConcurrencyConfiguratorExtensions, InterModuleRequestHandlerDefinition, RequestType, RunStockBulkAdjustJobHandlerDefinition, PushStockToWarehouseHandlerDefinition, RunProductImportJobHandlerDefinition

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "IOptions"
Cohesion: 0.05
Nodes (39): IntegrationEventHandlerBase, MaxEventAge, CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration (+31 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.07
Nodes (28): PaginationRequest, After, IncludeTotal, PageNumber, PageSize, ShouldIncludeTotal, Skip, Take (+20 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.12
Nodes (11): AuditableEntityConfiguration, JobRowConfiguration, TrigramIndexExtensions, StronglyTypedIdValueConverter, ProductSummaryConfiguration, StockBulkAdjustJobConfiguration, StockReservationConfiguration, ProductConfiguration (+3 more)

### Community 85 - "Store.RemoveProduct"
Cohesion: 0.13
Nodes (10): V1ProductImagesRemovedWithProductDomainEventHandlers, ProductImageObjectsOrphanedIntegrationEventPublishingHandler, V1ProductAddedToStoreDomainEvent, ProductSnapshot, V1ProductAddedToStoreDomainEventExtensions, V1ProductImagesRemovedWithProductDomainEvent, V1ProductRemovedFromStoreDomainEvent, ProductSnapshot (+2 more)

### Community 86 - "ILogger"
Cohesion: 0.05
Nodes (11): LoginCompletion, NoCaptchaService, ProductSummariesReconciliationJobRegistrar, StockReservationExpirySweepService, StoreAccessReconciliationJobRegistrar, NotifyRoleOnCriticalAlertRaisedHandler, DummyEmailGateway, NoEmailGateway (+3 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.06
Nodes (23): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator, Name (+15 more)

### Community 89 - "AlertRecipientsReconciliationJob.FetchPageAsync"
Cohesion: 0.16
Nodes (8): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, AlertRecipientsCursor, AlertRecipientsReconciliationJob

### Community 90 - "Dictionary"
Cohesion: 0.14
Nodes (10): TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames, Methods (+2 more)

### Community 91 - "DatabaseSeederOrchestrator"
Cohesion: 0.18
Nodes (3): DatabaseSeederOrchestrator, SeedingCompletionTracker, Setup

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 93 - "Setup.AddNotificationsSignalR"
Cohesion: 0.13
Nodes (5): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup, Setup, SubjectUserIdProvider

### Community 94 - "DefaultIdType"
Cohesion: 0.05
Nodes (20): IEvent, CreatedOn, Id, IntegrationEvent, CreatedOn, Id, StockBulkAdjustRequestedIntegrationEvent, StockLowThresholdCrossedIntegrationEvent (+12 more)

### Community 96 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 98 - "ProductsOptions"
Cohesion: 0.06
Nodes (31): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+23 more)

### Community 99 - "ProductId"
Cohesion: 0.05
Nodes (27): GetProductRequest, GetProductResponse, V1ProductCreatedDomainEvent, V1ProductDescriptionUpdatedDomainEvent, V1ProductNameUpdatedDomainEvent, V1ProductPriceDecreasedDomainEvent, V1ProductPriceIncreasedDomainEvent, V1ProductQuantityDecreasedDomainEvent (+19 more)

### Community 100 - "Response"
Cohesion: 0.07
Nodes (29): IAM.Endpoints.Users.VersionNeutral.Me.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email, FirstName (+21 more)

### Community 101 - "JobRow"
Cohesion: 0.11
Nodes (8): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.10
Nodes (8): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, NotificationsTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.12
Nodes (12): IAM.Endpoints.ApiKeys.v1.ListScopes, Endpoint, Response, Description, Endpoints, Mode, Name, Resource (+4 more)

### Community 105 - "ProductImage"
Cohesion: 0.14
Nodes (12): V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage, ContentType, ObjectKey, ProductId, SizeBytes, ProductImageId (+4 more)

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.05
Nodes (21): Notifications.Application.Otp, Common.Endpoints, Products.Infrastructure.InterModuleRequestHandlers, Notifications.Infrastructure.Email, Common.Application.Caching, IAM.Endpoints.Otp, Notifications.Application.Persistence, Notifications.Infrastructure.Telemetry (+13 more)

### Community 107 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 108 - "OtpOptions"
Cohesion: 0.06
Nodes (26): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+18 more)

### Community 109 - "StoreId"
Cohesion: 0.07
Nodes (21): V1StoreCreatedDomainEventHandlers, SimulateSomeBusinessHandler, StoreCreatedIntegrationEventPublishingHandler, V1StoreAddressUpdatedDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreCreatedDomainEvent, V1StoreDescriptionUpdatedDomainEvent, V1StoreNameUpdatedDomainEvent (+13 more)

### Community 110 - "Common.Domain"
Cohesion: 0.09
Nodes (7): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1, Common.Domain

### Community 111 - "CaptchaOptions"
Cohesion: 0.15
Nodes (13): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+5 more)

### Community 114 - "IlScanner"
Cohesion: 0.18
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 115 - "GrantedPermissionReader"
Cohesion: 0.10
Nodes (8): ApiKeyClients, IdAsString, IKeycloakPermissionClient, Endpoint, GrantedPermissionReader, GrantedPermissionSet, AccessTokenReader, KeycloakPermissionAuthorizationHandler

### Community 116 - "Response"
Cohesion: 0.29
Nodes (7): Response, Id, LowStockThreshold, ProductId, ProductName, QuantityOnHand, StoreId

### Community 117 - "Setup"
Cohesion: 0.04
Nodes (30): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator, ModulesOptions, EnabledModules (+22 more)

### Community 118 - "ClientRepresentation"
Cohesion: 0.13
Nodes (13): CreatedKeycloakApiKey, KeycloakApiKey, KeycloakApiKeyPage, ClientRepresentation, Attributes, ClientId, Enabled, Id (+5 more)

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

### Community 124 - "KeycloakPermissionRequirement"
Cohesion: 0.29
Nodes (3): KeycloakPermission, KeycloakPermissionRequirement, Permission

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.20
Nodes (9): Request, Body, Id, RequestBody, Address, Description, Name, RequestBodyValidator (+1 more)

### Community 126 - "OptionsSource"
Cohesion: 0.06
Nodes (21): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+13 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "IReadOnlyList"
Cohesion: 0.16
Nodes (9): EffectAudit, Observed, Calls, DomainEvents, ErrorKeys, IntegrationEvents, Rows, ObservedRow (+1 more)

### Community 129 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.18
Nodes (3): ProblemDetailsServiceExtensions, ApiKeyBearer, JwtBearerConfigureOptions

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.05
Nodes (20): Setup, Setup, Setup, Setup, Setup, Setup, Setup, Setup (+12 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.05
Nodes (29): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+21 more)

### Community 134 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.09
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "ResolveReadOnly/Request.cs"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, ProviderReference, TargetStatus, RequestBodyValidator, RequestValidator

### Community 137 - "HttpContext"
Cohesion: 0.23
Nodes (7): FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, HttpContextExtensions, RateLimitPartitions

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "Host.Swagger"
Cohesion: 0.14
Nodes (6): Host.Swagger, AuthorizationOperationFilter, FlagsEnumSchemaFilter, NullableReferenceSchemaFilter, ProblemDetailsSchemaFilter, StronglyTypedIdSchemaFilter

### Community 141 - "Type"
Cohesion: 0.09
Nodes (16): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant, ModuleCatalogGenerator (+8 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "KeycloakAdminClient.CreateUserAsync"
Cohesion: 0.13
Nodes (7): UpdateKeycloakUser, HttpContentJsonExtensions, ErrorRepresentation, Error, ErrorDescription, ErrorMessage, Field

### Community 146 - "ProductsDbContext"
Cohesion: 0.13
Nodes (12): IntegrationEventOutbox, HasPending, ProductExportJob, FileName, ObjectKey, StoreId, ProductsDbContext, ExportJobs (+4 more)

### Community 147 - "IApplicationBuilder"
Cohesion: 0.11
Nodes (7): SecurityHeadersOptions, Headers, SecurityHeadersOptionsValidator, RequestBodyLimitMiddleware, Setup, SecurityHeadersMiddleware, Setup

### Community 148 - "InterModuleRequestOptions"
Cohesion: 0.12
Nodes (9): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestOptionsValidator, MassTransitInterModuleRequestClient (+1 more)

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "SecretProtectionOptionsValidator"
Cohesion: 0.36
Nodes (4): SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator

### Community 151 - "WarehouseConnectionId"
Cohesion: 0.06
Nodes (23): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+15 more)

### Community 152 - "AuthorizationMatrixGenerator.Generate"
Cohesion: 0.25
Nodes (7): AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry, RouteRef, ScopeEntry

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.12
Nodes (14): NetGsmSmsGateway, SendMessageBody, Msg, No, SendRequestBody, AppName, Encoding, IysFilter (+6 more)

### Community 154 - "ProcessedMessage"
Cohesion: 0.24
Nodes (5): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, ProcessedMessageConfiguration

### Community 155 - "Setup.AddModuleDbContext"
Cohesion: 0.07
Nodes (18): IDatabaseSeeder, Priority, IInboxCleanupTarget, ModuleName, IAuditableEntity, CreatedBy, CreatedOn, LastModifiedBy (+10 more)

### Community 156 - "PolicyEvaluation.PolicyEvaluation"
Cohesion: 0.18
Nodes (10): AggregatePolicyKind, Type, ClientPolicyKind, Type, IPolicyKind, Type, RolePolicyKind, RoleEntryJson (+2 more)

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.16
Nodes (9): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable (+1 more)

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "OpenApiOptions"
Cohesion: 0.20
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 160 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 162 - "V1WarehouseConnectionCreatedDomainEvent"
Cohesion: 0.14
Nodes (11): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, WarehouseProvider, Dummy (+3 more)

### Community 163 - "ProductImportJob"
Cohesion: 0.14
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 164 - "ProjectCompilation"
Cohesion: 0.20
Nodes (5): BehaviorTracer, ProjectCompilation, Options, LoadedProgram, WorkspaceLoader

### Community 165 - "CustomValidator"
Cohesion: 0.06
Nodes (19): AlertRecipientsOptionsValidator, BulkImportOptionsValidator, CorsOptionsValidator, CustomRateLimitingOptionsValidator, FixedWindowValidator, JobHousekeepingOptionsValidator, ResxLocalizationOptionsValidator, CustomValidator (+11 more)

### Community 166 - "DateTimeOffset"
Cohesion: 0.03
Nodes (44): StockPushDueIntegrationEvent, CoalesceKey, ServiceAccountTokenCache, AccessToken, ExpiresAt, ServiceAccountTokenProvider, V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent (+36 more)

### Community 167 - "CancellationToken"
Cohesion: 0.05
Nodes (37): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, PaginationResponse, HasNext (+29 more)

### Community 168 - "Endpoint.GetStockLevelSafelyAsync"
Cohesion: 0.42
Nodes (3): GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 169 - "Request"
Cohesion: 0.25
Nodes (7): Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 171 - "InventoryDbContext"
Cohesion: 0.05
Nodes (32): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+24 more)

### Community 172 - "Response"
Cohesion: 0.29
Nodes (7): Response, Address, CreatedOn, Description, Id, Name, OwnerId

### Community 173 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

### Community 174 - "IInterModuleRequest"
Cohesion: 0.23
Nodes (7): ActorNames, IInterModuleRequest, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, UserDisplayCacheEntry

### Community 175 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.21
Nodes (3): ProblemDetailsExtensions, RetryAfterHeaderExtensions, RateLimitingMiddleware

### Community 176 - "Response"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Response, EmailVerificationToken, IsRegistered

### Community 177 - "RequestBody"
Cohesion: 0.13
Nodes (14): Request, Body, RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence (+6 more)

### Community 179 - "OutboxOptions.cs"
Cohesion: 0.25
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 180 - "StringExtensions"
Cohesion: 0.21
Nodes (3): StringExtensions, WorkbookReader, FormulaGuard

### Community 181 - "RabbitMqOptions"
Cohesion: 0.14
Nodes (13): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+5 more)

### Community 182 - "Endpoint.DownloadExportAsync"
Cohesion: 0.44
Nodes (4): Endpoint, FileDownload, FileReference, FileRow

### Community 183 - "ProvisionUserResponseExtensions.cs"
Cohesion: 0.16
Nodes (7): Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, StoreErrors, ProvisionUserResponseExtensions, Response, Id, VerifyEmailOtpResponseExtensions

### Community 184 - "Response"
Cohesion: 0.15
Nodes (11): Products.Endpoints.Products.v1.Get, PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions (+3 more)

### Community 185 - "Dictionary"
Cohesion: 0.14
Nodes (11): ClientRoleRepresentation, Attributes, Description, Id, Name, ProtocolMapperRepresentation, Config, Id (+3 more)

### Community 186 - "SendPhoneOtpRequestHandler.HandleAsync"
Cohesion: 0.13
Nodes (10): CacheKeys, For, OtpDispatchErrors, SendPhoneOtpRequest, SendPhoneOtpResponse, SmsOtpDispatchOutcome, ProviderUnavailable, Sent (+2 more)

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.32
Nodes (5): StockBulkAdjustRowError, BatchSummary, RowResult, Adjusted, SheetRow

### Community 188 - "JobStatus"
Cohesion: 0.33
Nodes (5): JobStatus, Failed, Queued, Running, Succeeded

### Community 189 - "InterModuleRequestHandler"
Cohesion: 0.11
Nodes (14): IInterModuleRequestHandler, InterModuleRequestHandler, DeprovisionUserRequest, DeprovisionUserResponse, IssueVerificationTokenRequest, IssueVerificationTokenResponse, VerifyEmailOtpRequest, VerifyEmailOtpResponse (+6 more)

### Community 190 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 191 - "FeatureFlags"
Cohesion: 0.18
Nodes (7): IAM.Domain, FeatureFlags, Checkout, IAM, Notifications, Products, IAssemblyReference

### Community 192 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 193 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 194 - "FormApiWarehouseGateway"
Cohesion: 0.26
Nodes (3): FormApiWarehouseGateway, HoldEnvelope, HoldResult

### Community 195 - "Attribute"
Cohesion: 0.16
Nodes (8): Common.Domain.DataProtection, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute

### Community 196 - "Uri"
Cohesion: 0.23
Nodes (4): Products.Endpoints.Products.v1.AddImage, Response, Id, Url

### Community 197 - "INotificationsDbContext"
Cohesion: 0.18
Nodes (11): ResxLocalizationOptions, DefaultCulture, SupportedCultures, SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, INotificationsDbContext (+3 more)

### Community 198 - "KeyedResiliencePipelines"
Cohesion: 0.17
Nodes (3): HttpClientKeyedExtensions, KeyedResiliencePipelines, WarehouseResiliencePipelines

### Community 199 - "AuditLogRetentionService"
Cohesion: 0.22
Nodes (3): AuditLogRetentionJobRegistrar, AuditLogRetentionService, Setup

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.18
Nodes (7): ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 205 - "ProductImportJobRunner.SaveBatchAsync"
Cohesion: 0.31
Nodes (4): ProductImportRowError, BatchSummary, RowParser, SheetRow

### Community 210 - "Response"
Cohesion: 0.14
Nodes (12): Endpoint, Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn (+4 more)

### Community 211 - "Request"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 212 - "RequestBody"
Cohesion: 0.15
Nodes (12): Request, Body, Id, RequestBody, Description, Name, Price, ProductTemplateId (+4 more)

### Community 213 - "CorsOptions"
Cohesion: 0.33
Nodes (6): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds

### Community 215 - "VerifyPhoneOtpResponse"
Cohesion: 0.21
Nodes (8): OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse, VerifyPhoneOtpResponseExtensions, VerifyPhoneOtpRequestHandler

### Community 216 - "Response"
Cohesion: 0.22
Nodes (7): Products.Endpoints.Products.v1.Search, Endpoint, Response, Description, Name, Price, Quantity

### Community 218 - "IResxLocalizer"
Cohesion: 0.13
Nodes (7): RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, RequestValidator, RequestValidator, Request, RequestValidator

### Community 219 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 220 - "Request"
Cohesion: 0.17
Nodes (12): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken (+4 more)

### Community 221 - "Response"
Cohesion: 0.18
Nodes (9): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent, LastAccessAt (+1 more)

### Community 222 - "ProductTemplateId"
Cohesion: 0.14
Nodes (11): Products.Endpoints.ProductTemplates.v1.Create, ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId (+3 more)

### Community 223 - "NotificationsDbContext"
Cohesion: 0.20
Nodes (8): AlertRecipient, Email, LastSeenOn, UserId, AlertRecipientConfiguration, NotificationsDbContext, AlertRecipients, DeviceRegistrations

### Community 224 - "InventoryOptions"
Cohesion: 0.04
Nodes (44): IIntegrationEventOutbox, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays (+36 more)

### Community 226 - "RequestBody"
Cohesion: 0.12
Nodes (14): Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator, Request (+6 more)

### Community 227 - "SecretProtector"
Cohesion: 0.14
Nodes (7): SecretGenerator, SecretProtector, Endpoint, Response, Id, WebhookPath, WebhookSecret

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "Endpoint.ListSessions"
Cohesion: 0.28
Nodes (5): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, Endpoint, GetDeviceSessionsRequestHandler

### Community 230 - "FullTextSearchOptions"
Cohesion: 0.05
Nodes (39): Project Instructions (CLAUDE.md), 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids (+31 more)

### Community 231 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 232 - "DomainEventConverter"
Cohesion: 0.20
Nodes (3): DomainEventConverter, IntegrationEventConverter, UtcDateTimeOffsetConverter

### Community 233 - "Approve/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "ProvisionUserRequestHandler"
Cohesion: 0.23
Nodes (9): ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected, ProvisionUserRequest, ProvisionUserResponse (+1 more)

### Community 235 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.06
Nodes (27): Products.Endpoints.Stores.v1.Create, RouteHandlerBuilderExtensions, Endpoint, Response, Id, Endpoint, Endpoint, Response (+19 more)

### Community 236 - "Request"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg, WidthCm (+2 more)

### Community 238 - "Error"
Cohesion: 0.09
Nodes (19): Error, Key, ParameterName, StatusCode, SubErrors, Value, StockBulkAdjustErrors, StockBulkAdjustRowErrors (+11 more)

### Community 239 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 240 - "Response"
Cohesion: 0.07
Nodes (20): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Setup, Endpoint, Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId (+12 more)

### Community 241 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 242 - "Request"
Cohesion: 0.18
Nodes (11): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, FirstName, LastName (+3 more)

### Community 243 - "FirebasePushGateway"
Cohesion: 0.12
Nodes (4): IPushGateway, DummyPushGateway, FirebasePushGateway, NoPushGateway

### Community 244 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 245 - "PathConditions"
Cohesion: 0.12
Nodes (4): ConditionText, PathCondition, PathConditions, SourceComments

### Community 247 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 248 - "Request"
Cohesion: 0.18
Nodes (10): Request, MaxPrice, MaxQuantity, MinPrice, MinQuantity, Name, OwnerId, SearchTerm (+2 more)

### Community 250 - "KeycloakPermissionClient.ListPermissionsAsync"
Cohesion: 0.24
Nodes (7): GrantedPermission, PermissionRepresentation, ResourceName, Scopes, TokenErrorRepresentation, Error, ErrorDescription

### Community 251 - "BackgroundJobsModule.AddServices"
Cohesion: 0.14
Nodes (5): DatabaseOptions, ConnectionString, DatabaseOptionsValidator, JobMetricsFilter, SkipOverlappingRecurringJobFilter

### Community 252 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 260 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator, RequestValidator

### Community 261 - "IModule"
Cohesion: 0.09
Nodes (18): IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, StringExtensions, NotificationsModule (+10 more)

### Community 262 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator, RequestValidator

### Community 263 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 266 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 269 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 270 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 271 - "Endpoint.MapEndpoint"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, Response, IsRegistered

### Community 273 - "RequestBody"
Cohesion: 0.22
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 276 - "KeycloakAdminClient"
Cohesion: 0.14
Nodes (5): IServiceAccountTokenProvider, ApiKeyFormat, KeycloakAdminClient, ServiceAccountRepresentation, Id

### Community 277 - "IDecisionStrategy"
Cohesion: 0.29
Nodes (6): AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name

### Community 278 - "JsonElement"
Cohesion: 0.36
Nodes (3): ApiOperation, Route, ApiOperations

### Community 279 - "Redis"
Cohesion: 0.25
Nodes (7): CachingOptionsValidator, Redis, AppName, Host, Password, Port, RedisValidator

### Community 280 - "Request"
Cohesion: 0.22
Nodes (8): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken, RequestValidator

### Community 283 - "ProductImportJobId"
Cohesion: 0.28
Nodes (4): ProductImportJobId, Request, Id, RequestValidator

### Community 284 - "Request"
Cohesion: 0.22
Nodes (8): Request, Description, Name, Price, ProductTemplateId, Quantity, Sku, RequestValidator

### Community 285 - "ReferenceGenerators.Authorization"
Cohesion: 0.25
Nodes (3): ReferenceGenerators.Authorization, AuthorizationMatrixGenerator, Name

### Community 286 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 287 - "ResultToResponseTransformer.cs"
Cohesion: 0.25
Nodes (3): Common.Application.EndpointFilters, ProblemResponse, StringLocalizerExtensions

### Community 290 - "KeycloakPermissionClient"
Cohesion: 0.38
Nodes (3): KeycloakPermissionClient, DecisionRepresentation, Result

### Community 291 - "ProviderStatusSnapshot"
Cohesion: 0.29
Nodes (7): ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 292 - "Request"
Cohesion: 0.29
Nodes (6): WarehouseConnectionStatus, Active, Deactivated, Request, Status, StoreId

### Community 293 - "Request"
Cohesion: 0.29
Nodes (7): Request, MaxPrice, MaxQuantity, MinPrice, MinQuantity, Name, SearchTerm

### Community 294 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 295 - "HealthCheckOptions"
Cohesion: 0.33
Nodes (5): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, HealthCheckOptionsValidator

### Community 296 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 297 - "MigrationGuard.EnsureNoMigrationsPending"
Cohesion: 0.39
Nodes (3): AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard

### Community 298 - "Stores/v1/AuditLog/Request.cs"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.AuditLog, Request, Id, RequestValidator

### Community 299 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, ExpiresAt, Name, Scopes, RequestValidator

### Community 300 - "CurrentUser.cs"
Cohesion: 0.33
Nodes (3): Common.Infrastructure.Auth.Services, Common.Infrastructure.Auth, Setup

### Community 302 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 303 - "ListImports/Request.cs"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Products.v1.ListImports, Request, RequestValidator

### Community 304 - "StockBulkAdjustJobId"
Cohesion: 0.28
Nodes (4): StockBulkAdjustJobId, Request, Id, RequestValidator

### Community 305 - "Common.InterModuleRequests/Setup.cs"
Cohesion: 0.40
Nodes (3): Common.InterModuleRequests, IAssemblyReference, Setup

### Community 306 - "Stores/v1/My/AuditLog/Request.cs"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.My.AuditLog, Request, RequestValidator

### Community 307 - "ListBulkAdjustments/Request.cs"
Cohesion: 0.50
Nodes (3): Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, Request, RequestValidator

### Community 308 - "List/Request.cs"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.ApiKeys.v1.List, Request, RequestValidator

### Community 309 - "WarehouseConnections/v1/My/Search/Request.cs"
Cohesion: 0.50
Nodes (3): Inventory.Endpoints.WarehouseConnections.v1.My.Search, Request, RequestValidator

### Community 311 - "Request"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, PhoneNumber, RequestValidator

### Community 312 - "Request"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, PhoneNumber, RequestValidator

### Community 314 - "Request"
Cohesion: 0.40
Nodes (4): Request, File, Id, RequestValidator

### Community 316 - "Common.Application.Options"
Cohesion: 0.03
Nodes (39): Common.Infrastructure.Modules, Notifications.Application.Sms, IAM.Infrastructure.Auth.ApiKeys, Notifications.Infrastructure.Devices, Notifications.Application.Push, Common.Endpoints.Versioning, Host, Outbox (+31 more)

### Community 317 - "WarehouseAddressPolicy"
Cohesion: 0.17
Nodes (10): Connect a store to a warehouse system, Queued work: accept, queue, poll, Your first requests, WarehouseAddressPolicy, Request, ApiCredential, BaseUrl, Provider (+2 more)

### Community 318 - "RowOutcome"
Cohesion: 0.40
Nodes (5): RowOutcome, Created, Rejected, Unchanged, Updated

### Community 319 - "Response"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.My.AddProduct, Response, Id

### Community 320 - "Response"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, Response, ClientKey

### Community 322 - "ApiKeySecretResponse"
Cohesion: 0.50
Nodes (3): ApiKeySecretResponse, Id, Key

### Community 323 - "fluentvalidation"
Cohesion: 0.03
Nodes (66): Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Products.v1.My.SetAttributes, Inventory.Endpoints.StockReservations.v1.Commit, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Products.Endpoints.Stores.v1.GetApplication, Inventory.Endpoints.StockReservations.v1.ResolveReadOnly (+58 more)

### Community 324 - "Request"
Cohesion: 0.50
Nodes (3): Request, RefreshToken, RequestValidator

### Community 325 - "Request"
Cohesion: 0.50
Nodes (3): Request, PhoneNumber, RequestValidator

### Community 326 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 328 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 329 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 330 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 331 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 332 - "Request"
Cohesion: 0.50
Nodes (3): Request, StoreId, RequestValidator

### Community 333 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 334 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 335 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 336 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 337 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 339 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 340 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

## Knowledge Gaps
- **1402 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1397 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2102 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **84 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Result` connect `CancellationToken` to `IPrivateObjectStore`, `List`, `Task`, `ReservationStatus`, `KeycloakTokenClient`, `IInventoryDbContext`, `StockLevel`, `IInterModuleRequestClient`, `IDbContext`, `StockBulkAdjustJobRunner`, `DefaultIdType`, `NotificationPayload`, `BrevoEmailGateway`, `ApplicationUserId`, `TimeProvider`, `CancellationToken`, `DomainEventHandlerBase`, `Persistence conventions`, `Result`, `Response`, `Store.RemoveProduct`, `DefaultIdType`, `ResultTelemetryExtensions`, `ProductId`, `ProductImage`, `OtpOptions`, `StoreId`, `GrantedPermissionReader`, `KeycloakAdminClient.CreateUserAsync`, `WarehouseHttpGateway`, `WarehouseConnectionId`, `NetGsmSmsGateway`, `ProductImportJobRunner`, `DateTimeOffset`, `Endpoint.GetStockLevelSafelyAsync`, `Endpoint.DownloadExportAsync`, `ProvisionUserResponseExtensions.cs`, `SendPhoneOtpRequestHandler.HandleAsync`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `InterModuleRequestHandler`, `ReCaptchaService`, `ProductImportJobRunner.SaveBatchAsync`, `VerifyPhoneOtpResponse`, `ProductTemplateId`, `Refusals.Note`, `SecretProtector`, `Endpoint.ListSessions`, `Error`, `FirebasePushGateway`, `RowParser.Parse`, `KeycloakAdminClient`, `ICaptchaService.GetClientKey`, `IResult`?**
  _High betweenness centrality (0.059) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1402 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `EntryPoints.Of` be split into smaller, more focused modules?**
  _Cohesion score 0.1282051282051282 - nodes in this community are weakly interconnected._
- **Why does `Common.Application.Options` connect `Common.Application.Options` to `system_text_json`, `Common.Domain.ResultMonad`, `microsoft_extensions_logging`, `CustomRateLimitingOptions`, `RecordFile`, `microsoft_entityframeworkcore`, `Common.InterModuleRequests.Contracts`, `Setup`, `Host.Swagger`, `Attribute`, `Setup.Logger.cs`, `SecretSettingNames`, `fluentvalidation`?**
  _High betweenness centrality (0.052) - this node is a cross-community bridge._
- **Should `system_diagnostics` be split into smaller, more focused modules?**
  _Cohesion score 0.07936507936507936 - nodes in this community are weakly interconnected._
- **Why does `CustomValidator` connect `CustomValidator` to `ReservationStatus`, `BoundedCaptureStream`, `ResiliencyOptions`, `BackgroundJobsOptions`, `PaginationRequestValidator`, `IamModule.MapEndpoints`, `ValidationContextExtensions.IsProduction`, `SetAttributes/Request.cs`, `Request`, `Products/v1/Update/Request.cs`, `Request`, `ProductsOptions`, `Response`, `Setup`, `Stores/v1/Update/Request.cs`, `ObjectStorageOptions`, `PushOptions`, `ResolveReadOnly/Request.cs`, `IApplicationBuilder`, `InterModuleRequestOptions`, `SecretProtectionOptionsValidator`, `Stores/v1/My/Update/Request.cs`, `OpenApiOptions`, `Request`, `Request`, `RequestBody`, `OutboxOptions.cs`, `RabbitMqOptions`, `Request`, `RequestBody`, `IResxLocalizer`, `Request`, `RequestBody`, `SendForEmail/Request.cs`, `FullTextSearchOptions`, `Approve/Request.cs`, `Request`, `Request`, `DevicesOptions`, `Request`, `BackgroundJobsModule.AddServices`, `Request`, `Request`, `Request`, `Products/v1/My/Update/Request.cs`, `RequestBody`, `ReverseProxyOptions`, `Request`, `Redis`, `Request`, `ProductImportJobId`, `Request`, `Request`, `Request`, `HealthCheckOptions`, `Request`, `Request`, `Request`, `StockBulkAdjustJobId`, `Request`, `Request`, `Request`, `WarehouseAddressPolicy`, `fluentvalidation`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`?**
  _High betweenness centrality (0.033) - this node is a cross-community bridge._
- **Should `system_text_json` be split into smaller, more focused modules?**
  _Cohesion score 0.029985007496251874 - nodes in this community are weakly interconnected._