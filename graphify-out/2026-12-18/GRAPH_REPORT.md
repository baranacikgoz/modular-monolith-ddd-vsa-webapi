# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-17)

## Corpus Check
- 929 files · ~200,502 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7083 nodes · 21555 edges · 346 communities (254 shown, 92 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 1910 edges (avg confidence: 0.83)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `1a2636b7`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevel
- DateTimeOffset
- microsoft_extensions_logging
- IReadOnlyList
- KeycloakAdminClient
- IInventoryDbContext
- system_diagnostics
- IPrivateObjectStore
- DomainEvent
- Result
- Common.Domain.ResultMonad
- Evaluator
- ProductId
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
- TimeProvider
- InventoryOptions
- Response
- CreateStoreRateLimitingPolicy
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
- IIntegrationEventOutbox.Collect
- Tracer
- PersistenceQueryableExtensions.TagWith
- JwtBearerConfigureOptions.cs
- OutboxOptions
- ProcessedMessage
- Outbox Misuse Check
- Request
- ProgramIndex
- host
- Response
- CaptchaOptions
- Setup.AddCustomHealthChecks
- RedisFixedWindowRateLimiter
- AlertRecipientsReconciliationJob
- DeviceRegistryReconciliationService
- Cross-Module Reference Violation
- DummyCaptchaService.cs
- ProductImportJobRunner
- Dictionary
- InventoryDbContext
- RequestLoggingOptions
- WarehouseConnectionId
- StoreAccess
- BrevoEmailGateway
- BehaviorTracer.Analysis
- RouteGroupBuilder
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- RequestBody
- Getting started
- EffectKind
- JsonApiWarehouseGateway
- AsNoTracking Coverage Check
- IIntegrationEventOutbox
- InterModuleRequestHandler
- NotificationsTelemetry
- KeycloakOptions
- BaseDbContext
- ReserveSeries/Request.cs
- Request
- DefaultIdType
- PaginationRequest
- EntityTypeBuilder
- Inventory.Application.Persistence
- ILogger
- NotificationsDbContext
- Configuration-Driven Module Registration
- SetPackageDimensions/Request.cs
- StoreAccessReconciliationJob
- AssignStoreOwnerRoleOnStoreApprovedHandler
- BackgroundJobsModule.AddServices
- LoggerMessage
- Inventory
- DefaultResponsesOperationFilter
- Guid
- Endpoint.GetProductAsync
- Response
- Request
- Endpoint.SendOtp
- ResiliencyOptions
- NotificationsTelemetry
- StockBulkAdjustJobRunner
- Endpoint.EndpointsByScope
- Response
- Common.InterModuleRequests.Contracts
- RouteGroupBuilder
- PaginationQueryableExtensions
- Products/v1/Update/Request.cs
- StockReservation.MirrorProviderStatus
- KeycloakAdminClient.CreateAsync
- ProductAttribute
- Products/v1/My/Update/Request.cs
- Receive/Request.cs
- KeyedResiliencePipelines
- RaiseCriticalAlertOnStockLowThresholdCrossedHandler
- CurrentUser
- NotificationPayload
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- IamModule.MapEndpoints
- Commit/Request.cs
- ProductsOptions
- INamedTypeSymbol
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
- Type
- mm.rabbitmq
- Program.cs
- OutboxOptions.cs
- Response
- List
- IApplicationBuilder
- Response
- JsonSerializerOptions
- RequestBody
- ProductTemplates/Constants.cs
- README (Boilerplate Overview)
- NetGsmSmsGateway
- Response
- Pagination and search
- ValidationContextExtensions.IsProduction
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- InterModuleRequestOptions
- DomainEventConverter
- Response
- Host.Swagger
- SmsOtpDispatchOutcome
- FixedWindow
- CustomValidator
- Exception
- Task
- IEnumerable
- Response
- Notifications.Application/IAssemblyReference.cs
- GrantedPermissionReader
- Product
- Setup.AddAuthInfrastructure
- ProductImportJob
- IConfiguration
- TimeProvider
- CorsOptions
- Setup
- Setup
- SmsOptions
- RabbitMqOptions
- ProductsOptions
- ProductsDbContext
- ChunkEncodingFreeS3Client
- ReprotectWarehouseSecretsHandler
- Uri
- StockBulkAdjustJobRunner.SaveBatchAsync
- Import/Request.cs
- ProductTemplateId
- IReceiveEndpointConfigurator
- Endpoint.MapEndpoint
- StoreId
- Response
- Keycloak realm as code
- PersonalDataRedaction.cs
- Response
- SetAttributes/Request.cs
- OutboxSaveHelper.SaveWithOutboxAsync
- WarehouseAddressPolicy
- EmailOtpDispatchOutcome
- KeycloakScopes
- ReCaptchaService
- CachingEntryDefaults
- OpenApiOptions
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- RouteHandlerBuilderExtensions.RequireScope
- HttpClient
- WarehouseOutcomeUnknownException
- VerifyPhoneOtpResponse
- AddImage/Request.cs
- Response
- ApiKeyResponse
- SecretProtector
- IResxLocalizer
- BulkAdjust/Request.cs
- NonEffectList
- ReleaseReconcileOutcome
- StockLevelErrors.cs
- IResult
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
- Setup.AddModuleDbContext
- Request
- KeycloakAdminClient.GetUserSessionsAsync
- Response
- Stores/v1/Deactivate/Request.cs
- ConstraintViolationExtensions
- ProductTemplates/v1/Deactivate/Request.cs
- Response
- Reinstate/Request.cs
- Activate/Request.cs
- DeviceRegistryReconciliationService
- Common.Domain.StronglyTypedIds
- How it works
- IAM.Domain
- StockBulkAdjustJob
- AlertRecipientsOptions
- StockJobRequeueService
- JobStatus
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- RunProductImportJobHandler
- IOpenApiSchema
- Request
- Request
- Inventory.Application/IAssemblyReference.cs
- RowOutcome
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- RouteHandlerBuilderExtensions.RequireScope
- PaginationCursor
- ProvisionUserResponseExtensions.cs
- v1/Request.cs
- FlagsEnumDocumentFilter.CombinedValue
- ReverseProxyOptions
- Request
- Request
- Setup.AddCommonObjectStorage
- WarehouseAddressRefusedException
- WebhookDeliveryOutcome
- Notifications.Infrastructure
- ProductSummariesReconciliationJobRegistrar
- Response
- FormulaGuard
- V1ProductPackageDimensionsChangedDomainEvent
- BulkAdjustments/WorkbookReader.cs
- PolymorphicEventConverter
- ProvisionUserFailureReason
- Request
- Reserve/Request.cs
- Response
- Common.InterModuleRequests/Setup.cs
- Response
- Response
- HttpStatusCode
- JsonbListExtensions.HasJsonbList
- SecurityHeadersOptions.cs
- KeyedRow
- Request
- Request
- ApiKeyExchangeStatus
- RowParser.Parse
- WorkbookReader.ReadRows
- Response
- ApiKeySecretResponse
- Request
- Request
- Request
- Request
- Request
- Request
- KeycloakPaths
- StockBulkAdjustErrors.cs
- RowOutcome
- ProductImportErrors.cs
- BulkAdjust/Response.cs
- JwtClaimNames.cs
- KeycloakRoles.cs
- DeviceSessionConstants.cs
- Stores/Constants.cs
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
1. `Result` - 343 edges
2. `Common.Application.Options` - 209 edges
3. `Common.Domain.ResultMonad` - 194 edges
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
- `Watch two modules cooperate` --references--> `ProductCreatedIntegrationEvent`  [INFERRED]
  docs/getting-started.md → src/Common/Common.IntegrationEvents/Products.cs
- `Concurrent safety` --references--> `OutboxProcessor`  [INFERRED]
  docs/split-deployment-poc.md → src/Modules/Outbox/Outbox/OutboxProcessor.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Local Infrastructure Stack** — docker_compose_postgres, docker_compose_rabbitmq, docker_compose_redis, docker_compose_aspire_dashboard [EXTRACTED 1.00]

## Communities (346 total, 92 thin omitted)

### Community 0 - "StockLevel"
Cohesion: 0.08
Nodes (26): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+18 more)

### Community 1 - "DateTimeOffset"
Cohesion: 0.07
Nodes (3): IBackgroundJobs, OtpCacheEntry, BackgroundJobsService

### Community 2 - "microsoft_extensions_logging"
Cohesion: 0.03
Nodes (46): Products.Domain.Products.DomainEvents.v1, Notifications.Application.Sms, Notifications.Infrastructure.Devices, Common.Application.Persistence.Inbox, IAM.Infrastructure.Keycloak.Representations, Notifications.Infrastructure.Email, Inventory.Application.IntegrationEventHandlers, Notifications.Infrastructure.Alerts (+38 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.07
Nodes (30): RequestBody, ExpiresAt, Name, Scopes, Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint (+22 more)

### Community 6 - "IInventoryDbContext"
Cohesion: 0.07
Nodes (21): Dirty set and lease, IInventoryDbContext, ProductSummaries, StockBulkAdjustJobs, StockLevels, StockMovements, StockPushDirtyItems, StockReservations (+13 more)

### Community 7 - "system_diagnostics"
Cohesion: 0.07
Nodes (9): Notifications.Application.Push, Notifications.Infrastructure.Push, BackgroundJobs.Telemetry, Products.Endpoints.Products.v1.Import, BackgroundJobs, Notifications.Infrastructure.Push.Firebase, LoginMethods, SessionRevokedReasons (+1 more)

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.05
Nodes (15): Object storage, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore, S3PrivateObjectStore (+7 more)

### Community 9 - "DomainEvent"
Cohesion: 0.04
Nodes (30): Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, AggregateRoot, Events, Id, Version, IAggregateRoot (+22 more)

### Community 10 - "Result"
Cohesion: 0.05
Nodes (15): CollectionExtensions, FeatureFlagResultExtensions, Result, Result, Error, IsFailure, Value, Error (+7 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (38): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Products.Infrastructure.Persistence, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Common.Application.Search, Products.Application.Exports, Products.Infrastructure.Imports (+30 more)

### Community 12 - "Evaluator"
Cohesion: 0.11
Nodes (9): Evaluator, Frame, Locals, ThisType, Variables, ConstantValue, ObjectValue, UnknownValue (+1 more)

### Community 13 - "ProductId"
Cohesion: 0.06
Nodes (21): Products.Endpoints.Stores.v1.AddProduct, V1ProductCreatedDomainEvent, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, V1ProductSkuAssignedDomainEvent, ProductId, ProductImage, ContentType (+13 more)

### Community 14 - "Response"
Cohesion: 0.06
Nodes (38): IAM.Endpoints.Users.VersionNeutral.Me.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email, Enabled (+30 more)

### Community 15 - "CreateStoreRateLimitingPolicy"
Cohesion: 0.19
Nodes (3): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RateLimitingMiddleware

### Community 16 - "EmailOptions"
Cohesion: 0.11
Nodes (19): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+11 more)

### Community 17 - "OtpOptions"
Cohesion: 0.07
Nodes (22): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+14 more)

### Community 18 - "ResultToResponseTransformer.cs"
Cohesion: 0.09
Nodes (6): Common.Application.EndpointFilters, ProblemResponse, ResultToAcceptedResponseTransformer, ResultToCreatedResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter

### Community 19 - "Common.Infrastructure.Extensions"
Cohesion: 0.04
Nodes (36): Common.Infrastructure.Modules, Products.Endpoints.Stores, Common.Endpoints.Versioning, Products.Endpoints.Probe, Host, Common.Infrastructure.RateLimiting, Products.Infrastructure.RateLimiting, Products.Endpoints.Products (+28 more)

### Community 20 - "FullTextSearchOptions"
Cohesion: 0.13
Nodes (18): Add a new language/culture, Add search to a new entity _(Build checklist)_, Change the vector (weights, fields, or config), Configuration, Extending and maintaining, Full-Text Search, Gotchas, Non-goals (+10 more)

### Community 21 - "BoundedRequestCaptureStream"
Cohesion: 0.05
Nodes (20): Observability, LogRedaction, None, QueryString, RequestBody, ResponseBody, ImageSignature, RequestResponseBodyLoggingMiddleware (+12 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.05
Nodes (42): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+34 more)

### Community 24 - "TimeProvider"
Cohesion: 0.09
Nodes (13): JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, IPrivateObjectStore, WarehouseStockQuantity, Endpoint (+5 more)

### Community 25 - "InventoryOptions"
Cohesion: 0.04
Nodes (40): InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays, MaxOccurrencesPerSeries (+32 more)

### Community 26 - "Response"
Cohesion: 0.50
Nodes (4): Response, Id, WebhookPath, WebhookSecret

### Community 27 - "CreateStoreRateLimitingPolicy"
Cohesion: 0.12
Nodes (12): RetryAfterHeaderExtensions, ProductsModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, Policies (+4 more)

### Community 28 - "Endpoint.PageMovementsAsync"
Cohesion: 0.15
Nodes (11): Inventory.Endpoints.StockReservations.v1.ReserveSeries, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, UserDisplayCacheEntry, Endpoint, Request (+3 more)

### Community 29 - "KeycloakPermissionClient.ListPermissionsAsync"
Cohesion: 0.15
Nodes (11): IKeycloakPermissionClient, GrantedPermission, KeycloakPermissionClient, DecisionRepresentation, Result, PermissionRepresentation, ResourceName, Scopes (+3 more)

### Community 30 - "Error"
Cohesion: 0.10
Nodes (14): Error, Key, ParameterName, StatusCode, SubErrors, Value, ApiKeyErrors, IdentityErrors (+6 more)

### Community 32 - "IDbContext"
Cohesion: 0.11
Nodes (10): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, INotificationsDbContext (+2 more)

### Community 33 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 34 - "Response"
Cohesion: 0.04
Nodes (50): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, WarehouseConnectionResponse, BaseUrl (+42 more)

### Community 35 - "OutboxMessage"
Cohesion: 0.06
Nodes (27): Common.Application.Persistence.Outbox, IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage (+19 more)

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.10
Nodes (15): Cross-process call path, How it works, BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount (+7 more)

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.07
Nodes (29): CredentialRepresentation, Temporary, Type, Value, ErrorRepresentation, Error, ErrorDescription, ErrorMessage (+21 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.05
Nodes (30): Common.Infrastructure.Persistence.Inbox, Inventory.Domain.WebhookDeliveries, Inventory.Endpoints.StockLevels.v1.Search, Common.Infrastructure.Persistence, Products.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Persistence.Seeding, Inventory.Infrastructure.IntegrationEventHandlers, Inventory.Infrastructure.InterModuleRequestHandlers (+22 more)

### Community 39 - "ObservabilityOptions"
Cohesion: 0.06
Nodes (27): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+19 more)

### Community 40 - "KeycloakPermissionPolicyProvider"
Cohesion: 0.14
Nodes (4): KeycloakPermission, KeycloakPermissionPolicyProvider, KeycloakPermissionRequirement, Permission

### Community 41 - "IIntegrationEventOutbox.Collect"
Cohesion: 0.10
Nodes (12): Projections and reconciliation, IntegrationEventConverter, IntegrationEvent, CreatedOn, Id, StockReservationCommittedIntegrationEvent, ProductChangedIntegrationEvent, ProductExportRequestedIntegrationEvent (+4 more)

### Community 42 - "Tracer"
Cohesion: 0.15
Nodes (4): MethodResolver, Tracer, Scope, Condition

### Community 43 - "PersistenceQueryableExtensions.TagWith"
Cohesion: 0.08
Nodes (17): PaginationResponse, HasNext, HasPrevious, HasTotal, NextPageNumber, PreviousPageNumber, TotalPages, ISearchLanguageResolver (+9 more)

### Community 44 - "JwtBearerConfigureOptions.cs"
Cohesion: 0.08
Nodes (7): Common.Infrastructure.Auth.Services, IAM.Infrastructure.Auth, Notifications.Infrastructure.Hubs, Notifications.Application.Hubs, Common.Infrastructure.Auth, Setup, AccessTokenReader

### Community 45 - "OutboxOptions"
Cohesion: 0.05
Nodes (27): Outbox, OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes (+19 more)

### Community 46 - "ProcessedMessage"
Cohesion: 0.16
Nodes (6): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, ProjectionUpsertExtensions, ProcessedMessageConfiguration

### Community 48 - "Request"
Cohesion: 0.29
Nodes (7): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord

### Community 49 - "ProgramIndex"
Cohesion: 0.12
Nodes (5): HandlerEntry, Implementation, ProgramIndex, AllHandlers, Bodies

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "Response"
Cohesion: 0.07
Nodes (17): StronglyTypedIdHelper, ProductExportJob, FileName, ObjectKey, StoreId, ProductExportJobId, Response, FailureKey (+9 more)

### Community 52 - "CaptchaOptions"
Cohesion: 0.08
Nodes (19): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold (+11 more)

### Community 53 - "Setup.AddCustomHealthChecks"
Cohesion: 0.12
Nodes (7): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, HealthCheckOptionsValidator, OpenRedisConnection, Setup

### Community 54 - "RedisFixedWindowRateLimiter"
Cohesion: 0.21
Nodes (5): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration

### Community 55 - "AlertRecipientsReconciliationJob"
Cohesion: 0.16
Nodes (8): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, KeycloakUser, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, AlertRecipientsCursor

### Community 56 - "DeviceRegistryReconciliationService"
Cohesion: 0.44
Nodes (4): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler

### Community 59 - "ProductImportJobRunner"
Cohesion: 0.15
Nodes (4): ProductImportRequestedIntegrationEvent, ProductImportJobId, ProductImportJobRunner, Slice

### Community 60 - "Dictionary"
Cohesion: 0.10
Nodes (18): KeycloakApiKey, KeycloakApiKeyPage, ClientRepresentation, Attributes, ClientId, Enabled, Id, Name (+10 more)

### Community 61 - "InventoryDbContext"
Cohesion: 0.08
Nodes (22): StoreDailyStockTotal, CommittedReservations, CommittedUnits, Day, StoreId, StockPushDirtyItem, LastErrorKey, MarkedOn (+14 more)

### Community 62 - "RequestLoggingOptions"
Cohesion: 0.21
Nodes (8): RequestLoggingOptions, ExcludedPathPrefixes, LogQueryString, LogRequestBody, LogResponseBody, RequestBodyLogLimitBytes, ResponseBodyLogLimitBytes, RequestLoggingPathPostConfigure

### Community 63 - "WarehouseConnectionId"
Cohesion: 0.06
Nodes (23): Inventory.Domain.WarehouseConnections.DomainEvents.v1, V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, V1WarehouseConnectionCredentialsReplacedDomainEvent (+15 more)

### Community 64 - "StoreAccess"
Cohesion: 0.10
Nodes (14): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+6 more)

### Community 65 - "BrevoEmailGateway"
Cohesion: 0.12
Nodes (15): BrevoEmailGateway, SendContact, Email, Name, SendErrorBody, Code, Message, SendRequestBody (+7 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.15
Nodes (6): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ProjectCompilation, LoadedProgram, WorkspaceLoader

### Community 67 - "RouteGroupBuilder"
Cohesion: 0.07
Nodes (15): Inventory.Endpoints.StockLevels.v1.DailyTotals, Setup, Endpoint, Endpoint, Response, CommittedReservations, CommittedUnits, Day (+7 more)

### Community 68 - "Persistence conventions"
Cohesion: 0.11
Nodes (8): Common.Domain, ValueObject, PackageDimensions, HeightCm, LengthCm, VolumeCm3, WeightKg, WidthCm

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.28
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "RequestBody"
Cohesion: 0.05
Nodes (36): Products.Endpoints.Stores.v1.Update, Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Quantity, Reason (+28 more)

### Community 71 - "Getting started"
Cohesion: 0.12
Nodes (17): Configuration, Connect a store to a warehouse system, Errors, Getting started, Prerequisites, Queued work: accept, queue, poll, Run the API from the command line instead, Run the load test (+9 more)

### Community 72 - "EffectKind"
Cohesion: 0.10
Nodes (18): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, EffectKind, BulkSql, Calls, Deletes (+10 more)

### Community 73 - "JsonApiWarehouseGateway"
Cohesion: 0.21
Nodes (6): JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 75 - "IIntegrationEventOutbox"
Cohesion: 0.06
Nodes (32): Inventory.Application.StockReservations.DomainEventHandlers.v1, DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, IIntegrationEventOutbox, V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler, StockLowThresholdRecoveredIntegrationEventPublishingHandler (+24 more)

### Community 76 - "InterModuleRequestHandler"
Cohesion: 0.11
Nodes (10): IInterModuleRequest, IInterModuleRequestHandler, InterModuleRequestHandler, DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, GetProductRequest, GetProductResponse (+2 more)

### Community 77 - "NotificationsTelemetry"
Cohesion: 0.09
Nodes (4): IPushGateway, DummyPushGateway, FirebasePushGateway, NotificationsTelemetry

### Community 78 - "KeycloakOptions"
Cohesion: 0.10
Nodes (21): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+13 more)

### Community 79 - "BaseDbContext"
Cohesion: 0.15
Nodes (9): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, BaseDbContext, AuditLog (+1 more)

### Community 80 - "ReserveSeries/Request.cs"
Cohesion: 0.43
Nodes (4): Request, Body, RequestBodyValidator, RequestValidator

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "DefaultIdType"
Cohesion: 0.06
Nodes (30): IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration, MemoryCacheSizeLimit (+22 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.02
Nodes (82): Products.Endpoints.Products.v1.ListImports, Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, IAM.Endpoints.ApiKeys.v1.List, Inventory.Endpoints.WarehouseConnections.v1.My.Search, PaginationRequest, After, IncludeTotal (+74 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.15
Nodes (10): AuditableEntityConfiguration, JobRowConfiguration, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StockReservationConfiguration, WarehouseConnectionConfiguration, ProductConfiguration, ProductExportJobConfiguration (+2 more)

### Community 85 - "Inventory.Application.Persistence"
Cohesion: 0.05
Nodes (30): Inventory.Application.WarehouseConnections, Inventory.Domain.WarehouseConnections.Errors, Inventory.Endpoints, Inventory.Application.Persistence, Inventory.Endpoints.StockReservations.v1.WebhookCallback, Inventory.Infrastructure.Gateway, Inventory.Endpoints.StockLevels, Inventory.Domain.StockReservations (+22 more)

### Community 86 - "ILogger"
Cohesion: 0.06
Nodes (20): BackgroundJobs, AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, ProjectionReconciliationOptions, MaxPages (+12 more)

### Community 87 - "NotificationsDbContext"
Cohesion: 0.13
Nodes (10): IntegrationEventOutbox, HasPending, AlertRecipient, Email, LastSeenOn, UserId, AlertRecipientConfiguration, NotificationsDbContext (+2 more)

### Community 89 - "SetPackageDimensions/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg (+3 more)

### Community 90 - "StoreAccessReconciliationJob"
Cohesion: 0.29
Nodes (5): GetStoresPageRequest, GetStoresPageResponse, StorePageItem, StoreAccessReconciliationCursor, GetStoresPageRequestHandler

### Community 91 - "AssignStoreOwnerRoleOnStoreApprovedHandler"
Cohesion: 0.12
Nodes (10): Transactional outbox and inbox, StatelessInboxStore, Instance, ICoalescableIntegrationEvent, CoalesceKey, StoreApprovedIntegrationEvent, AssignStoreOwnerRoleOnStoreApprovedHandler, V1StoreApprovedDomainEventHandlers (+2 more)

### Community 93 - "LoggerMessage"
Cohesion: 0.10
Nodes (10): DatabaseSeederOrchestrator, AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard, SeedingCompletionTracker, OutboxModule, ActivitySourceNames, MeterNames (+2 more)

### Community 94 - "Inventory"
Cohesion: 0.04
Nodes (45): Inventory, Webhooks, RequestBodyLimitMiddleware, V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderEventTimeRecordedDomainEvent, V1StockReservationProviderStatusUnrecognizedDomainEvent (+37 more)

### Community 95 - "DefaultResponsesOperationFilter"
Cohesion: 0.26
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 96 - "Guid"
Cohesion: 0.11
Nodes (5): CriticalAlertRaisedIntegrationEvent, UserSignedInIntegrationEvent, MarkStoreStockForPushHandler, NotifyRoleOnCriticalAlertRaisedHandler, ProductExportJobRunner

### Community 97 - "Endpoint.GetProductAsync"
Cohesion: 0.44
Nodes (3): GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 98 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 99 - "Request"
Cohesion: 0.25
Nodes (7): Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 100 - "Endpoint.SendOtp"
Cohesion: 0.09
Nodes (13): CacheKeys, For, SendEmailOtpRequest, SendEmailOtpResponse, SendPhoneOtpRequest, SendPhoneOtpResponse, SmsCategory, CommercialIndividual (+5 more)

### Community 101 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.21
Nodes (7): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 103 - "StockBulkAdjustJobRunner"
Cohesion: 0.17
Nodes (4): StockBulkAdjustRequestedIntegrationEvent, StockBulkAdjustJobId, StockBulkAdjustJobRunner, Slice

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.12
Nodes (12): IAM.Endpoints.ApiKeys.v1.ListScopes, Endpoint, Response, Description, Endpoints, Mode, Name, Resource (+4 more)

### Community 105 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.04
Nodes (42): Notifications.Application.Otp, Common.Endpoints, IAM.Infrastructure.Auth.ApiKeys, IAM.Endpoints.Otp.VersionNeutral.SendForLogin, Common.Application.FeatureManagement, IAM.Endpoints.Otp, Notifications.Application.Persistence, Notifications.Infrastructure.Telemetry (+34 more)

### Community 107 - "RouteGroupBuilder"
Cohesion: 0.08
Nodes (20): LogRedactionExtensions, LogRedactionMetadata, Setup, Endpoint, Endpoint, Endpoint, Setup, Endpoint (+12 more)

### Community 108 - "PaginationQueryableExtensions"
Cohesion: 0.15
Nodes (4): PaginationQueryableExtensions, CursorBound, Value, ParameterReplacer

### Community 109 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 110 - "StockReservation.MirrorProviderStatus"
Cohesion: 0.18
Nodes (9): V1StockReservationProviderStatusMirroredDomainEvent, ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown (+1 more)

### Community 111 - "KeycloakAdminClient.CreateAsync"
Cohesion: 0.15
Nodes (4): CreatedKeycloakApiKey, ApiKeyFormat, ServiceAccountRepresentation, Id

### Community 112 - "ProductAttribute"
Cohesion: 0.33
Nodes (3): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions

### Community 113 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 114 - "Receive/Request.cs"
Cohesion: 0.21
Nodes (9): Inventory.Endpoints.StockLevels.v1.Receive, Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator (+1 more)

### Community 116 - "RaiseCriticalAlertOnStockLowThresholdCrossedHandler"
Cohesion: 0.12
Nodes (13): Adding a module or a feature, How modules fit together, IAM, Modules, Notifications, Localization, ResxLocalizationOptions, DefaultCulture (+5 more)

### Community 117 - "CurrentUser"
Cohesion: 0.12
Nodes (9): CurrentUser, BackgroundUserIdAsString, Id, IsAuthenticated, Principal, Roles, SessionId, HttpContextTargetingContextAccessor (+1 more)

### Community 118 - "NotificationPayload"
Cohesion: 0.12
Nodes (10): SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage (+2 more)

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
Cohesion: 0.26
Nodes (6): GetProductsPageRequest, GetProductsPageResponse, ProductPageItem, ProductSummariesReconciliationCursor, ProductSummariesReconciliationJob, GetProductsPageRequestHandler

### Community 126 - "INamedTypeSymbol"
Cohesion: 0.21
Nodes (6): CandidateKind, GatewayLikeInterface, HttpClientUser, OutboundCandidate, Why, OutboundCandidates

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "Endpoint.DownloadExportAsync"
Cohesion: 0.44
Nodes (4): Endpoint, FileDownload, FileReference, FileRow

### Community 129 - "ProductImportJobRunner.SaveBatchAsync"
Cohesion: 0.21
Nodes (8): ProductImportRowError, BatchSummary, RowResult, Created, Unchanged, Updated, RowParser, SheetRow

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.06
Nodes (14): Setup, Setup, Setup, Setup, Setup, Setup, EnrichLogsWithUserInfoMiddleware, Setup (+6 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.08
Nodes (25): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+17 more)

### Community 135 - "PushOptions"
Cohesion: 0.11
Nodes (20): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+12 more)

### Community 136 - "AuditableEntity"
Cohesion: 0.18
Nodes (11): AuditableEntity, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version, IAuditableEntity, CreatedBy (+3 more)

### Community 137 - "HttpContext"
Cohesion: 0.17
Nodes (6): Rate limiting and resilience, RequestBodyLimitMetadata, MaxBodyBytes, HttpContextExtensions, RateLimitPartitions, SecurityHeadersMiddleware

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "AuditableEntityResponse"
Cohesion: 0.09
Nodes (15): Products.Endpoints.ProductTemplates.v1.Create, Endpoint, Response, Id, Endpoint, Endpoint, Response, Brand (+7 more)

### Community 141 - "Type"
Cohesion: 0.18
Nodes (5): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, InterModuleRequestHandlerDefinition, RequestType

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
Cohesion: 0.17
Nodes (9): ApiKeyScope, ApiKeyMode, Platform, User, ClientRoleRepresentation, Attributes, Description, Id (+1 more)

### Community 148 - "Response"
Cohesion: 0.07
Nodes (20): Inventory.Endpoints.StockReservations.v1.Reserve, Setup, Endpoint, Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId (+12 more)

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.21
Nodes (4): StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, IStronglyTypedId, Value

### Community 150 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.12
Nodes (14): NetGsmSmsGateway, SendMessageBody, Msg, No, SendRequestBody, AppName, Encoding, IysFilter (+6 more)

### Community 154 - "Response"
Cohesion: 0.15
Nodes (11): Products.Endpoints.Products.v1.My.Get, Endpoint, PackageDimensionsResponse, Response, Attributes, Description, Name, PackageDimensions (+3 more)

### Community 155 - "Pagination and search"
Cohesion: 0.42
Nodes (3): Pagination and search, LikePattern, TrigramIndexExtensions

### Community 156 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.05
Nodes (30): Troubleshooting, CachingOptionsValidator, Redis, AppName, Host, Password, Port, RedisValidator (+22 more)

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.21
Nodes (4): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyTokenExchanger

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "InterModuleRequestOptions"
Cohesion: 0.13
Nodes (10): Products.Infrastructure.Caching, Inter-module requests, InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds (+2 more)

### Community 161 - "Response"
Cohesion: 0.29
Nodes (6): Endpoint, Response, Description, Name, Price, Quantity

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "FixedWindow"
Cohesion: 0.27
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (71): AlertRecipientsOptionsValidator, AuditLogOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, DatabaseOptions, ConnectionString, DatabaseOptionsValidator, DevicesOptionsValidator (+63 more)

### Community 166 - "Exception"
Cohesion: 0.11
Nodes (4): ActorNames, GlobalExceptionHandlingMiddleware, NotificationGroupName, NotificationsHub

### Community 167 - "Task"
Cohesion: 0.04
Nodes (19): ICurrentUser, Id, IdAsString, Roles, SessionId, IVariantFeatureManagerExtensions, StockPushDueIntegrationEvent, CoalesceKey (+11 more)

### Community 168 - "IEnumerable"
Cohesion: 0.26
Nodes (3): ConditionText, PathCondition, PathConditions

### Community 169 - "Response"
Cohesion: 0.15
Nodes (11): Products.Endpoints.Products.v1.Get, PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions (+3 more)

### Community 171 - "GrantedPermissionReader"
Cohesion: 0.24
Nodes (4): ApiKeyClients, IdAsString, GrantedPermissionReader, GrantedPermissionSet

### Community 172 - "Product"
Cohesion: 0.05
Nodes (43): File map _(Build)_, Products, Persistence conventions, ISearchLocalized, Language, Product, Attributes, Description (+35 more)

### Community 173 - "Setup.AddAuthInfrastructure"
Cohesion: 0.18
Nodes (3): ApiKeyBearer, JwtBearerConfigureOptions, Setup

### Community 174 - "ProductImportJob"
Cohesion: 0.15
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 175 - "IConfiguration"
Cohesion: 0.11
Nodes (8): Setup, Setup, Setup, SubjectUserIdProvider, OtpTemplateConfiguration, Setup, Setup, Setup

### Community 176 - "TimeProvider"
Cohesion: 0.07
Nodes (13): IWarehouseGateway, IWarehouseGatewayFactory, StockReservationId, Endpoint, Request, Id, Endpoint, DummyWarehouseGateway (+5 more)

### Community 177 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 180 - "SmsOptions"
Cohesion: 0.11
Nodes (19): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+11 more)

### Community 181 - "RabbitMqOptions"
Cohesion: 0.17
Nodes (12): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+4 more)

### Community 182 - "ProductsOptions"
Cohesion: 0.12
Nodes (15): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+7 more)

### Community 183 - "ProductsDbContext"
Cohesion: 0.11
Nodes (8): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status

### Community 185 - "ReprotectWarehouseSecretsHandler"
Cohesion: 0.22
Nodes (3): WarehouseSecretsReprotectRequestedIntegrationEvent, ReprotectWarehouseSecretsHandler, WarehouseSecretReprotectSweepService

### Community 186 - "Uri"
Cohesion: 0.15
Nodes (9): Products.Endpoints.Products.v1.AddImage, Request, ApiCredential, BaseUrl, Provider, StoreId, Response, Id (+1 more)

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.32
Nodes (5): StockBulkAdjustRowError, BatchSummary, RowResult, Adjusted, SheetRow

### Community 188 - "Import/Request.cs"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 189 - "ProductTemplateId"
Cohesion: 0.08
Nodes (20): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, ProductTemplate, Brand, Color, IsActive, Model (+12 more)

### Community 191 - "Endpoint.MapEndpoint"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.My.AddProduct, Response, Id

### Community 192 - "StoreId"
Cohesion: 0.08
Nodes (9): Products.Endpoints.Stores.v1.My.Create, V1StoreAddressUpdatedDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreDeactivatedDomainEvent, V1StoreDeactivatedWithStockOnHandDomainEvent, StoreId, Response, Id (+1 more)

### Community 193 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 194 - "Keycloak realm as code"
Cohesion: 0.20
Nodes (10): API keys, Editing the realm, Identity audit trail, Keycloak realm as code, Model, Production, Realms that already exist, Secrets (+2 more)

### Community 195 - "PersonalDataRedaction.cs"
Cohesion: 0.19
Nodes (4): Common.Domain.DataProtection, PiiDataAttribute, SensitiveDataAttribute, PersonalDataRedaction

### Community 196 - "Response"
Cohesion: 0.17
Nodes (10): Products.Endpoints.Stores.v1.ListApplications, Request, RequestValidator, Response, Address, CreatedOn, Description, Id (+2 more)

### Community 197 - "SetAttributes/Request.cs"
Cohesion: 0.29
Nodes (8): Request, AttributeItem, Name, Value, Body, Id, RequestBody, Attributes

### Community 200 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.17
Nodes (7): ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 203 - "CachingEntryDefaults"
Cohesion: 0.33
Nodes (6): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration

### Community 205 - "OpenApiOptions"
Cohesion: 0.25
Nodes (8): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title

### Community 210 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.06
Nodes (26): Products.Endpoints.Stores.v1.Create, AuditLogDto, RouteHandlerBuilderExtensions, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+18 more)

### Community 211 - "HttpClient"
Cohesion: 0.14
Nodes (7): Setup, IServiceAccountTokenProvider, ServiceAccountTokenCache, AccessToken, ExpiresAt, ServiceAccountTokenProvider, Setup

### Community 213 - "VerifyPhoneOtpResponse"
Cohesion: 0.23
Nodes (8): OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse, VerifyPhoneOtpResponseExtensions, VerifyPhoneOtpRequestHandler

### Community 214 - "AddImage/Request.cs"
Cohesion: 0.40
Nodes (4): Request, File, Id, RequestValidator

### Community 215 - "Response"
Cohesion: 0.20
Nodes (9): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent, LastAccessAt (+1 more)

### Community 216 - "ApiKeyResponse"
Cohesion: 0.17
Nodes (11): ApiKeyResponse, ActsForUserId, CreatedAt, CreatedBy, ExpiresAt, Id, LastUsedAt, Mode (+3 more)

### Community 217 - "SecretProtector"
Cohesion: 0.11
Nodes (6): Secret protection, SecretGenerator, SecretProtector, Endpoint, Endpoint, WarehouseWebhookIntake

### Community 218 - "IResxLocalizer"
Cohesion: 0.03
Nodes (49): RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, CommonValidations, Request, CaptchaToken, PhoneNumber, RequestValidator (+41 more)

### Community 219 - "BulkAdjust/Request.cs"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 220 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 221 - "ReleaseReconcileOutcome"
Cohesion: 0.25
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 224 - "IServiceProvider"
Cohesion: 0.06
Nodes (10): IRecurringBackgroundJobs, ResultToResponseTransformer, RecurringBackgroundJobsService, RecurringJobDue, RecurringJobDueGauge, StockJobsHousekeepingRegistrar, StockPushSweepJobRegistrar, StockReleaseReconcileSweepJobRegistrar (+2 more)

### Community 225 - "StockLevelId"
Cohesion: 0.08
Nodes (19): Inventory.Domain.StockLevels.DomainEvents.v1, V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent, V1StockLowThresholdRecoveredDomainEvent, V1StockQuantityChangedDomainEvent, MovementTypeSnapshot, Adjusted (+11 more)

### Community 226 - "Split-Deployment PoC"
Cohesion: 0.33
Nodes (6): Concurrent safety, Files added by this PoC, How to run, Split-Deployment PoC, What this proves, What to check

### Community 227 - "Platform building blocks"
Cohesion: 0.17
Nodes (11): Authorization, Caching, Feature flags, Options and configuration, Platform building blocks, Results and errors, FeatureFlags, Checkout (+3 more)

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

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
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "ApplicationUserId"
Cohesion: 0.03
Nodes (36): ApplicationUserId, IsEmpty, Value, IInterModuleRequestClient, DeprovisionUserRequest, DeprovisionUserResponse, ProvisionUserRequest, ProvisionUserResponse (+28 more)

### Community 235 - "Setup.AddModuleDbContext"
Cohesion: 0.15
Nodes (9): IInboxCleanupTarget, ModuleName, ApplyAuditingInterceptor, ApplySearchLanguageInterceptor, Setup, InboxStore, ModuleName, Setup (+1 more)

### Community 236 - "Request"
Cohesion: 0.22
Nodes (8): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken, RequestValidator

### Community 237 - "KeycloakAdminClient.GetUserSessionsAsync"
Cohesion: 0.20
Nodes (7): KeycloakUserPage, KeycloakUserSession, UserSessionRepresentation, Id, IpAddress, LastAccess, Start

### Community 238 - "Response"
Cohesion: 0.29
Nodes (7): Response, Id, LowStockThreshold, ProductId, ProductName, QuantityOnHand, StoreId

### Community 239 - "Stores/v1/Deactivate/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 241 - "ProductTemplates/v1/Deactivate/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 242 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 243 - "Reinstate/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 244 - "Activate/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 245 - "DeviceRegistryReconciliationService"
Cohesion: 0.17
Nodes (6): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DeviceRegistryReconcileJobRegistrar, DeviceRegistryReconciliationService

### Community 246 - "Common.Domain.StronglyTypedIds"
Cohesion: 0.03
Nodes (34): IAM.Endpoints.Users.VersionNeutral.Search, Products.Endpoints.Stores.v1.GetApplication, Products.Infrastructure.Spreadsheets, Common.Domain.StronglyTypedIds, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Endpoints.ProductTemplates.v1.Search, Products.Endpoints.Products.v1.Search (+26 more)

### Community 247 - "How it works"
Cohesion: 0.33
Nodes (6): Cross-module term search, How it works, One-time setup _(Build, in a migration)_, Query path, Ranking, Write path

### Community 249 - "StockBulkAdjustJob"
Cohesion: 0.17
Nodes (11): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+3 more)

### Community 250 - "AlertRecipientsOptions"
Cohesion: 0.22
Nodes (7): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, AlertRecipientsReconcileJobRegistrar

### Community 252 - "JobStatus"
Cohesion: 0.33
Nodes (5): JobStatus, Failed, Queued, Running, Succeeded

### Community 260 - "RunProductImportJobHandler"
Cohesion: 0.22
Nodes (6): Job rows, IBackgroundUserContext, UserId, BackgroundUserContext, UserId, RunProductImportJobHandler

### Community 262 - "IOpenApiSchema"
Cohesion: 0.26
Nodes (4): FlagsEnumSchemaFilter, NullableReferenceSchemaFilter, ProblemDetailsSchemaFilter, StronglyTypedIdSchemaFilter

### Community 263 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 264 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 266 - "RowOutcome"
Cohesion: 0.40
Nodes (5): RowOutcome, Created, Rejected, Unchanged, Updated

### Community 269 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.06
Nodes (19): ResultToResponseTransformer, RouteHandlerBuilderExtensions, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, Endpoint (+11 more)

### Community 270 - "PaginationCursor"
Cohesion: 0.36
Nodes (3): PaginationCursor, Payload, TaggedValue

### Community 271 - "ProvisionUserResponseExtensions.cs"
Cohesion: 0.18
Nodes (7): Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, StoreErrors, ProvisionUserResponseExtensions, Response, Id, VerifyEmailOtpResponseExtensions

### Community 272 - "v1/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Count, RequestValidator

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 276 - "Request"
Cohesion: 0.22
Nodes (8): Request, Description, Name, Price, ProductTemplateId, Quantity, Sku, RequestValidator

### Community 279 - "WebhookDeliveryOutcome"
Cohesion: 0.25
Nodes (7): WebhookDeliveryOutcome, Applied, Duplicate, Ignored, Mirrored, Stale, Unrecognized

### Community 283 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 284 - "FormulaGuard"
Cohesion: 0.13
Nodes (4): StringExtensions, HmacSignatureVerifier, CsvWriter, FormulaGuard

### Community 285 - "V1ProductPackageDimensionsChangedDomainEvent"
Cohesion: 0.43
Nodes (3): V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions

### Community 288 - "ProvisionUserFailureReason"
Cohesion: 0.29
Nodes (6): ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected

### Community 289 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 290 - "Reserve/Request.cs"
Cohesion: 0.43
Nodes (4): Request, Body, RequestBodyValidator, RequestValidator

### Community 291 - "Response"
Cohesion: 0.29
Nodes (6): Endpoint, Response, Description, Name, Price, Quantity

### Community 292 - "Common.InterModuleRequests/Setup.cs"
Cohesion: 0.40
Nodes (3): Common.InterModuleRequests, IAssemblyReference, Setup

### Community 293 - "Response"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Response, EmailVerificationToken, IsRegistered

### Community 294 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 297 - "SecurityHeadersOptions.cs"
Cohesion: 0.50
Nodes (3): SecurityHeadersOptions, Headers, SecurityHeadersOptionsValidator

### Community 298 - "KeyedRow"
Cohesion: 0.40
Nodes (4): KeyedRow, Item, Sort, Tie

### Community 299 - "Request"
Cohesion: 0.40
Nodes (4): Request, Body, Id, RequestValidator

### Community 300 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 301 - "ApiKeyExchangeStatus"
Cohesion: 0.40
Nodes (5): ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable

### Community 304 - "Response"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, Response, IsRegistered

### Community 305 - "ApiKeySecretResponse"
Cohesion: 0.50
Nodes (3): ApiKeySecretResponse, Id, Key

### Community 306 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 307 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 308 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 309 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 310 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 311 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 314 - "RowOutcome"
Cohesion: 0.67
Nodes (3): RowOutcome, Adjusted, Rejected

### Community 323 - "fluentvalidation"
Cohesion: 0.05
Nodes (38): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Products.v1.My.SetAttributes, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Inventory.Endpoints.StockReservations.v1.My.Search (+30 more)

## Knowledge Gaps
- **1322 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1317 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2019 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **92 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Result` connect `Result` to `Endpoint.DownloadExportAsync`, `ProductImportJobRunner.SaveBatchAsync`, `KeycloakAdminClient`, `IInventoryDbContext`, `IPrivateObjectStore`, `DomainEvent`, `ProductId`, `TimeProvider`, `NetGsmSmsGateway`, `Endpoint.PageMovementsAsync`, `Error`, `SmsOtpDispatchOutcome`, `Task`, `PersistenceQueryableExtensions.TagWith`, `Product`, `RowParser.Parse`, `TimeProvider`, `CaptchaOptions`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `Dictionary`, `ProductTemplateId`, `ProductImportJobRunner`, `WarehouseConnectionId`, `StoreId`, `BrevoEmailGateway`, `Persistence conventions`, `EmailOtpDispatchOutcome`, `ReCaptchaService`, `NotificationsTelemetry`, `VerifyPhoneOtpResponse`, `SecretProtector`, `AssignStoreOwnerRoleOnStoreApprovedHandler`, `Inventory`, `IResult`, `StockLevelId`, `StockBulkAdjustJobRunner`, `Endpoint.EndpointsByScope`, `ApplicationUserId`, `StockReservation.MirrorProviderStatus`, `KeycloakAdminClient.CreateAsync`, `ProductAttribute`, `ConstraintViolationExtensions`, `NotificationPayload`?**
  _High betweenness centrality (0.049) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1322 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevel` be split into smaller, more focused modules?**
  _Cohesion score 0.07862903225806452 - nodes in this community are weakly interconnected._
- **Why does `Common.Application.Options` connect `microsoft_extensions_logging` to `Setup.Logger.cs`, `PushOptions`, `system_diagnostics`, `Common.Domain.ResultMonad`, `OutboxOptions.cs`, `ReverseProxyOptions`, `Common.Infrastructure.Extensions`, `ValidationContextExtensions.IsProduction`, `Host.Swagger`, `FixedWindow`, `CustomValidator`, `microsoft_entityframeworkcore`, `SecurityHeadersOptions.cs`, `JwtBearerConfigureOptions.cs`, `CorsOptions`, `Setup`, `Setup.AddCustomHealthChecks`, `fluentvalidation`, `Setup.AddWarehouseGatewayInfrastructure`, `Inventory.Application.Persistence`, `IResxLocalizer`, `ResiliencyOptions`, `Common.InterModuleRequests.Contracts`, `Common.Domain.StronglyTypedIds`, `IamModule.MapEndpoints`?**
  _High betweenness centrality (0.047) - this node is a cross-community bridge._
- **Should `DateTimeOffset` be split into smaller, more focused modules?**
  _Cohesion score 0.07243195785776997 - nodes in this community are weakly interconnected._
- **Why does `CustomValidator` connect `CustomValidator` to `PushOptions`, `Request`, `Request`, `OutboxOptions.cs`, `v1/Request.cs`, `ReverseProxyOptions`, `Request`, `Request`, `ValidationContextExtensions.IsProduction`, `Stores/v1/My/Update/Request.cs`, `Request`, `Reserve/Request.cs`, `FixedWindow`, `SecurityHeadersOptions.cs`, `Request`, `Request`, `CorsOptions`, `Request`, `Request`, `Request`, `Setup.AddCustomHealthChecks`, `Request`, `Request`, `Request`, `Import/Request.cs`, `fluentvalidation`, `RequestBody`, `ReserveSeries/Request.cs`, `Request`, `PaginationRequest`, `AddImage/Request.cs`, `SetPackageDimensions/Request.cs`, `IResxLocalizer`, `BulkAdjust/Request.cs`, `Request`, `SendForEmail/Request.cs`, `ResiliencyOptions`, `ProductTemplates/v1/Create/Request.cs`, `Approve/Request.cs`, `Request`, `Products/v1/Update/Request.cs`, `Stores/v1/Deactivate/Request.cs`, `Products/v1/My/Update/Request.cs`, `Receive/Request.cs`, `ProductTemplates/v1/Deactivate/Request.cs`, `Activate/Request.cs`, `Reinstate/Request.cs`, `Common.Domain.StronglyTypedIds`, `IamModule.MapEndpoints`, `Commit/Request.cs`?**
  _High betweenness centrality (0.041) - this node is a cross-community bridge._
- **Should `microsoft_extensions_logging` be split into smaller, more focused modules?**
  _Cohesion score 0.03409731836127775 - nodes in this community are weakly interconnected._