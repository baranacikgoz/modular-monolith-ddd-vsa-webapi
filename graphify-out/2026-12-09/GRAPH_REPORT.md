# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-05)

## Corpus Check
- 882 files · ~193,103 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 6513 nodes · 19531 edges · 328 communities (213 shown, 115 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 1702 edges (avg confidence: 0.83)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `4cb2ffe9`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevel
- StockReservation
- microsoft_extensions_logging
- Products.Endpoints
- ApplicationUserId
- KeycloakTokenClient
- Common.InterModuleRequests.Products
- IPrivateObjectStore
- DomainEvent
- Result
- Common.Domain.ResultMonad
- ProductExportJobRunner
- ProductImage
- Response
- CreateStoreRateLimitingPolicy
- EmailOptions
- OtpOptions
- ResultToResponseTransformer.cs
- Common.Infrastructure.Extensions
- FullTextSearchOptions
- BoundedRequestCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- IInterModuleRequestClient
- InventoryOptions
- IInventoryDbContext
- IEnumerable
- Endpoint.PageMovementsAsync
- KeycloakPermissionAuthorizationHandler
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
- JwtBearerConfigureOptions
- Common.Domain.Events
- StoreId
- PaginationQueryableExtensions
- system_diagnostics
- OutboxOptions
- ProcessedMessage
- Outbox Misuse Check
- Request
- Add Integration Event Command
- host
- Response
- CaptchaOptions
- BulkImportOptions
- RedisFixedWindowRateLimiter
- AlertRecipientsReconciliationJob
- DeviceRegistryReconciliationService
- Cross-Module Reference Violation
- KeycloakPermissionAuthorizationHandler.cs
- ProductImportJobRunner
- Bogus Test Data
- InventoryDbContext
- RequestLoggingOptions
- V1WarehouseConnectionCreatedDomainEvent
- StoreAccess
- BrevoEmailGateway
- IAuditableEntity
- RouteHandlerBuilderExtensions.TransformResultTo
- Persistence conventions
- .AddWarehouseGatewayInfrastructure
- Stores/v1/Update/Request.cs
- Getting started
- Endpoint.HandleAsync
- JsonApiWarehouseGateway
- AsNoTracking Coverage Check
- IIntegrationEventOutbox.Collect
- ProvisionUserRequestHandler
- InterModuleRequestHandler
- KeycloakOptions
- BaseDbContext
- Request
- Request
- IOptions
- PaginationRequest
- EntityTypeBuilder
- Inventory.Domain.StockReservations
- AlertRecipientsReconciliationJob
- Endpoint.SendOtp
- Configuration-Driven Module Registration
- SetPackageDimensions/Request.cs
- StoreAccessReconciliationJob
- IApplicationBuilder
- BackgroundJobsModule.AddServices
- DatabaseSeederOrchestrator
- DateTimeOffset
- OpenApiOptions
- ILogger
- Endpoint.GetProductAsync
- Response
- RequestBody
- SendPhoneOtpRequestHandler.HandleAsync
- ResiliencyOptions
- NotificationsTelemetry
- StockBulkAdjustJobRunner
- Products.Domain.Stores
- Setup.MapUsersEndpoints
- Common.InterModuleRequests.Contracts
- WarehouseConnectionResponse
- Endpoint.RegisterAsync
- Products/v1/Update/Request.cs
- StockReservation.MirrorProviderStatus
- WarehouseConnection
- ProductAttribute
- Products/v1/My/Update/Request.cs
- Receive/Request.cs
- KeyedResiliencePipelines
- StronglyTypedIdHelper.TryDeserialize
- CurrentUser
- CancellationToken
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
- AuditLogRetentionService
- PushOptions
- AuditableEntity
- HttpContext
- services
- mm.postgres
- AuditableEntityResponse
- IStronglyTypedId
- mm.rabbitmq
- Endpoint.ReserveSeriesAsync
- OutboxOptions.cs
- Response
- Reserve/Request.cs
- NotificationsTelemetry
- Response
- ResolveReadOnly/Request.cs
- RequestBody
- Response
- README (Boilerplate Overview)
- NetGsmSmsGateway
- KeycloakPermissionRequirement
- Pagination and search
- CachingOptions.cs
- Result
- Stores/v1/My/Update/Request.cs
- FirebasePushGateway
- DomainEventConverter
- EmailOptions.cs
- KeycloakPermissionPolicyProvider
- SmsOtpDispatchOutcome
- FixedWindow
- CustomValidator
- NotificationsHub.OnConnectedAsync
- IProductsDbContext
- MigrationGuard.EnsureNoMigrationsPending
- Response
- Notifications.Application/IAssemblyReference.cs
- WebhookDeliveryOutcome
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
- IReceiveEndpointConfigurator
- ProductsDbContext
- ChunkEncodingFreeS3Client
- SecretProtectionOptionsValidator
- Uri
- Import/Request.cs
- ProductTemplateId
- AI-assisted development workflow
- Endpoint.MapEndpoint
- ProductId
- Response
- Keycloak realm as code
- Endpoint.MapEndpoint
- IntegrationEventOutbox
- SetAttributes/Request.cs
- StronglyTypedIdBinder.cs
- system_net
- EmailOtpDispatchOutcome
- KeycloakScopes
- ReCaptchaService
- CachingEntryDefaults
- VerifyEmail/Request.cs
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- Endpoint.MapEndpoint
- HttpClient
- WarehouseOutcomeUnknownException
- Response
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
- Split-Deployment PoC
- ProductTemplates/v1/Create/Request.cs
- ProjectionUpsertOutcome
- SearchLanguageResolver
- Approve/Request.cs
- IInterModuleRequest
- WarehouseAddressRefusedException
- ConstraintViolationExtensions
- Response
- DevicesOptions
- system_globalization
- IAM.Domain
- BoundedCaptureStream
- Request
- Response
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- Request
- Request
- Request
- Inventory.Application/IAssemblyReference.cs
- Request
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- RouteGroupBuilder
- Request
- v1/Request.cs
- ReverseProxyOptions
- Request
- Request
- Inventory.Endpoints
- IAM.Endpoints
- Notifications.Infrastructure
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

## Communities (328 total, 115 thin omitted)

### Community 0 - "StockLevel"
Cohesion: 0.08
Nodes (26): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+18 more)

### Community 1 - "StockReservation"
Cohesion: 0.05
Nodes (37): V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationReadOnlyResolvedDomainEvent, StatusSnapshot, Active, Committed, Expired, Released (+29 more)

### Community 2 - "microsoft_extensions_logging"
Cohesion: 0.04
Nodes (36): Notifications.Application.Sms, Notifications.Infrastructure.Devices, Common.Application.Persistence.Inbox, Notifications.Infrastructure.Email, Inventory.Application.Persistence, Inventory.Application.IntegrationEventHandlers, Notifications.Infrastructure.Alerts, Common.IntegrationEvents (+28 more)

### Community 5 - "ApplicationUserId"
Cohesion: 0.06
Nodes (25): ApplicationUserId, IsEmpty, Value, Id, IKeycloakAdminClient, KeycloakUser, KeycloakUserPage, KeycloakUserSession (+17 more)

### Community 6 - "KeycloakTokenClient"
Cohesion: 0.10
Nodes (16): KeycloakTokens, KeycloakTokenClient, DecisionRepresentation, Result, PermissionRepresentation, ResourceName, Scopes, TokenErrorRepresentation (+8 more)

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.04
Nodes (24): Object storage, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, IPrivateObjectStore, IPublicObjectStore, ObjectListItem (+16 more)

### Community 9 - "DomainEvent"
Cohesion: 0.06
Nodes (21): Inventory.Domain.WarehouseConnections.DomainEvents.v1, AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id (+13 more)

### Community 10 - "Result"
Cohesion: 0.05
Nodes (9): IBackgroundJobs, IRecurringBackgroundJobs, OtpCacheEntry, FeatureFlagResultExtensions, AsyncExtensions, BackgroundJobsService, RecurringBackgroundJobsService, StockCounterWriter (+1 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (38): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Endpoints.StockLevels.v1.Search, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Common.Application.Search, Products.Endpoints.Stores, Inventory.Endpoints.StockReservations.v1.WebhookCallback (+30 more)

### Community 12 - "ProductExportJobRunner"
Cohesion: 0.16
Nodes (5): ProductExportJobId, CsvWriter, ProductExportJobRunner, ExportPageRequest, ExportRow

### Community 13 - "ProductImage"
Cohesion: 0.08
Nodes (17): V1ProductImageRemovedDomainEventHandlers, RemovedImageObjectOrphanedIntegrationEventPublishingHandler, V1ProductImagesRemovedWithProductDomainEventHandlers, ProductImageObjectsOrphanedIntegrationEventPublishingHandler, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage, ContentType (+9 more)

### Community 14 - "Response"
Cohesion: 0.05
Nodes (40): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, IAM.Endpoints.Users.VersionNeutral.Me.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn (+32 more)

### Community 15 - "CreateStoreRateLimitingPolicy"
Cohesion: 0.12
Nodes (6): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RetryAfterHeaderExtensions, RateLimitingMiddleware, CreateStoreRateLimitingPolicy, OnRejected

### Community 16 - "EmailOptions"
Cohesion: 0.09
Nodes (21): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+13 more)

### Community 17 - "OtpOptions"
Cohesion: 0.07
Nodes (20): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+12 more)

### Community 18 - "ResultToResponseTransformer.cs"
Cohesion: 0.11
Nodes (6): Common.Application.EndpointFilters, ProblemResponse, ResultToCreatedResponseTransformer, ResultToResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter

### Community 19 - "Common.Infrastructure.Extensions"
Cohesion: 0.08
Nodes (18): Common.Infrastructure.Modules, Common.Endpoints.Versioning, Products.Endpoints.Probe, Common.Infrastructure.RateLimiting, Products.Infrastructure.RateLimiting, Inventory.Endpoints.StockLevels, Common.Infrastructure.Extensions, IAM.Endpoints.Otp.VersionNeutral (+10 more)

### Community 20 - "FullTextSearchOptions"
Cohesion: 0.08
Nodes (27): 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, 6. No language filter on read, Configuration, Cross-module term search (+19 more)

### Community 21 - "BoundedRequestCaptureStream"
Cohesion: 0.09
Nodes (11): Observability, SensitivePathRule, Methods, Path, RequestResponseBodyLoggingMiddleware, BoundedRequestCaptureStream, CanRead, CanSeek (+3 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.08
Nodes (19): AlertRecipient, Email, LastSeenOn, UserId, DeviceRegistration, ClientId, DeviceId, DeviceName (+11 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.06
Nodes (35): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+27 more)

### Community 24 - "IInterModuleRequestClient"
Cohesion: 0.13
Nodes (13): IInterModuleRequestClient, DeprovisionUserRequest, DeprovisionUserResponse, VerifyEmailOtpRequest, VerifyEmailOtpResponse, EmailNormalization, VerifyEmailOtpResponseExtensions, Endpoint (+5 more)

### Community 25 - "InventoryOptions"
Cohesion: 0.04
Nodes (40): BackgroundJobs, IIntegrationEventOutbox, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId (+32 more)

### Community 26 - "IInventoryDbContext"
Cohesion: 0.07
Nodes (21): IInventoryDbContext, ProductSummaries, StockBulkAdjustJobs, StockLevels, StockMovements, StockPushDirtyItems, StockReservations, StoreAccess (+13 more)

### Community 27 - "IEnumerable"
Cohesion: 0.08
Nodes (28): IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, IamModule, ActivitySourceNames (+20 more)

### Community 28 - "Endpoint.PageMovementsAsync"
Cohesion: 0.14
Nodes (12): Inventory.Endpoints.StockReservations.v1.ReserveSeries, CollectionExtensions, ActorNames, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, Endpoint (+4 more)

### Community 29 - "KeycloakPermissionAuthorizationHandler"
Cohesion: 0.10
Nodes (7): IKeycloakPermissionClient, GrantedPermission, AccessTokenReader, KeycloakPermissionAuthorizationHandler, HttpContentJsonExtensions, KeycloakPaths, KeycloakPermissionClient

### Community 30 - "Error"
Cohesion: 0.08
Nodes (24): Error, Key, ParameterName, StatusCode, SubErrors, Value, CaptchaErrors, IdentityErrors (+16 more)

### Community 32 - "IDbContext"
Cohesion: 0.14
Nodes (7): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database

### Community 33 - "Response"
Cohesion: 0.22
Nodes (7): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Endpoint, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 34 - "Response"
Cohesion: 0.05
Nodes (38): StoreStatus, Active, Inactive, PendingApproval, Suspended, Endpoint, Response, Address (+30 more)

### Community 35 - "OutboxMessage"
Cohesion: 0.06
Nodes (24): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+16 more)

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.11
Nodes (12): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, BackgroundJobsModule, ActivitySourceNames (+4 more)

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.08
Nodes (23): CredentialRepresentation, Temporary, Type, Value, ErrorRepresentation, Error, ErrorDescription, ErrorMessage (+15 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.04
Nodes (32): Common.Infrastructure.Persistence.Inbox, Inventory.Domain.WebhookDeliveries, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence.Seeding, Inventory.Infrastructure.IntegrationEventHandlers, Common.Domain.StronglyTypedIds, Inventory.Domain.StockCounters, Inventory.Application.ProductSummaries (+24 more)

### Community 39 - "ObservabilityOptions"
Cohesion: 0.08
Nodes (17): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+9 more)

### Community 41 - "Common.Domain.Events"
Cohesion: 0.07
Nodes (13): Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Application.StockReservations.DomainEventHandlers.v1, Inventory.Domain.StockLevels.DomainEvents.v1, IEventHandler, V1StockReservationCommittedDomainEventHandlers, V1StockReservationProviderEventTimeRecordedDomainEvent (+5 more)

### Community 42 - "StoreId"
Cohesion: 0.09
Nodes (7): Products.Domain.Stores.DomainEvents.v1, V1StoreAddressUpdatedDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreReinstatedDomainEvent, V1StoreSuspendedDomainEvent, StoreId, StoreConfiguration

### Community 43 - "PaginationQueryableExtensions"
Cohesion: 0.11
Nodes (8): PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie, ParameterReplacer

### Community 44 - "system_diagnostics"
Cohesion: 0.08
Nodes (6): BackgroundJobs.Telemetry, Products.Endpoints.Products.v1.Import, BackgroundJobs, Inventory.Endpoints.StockLevels.v1.BulkAdjust, LoginMethods, SessionRevokedReasons

### Community 45 - "OutboxOptions"
Cohesion: 0.05
Nodes (28): Adding a module or a feature, How modules fit together, Modules, Outbox, OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds (+20 more)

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
Cohesion: 0.20
Nodes (10): Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn, StartedOn (+2 more)

### Community 52 - "CaptchaOptions"
Cohesion: 0.09
Nodes (19): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold (+11 more)

### Community 53 - "BulkImportOptions"
Cohesion: 0.18
Nodes (7): RouteHandlerBuilderExtensions, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, Endpoint

### Community 54 - "RedisFixedWindowRateLimiter"
Cohesion: 0.22
Nodes (5): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration

### Community 55 - "AlertRecipientsReconciliationJob"
Cohesion: 0.19
Nodes (7): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, AlertRecipientsCursor

### Community 56 - "DeviceRegistryReconciliationService"
Cohesion: 0.25
Nodes (5): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler, DeviceRegistryReconciliationService

### Community 58 - "KeycloakPermissionAuthorizationHandler.cs"
Cohesion: 0.11
Nodes (4): Common.Infrastructure.Auth.Services, IAM.Infrastructure.Auth, Notifications.Infrastructure.Hubs, Notifications.Application.Hubs

### Community 59 - "ProductImportJobRunner"
Cohesion: 0.14
Nodes (8): ProductImportJobId, ProductImportJobRunner, RowOutcome, Created, Rejected, Unchanged, Updated, Slice

### Community 61 - "InventoryDbContext"
Cohesion: 0.09
Nodes (22): StoreDailyStockTotal, CommittedReservations, CommittedUnits, Day, StoreId, StockPushDirtyItem, LastErrorKey, MarkedOn (+14 more)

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
Cohesion: 0.13
Nodes (15): BrevoEmailGateway, SendContact, Email, Name, SendErrorBody, Code, Message, SendRequestBody (+7 more)

### Community 66 - "IAuditableEntity"
Cohesion: 0.12
Nodes (12): Add a new language/culture, Add search to a new entity _(Build checklist)_, Change the vector (weights, fields, or config), Extending and maintaining, IAuditableEntity, CreatedBy, CreatedOn, LastModifiedBy (+4 more)

### Community 67 - "RouteHandlerBuilderExtensions.TransformResultTo"
Cohesion: 0.06
Nodes (22): Inventory.Endpoints.StockLevels.v1.DailyTotals, ResultToResponseTransformer, Setup, Response, CommittedReservations, CommittedUnits, Day, Endpoint (+14 more)

### Community 68 - "Persistence conventions"
Cohesion: 0.08
Nodes (13): Common.Domain, Persistence conventions, ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm (+5 more)

### Community 69 - ".AddWarehouseGatewayInfrastructure"
Cohesion: 0.17
Nodes (5): WarehouseAddressPolicy, Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "Stores/v1/Update/Request.cs"
Cohesion: 0.19
Nodes (10): Products.Endpoints.Stores.v1.Update, Request, Body, Id, RequestBody, Address, Description, Name (+2 more)

### Community 71 - "Getting started"
Cohesion: 0.12
Nodes (17): Configuration, Connect a store to a warehouse system, Errors, Getting started, Prerequisites, Queued work: accept, queue, poll, Run the API from the command line instead, Run the load test (+9 more)

### Community 72 - "Endpoint.HandleAsync"
Cohesion: 0.23
Nodes (7): Cross-process call path, How it works, ICoreModule, GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, Endpoint

### Community 73 - "JsonApiWarehouseGateway"
Cohesion: 0.23
Nodes (6): JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 75 - "IIntegrationEventOutbox.Collect"
Cohesion: 0.08
Nodes (19): DomainEventHandlerBase, IEventHandlerWrapper, StoreAccessChangedIntegrationEvent, V1StoreAccessDomainEventHandlers, StoreApprovedAccessPublishingHandler, StoreCreatedAccessPublishingHandler, StoreDeactivatedAccessPublishingHandler, StoreDeactivatedWithStockOnHandAccessPublishingHandler (+11 more)

### Community 76 - "ProvisionUserRequestHandler"
Cohesion: 0.18
Nodes (10): ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected, ProvisionUserRequest, ProvisionUserResponse (+2 more)

### Community 77 - "InterModuleRequestHandler"
Cohesion: 0.38
Nodes (4): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, GetDeviceSessionsRequestHandler

### Community 78 - "KeycloakOptions"
Cohesion: 0.07
Nodes (24): KeycloakOptions, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds, Realm, RequireHttpsMetadata, ResourceClientId (+16 more)

### Community 79 - "BaseDbContext"
Cohesion: 0.15
Nodes (9): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, BaseDbContext, AuditLog (+1 more)

### Community 80 - "Request"
Cohesion: 0.33
Nodes (6): Request, Body, Id, RequestBody, Quantity, Reason

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "IOptions"
Cohesion: 0.03
Nodes (68): IAM, Inventory, Notifications, Projections and reconciliation, Transactional outbox and inbox, IntegrationEventHandlerBase, MaxEventAge, CachingOptions (+60 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.03
Nodes (71): Products.Endpoints.Products.v1.ListImports, Inventory.Endpoints.StockReservations.v1.My.Search, Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, Inventory.Endpoints.WarehouseConnections.v1.My.Search, Products.Endpoints.Products.v1.AuditLog, PaginationRequest, After (+63 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.13
Nodes (10): AuditableEntityConfiguration, JobRowConfiguration, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StockReservationConfiguration, WarehouseConnectionConfiguration, DeviceRegistrationConfiguration, ProductConfiguration (+2 more)

### Community 85 - "Inventory.Domain.StockReservations"
Cohesion: 0.19
Nodes (7): Inventory.Application.WarehouseConnections, Inventory.Infrastructure.InterModuleRequestHandlers, Inventory.Domain.StockReservations, Inventory.Domain.StockReservations.Errors, Inventory.Infrastructure.Telemetry, Common.InterModuleRequests.Inventory, Inventory.Infrastructure.StockReservations

### Community 86 - "AlertRecipientsReconciliationJob"
Cohesion: 0.11
Nodes (12): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, ProjectionReconciliationOptions, MaxPages (+4 more)

### Community 87 - "Endpoint.SendOtp"
Cohesion: 0.17
Nodes (5): CacheKeys, For, SendEmailOtpRequest, SendEmailOtpResponse, SendEmailOtpRequestHandler

### Community 89 - "SetPackageDimensions/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg (+3 more)

### Community 90 - "StoreAccessReconciliationJob"
Cohesion: 0.17
Nodes (7): GetStoresPageRequest, GetStoresPageResponse, StorePageItem, StoreAccessReconciliationCursor, StoreAccessReconciliationJob, StoreAccessReconciliationJobRegistrar, GetStoresPageRequestHandler

### Community 91 - "IApplicationBuilder"
Cohesion: 0.13
Nodes (5): Setup, EnrichLogsWithUserInfoMiddleware, Setup, Setup, Setup

### Community 93 - "DatabaseSeederOrchestrator"
Cohesion: 0.13
Nodes (7): DatabaseOptions, ConnectionString, IDatabaseSeeder, Priority, DatabaseSeederOrchestrator, SeedingCompletionTracker, Setup

### Community 94 - "DateTimeOffset"
Cohesion: 0.05
Nodes (11): Dirty set and lease, WarehouseConnectionId, Endpoint, Request, Id, Request, Id, MarkStockPushDirtyOnStockQuantityChangedHandler (+3 more)

### Community 95 - "OpenApiOptions"
Cohesion: 0.05
Nodes (18): Host, Host.Configurations, Host.Swagger, OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger (+10 more)

### Community 96 - "ILogger"
Cohesion: 0.05
Nodes (13): EventDispatcher, OutboxSaveHelper, GlobalExceptionHandlingMiddleware, LoginCompletion, RegistrationCompletion, StockReservationExpirySweepService, NotifyRoleOnCriticalAlertRaisedHandler, NotificationsHub (+5 more)

### Community 97 - "Endpoint.GetProductAsync"
Cohesion: 0.26
Nodes (5): IInterModuleRequestHandler, InterModuleRequestHandler, GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 98 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 99 - "RequestBody"
Cohesion: 0.09
Nodes (20): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator (+12 more)

### Community 100 - "SendPhoneOtpRequestHandler.HandleAsync"
Cohesion: 0.18
Nodes (9): SendPhoneOtpRequest, SendPhoneOtpResponse, Endpoint, SmsCategory, CommercialIndividual, CommercialMerchant, Transactional, SmsMessage (+1 more)

### Community 101 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.21
Nodes (7): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 103 - "StockBulkAdjustJobRunner"
Cohesion: 0.05
Nodes (33): Job rows, IBackgroundUserContext, UserId, JobHousekeepingJob, BackgroundUserContext, UserId, StockBulkAdjustJob, ClientRequestId (+25 more)

### Community 104 - "Products.Domain.Stores"
Cohesion: 0.06
Nodes (29): Products.Infrastructure.Persistence, Products.Domain.Products.DomainEvents.v1, Products.Endpoints.Stores.v1.GetApplication, Products.Infrastructure.InterModuleRequestHandlers, Products.Application.Exports, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Infrastructure.Imports (+21 more)

### Community 105 - "Setup.MapUsersEndpoints"
Cohesion: 0.07
Nodes (20): IAM.Endpoints.Users.VersionNeutral.SelfRegister, IAM.Endpoints.Users.VersionNeutral.CheckRegistration, IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Endpoint, Response, IsRegistered, Endpoint, Endpoint (+12 more)

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.06
Nodes (24): Notifications.Application.Otp, Common.Endpoints, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Common.Application.Caching, Common.Application.FeatureManagement, IAM.Endpoints.Otp, Notifications.Application.Persistence (+16 more)

### Community 107 - "WarehouseConnectionResponse"
Cohesion: 0.08
Nodes (20): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Inventory.Endpoints.WarehouseConnections.v1.Create, Setup, Response, Id, WebhookPath, WebhookSecret, Endpoint (+12 more)

### Community 108 - "Endpoint.RegisterAsync"
Cohesion: 0.13
Nodes (13): UserSignedInIntegrationEvent, BindDeviceSessionRequest, BindDeviceSessionResponse, OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest (+5 more)

### Community 109 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 110 - "StockReservation.MirrorProviderStatus"
Cohesion: 0.18
Nodes (9): V1StockReservationProviderStatusMirroredDomainEvent, ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown (+1 more)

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
Cohesion: 0.14
Nodes (8): CurrentUser, BackgroundUserIdAsString, IdAsString, IsAuthenticated, Principal, Roles, SessionId, HttpContextTargetingContextAccessor

### Community 118 - "CancellationToken"
Cohesion: 0.04
Nodes (9): IVariantFeatureManagerExtensions, IInboxStore, EmailMessage, INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage, SignalRNotificationDispatcher (+1 more)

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
Cohesion: 0.09
Nodes (21): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+13 more)

### Community 126 - "WarehouseConnections/v1/Search/Request.cs"
Cohesion: 0.20
Nodes (8): Inventory.Endpoints.WarehouseConnections.v1.Search, WarehouseConnectionStatus, Active, Deactivated, Request, Status, StoreId, RequestValidator

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "Endpoint.DownloadExportAsync"
Cohesion: 0.21
Nodes (9): JobStatus, Failed, Queued, Running, Succeeded, Endpoint, FileDownload, FileReference (+1 more)

### Community 129 - "ProductImportJobRunner.SaveBatchAsync"
Cohesion: 0.20
Nodes (9): ProductImportRowError, BatchSummary, RowResult, Created, Unchanged, Updated, ProductRow, RowParser (+1 more)

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.06
Nodes (18): Setup, Setup, Setup, Setup, Setup, Setup, Setup, Setup (+10 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.08
Nodes (25): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+17 more)

### Community 134 - "AuditLogRetentionService"
Cohesion: 0.22
Nodes (3): AuditLogRetentionJobRegistrar, AuditLogRetentionService, Setup

### Community 135 - "PushOptions"
Cohesion: 0.11
Nodes (20): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+12 more)

### Community 136 - "AuditableEntity"
Cohesion: 0.20
Nodes (8): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version

### Community 137 - "HttpContext"
Cohesion: 0.15
Nodes (7): Rate limiting and resilience, RequestBodyLimitMetadata, MaxBodyBytes, RequestBodyLimitMiddleware, HttpContextExtensions, RateLimitPartitions, SecurityHeadersMiddleware

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "AuditableEntityResponse"
Cohesion: 0.05
Nodes (39): Products.Endpoints.Products.v1.Search, AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, PackageDimensionsResponse (+31 more)

### Community 141 - "IStronglyTypedId"
Cohesion: 0.05
Nodes (23): Inter-module requests, StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds (+15 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 143 - "Endpoint.ReserveSeriesAsync"
Cohesion: 0.33
Nodes (4): GetProductRequest, GetProductResponse, Endpoint, GetProductRequestHandler

### Community 144 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 145 - "Response"
Cohesion: 0.25
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 146 - "Reserve/Request.cs"
Cohesion: 0.24
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 148 - "Response"
Cohesion: 0.15
Nodes (11): Inventory.Endpoints.StockReservations.v1.Get, Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId, ProviderReference, ProviderStatus (+3 more)

### Community 149 - "ResolveReadOnly/Request.cs"
Cohesion: 0.31
Nodes (6): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Request, Body, Id, RequestBodyValidator, RequestValidator

### Community 150 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 151 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, CreatedOn, Description, Id, Name, OwnerId

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.12
Nodes (14): NetGsmSmsGateway, SendMessageBody, Msg, No, SendRequestBody, AppName, Encoding, IysFilter (+6 more)

### Community 154 - "KeycloakPermissionRequirement"
Cohesion: 0.24
Nodes (3): KeycloakPermission, KeycloakPermissionRequirement, Permission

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

### Community 159 - "FirebasePushGateway"
Cohesion: 0.22
Nodes (3): IPushGateway, DummyPushGateway, FirebasePushGateway

### Community 161 - "EmailOptions.cs"
Cohesion: 0.25
Nodes (7): EmailOptionsValidator, EmailTemplate, HtmlBody, Subject, TextBody, EmailTemplatesOptions, Otp

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "FixedWindow"
Cohesion: 0.29
Nodes (6): FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 165 - "CustomValidator"
Cohesion: 0.03
Nodes (43): Inventory.Endpoints.StockLevels.v1.Adjust, Common.Application.Validation, AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, CaptchaOptionsValidator, DatabaseOptionsValidator, FullTextSearchOptionsValidator (+35 more)

### Community 167 - "IProductsDbContext"
Cohesion: 0.04
Nodes (30): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, PaginationResponse, HasNext (+22 more)

### Community 168 - "MigrationGuard.EnsureNoMigrationsPending"
Cohesion: 0.39
Nodes (3): AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard

### Community 169 - "Response"
Cohesion: 0.17
Nodes (10): PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions, Price (+2 more)

### Community 171 - "WebhookDeliveryOutcome"
Cohesion: 0.25
Nodes (7): WebhookDeliveryOutcome, Applied, Duplicate, Ignored, Mirrored, Stale, Unrecognized

### Community 172 - "Product"
Cohesion: 0.05
Nodes (40): File map _(Build)_, Products, ISearchLocalized, Language, V1ProductDescriptionUpdatedDomainEvent, Product, Attributes, Description (+32 more)

### Community 174 - "ProductImportJob"
Cohesion: 0.15
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 175 - "Setup.AddNotificationsSignalR"
Cohesion: 0.16
Nodes (4): Setup, Setup, SubjectUserIdProvider, RedisOtpService

### Community 176 - "TimeProvider"
Cohesion: 0.05
Nodes (20): HttpClientKeyedExtensions, IWarehouseGateway, IWarehouseGatewayFactory, WarehouseStockQuantity, StockReservationId, Endpoint, Request, Id (+12 more)

### Community 177 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 179 - "Setup"
Cohesion: 0.07
Nodes (7): Host.Infrastructure, HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, Setup, ModuleRegistry

### Community 180 - "SmsOptions"
Cohesion: 0.09
Nodes (23): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+15 more)

### Community 181 - "RabbitMqOptions"
Cohesion: 0.17
Nodes (12): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+4 more)

### Community 183 - "ProductsDbContext"
Cohesion: 0.09
Nodes (13): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+5 more)

### Community 184 - "ChunkEncodingFreeS3Client"
Cohesion: 0.15
Nodes (3): ChunkEncodingFreeS3Client, DisableChunkEncodingHandler, Setup

### Community 185 - "SecretProtectionOptionsValidator"
Cohesion: 0.29
Nodes (5): Troubleshooting, SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator

### Community 186 - "Uri"
Cohesion: 0.17
Nodes (8): Request, ApiCredential, BaseUrl, Provider, StoreId, Response, Id, Url

### Community 188 - "Import/Request.cs"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 189 - "ProductTemplateId"
Cohesion: 0.06
Nodes (29): Products.Endpoints.ProductTemplates.v1.Create, ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId (+21 more)

### Community 190 - "AI-assisted development workflow"
Cohesion: 0.25
Nodes (8): Adapting it, AI-assisted development workflow, `CLAUDE.md`, Guards, The commands, The four layers, The issue-to-pull-request automation, The knowledge graph

### Community 191 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.AddProduct, Endpoint, Response, Id

### Community 192 - "ProductId"
Cohesion: 0.06
Nodes (14): V1ProductCreatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, ProductCreatedIntegrationEventPublishingHandler, V1ProductNameUpdatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, V1ProductCreatedDomainEvent, V1ProductNameUpdatedDomainEvent, V1ProductPriceDecreasedDomainEvent (+6 more)

### Community 193 - "Response"
Cohesion: 0.12
Nodes (15): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+7 more)

### Community 194 - "Keycloak realm as code"
Cohesion: 0.22
Nodes (9): Editing the realm, Identity audit trail, Keycloak realm as code, Model, Production, Realms that already exist, Secrets, Seed users (dev / test only) (+1 more)

### Community 195 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.AddProduct, Endpoint, Response, Id

### Community 197 - "SetAttributes/Request.cs"
Cohesion: 0.19
Nodes (11): Products.Endpoints.Products.v1.My.SetAttributes, Request, AttributeItem, Name, Value, Body, Id, RequestBody (+3 more)

### Community 199 - "system_net"
Cohesion: 0.04
Nodes (13): Inventory.Domain.WarehouseConnections.Errors, Notifications.Application.Push, IAM.Infrastructure.Keycloak.Representations, Common.Infrastructure.Storage, Inventory.Infrastructure.Gateway, Common.Application.Storage, Notifications.Application.Email, Notifications.Infrastructure.Sms.NetGsm (+5 more)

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

### Community 205 - "VerifyEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 210 - "Endpoint.MapEndpoint"
Cohesion: 0.40
Nodes (3): Products.Endpoints.Stores.v1.Create, Response, Id

### Community 213 - "Response"
Cohesion: 0.50
Nodes (3): Inventory.Endpoints.StockReservations.v1.Reserve, Response, Id

### Community 214 - "AddImage/Request.cs"
Cohesion: 0.29
Nodes (5): Products.Endpoints.Products.v1.AddImage, Request, File, Id, RequestValidator

### Community 215 - "Response"
Cohesion: 0.17
Nodes (10): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Endpoint, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent (+2 more)

### Community 216 - ".SearchAsync"
Cohesion: 0.29
Nodes (6): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, Request, ProductName, SearchProductsByTermRequestHandler

### Community 217 - "SecretProtector"
Cohesion: 0.09
Nodes (19): Authorization, Caching, Feature flags, Localization, Options and configuration, Platform building blocks, Results and errors, Secret protection (+11 more)

### Community 218 - "Request"
Cohesion: 0.03
Nodes (61): IAM.Domain.Users, IAM.Endpoints.Otp.VersionNeutral.SendForLogin, Common.Domain.Extensions, Common.Domain.Devices, IAM.Endpoints.Otp.VersionNeutral.SendForRegistration, IAM.Endpoints.Common.Validations, DeviceSessionConstants, CommonValidations (+53 more)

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
Cohesion: 0.07
Nodes (9): ResultToAcceptedResponseTransformer, StockJobRequeueJobRegistrar, StockJobsHousekeepingRegistrar, StockPushSweepJobRegistrar, StockReleaseReconcileSweepJobRegistrar, StockReservationExpirySweepJobRegistrar, WarehouseSecretReprotectSweepJobRegistrar, DeviceRegistryReconcileJobRegistrar (+1 more)

### Community 225 - "StockLevelId"
Cohesion: 0.05
Nodes (30): Inventory.Application.StockLevels.DomainEventHandlers.v1, V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers, StockLowThresholdRecoveredIntegrationEventPublishingHandler, V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent (+22 more)

### Community 226 - "Split-Deployment PoC"
Cohesion: 0.33
Nodes (6): Concurrent safety, Files added by this PoC, How to run, Split-Deployment PoC, What this proves, What to check

### Community 229 - "ProductTemplates/v1/Create/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 231 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 233 - "Approve/Request.cs"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.Approve, Request, Id, RequestValidator

### Community 234 - "IInterModuleRequest"
Cohesion: 0.13
Nodes (15): IInterModuleRequest, DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse, SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, Endpoint (+7 more)

### Community 242 - "Response"
Cohesion: 0.25
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 245 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 246 - "system_globalization"
Cohesion: 0.05
Nodes (26): Common.InterModuleRequests, Common.Infrastructure.Localization, Common.Application.JsonConverters, Common.Infrastructure.Caching, Common.Infrastructure.Auth, IAssemblyReference, Constants, RequestValidator (+18 more)

### Community 249 - "BoundedCaptureStream"
Cohesion: 0.10
Nodes (8): ImageSignature, HmacSignatureVerifier, BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 250 - "Request"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Tokens.VersionNeutral.Sessions.Revoke, Request, Id, RequestValidator

### Community 251 - "Response"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.Create, Endpoint, Response, Id

### Community 261 - "Request"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Request, Id, RequestValidator

### Community 263 - "Request"
Cohesion: 0.40
Nodes (4): Notifications.Infrastructure.Devices.UpdateCurrentPushToken, Request, PushToken, RequestValidator

### Community 264 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Products.v1.DownloadExport, Request, Id, RequestValidator

### Community 266 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Products.v1.GetExport, Request, Id, RequestValidator

### Community 269 - "RouteGroupBuilder"
Cohesion: 0.05
Nodes (35): RouteHandlerBuilderExtensions, Setup, Endpoint, Endpoint, Endpoint, Setup, Endpoint, Endpoint (+27 more)

### Community 270 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Products.v1.GetImport, Request, Id, RequestValidator

### Community 272 - "v1/Request.cs"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Probe.v1, Request, Count, RequestValidator

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.My.RemoveProduct, Request, Id, RequestValidator

### Community 277 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.Suspend, Request, Id, RequestValidator

### Community 284 - "WorkbookReader.ReadRows"
Cohesion: 0.21
Nodes (3): StringExtensions, WorkbookReader, FormulaGuard

### Community 323 - "common_application_localization_resources"
Cohesion: 0.03
Nodes (58): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.Deactivate, Products.Endpoints.ProductTemplates.v1.Deactivate, Products.Endpoints.Products.v1.RemoveImage, Inventory.Endpoints.WarehouseConnections.v1.Get, Products.Endpoints.Stores.v1.Reinstate, Inventory.Endpoints.WarehouseConnections.v1.Deactivate, Inventory.Endpoints.StockReservations.v1.Release (+50 more)

## Knowledge Gaps
- **1274 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1269 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 1927 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **115 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `microsoft_extensions_logging` to `PushOptions`, `Common.InterModuleRequests.Products`, `Common.Domain.ResultMonad`, `OutboxOptions.cs`, `ReverseProxyOptions`, `Common.Infrastructure.Extensions`, `CustomRateLimitingOptions`, `CachingOptions.cs`, `EmailOptions.cs`, `CustomValidator`, `microsoft_entityframeworkcore`, `system_diagnostics`, `CorsOptions`, `Setup`, `SecretProtectionOptionsValidator`, `KeycloakPermissionAuthorizationHandler.cs`, `RequestLoggingOptions`, `.AddWarehouseGatewayInfrastructure`, `system_net`, `Inventory.Domain.StockReservations`, `Request`, `AuditLogOptions`, `OpenApiOptions`, `ResiliencyOptions`, `Products.Domain.Stores`, `Common.InterModuleRequests.Contracts`, `DevicesOptions`, `system_globalization`, `IamModule.MapEndpoints`?**
  _High betweenness centrality (0.059) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1274 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevel` be split into smaller, more focused modules?**
  _Cohesion score 0.07575757575757576 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `IProductsDbContext` to `Endpoint.DownloadExportAsync`, `StockReservation`, `ProductImportJobRunner.SaveBatchAsync`, `ApplicationUserId`, `KeycloakTokenClient`, `IPrivateObjectStore`, `DomainEvent`, `Result`, `ProductImage`, `Endpoint.ReserveSeriesAsync`, `IInterModuleRequestClient`, `NetGsmSmsGateway`, `IInventoryDbContext`, `Endpoint.PageMovementsAsync`, `KeycloakPermissionAuthorizationHandler`, `Result`, `Error`, `SmsOtpDispatchOutcome`, `Common.Domain.Events`, `StoreId`, `Product`, `ResultTelemetryExtensions`, `TimeProvider`, `CaptchaOptions`, `ProductImportJobRunner`, `ProductTemplateId`, `BrevoEmailGateway`, `Persistence conventions`, `EmailOtpDispatchOutcome`, `ReCaptchaService`, `IIntegrationEventOutbox.Collect`, `Endpoint.SendOtp`, `.SearchAsync`, `DateTimeOffset`, `IResult`, `StockLevelId`, `SendPhoneOtpRequestHandler.HandleAsync`, `StockBulkAdjustJobRunner`, `IInterModuleRequest`, `Endpoint.RegisterAsync`, `StockReservation.MirrorProviderStatus`, `WarehouseConnection`, `ProductAttribute`, `ConstraintViolationExtensions`, `CancellationToken`?**
  _High betweenness centrality (0.050) - this node is a cross-community bridge._
- **Should `StockReservation` be split into smaller, more focused modules?**
  _Cohesion score 0.0453551912568306 - nodes in this community are weakly interconnected._
- **Why does `CustomValidator` connect `CustomValidator` to `Request`, `PushOptions`, `Request`, `Request`, `Request`, `Request`, `OutboxOptions.cs`, `v1/Request.cs`, `ReverseProxyOptions`, `Reserve/Request.cs`, `Request`, `ResolveReadOnly/Request.cs`, `Request`, `CustomRateLimitingOptions`, `CachingOptions.cs`, `Stores/v1/My/Update/Request.cs`, `EmailOptions.cs`, `FixedWindow`, `CorsOptions`, `SecretProtectionOptionsValidator`, `Import/Request.cs`, `common_application_localization_resources`, `SetAttributes/Request.cs`, `Stores/v1/Update/Request.cs`, `VerifyEmail/Request.cs`, `Request`, `PaginationRequest`, `AddImage/Request.cs`, `SetPackageDimensions/Request.cs`, `Request`, `BulkAdjust/Request.cs`, `AuditLogOptions`, `RequestBody`, `ResiliencyOptions`, `ProductTemplates/v1/Create/Request.cs`, `Approve/Request.cs`, `Products/v1/Update/Request.cs`, `Products/v1/My/Update/Request.cs`, `Receive/Request.cs`, `DevicesOptions`, `system_globalization`, `Request`, `IamModule.MapEndpoints`, `Commit/Request.cs`?**
  _High betweenness centrality (0.033) - this node is a cross-community bridge._
- **Should `microsoft_extensions_logging` be split into smaller, more focused modules?**
  _Cohesion score 0.04450282620810445 - nodes in this community are weakly interconnected._