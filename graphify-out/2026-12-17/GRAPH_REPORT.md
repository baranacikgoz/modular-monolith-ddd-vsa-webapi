# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-09)

## Corpus Check
- 882 files · ~193,552 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 6513 nodes · 19550 edges · 347 communities (234 shown, 113 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 1721 edges (avg confidence: 0.83)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `e281fd91`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevel
- ReservationStatusTransitions
- microsoft_extensions_logging
- Products.Endpoints
- List
- WarehouseConnectionId
- system_diagnostics
- IPrivateObjectStore
- DomainEvent
- Result
- Common.Domain.ResultMonad
- ProductExportJobRunner
- ProductImage
- Response
- CreateStoreRateLimitingPolicy
- EmailOptions
- IOtpService
- ResultToResponseTransformer.cs
- Common.Infrastructure.Extensions
- FullTextSearchOptions
- BoundedRequestCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- Endpoint.VerifyOtp
- InventoryOptions
- IInventoryDbContext
- IEnumerable
- Endpoint.PageMovementsAsync
- KeycloakPermissionClient.ListPermissionsAsync
- Error
- FormApiWarehouseGateway
- IDbContext
- Response
- Response
- OutboxMessage
- BackgroundJobsOptions
- AdminRepresentations.cs
- microsoft_entityframeworkcore
- ObservabilityOptions
- KeycloakPermissionPolicyProvider
- Common.Domain.Events
- Products.Domain.Stores.DomainEvents.v1
- PaginationResponse
- KeycloakPermissionAuthorizationHandler.cs
- OutboxOptions
- ProcessedMessage
- Outbox Misuse Check
- Request
- Add Integration Event Command
- host
- Response
- CaptchaOptions
- Host.Infrastructure
- RedisFixedWindowRateLimiter
- AlertRecipientsReconciliationJob
- DeviceRegistryReconciliationService
- Cross-Module Reference Violation
- IAMModule.cs
- ProductImportJobRunner
- Bogus Test Data
- InventoryDbContext
- RequestLoggingOptions
- V1WarehouseConnectionCreatedDomainEvent
- StoreAccess
- BrevoEmailGateway
- IAuditableEntity
- RouteGroupBuilder
- Persistence conventions
- .AddWarehouseGatewayInfrastructure
- Stores/v1/Update/Request.cs
- Getting started
- IModule
- JsonApiWarehouseGateway
- AsNoTracking Coverage Check
- IIntegrationEventOutbox.Collect
- InterModuleRequestHandler
- InterModuleRequestHandler
- KeycloakOptions
- BaseDbContext
- CustomValidator
- Request
- IOptions
- PaginationRequest
- EntityTypeBuilder
- Inventory.Domain.StockReservations
- AlertRecipientsReconciliationJob
- NotificationsDbContext
- Configuration-Driven Module Registration
- SetPackageDimensions/Request.cs
- StoreAccessReconciliationJob
- EnrichLogsWithUserInfoMiddleware
- BackgroundJobsModule.AddServices
- DatabaseSeederOrchestrator
- DateTimeOffset
- DefaultResponsesOperationFilter
- ILogger
- Endpoint.GetProductAsync
- Response
- RequestBody
- Endpoint.SendOtp
- ResiliencyOptions
- NotificationsTelemetry
- StockBulkAdjustJobRunner
- Common.Application.DTOs
- Setup.MapUsersEndpoints
- Common.InterModuleRequests.Contracts
- WarehouseConnectionResponse
- IInterModuleRequestClient
- Products/v1/Update/Request.cs
- ProviderStatusSnapshot
- WarehouseConnection
- ProductAttribute
- Products/v1/My/Update/Request.cs
- Receive/Request.cs
- KeyedResiliencePipelines
- StronglyTypedIdHelper.TryDeserialize
- CurrentUser
- NotificationPayload
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- IamModule.MapEndpoints
- Commit/Request.cs
- ProductsOptions
- WarehouseConnections/v1/Search/Request.cs
- WebhookDelivery
- Endpoint.DownloadExportAsync
- ProductImportJobRunner.SaveBatchAsync
- docker-compose.yml (Base Stack)
- IServiceCollection
- ObjectStorageOptions
- ConfigureSwaggerOptions
- PushOptions
- AuditableEntity
- HttpContext
- services
- mm.postgres
- AuditableEntityResponse
- IStronglyTypedId
- mm.rabbitmq
- Program.cs
- OutboxOptions.cs
- Response
- Request
- ReservationStatus
- Response
- ResolveReadOnly/Request.cs
- RequestBody
- ProductTemplates/v1/Search/Request.cs
- README (Boilerplate Overview)
- NetGsmSmsGateway
- Response
- Pagination and search
- CachingOptions.cs
- Result
- Stores/v1/My/Update/Request.cs
- Request
- DomainEventConverter
- Response
- Host.Swagger
- SmsOtpDispatchOutcome
- FixedWindow
- CustomValidator
- ApplicationUserId
- Task
- IAutoMigrateMarker.cs
- Response
- Notifications.Application/IAssemblyReference.cs
- Request
- Product
- ResultTelemetryExtensions
- ProductImportJob
- Setup.AddNotificationsSignalR
- TimeProvider
- CorsOptions
- Setup
- Setup
- SmsOptions
- RabbitMqOptions
- ProductsOptions
- ProductsDbContext
- ChunkEncodingFreeS3Client
- SecretProtectionOptionsValidator
- Uri
- Response
- Import/Request.cs
- ProductTemplateId
- AI-assisted development workflow
- Endpoint.MapEndpoint
- StoreId
- Response
- Keycloak realm as code
- Endpoint.MapEndpoint
- Response
- SetAttributes/Request.cs
- StronglyTypedIdBinder.cs
- system_net
- EmailOtpDispatchOutcome
- KeycloakScopes
- ReCaptchaService
- CachingEntryDefaults
- OpenApiOptions
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- Endpoint.MapEndpoint
- HttpClient
- WarehouseOutcomeUnknownException
- Request
- AddImage/Request.cs
- Response
- .SearchAsync
- SecretProtector
- Request
- BulkAdjust/Request.cs
- AuditLogOptions
- ReleaseReconcileOutcome
- StockLevelErrors.cs
- IResult
- IServiceProvider
- StockLevelId
- BackgroundJobsModule
- SendForRegistration/Request.cs
- SendForEmail/Request.cs
- ProductTemplates/v1/Create/Request.cs
- Key decisions
- ProjectionUpsertOutcome
- SearchLanguageResolver
- Approve/Request.cs
- IInterModuleRequest
- ApplyAuditingInterceptor
- Request
- StatusSnapshot
- Response
- Stores/v1/Deactivate/Request.cs
- ConstraintViolationExtensions
- ProductTemplates/v1/Deactivate/Request.cs
- Response
- Reinstate/Request.cs
- Activate/Request.cs
- DevicesOptions
- system_globalization
- How it works
- IAM.Domain
- StockReservation.MirrorProviderStatus
- Request
- Response
- JobStatus
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- StockReservation.ResolveReadOnly
- Request
- StronglyTypedIdSchemaFilter
- Request
- Request
- Inventory.Application/IAssemblyReference.cs
- RowOutcome
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- RouteHandlerBuilderExtensions.RequireScope
- Add search to a new entity _(Build checklist)_
- ProvisionUserResponseExtensions.ToResult
- v1/Request.cs
- Request
- ReverseProxyOptions
- Request
- RequestBody
- Request
- Inventory.Endpoints
- IAM.Endpoints
- Notifications.Infrastructure
- Inventory.Endpoints.WarehouseConnections.v1.Create
- WorkbookReader.ReadRows
- common_application_localization_resources
- DomainEventHandler
- IEventBus
- IntegrationEvent
- MassTransit IConsumer
- ModuleInstaller
- IInterModuleRequestClient
- Add Inter-Module Request Command
- InterModuleRequestHandler
- InterModuleRequest
- Audit Architecture Command
- Localization Drift Check (IResxLocalizer)
- Mapping Library Usage Check
- REPR Minimal API (No Controllers)
- Execute Feature Command
- Aggregate RaiseEvent
- Functional Result Pipeline
- Execute Refactor Command
- Fix Bug Command
- OTel Trace ID Diagnosis
- Scientific Red/Green Bug-Fix Method
- Manage Feature Flag Command
- FeatureManagement Config
- RequireFeature Endpoint Gate
- Manage Migration Command
- Debezium CDC Connector
- EF Core Migration
- Idempotent SQL Script
- Plan Feature Command
- Module Boundary Identification
- Telemetry Plan (ActivitySource/Meter)
- Plan Refactor Command
- Scaffold Feature Command
- TapAsync Result Extension
- Vertical Slice (VSA)
- BaseDbContext
- Scaffold Module Command
- IModule Implementation
- IntegrationTestFactory
- Split-Project DDD Layering
- Module Telemetry Class
- Scaffold Test Command
- IClassFixture Test Pattern
- OutboxMessages DB Assertion
- Update Dependencies Command
- Central Package Management
- Verify Feature Command
- InterModuleRequests (Sync Cross-Module)
- BackgroundJobs Module
- Outbox Module
- REPR Pattern (Minimal API Endpoints)

## God Nodes (most connected - your core abstractions)
1. `Result` - 317 edges
2. `Common.Application.Options` - 205 edges
3. `Common.Domain.ResultMonad` - 181 edges
4. `ApplicationUserId` - 129 edges
5. `CustomValidator` - 122 edges
6. `Common.Application.Auth` - 113 edges
7. `IInventoryDbContext` - 108 edges
8. `Common.Application.Extensions` - 107 edges
9. `Common.Domain.StronglyTypedIds` - 106 edges
10. `Common.Application.Validation` - 105 edges

## Surprising Connections (you probably didn't know these)
- `Authorization` --references--> `ICurrentUser`  [INFERRED]
  docs/platform.md → src/Common/Common.Application/Auth/ICurrentUser.cs
- `Queued work: accept, queue, poll` --references--> `ObjectStorageOptions`  [INFERRED]
  docs/getting-started.md → src/Common/Common.Application/Options/ObjectStorageOptions.cs
- `The commands` --references--> `IModule`  [INFERRED]
  docs/ai-workflow.md → src/Common/Common.Infrastructure/Modules/IModule.cs
- `Adding a module or a feature` --references--> `IModule`  [INFERRED]
  docs/modules.md → src/Common/Common.Infrastructure/Modules/IModule.cs
- `Watch two modules cooperate` --references--> `ProductCreatedIntegrationEvent`  [INFERRED]
  docs/getting-started.md → src/Common/Common.IntegrationEvents/Products.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Local Infrastructure Stack** — docker_compose_postgres, docker_compose_rabbitmq, docker_compose_redis, docker_compose_aspire_dashboard [EXTRACTED 1.00]

## Communities (347 total, 113 thin omitted)

### Community 0 - "StockLevel"
Cohesion: 0.08
Nodes (26): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+18 more)

### Community 1 - "ReservationStatusTransitions"
Cohesion: 0.20
Nodes (5): ProviderStatusMap, ProviderStatusResolution, Mapped, Unrecognized, ReservationStatusTransitions

### Community 2 - "microsoft_extensions_logging"
Cohesion: 0.04
Nodes (46): Products.Domain.Products.DomainEvents.v1, Inventory.Infrastructure.IntegrationEventHandlers, Common.Application.Persistence.Inbox, Inventory.Domain.WarehouseConnections.Errors, Products.Infrastructure.Imports, Inventory.Application.Persistence, Inventory.Domain.StockCounters, Inventory.Application.ProductSummaries (+38 more)

### Community 5 - "List"
Cohesion: 0.12
Nodes (14): KeycloakUser, KeycloakUserPage, KeycloakAdminClient, UserRepresentation, Attributes, CreatedTimestamp, Credentials, Email (+6 more)

### Community 6 - "WarehouseConnectionId"
Cohesion: 0.09
Nodes (12): Dirty set and lease, WarehouseStockQuantity, WarehouseConnectionId, Request, Id, Request, Id, StockPushLease (+4 more)

### Community 7 - "system_diagnostics"
Cohesion: 0.12
Nodes (5): Notifications.Application.Push, Notifications.Infrastructure.Push, Notifications.Infrastructure.Push.Firebase, LoginMethods, SessionRevokedReasons

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.03
Nodes (27): Object storage, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, IPrivateObjectStore, IPublicObjectStore, ObjectListItem (+19 more)

### Community 9 - "DomainEvent"
Cohesion: 0.05
Nodes (24): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+16 more)

### Community 10 - "Result"
Cohesion: 0.04
Nodes (12): IBackgroundJobs, IRecurringBackgroundJobs, CollectionExtensions, FeatureFlagResultExtensions, Result, Error, IsFailure, Success (+4 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (40): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Endpoints.StockLevels.v1.Search, Inventory.Application.StockReservations, Common.Application.Search, Products.Application.Exports, Products.Domain.Products.Errors, Common.Application.AuditLog (+32 more)

### Community 12 - "ProductExportJobRunner"
Cohesion: 0.16
Nodes (5): ProductExportJobId, CsvWriter, ProductExportJobRunner, ExportPageRequest, ExportRow

### Community 13 - "ProductImage"
Cohesion: 0.09
Nodes (14): V1ProductImageRemovedDomainEventHandlers, RemovedImageObjectOrphanedIntegrationEventPublishingHandler, V1ProductImagesRemovedWithProductDomainEventHandlers, ProductImageObjectsOrphanedIntegrationEventPublishingHandler, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage, ContentType (+6 more)

### Community 14 - "Response"
Cohesion: 0.05
Nodes (40): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, IAM.Endpoints.Users.VersionNeutral.Me.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn (+32 more)

### Community 15 - "CreateStoreRateLimitingPolicy"
Cohesion: 0.14
Nodes (6): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RetryAfterHeaderExtensions, RateLimitingMiddleware, CreateStoreRateLimitingPolicy, OnRejected

### Community 16 - "EmailOptions"
Cohesion: 0.09
Nodes (21): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+13 more)

### Community 17 - "IOtpService"
Cohesion: 0.11
Nodes (14): OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse, VerifyPhoneOtpResponseExtensions, IOtpService (+6 more)

### Community 18 - "ResultToResponseTransformer.cs"
Cohesion: 0.11
Nodes (6): Common.Application.EndpointFilters, ProblemResponse, ResultToCreatedResponseTransformer, ResultToResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter

### Community 19 - "Common.Infrastructure.Extensions"
Cohesion: 0.16
Nodes (7): Common.Infrastructure.RateLimiting, Products.Infrastructure.RateLimiting, Common.Infrastructure.Extensions, IAM.Infrastructure.RateLimiting, Inventory.Infrastructure.RateLimiting, Policies, RateLimitingConstants

### Community 20 - "FullTextSearchOptions"
Cohesion: 0.16
Nodes (14): Configuration, Full-Text Search, Gotchas, Non-goals, Per-entity strategy, Testing, The problem, TL;DR: what the feature gives you (+6 more)

### Community 21 - "BoundedRequestCaptureStream"
Cohesion: 0.05
Nodes (19): Observability, SensitivePathRule, Methods, Path, ImageSignature, HmacSignatureVerifier, RequestResponseBodyLoggingMiddleware, BoundedCaptureStream (+11 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.06
Nodes (30): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+22 more)

### Community 24 - "Endpoint.VerifyOtp"
Cohesion: 0.16
Nodes (8): IssueVerificationTokenRequest, IssueVerificationTokenResponse, VerifyEmailOtpRequest, VerifyEmailOtpResponse, VerifyEmailOtpResponseExtensions, IssueVerificationTokenRequestHandler, VerifyEmailOtpRequestHandler, VerifyEmailOtpResponseExtensions

### Community 25 - "InventoryOptions"
Cohesion: 0.04
Nodes (39): BackgroundJobs, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays (+31 more)

### Community 26 - "IInventoryDbContext"
Cohesion: 0.06
Nodes (26): IInventoryDbContext, ProductSummaries, StockBulkAdjustJobs, StockLevels, StockMovements, StockPushDirtyItems, StockReservations, StoreAccess (+18 more)

### Community 27 - "IEnumerable"
Cohesion: 0.10
Nodes (21): IamModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, InventoryModule, ActivitySourceNames (+13 more)

### Community 28 - "Endpoint.PageMovementsAsync"
Cohesion: 0.16
Nodes (9): Inventory.Endpoints.StockReservations.v1.ReserveSeries, ActorNames, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, UserDisplayCacheEntry, Response (+1 more)

### Community 29 - "KeycloakPermissionClient.ListPermissionsAsync"
Cohesion: 0.11
Nodes (12): GrantedPermission, KeycloakUserSession, KeycloakPaths, KeycloakPermissionClient, DecisionRepresentation, Result, PermissionRepresentation, ResourceName (+4 more)

### Community 30 - "Error"
Cohesion: 0.08
Nodes (23): Error, Key, ParameterName, StatusCode, SubErrors, Value, CaptchaErrors, IdentityErrors (+15 more)

### Community 32 - "IDbContext"
Cohesion: 0.15
Nodes (7): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database

### Community 33 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 34 - "Response"
Cohesion: 0.06
Nodes (30): StoreStatus, Active, Inactive, PendingApproval, Suspended, Endpoint, Response, Address (+22 more)

### Community 35 - "OutboxMessage"
Cohesion: 0.07
Nodes (23): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+15 more)

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.17
Nodes (7): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, HangfireCustomAuthorizationFilter

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.08
Nodes (23): CredentialRepresentation, Temporary, Type, Value, ErrorRepresentation, Error, ErrorDescription, ErrorMessage (+15 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.05
Nodes (25): Common.Infrastructure.Persistence.Inbox, Inventory.Domain.WebhookDeliveries, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence, Products.Infrastructure.Persistence.Seeding, Common.Domain.StronglyTypedIds, Common.Application.Persistence, Common.Infrastructure.Persistence.Outbox (+17 more)

### Community 39 - "ObservabilityOptions"
Cohesion: 0.11
Nodes (16): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+8 more)

### Community 40 - "KeycloakPermissionPolicyProvider"
Cohesion: 0.10
Nodes (6): KeycloakPermission, JwtBearerConfigureOptions, KeycloakPermissionPolicyProvider, KeycloakPermissionRequirement, Permission, Setup

### Community 41 - "Common.Domain.Events"
Cohesion: 0.08
Nodes (10): Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Inventory.Application.StockReservations.DomainEventHandlers.v1, IEventHandler, IEventHandlerWrapper, V1StockReservationCommittedDomainEventHandlers (+2 more)

### Community 42 - "Products.Domain.Stores.DomainEvents.v1"
Cohesion: 0.14
Nodes (5): Products.Domain.Stores.DomainEvents.v1, V1StoreAddressUpdatedDomainEvent, V1StoreNameUpdatedDomainEvent, V1StoreReinstatedDomainEvent, V1StoreSuspendedDomainEvent

### Community 43 - "PaginationResponse"
Cohesion: 0.06
Nodes (21): PaginationResponse, HasNext, HasPrevious, HasTotal, NextPageNumber, PreviousPageNumber, TotalPages, ISearchLanguageResolver (+13 more)

### Community 44 - "KeycloakPermissionAuthorizationHandler.cs"
Cohesion: 0.05
Nodes (8): Products.Infrastructure.Spreadsheets, BackgroundJobs.Telemetry, Products.Endpoints.Products.v1.Import, Products.Application.Imports, BackgroundJobs, Common.Infrastructure.Auth.Services, IAM.Infrastructure.Auth, Inventory.Endpoints.StockLevels.v1.BulkAdjust

### Community 45 - "OutboxOptions"
Cohesion: 0.04
Nodes (33): Adding a module or a feature, How modules fit together, Modules, Outbox, OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds (+25 more)

### Community 46 - "ProcessedMessage"
Cohesion: 0.11
Nodes (10): IInboxCleanupTarget, ModuleName, ProcessedMessage, ConsumerName, MessageId, ProcessedOn, ProjectionUpsertExtensions, InboxStore (+2 more)

### Community 48 - "Request"
Cohesion: 0.25
Nodes (7): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "Response"
Cohesion: 0.12
Nodes (15): ProductExportJob, FileName, ObjectKey, StoreId, Response, FailureKey, FileName, FinishedOn (+7 more)

### Community 52 - "CaptchaOptions"
Cohesion: 0.05
Nodes (30): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold (+22 more)

### Community 53 - "Host.Infrastructure"
Cohesion: 0.10
Nodes (6): Host.Infrastructure, HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, StringExtensions

### Community 54 - "RedisFixedWindowRateLimiter"
Cohesion: 0.22
Nodes (5): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration

### Community 55 - "AlertRecipientsReconciliationJob"
Cohesion: 0.19
Nodes (7): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, AlertRecipientsCursor

### Community 56 - "DeviceRegistryReconciliationService"
Cohesion: 0.25
Nodes (5): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler, DeviceRegistryReconciliationService

### Community 58 - "IAMModule.cs"
Cohesion: 0.05
Nodes (21): Common.Infrastructure.Modules, Notifications.Infrastructure.Devices, Products.Endpoints.Stores, Common.Endpoints.Versioning, Products.Endpoints.Probe, IAM.Domain.Captcha, IAM.Endpoints.Otp.VersionNeutral, IAM.Infrastructure.Captcha.Services (+13 more)

### Community 59 - "ProductImportJobRunner"
Cohesion: 0.19
Nodes (3): ProductImportJobId, ProductImportJobRunner, Slice

### Community 61 - "InventoryDbContext"
Cohesion: 0.09
Nodes (21): StoreDailyStockTotal, CommittedReservations, CommittedUnits, Day, StoreId, StockPushDirtyItem, LastErrorKey, MarkedOn (+13 more)

### Community 62 - "RequestLoggingOptions"
Cohesion: 0.09
Nodes (11): RequestLoggingOptions, ExcludedPathPrefixes, LogQueryString, LogRequestBody, LogResponseBody, RequestBodyLogLimitBytes, ResponseBodyLogLimitBytes, SensitiveQueryParamPaths (+3 more)

### Community 63 - "V1WarehouseConnectionCreatedDomainEvent"
Cohesion: 0.16
Nodes (10): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, WarehouseProvider, Dummy (+2 more)

### Community 64 - "StoreAccess"
Cohesion: 0.11
Nodes (14): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+6 more)

### Community 65 - "BrevoEmailGateway"
Cohesion: 0.12
Nodes (15): BrevoEmailGateway, SendContact, Email, Name, SendErrorBody, Code, Message, SendRequestBody (+7 more)

### Community 66 - "IAuditableEntity"
Cohesion: 0.25
Nodes (5): IAuditableEntity, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn

### Community 67 - "RouteGroupBuilder"
Cohesion: 0.07
Nodes (17): Inventory.Endpoints.StockLevels.v1.DailyTotals, Setup, Endpoint, Setup, Endpoint, Endpoint, Response, CommittedReservations (+9 more)

### Community 68 - "Persistence conventions"
Cohesion: 0.07
Nodes (13): Common.Domain, Persistence conventions, ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm (+5 more)

### Community 69 - ".AddWarehouseGatewayInfrastructure"
Cohesion: 0.11
Nodes (6): WarehouseAddressPolicy, Setup, WarehouseAddressRefusedException, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "Stores/v1/Update/Request.cs"
Cohesion: 0.19
Nodes (10): Products.Endpoints.Stores.v1.Update, Request, Body, Id, RequestBody, Address, Description, Name (+2 more)

### Community 71 - "Getting started"
Cohesion: 0.12
Nodes (17): Configuration, Connect a store to a warehouse system, Errors, Getting started, Prerequisites, Queued work: accept, queue, poll, Run the API from the command line instead, Run the load test (+9 more)

### Community 72 - "IModule"
Cohesion: 0.14
Nodes (11): IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, NotificationsModule, ActivitySourceNames (+3 more)

### Community 73 - "JsonApiWarehouseGateway"
Cohesion: 0.23
Nodes (6): JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 75 - "IIntegrationEventOutbox.Collect"
Cohesion: 0.06
Nodes (23): DomainEventHandlerBase, StoreAccessChangedIntegrationEvent, V1ProductCreatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, ProductCreatedIntegrationEventPublishingHandler, V1ProductNameUpdatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, V1StoreAccessDomainEventHandlers (+15 more)

### Community 76 - "InterModuleRequestHandler"
Cohesion: 0.09
Nodes (19): IInterModuleRequest, IInterModuleRequestHandler, InterModuleRequestHandler, DeprovisionUserRequest, DeprovisionUserResponse, ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable (+11 more)

### Community 77 - "InterModuleRequestHandler"
Cohesion: 0.38
Nodes (4): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, GetDeviceSessionsRequestHandler

### Community 78 - "KeycloakOptions"
Cohesion: 0.11
Nodes (18): KeycloakOptions, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds, Realm, RequireHttpsMetadata, ResourceClientId (+10 more)

### Community 79 - "BaseDbContext"
Cohesion: 0.15
Nodes (9): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, BaseDbContext, AuditLog (+1 more)

### Community 80 - "CustomValidator"
Cohesion: 0.06
Nodes (26): Inventory.Endpoints.StockLevels.v1.Adjust, SecurityHeadersOptions, Headers, SecurityHeadersOptionsValidator, CustomValidator, Request, RefreshToken, RequestValidator (+18 more)

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "IOptions"
Cohesion: 0.03
Nodes (69): IAM, Inventory, Notifications, Projections and reconciliation, Transactional outbox and inbox, IIntegrationEventOutbox, IntegrationEventHandlerBase, MaxEventAge (+61 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.03
Nodes (62): Products.Endpoints.Products.v1.ListImports, IAM.Domain.Users, Products.Endpoints.Stores.v1.My.AuditLog, IAM.Endpoints.Otp.VersionNeutral.SendForLogin, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, Common.Domain.Extensions, Inventory.Endpoints.WarehouseConnections.v1.My.Search, Common.Domain.Devices (+54 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.13
Nodes (10): AuditableEntityConfiguration, JobRowConfiguration, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StockPushDirtyItemConfiguration, StockReservationConfiguration, WarehouseConnectionConfiguration, ProductConfiguration (+2 more)

### Community 85 - "Inventory.Domain.StockReservations"
Cohesion: 0.07
Nodes (12): Inventory.Application.WarehouseConnections, Common.Endpoints.Webhooks, Inventory.Infrastructure.InterModuleRequestHandlers, Inventory.Endpoints.StockReservations.v1.WebhookCallback, Inventory.Domain.StockReservations, Inventory.Domain.StockReservations.Errors, Common.Infrastructure.Security, Inventory.Infrastructure.Telemetry (+4 more)

### Community 86 - "AlertRecipientsReconciliationJob"
Cohesion: 0.11
Nodes (12): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, ProjectionReconciliationOptions, MaxPages (+4 more)

### Community 87 - "NotificationsDbContext"
Cohesion: 0.18
Nodes (8): AlertRecipient, Email, LastSeenOn, UserId, AlertRecipientConfiguration, NotificationsDbContext, AlertRecipients, DeviceRegistrations

### Community 89 - "SetPackageDimensions/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg (+3 more)

### Community 90 - "StoreAccessReconciliationJob"
Cohesion: 0.17
Nodes (7): GetStoresPageRequest, GetStoresPageResponse, StorePageItem, StoreAccessReconciliationCursor, StoreAccessReconciliationJob, StoreAccessReconciliationJobRegistrar, GetStoresPageRequestHandler

### Community 91 - "EnrichLogsWithUserInfoMiddleware"
Cohesion: 0.20
Nodes (3): RequestBodyLimitMiddleware, EnrichLogsWithUserInfoMiddleware, SecurityHeadersMiddleware

### Community 93 - "DatabaseSeederOrchestrator"
Cohesion: 0.16
Nodes (4): IDatabaseSeeder, Priority, DatabaseSeederOrchestrator, SeedingCompletionTracker

### Community 94 - "DateTimeOffset"
Cohesion: 0.05
Nodes (28): OtpCacheEntry, V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationReleaseAttemptAbandonedDomainEvent, V1StockReservationReleaseAttemptConfirmedDomainEvent, V1StockReservationReleasedDomainEvent, V1StockReservationReservedDomainEvent, StockReservation (+20 more)

### Community 95 - "DefaultResponsesOperationFilter"
Cohesion: 0.29
Nodes (3): DefaultResponsesOperationFilter, RemoveDefaultResponseSchemaFilter, SwaggerDefaultValues

### Community 96 - "ILogger"
Cohesion: 0.05
Nodes (13): EventDispatcher, AuditLogRetentionService, MigrationGuard, OutboxSaveHelper, GlobalExceptionHandlingMiddleware, LoginCompletion, RegistrationCompletion, MarkStoreStockForPushHandler (+5 more)

### Community 97 - "Endpoint.GetProductAsync"
Cohesion: 0.44
Nodes (3): GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 98 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 99 - "RequestBody"
Cohesion: 0.07
Nodes (24): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator (+16 more)

### Community 100 - "Endpoint.SendOtp"
Cohesion: 0.09
Nodes (18): Localization, CacheKeys, For, ResxLocalizationOptions, DefaultCulture, SupportedCultures, SendEmailOtpRequest, SendEmailOtpResponse (+10 more)

### Community 101 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.11
Nodes (8): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, NotificationsTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 103 - "StockBulkAdjustJobRunner"
Cohesion: 0.06
Nodes (30): Job rows, IBackgroundUserContext, UserId, StockBulkAdjustRequestedIntegrationEvent, StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow (+22 more)

### Community 104 - "Common.Application.DTOs"
Cohesion: 0.08
Nodes (12): Products.Endpoints.Stores.v1.GetApplication, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Endpoints.Products.v1.My.Get, Products.Endpoints.ProductTemplates.v1.Search, Common.Application.DTOs, Products.Endpoints.Stores.v1.Get, Products.Endpoints.Products.v1.My.Search (+4 more)

### Community 105 - "Setup.MapUsersEndpoints"
Cohesion: 0.05
Nodes (26): IAM.Endpoints.Users.VersionNeutral.SelfRegister, IAM.Endpoints.Users.VersionNeutral.CheckRegistration, IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, ResultToResponseTransformer, Endpoint, Response, IsRegistered, Endpoint (+18 more)

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.07
Nodes (21): Notifications.Application.Otp, Common.Endpoints, Products.Infrastructure.InterModuleRequestHandlers, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Common.Application.Caching, IAM.Endpoints.Otp, Notifications.Application.Persistence (+13 more)

### Community 107 - "WarehouseConnectionResponse"
Cohesion: 0.08
Nodes (17): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+9 more)

### Community 108 - "IInterModuleRequestClient"
Cohesion: 0.15
Nodes (11): UserSignedInIntegrationEvent, IInterModuleRequestClient, BindDeviceSessionRequest, BindDeviceSessionResponse, IKeycloakTokenClient, KeycloakTokens, CreateKeycloakUser, EmailNormalization (+3 more)

### Community 109 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 110 - "ProviderStatusSnapshot"
Cohesion: 0.29
Nodes (7): ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 111 - "WarehouseConnection"
Cohesion: 0.18
Nodes (8): WarehouseConnection, BaseUrl, EncryptedApiCredential, EncryptedWebhookSecret, Provider, Status, StoreId, WarehouseResiliencePipelines

### Community 112 - "ProductAttribute"
Cohesion: 0.24
Nodes (4): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, ProductAttribute

### Community 113 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 114 - "Receive/Request.cs"
Cohesion: 0.21
Nodes (9): Inventory.Endpoints.StockLevels.v1.Receive, Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator (+1 more)

### Community 117 - "CurrentUser"
Cohesion: 0.09
Nodes (9): CurrentUser, BackgroundUserIdAsString, IdAsString, IsAuthenticated, Principal, Roles, SessionId, HttpContextTargetingContextAccessor (+1 more)

### Community 118 - "NotificationPayload"
Cohesion: 0.15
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
Cohesion: 0.08
Nodes (14): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Endpoint (+6 more)

### Community 124 - "Commit/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockReservations.v1.Commit, Request, Body, Id, RequestBody, ProviderReference, RequestBodyValidator, RequestValidator

### Community 125 - "ProductsOptions"
Cohesion: 0.17
Nodes (7): GetProductsPageRequest, GetProductsPageResponse, ProductPageItem, ProductSummariesReconciliationCursor, ProductSummariesReconciliationJob, ProductSummariesReconciliationJobRegistrar, GetProductsPageRequestHandler

### Community 126 - "WarehouseConnections/v1/Search/Request.cs"
Cohesion: 0.20
Nodes (8): Inventory.Endpoints.WarehouseConnections.v1.Search, WarehouseConnectionStatus, Active, Deactivated, Request, Status, StoreId, RequestValidator

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "Endpoint.DownloadExportAsync"
Cohesion: 0.44
Nodes (4): Endpoint, FileDownload, FileReference, FileRow

### Community 129 - "ProductImportJobRunner.SaveBatchAsync"
Cohesion: 0.20
Nodes (9): ProductImportRowError, BatchSummary, RowResult, Created, Unchanged, Updated, ProductRow, RowParser (+1 more)

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.05
Nodes (22): DatabaseOptions, ConnectionString, Setup, Setup, Setup, Setup, Setup, Setup (+14 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.08
Nodes (25): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+17 more)

### Community 135 - "PushOptions"
Cohesion: 0.11
Nodes (20): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+12 more)

### Community 136 - "AuditableEntity"
Cohesion: 0.20
Nodes (8): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version

### Community 137 - "HttpContext"
Cohesion: 0.21
Nodes (5): Rate limiting and resilience, RequestBodyLimitMetadata, MaxBodyBytes, HttpContextExtensions, RateLimitPartitions

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "AuditableEntityResponse"
Cohesion: 0.06
Nodes (25): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, Endpoint, Response (+17 more)

### Community 141 - "IStronglyTypedId"
Cohesion: 0.05
Nodes (23): Inter-module requests, StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds (+15 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 143 - "Program.cs"
Cohesion: 0.20
Nodes (4): Host, Host.Configurations, Setup, Program

### Community 144 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 145 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 146 - "Request"
Cohesion: 0.18
Nodes (11): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, FirstName, LastName (+3 more)

### Community 147 - "ReservationStatus"
Cohesion: 0.22
Nodes (7): ReservationStatus, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 148 - "Response"
Cohesion: 0.06
Nodes (21): Inventory.Endpoints.StockReservations.v1.Get, Inventory.Endpoints.StockReservations.v1.Reserve, Setup, Endpoint, Response, HasPendingReleaseAttempt, Id, IsReadOnly (+13 more)

### Community 149 - "ResolveReadOnly/Request.cs"
Cohesion: 0.31
Nodes (6): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Request, Body, Id, RequestBodyValidator, RequestValidator

### Community 150 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 151 - "ProductTemplates/v1/Search/Request.cs"
Cohesion: 0.22
Nodes (7): Constants, Request, Brand, Color, Model, SearchTerm, RequestValidator

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.12
Nodes (14): NetGsmSmsGateway, SendMessageBody, Msg, No, SendRequestBody, AppName, Encoding, IysFilter (+6 more)

### Community 154 - "Response"
Cohesion: 0.20
Nodes (9): PackageDimensionsResponse, Response, Attributes, Description, Name, PackageDimensions, Price, Quantity (+1 more)

### Community 155 - "Pagination and search"
Cohesion: 0.42
Nodes (3): Pagination and search, LikePattern, TrigramIndexExtensions

### Community 156 - "CachingOptions.cs"
Cohesion: 0.27
Nodes (7): CachingOptionsValidator, Redis, AppName, Host, Password, Port, RedisValidator

### Community 157 - "Result"
Cohesion: 0.17
Nodes (4): Result, Error, IsFailure, Value

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.29
Nodes (6): Products.Endpoints.Stores.v1.My.Update, Request, Address, Description, Name, RequestValidator

### Community 159 - "Request"
Cohesion: 0.22
Nodes (8): Request, MaxPrice, MaxQuantity, MinPrice, MinQuantity, Name, SearchTerm, RequestValidator

### Community 160 - "DomainEventConverter"
Cohesion: 0.20
Nodes (3): DomainEventConverter, IntegrationEventConverter, UtcDateTimeOffsetConverter

### Community 161 - "Response"
Cohesion: 0.22
Nodes (7): Products.Endpoints.Products.v1.Search, Endpoint, Response, Description, Name, Price, Quantity

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "FixedWindow"
Cohesion: 0.27
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 165 - "CustomValidator"
Cohesion: 0.03
Nodes (46): Inventory.Endpoints.StockReservations.v1.My.Search, Common.Application.Validation, AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, CaptchaOptionsValidator, DatabaseOptionsValidator, EmailOptionsValidator (+38 more)

### Community 166 - "ApplicationUserId"
Cohesion: 0.10
Nodes (14): ApplicationUserId, IsEmpty, Value, BackgroundUserContext, UserId, Id, NotificationGroupName, Response (+6 more)

### Community 167 - "Task"
Cohesion: 0.04
Nodes (21): ICurrentUser, Id, IdAsString, Roles, SessionId, IVariantFeatureManagerExtensions, IInboxStore, PersistenceQueryableExtensions (+13 more)

### Community 169 - "Response"
Cohesion: 0.17
Nodes (10): PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions, Price (+2 more)

### Community 171 - "Request"
Cohesion: 0.22
Nodes (9): Request, MaxPrice, MaxQuantity, MinPrice, MinQuantity, Name, OwnerId, SearchTerm (+1 more)

### Community 172 - "Product"
Cohesion: 0.06
Nodes (40): File map _(Build)_, Products, ISearchLocalized, Language, Product, Attributes, Description, Images (+32 more)

### Community 174 - "ProductImportJob"
Cohesion: 0.14
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 175 - "Setup.AddNotificationsSignalR"
Cohesion: 0.16
Nodes (4): Setup, Setup, SubjectUserIdProvider, RedisOtpService

### Community 176 - "TimeProvider"
Cohesion: 0.06
Nodes (15): HttpClientKeyedExtensions, HttpContentJsonExtensions, IWarehouseGateway, IWarehouseGatewayFactory, StockReservationId, Request, Id, Endpoint (+7 more)

### Community 177 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 179 - "Setup"
Cohesion: 0.09
Nodes (6): Setup, Setup, ModuleRegistry, Setup, Setup, Setup

### Community 180 - "SmsOptions"
Cohesion: 0.09
Nodes (23): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+15 more)

### Community 181 - "RabbitMqOptions"
Cohesion: 0.17
Nodes (12): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+4 more)

### Community 182 - "ProductsOptions"
Cohesion: 0.09
Nodes (19): ConcurrencyConfiguratorExtensions, ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit (+11 more)

### Community 183 - "ProductsDbContext"
Cohesion: 0.11
Nodes (8): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status

### Community 184 - "ChunkEncodingFreeS3Client"
Cohesion: 0.15
Nodes (3): ChunkEncodingFreeS3Client, DisableChunkEncodingHandler, Setup

### Community 185 - "SecretProtectionOptionsValidator"
Cohesion: 0.29
Nodes (5): Troubleshooting, SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator

### Community 186 - "Uri"
Cohesion: 0.17
Nodes (8): Request, ApiCredential, BaseUrl, Provider, StoreId, Response, Id, Url

### Community 187 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 188 - "Import/Request.cs"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 189 - "ProductTemplateId"
Cohesion: 0.06
Nodes (30): Products.Endpoints.ProductTemplates.v1.Create, GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, ProductTemplate, Brand, Color, IsActive (+22 more)

### Community 190 - "AI-assisted development workflow"
Cohesion: 0.25
Nodes (8): Adapting it, AI-assisted development workflow, `CLAUDE.md`, Guards, The commands, The four layers, The issue-to-pull-request automation, The knowledge graph

### Community 191 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.AddProduct, Endpoint, Response, Id

### Community 192 - "StoreId"
Cohesion: 0.08
Nodes (11): V1ProductCreatedDomainEvent, V1ProductSkuAssignedDomainEvent, ProductId, V1StoreApplicationSubmittedDomainEvent, StoreId, Request, Id, ImageId (+3 more)

### Community 193 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 194 - "Keycloak realm as code"
Cohesion: 0.22
Nodes (9): Editing the realm, Identity audit trail, Keycloak realm as code, Model, Production, Realms that already exist, Secrets, Seed users (dev / test only) (+1 more)

### Community 195 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.AddProduct, Endpoint, Response, Id

### Community 196 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 197 - "SetAttributes/Request.cs"
Cohesion: 0.19
Nodes (11): Products.Endpoints.Products.v1.My.SetAttributes, Request, AttributeItem, Name, Value, Body, Id, RequestBody (+3 more)

### Community 199 - "system_net"
Cohesion: 0.05
Nodes (12): Notifications.Application.Sms, IAM.Infrastructure.Keycloak.Representations, Notifications.Infrastructure.Email, Notifications.Infrastructure.Email.Brevo, Common.Infrastructure.Storage, Common.Application.Storage, Notifications.Application.Email, Notifications.Infrastructure.Sms.NetGsm (+4 more)

### Community 200 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 201 - "KeycloakScopes"
Cohesion: 0.17
Nodes (11): KeycloakScopes, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels, StockReservations (+3 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.17
Nodes (7): ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 203 - "CachingEntryDefaults"
Cohesion: 0.33
Nodes (6): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration

### Community 205 - "OpenApiOptions"
Cohesion: 0.25
Nodes (8): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title

### Community 210 - "Endpoint.MapEndpoint"
Cohesion: 0.40
Nodes (3): Products.Endpoints.Stores.v1.Create, Response, Id

### Community 211 - "HttpClient"
Cohesion: 0.11
Nodes (8): Setup, IServiceAccountTokenProvider, ServiceAccountTokenCache, AccessToken, ExpiresAt, ServiceAccountTokenProvider, Setup, WarehouseGatewayFactory

### Community 213 - "Request"
Cohesion: 0.25
Nodes (8): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken

### Community 214 - "AddImage/Request.cs"
Cohesion: 0.29
Nodes (5): Products.Endpoints.Products.v1.AddImage, Request, File, Id, RequestValidator

### Community 215 - "Response"
Cohesion: 0.17
Nodes (10): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Endpoint, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent (+2 more)

### Community 216 - ".SearchAsync"
Cohesion: 0.24
Nodes (7): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, Request, ProductName, ProductsSearchCacheExtensions, SearchProductsByTermRequestHandler

### Community 217 - "SecretProtector"
Cohesion: 0.11
Nodes (15): Authorization, Caching, Feature flags, Options and configuration, Platform building blocks, Results and errors, Secret protection, Webhooks (+7 more)

### Community 218 - "Request"
Cohesion: 0.17
Nodes (12): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken (+4 more)

### Community 219 - "BulkAdjust/Request.cs"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 220 - "AuditLogOptions"
Cohesion: 0.29
Nodes (6): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator

### Community 221 - "ReleaseReconcileOutcome"
Cohesion: 0.25
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 224 - "IServiceProvider"
Cohesion: 0.08
Nodes (8): ResultToAcceptedResponseTransformer, AuditLogRetentionJobRegistrar, StockJobRequeueJobRegistrar, StockJobsHousekeepingRegistrar, StockReleaseReconcileSweepJobRegistrar, WarehouseSecretReprotectSweepJobRegistrar, DeviceRegistryReconcileJobRegistrar, ProductJobsHousekeepingRegistrar

### Community 225 - "StockLevelId"
Cohesion: 0.06
Nodes (24): Inventory.Application.StockLevels.DomainEventHandlers.v1, Inventory.Domain.StockLevels.DomainEvents.v1, V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers, StockLowThresholdRecoveredIntegrationEventPublishingHandler, V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent (+16 more)

### Community 226 - "BackgroundJobsModule"
Cohesion: 0.13
Nodes (14): Concurrent safety, Cross-process call path, Files added by this PoC, How it works, How to run, Split-Deployment PoC, What this proves, What to check (+6 more)

### Community 227 - "SendForRegistration/Request.cs"
Cohesion: 0.33
Nodes (5): IAM.Endpoints.Otp.VersionNeutral.SendForRegistration, Request, CaptchaToken, PhoneNumber, RequestValidator

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.33
Nodes (5): IAM.Endpoints.Otp.VersionNeutral.SendForEmail, Request, CaptchaToken, Email, RequestValidator

### Community 229 - "ProductTemplates/v1/Create/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 230 - "Key decisions"
Cohesion: 0.29
Nodes (7): 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, 6. No language filter on read, Key decisions

### Community 231 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 233 - "Approve/Request.cs"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.Approve, Request, Id, RequestValidator

### Community 234 - "IInterModuleRequest"
Cohesion: 0.08
Nodes (21): DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse, SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, Endpoint, Endpoint (+13 more)

### Community 235 - "ApplyAuditingInterceptor"
Cohesion: 0.33
Nodes (3): ApplyAuditingInterceptor, ApplySearchLanguageInterceptor, Setup

### Community 236 - "Request"
Cohesion: 0.29
Nodes (7): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken

### Community 237 - "StatusSnapshot"
Cohesion: 0.29
Nodes (7): StatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 238 - "Response"
Cohesion: 0.29
Nodes (7): Response, Id, LowStockThreshold, ProductId, ProductName, QuantityOnHand, StoreId

### Community 239 - "Stores/v1/Deactivate/Request.cs"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.Deactivate, Request, Id, RequestValidator

### Community 241 - "ProductTemplates/v1/Deactivate/Request.cs"
Cohesion: 0.40
Nodes (4): Products.Endpoints.ProductTemplates.v1.Deactivate, Request, Id, RequestValidator

### Community 242 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 243 - "Reinstate/Request.cs"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.Reinstate, Request, Id, RequestValidator

### Community 244 - "Activate/Request.cs"
Cohesion: 0.40
Nodes (4): Products.Endpoints.ProductTemplates.v1.Activate, Request, Id, RequestValidator

### Community 245 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 246 - "system_globalization"
Cohesion: 0.06
Nodes (24): Common.InterModuleRequests, Common.Infrastructure.Localization, Common.Application.JsonConverters, Common.Infrastructure.Caching, Common.Infrastructure.Auth, IAssemblyReference, Constants, RequestValidator (+16 more)

### Community 247 - "How it works"
Cohesion: 0.33
Nodes (6): Cross-module term search, How it works, One-time setup _(Build, in a migration)_, Query path, Ranking, Write path

### Community 250 - "Request"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Tokens.VersionNeutral.Sessions.Revoke, Request, Id, RequestValidator

### Community 251 - "Response"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.Create, Endpoint, Response, Id

### Community 252 - "JobStatus"
Cohesion: 0.33
Nodes (5): JobStatus, Failed, Queued, Running, Succeeded

### Community 261 - "Request"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Request, Id, RequestValidator

### Community 263 - "Request"
Cohesion: 0.40
Nodes (4): Notifications.Infrastructure.Devices.UpdateCurrentPushToken, Request, PushToken, RequestValidator

### Community 264 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Products.v1.DownloadExport, Request, Id, RequestValidator

### Community 266 - "RowOutcome"
Cohesion: 0.40
Nodes (5): RowOutcome, Created, Rejected, Unchanged, Updated

### Community 269 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.05
Nodes (30): AuditLogDto, RouteHandlerBuilderExtensions, RouteHandlerBuilderExtensions, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions (+22 more)

### Community 270 - "Add search to a new entity _(Build checklist)_"
Cohesion: 0.50
Nodes (4): Add a new language/culture, Add search to a new entity _(Build checklist)_, Change the vector (weights, fields, or config), Extending and maintaining

### Community 272 - "v1/Request.cs"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Probe.v1, Request, Count, RequestValidator

### Community 273 - "Request"
Cohesion: 0.67
Nodes (3): Request, ProductId, Status

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.My.RemoveProduct, Request, Id, RequestValidator

### Community 276 - "RequestBody"
Cohesion: 0.67
Nodes (3): RequestBody, ProviderReference, TargetStatus

### Community 277 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.Suspend, Request, Id, RequestValidator

### Community 284 - "WorkbookReader.ReadRows"
Cohesion: 0.21
Nodes (3): StringExtensions, WorkbookReader, FormulaGuard

### Community 323 - "common_application_localization_resources"
Cohesion: 0.04
Nodes (41): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Products.v1.RemoveImage, Inventory.Endpoints.WarehouseConnections.v1.Get, Inventory.Endpoints.WarehouseConnections.v1.Deactivate, Inventory.Endpoints.StockReservations.v1.Release, Products.Endpoints.Products.v1.GetExport, Common.Application.ModelBinders (+33 more)

## Knowledge Gaps
- **1274 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1269 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1927 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **113 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `microsoft_extensions_logging` to `PushOptions`, `system_diagnostics`, `Common.Domain.ResultMonad`, `Program.cs`, `OutboxOptions.cs`, `ReverseProxyOptions`, `Common.Infrastructure.Extensions`, `CachingOptions.cs`, `FixedWindow`, `CustomValidator`, `microsoft_entityframeworkcore`, `KeycloakPermissionAuthorizationHandler.cs`, `CorsOptions`, `Host.Infrastructure`, `SecretProtectionOptionsValidator`, `IAMModule.cs`, `RequestLoggingOptions`, `.AddWarehouseGatewayInfrastructure`, `system_net`, `CustomValidator`, `PaginationRequest`, `Inventory.Domain.StockReservations`, `AuditLogOptions`, `ResiliencyOptions`, `Common.InterModuleRequests.Contracts`, `DevicesOptions`, `system_globalization`, `IamModule.MapEndpoints`?**
  _High betweenness centrality (0.059) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1274 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevel` be split into smaller, more focused modules?**
  _Cohesion score 0.07575757575757576 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `Endpoint.DownloadExportAsync`, `ProductImportJobRunner.SaveBatchAsync`, `StockReservation.ResolveReadOnly`, `List`, `WarehouseConnectionId`, `IPrivateObjectStore`, `DomainEvent`, `ProductImage`, `ProvisionUserResponseExtensions.ToResult`, `IOtpService`, `Endpoint.VerifyOtp`, `NetGsmSmsGateway`, `IInventoryDbContext`, `Result`, `Error`, `SmsOtpDispatchOutcome`, `Task`, `Common.Domain.Events`, `Products.Domain.Stores.DomainEvents.v1`, `PaginationResponse`, `Product`, `ResultTelemetryExtensions`, `TimeProvider`, `CaptchaOptions`, `ProductImportJobRunner`, `ProductTemplateId`, `BrevoEmailGateway`, `Persistence conventions`, `EmailOtpDispatchOutcome`, `ReCaptchaService`, `IIntegrationEventOutbox.Collect`, `InterModuleRequestHandler`, `.SearchAsync`, `DateTimeOffset`, `IResult`, `StockLevelId`, `Endpoint.SendOtp`, `StockBulkAdjustJobRunner`, `IInterModuleRequest`, `IInterModuleRequestClient`, `WarehouseConnection`, `ProductAttribute`, `ConstraintViolationExtensions`, `NotificationPayload`, `StockReservation.MirrorProviderStatus`?**
  _High betweenness centrality (0.050) - this node is a cross-community bridge._
- **Should `microsoft_extensions_logging` be split into smaller, more focused modules?**
  _Cohesion score 0.03664921465968586 - nodes in this community are weakly interconnected._
- **Why does `CustomValidator` connect `CustomValidator` to `Request`, `PushOptions`, `Request`, `Request`, `OutboxOptions.cs`, `v1/Request.cs`, `ReverseProxyOptions`, `Request`, `ResolveReadOnly/Request.cs`, `Request`, `CachingOptions.cs`, `Stores/v1/My/Update/Request.cs`, `FixedWindow`, `CustomValidator`, `CorsOptions`, `SecretProtectionOptionsValidator`, `Import/Request.cs`, `common_application_localization_resources`, `SetAttributes/Request.cs`, `Stores/v1/Update/Request.cs`, `Request`, `PaginationRequest`, `AddImage/Request.cs`, `SetPackageDimensions/Request.cs`, `BulkAdjust/Request.cs`, `AuditLogOptions`, `SendForRegistration/Request.cs`, `SendForEmail/Request.cs`, `ResiliencyOptions`, `RequestBody`, `ProductTemplates/v1/Create/Request.cs`, `Approve/Request.cs`, `Products/v1/Update/Request.cs`, `Stores/v1/Deactivate/Request.cs`, `Products/v1/My/Update/Request.cs`, `Receive/Request.cs`, `ProductTemplates/v1/Deactivate/Request.cs`, `Activate/Request.cs`, `DevicesOptions`, `system_globalization`, `Reinstate/Request.cs`, `Request`, `IamModule.MapEndpoints`, `Commit/Request.cs`?**
  _High betweenness centrality (0.033) - this node is a cross-community bridge._
- **Should `List` be split into smaller, more focused modules?**
  _Cohesion score 0.12181616832779624 - nodes in this community are weakly interconnected._