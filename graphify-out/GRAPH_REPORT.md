# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-18)

## Corpus Check
- 983 files · ~214,155 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7604 nodes · 23063 edges · 330 communities (254 shown, 76 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 2032 edges (avg confidence: 0.83)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `be9137c8`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevel
- DateTimeOffset
- Common.Application.Options
- IReadOnlyList
- KeycloakAdminClient
- IReadOnlyCollection
- system_diagnostics
- IPrivateObjectStore
- DomainEvent
- Result
- Common.Domain.ResultMonad
- Evaluator
- Product
- Response
- CreateStoreRateLimitingPolicy
- EmailOptions.cs
- IOtpService
- ResultToResponseTransformer.cs
- IAM.Endpoints
- FullTextSearchOptions
- BoundedRequestCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- Inventory
- InventoryOptions
- Response
- Baseline
- Endpoint.PageMovementsAsync
- GrantedPermissionReader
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
- V1ProductCreatedDomainEvent
- Tracer
- PersistenceQueryableExtensions.TagWith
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
- DeviceRegistryReconciliationService
- Cross-Module Reference Violation
- system_text_json
- ProductImportJobRunner
- Dictionary
- InventoryDbContext
- IReadOnlyDictionary
- V1WarehouseConnectionCreatedDomainEvent
- PolicyEvaluation
- BrevoEmailGateway
- BehaviorTracer.Analysis
- Response
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- RequestBody
- Your first requests
- EffectKind
- JsonApiWarehouseGateway
- AsNoTracking Coverage Check
- IIntegrationEventOutbox
- ProductId
- NotificationsTelemetry
- KeycloakOptions
- BaseDbContext
- ReserveSeries/Request.cs
- Request
- DefaultIdType
- PaginationRequest
- EntityTypeBuilder
- microsoft_extensions_logging
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- SetPackageDimensions/Request.cs
- Dictionary
- DefaultIdType
- RouteHandlerBuilderExtensions.TransformResultToNoContentResponse
- LoggerMessage
- ReservationStatus
- DefaultResponsesOperationFilter
- Guid
- InterModuleRequestHandler
- Response
- Request
- SendPhoneOtpRequestHandler.HandleAsync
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
- Products/v1/My/Update/Request.cs
- Receive/Request.cs
- KeyedResiliencePipelines
- IntegrationEvent
- ApplicationUserId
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
- Endpoint.DownloadExportAsync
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
- AuditableEntityResponse
- IEnumerable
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
- OtpOptions
- ValidationContextExtensions.IsProduction
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- InterModuleRequestOptions
- RealmAuthorization
- Stores/v1/Update/Request.cs
- Host.Swagger
- SmsOtpDispatchOutcome
- FixedWindow
- CustomValidator
- Exception
- Task
- IEnumerable
- Response
- Notifications.Application/IAssemblyReference.cs
- RecordFile
- Store
- StronglyTypedIdHelper.TryDeserialize
- ProductImportJob
- Request
- WarehouseHttpGateway
- TokenResponseRepresentation
- Setup
- AuditLogOptions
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
- ChangeLowStockThreshold/Request.cs
- StoreId
- Response
- Keycloak realm as code
- PersonalDataRedaction.cs
- Response
- SetAttributes/Request.cs
- ResiliencyOptions
- NotifyRoleOnCriticalAlertRaisedHandler
- SendEmailOtpRequestHandler.HandleAsync
- KeycloakScopes
- ReCaptchaService
- CachingOptions.cs
- SourceComments.Render
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- RouteHandlerBuilderExtensions.RequireScope
- Endpoint.EndpointsByScope
- ResolveReadOnly/Request.cs
- Response
- AddImage/Request.cs
- Response
- ApiKeyResponse
- SecretProtector
- IResxLocalizer
- BulkAdjust/Request.cs
- NonEffectList
- ReleaseReconcileOutcome
- IdentityScheme
- SecretSettingNames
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
- Request
- Request
- HealthCheckOptions
- Request
- Stores/v1/Deactivate/Request.cs
- ConstraintViolationExtensions
- ProductTemplates/v1/Deactivate/Request.cs
- Response
- Reinstate/Request.cs
- Activate/Request.cs
- DevicesOptions
- Common.Application.DTOs
- Request
- IAM.Domain
- StronglyTypedIdBinder.cs
- ProjectionReconciliationOptions
- StockJobRequeueService
- Endpoint.MapEndpoint
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- DatabaseOptions.cs
- My/Create/Request.cs
- IOpenApiSchema
- Request
- Request
- Inventory.Application/IAssemblyReference.cs
- BulkImportOptions
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- RouteGroupBuilder
- PaginationCursor
- Request
- Request
- FlagsEnumDocumentFilter.CombinedValue
- ReverseProxyOptions
- Request
- RouteParameters
- WebhookRoute.cs
- WarehouseAddressRefusedException
- Request
- Request
- ProductSummariesReconciliationJobRegistrar
- Request
- Response
- Imports/WorkbookReader.cs
- Request
- Inventory.Endpoints
- StockReservations/Constants.cs
- ProvisionUserFailureReason
- Request
- Response
- WarehouseConnectionResponse
- Request
- Request
- Response
- Request
- Request
- Request
- Request
- Request
- KeycloakPaths
- Common.Application.Jobs
- JwtClaimNames.cs
- KeycloakRoles.cs
- DeviceSessionConstants.cs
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
- `Troubleshooting` --references--> `SecretProtectionOptions`  [INFERRED]
  docs/getting-started.md → src/Common/Common.Application/Options/SecretProtectionOptions.cs
- `Adding a module or a feature` --references--> `IModule`  [INFERRED]
  docs/modules.md → src/Common/Common.Infrastructure/Modules/IModule.cs
- `Concurrent safety` --references--> `OutboxProcessor`  [INFERRED]
  docs/split-deployment-poc.md → src/Modules/Outbox/Outbox/OutboxProcessor.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Local Infrastructure Stack** — docker_compose_postgres, docker_compose_rabbitmq, docker_compose_redis, docker_compose_aspire_dashboard [EXTRACTED 1.00]

## Communities (330 total, 76 thin omitted)

### Community 0 - "StockLevel"
Cohesion: 0.08
Nodes (25): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+17 more)

### Community 1 - "DateTimeOffset"
Cohesion: 0.05
Nodes (10): IBackgroundJobs, PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie (+2 more)

### Community 2 - "Common.Application.Options"
Cohesion: 0.03
Nodes (51): Common.Infrastructure.Modules, Common.Infrastructure.Persistence, Notifications.Infrastructure.Devices, Notifications.Application.Push, Products.Endpoints.Stores, Common.Endpoints.Versioning, Products.Endpoints.Probe, Host (+43 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.08
Nodes (25): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, ScheduledJobDiscovery, Run, Effects, Stack (+17 more)

### Community 5 - "KeycloakAdminClient"
Cohesion: 0.15
Nodes (8): KeycloakUser, KeycloakUserPage, KeycloakUserSession, KeycloakAdminClient, RoleSummaryRepresentation, ClientRole, Composite, Name

### Community 6 - "IReadOnlyCollection"
Cohesion: 0.06
Nodes (15): Dirty set and lease, IWarehouseGateway, IWarehouseGatewayFactory, WarehouseStockQuantity, StockLevelId, Endpoint, DummyWarehouseGateway, WarehouseGatewayFactory (+7 more)

### Community 7 - "system_diagnostics"
Cohesion: 0.04
Nodes (12): IAM.Infrastructure.Auth.ApiKeys, BackgroundJobs.Telemetry, Inventory.Infrastructure.Gateway, BackgroundJobs, Common.Infrastructure.Auth.Services, IAM.Infrastructure.Auth, Inventory.Application.Gateway, Common.Infrastructure.Auth (+4 more)

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.04
Nodes (26): Object storage, JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, IPrivateObjectStore, IPublicObjectStore (+18 more)

### Community 9 - "DomainEvent"
Cohesion: 0.08
Nodes (21): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+13 more)

### Community 10 - "Result"
Cohesion: 0.04
Nodes (17): CollectionExtensions, FeatureFlagResultExtensions, Result, Result, Error, IsFailure, Value, Error (+9 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (45): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Application.WarehouseConnections, Products.Infrastructure.Persistence, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Products.Infrastructure.InterModuleRequestHandlers, Common.Application.Search (+37 more)

### Community 12 - "Evaluator"
Cohesion: 0.10
Nodes (10): ConditionText, Evaluator, Frame, Locals, ThisType, Variables, ConstantValue, ObjectValue (+2 more)

### Community 13 - "Product"
Cohesion: 0.09
Nodes (23): V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, Product, Attributes, Description, Images, Language, Name (+15 more)

### Community 14 - "Response"
Cohesion: 0.05
Nodes (40): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, IAM.Endpoints.Users.VersionNeutral.Me.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn (+32 more)

### Community 15 - "CreateStoreRateLimitingPolicy"
Cohesion: 0.20
Nodes (4): ApiKeyClients, ProblemDetailsExtensions, IdAsString, RateLimitingMiddleware

### Community 16 - "EmailOptions.cs"
Cohesion: 0.17
Nodes (11): EmailOptionsValidator, EmailProvider, Brevo, Dummy, None, EmailTemplate, HtmlBody, Subject (+3 more)

### Community 17 - "IOtpService"
Cohesion: 0.14
Nodes (9): IssueVerificationTokenRequest, IssueVerificationTokenResponse, IOtpService, OtpVerificationOutcome, InvalidOtp, Success, TooManyAttempts, IssueVerificationTokenRequestHandler (+1 more)

### Community 18 - "ResultToResponseTransformer.cs"
Cohesion: 0.08
Nodes (7): Common.Application.EndpointFilters, ProblemResponse, ResultToCreatedResponseTransformer, ResultToResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter, HttpContextTargetingContextAccessor

### Community 20 - "FullTextSearchOptions"
Cohesion: 0.20
Nodes (11): Full-Text Search, Gotchas, Non-goals, The problem, What the options control, and what they do not, FullTextSearchOptions, CultureToConfig, DefaultConfig (+3 more)

### Community 21 - "BoundedRequestCaptureStream"
Cohesion: 0.05
Nodes (16): ImageSignature, HmacSignatureVerifier, RequestResponseBodyLoggingMiddleware, BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length (+8 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.06
Nodes (26): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, INotificationsDbContext, AlertRecipients, DeviceRegistrations, AlertRecipient, Email (+18 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.04
Nodes (53): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+45 more)

### Community 24 - "Inventory"
Cohesion: 0.05
Nodes (32): Inventory.Endpoints.StockReservations.v1.Reserve, Inventory, StockReservationCommittedIntegrationEvent, V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderEventTimeRecordedDomainEvent, V1StockReservationProviderStatusUnrecognizedDomainEvent (+24 more)

### Community 25 - "InventoryOptions"
Cohesion: 0.04
Nodes (42): BackgroundJobs, ResultToAcceptedResponseTransformer, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId (+34 more)

### Community 26 - "Response"
Cohesion: 0.33
Nodes (5): Inventory.Endpoints.WarehouseConnections.v1.Create, Response, Id, WebhookPath, WebhookSecret

### Community 27 - "Baseline"
Cohesion: 0.07
Nodes (24): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, AuditResult, AuditRun, EntryPointAudit, EntryPointCoverage (+16 more)

### Community 28 - "Endpoint.PageMovementsAsync"
Cohesion: 0.15
Nodes (9): Inventory.Endpoints.StockReservations.v1.ReserveSeries, ActorNames, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, UserDisplayCacheEntry, Response (+1 more)

### Community 29 - "GrantedPermissionReader"
Cohesion: 0.07
Nodes (14): IKeycloakPermissionClient, IServiceAccountTokenProvider, GrantedPermission, GrantedPermissionReader, GrantedPermissionSet, KeycloakPermissionAuthorizationHandler, KeycloakPermissionClient, TokenErrorRepresentation (+6 more)

### Community 30 - "Error"
Cohesion: 0.06
Nodes (30): Inventory.Domain.StockLevels.Errors, Error, Key, ParameterName, StatusCode, SubErrors, Value, IResult (+22 more)

### Community 32 - "IDbContext"
Cohesion: 0.12
Nodes (9): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, DbContextExtensions (+1 more)

### Community 33 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 34 - "Response"
Cohesion: 0.06
Nodes (28): StoreStatus, Active, Inactive, PendingApproval, Suspended, Endpoint, Response, Address (+20 more)

### Community 35 - "OutboxMessage"
Cohesion: 0.05
Nodes (27): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+19 more)

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.07
Nodes (23): Cross-process call path, How it works, BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount (+15 more)

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.07
Nodes (28): UpdateKeycloakUser, CredentialRepresentation, Temporary, Type, Value, ErrorRepresentation, Error, ErrorDescription (+20 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.04
Nodes (26): Common.Infrastructure.Persistence.Inbox, Inventory.Domain.WebhookDeliveries, Inventory.Endpoints.StockLevels.v1.Search, Inventory.Domain.StockCounters, Common.Application.Persistence, Common.Infrastructure.Persistence.Outbox, Inventory.Infrastructure.Persistence.EntityConfigurations, Notifications.Domain.Devices (+18 more)

### Community 39 - "ObservabilityOptions"
Cohesion: 0.04
Nodes (32): ModulesOptions, EnabledModules, ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing (+24 more)

### Community 40 - "KeycloakPermissionPolicyProvider"
Cohesion: 0.24
Nodes (3): KeycloakPermission, KeycloakPermissionRequirement, Permission

### Community 41 - "V1ProductCreatedDomainEvent"
Cohesion: 0.19
Nodes (7): ProductChangedIntegrationEvent, V1ProductCreatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, ProductCreatedIntegrationEventPublishingHandler, V1ProductNameUpdatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, V1ProductCreatedDomainEvent

### Community 42 - "Tracer"
Cohesion: 0.15
Nodes (4): MethodResolver, Tracer, Scope, Condition

### Community 43 - "PersistenceQueryableExtensions.TagWith"
Cohesion: 0.06
Nodes (31): PaginationResponse, HasNext, HasPrevious, HasTotal, NextPageNumber, PreviousPageNumber, TotalPages, ISearchLanguageResolver (+23 more)

### Community 44 - "IReadOnlyList"
Cohesion: 0.07
Nodes (23): RequestBody, ExpiresAt, Name, Scopes, Options, ApiOperation, Route, ApiOperations (+15 more)

### Community 45 - "OutboxOptions"
Cohesion: 0.05
Nodes (27): OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes, MaxBackoffSeconds (+19 more)

### Community 46 - "ProcessedMessage"
Cohesion: 0.09
Nodes (14): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, ProjectionUpsertExtensions, AuditableEntity, AuditableEntity, Id (+6 more)

### Community 48 - "Request"
Cohesion: 0.29
Nodes (7): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord

### Community 49 - "ProgramIndex"
Cohesion: 0.13
Nodes (7): HandlerEntry, Implementation, MethodBody, ProgramIndex, AllHandlers, Bodies, HubMethods

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "Response"
Cohesion: 0.12
Nodes (15): ProductExportJob, FileName, ObjectKey, StoreId, Response, FailureKey, FileName, FinishedOn (+7 more)

### Community 52 - "CaptchaOptions"
Cohesion: 0.15
Nodes (13): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+5 more)

### Community 53 - "Setup.AddNotificationsSignalR"
Cohesion: 0.12
Nodes (5): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup, Setup, SubjectUserIdProvider

### Community 54 - "RedisFixedWindowRateLimiter"
Cohesion: 0.18
Nodes (6): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration, RetryAfterHeaderExtensions

### Community 55 - "AlertRecipientsReconciliationJob"
Cohesion: 0.16
Nodes (8): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, AlertRecipientsCursor, AlertRecipientsReconciliationJob

### Community 56 - "DeviceRegistryReconciliationService"
Cohesion: 0.25
Nodes (5): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler, DeviceRegistryReconciliationService

### Community 58 - "system_text_json"
Cohesion: 0.08
Nodes (8): Notifications.Application.Sms, Notifications.Infrastructure.Sms, Notifications.Infrastructure.Email.Brevo, IAM.Domain.Captcha, IAM.Infrastructure.Captcha.Services, IAM.Application.Captcha.Services, Common.Application.JsonConverters, Notifications.Infrastructure.Sms.NetGsm

### Community 59 - "ProductImportJobRunner"
Cohesion: 0.08
Nodes (18): ProductImportRequestedIntegrationEvent, ProductImportJobId, ProductImportRowError, ProductImportJobRunner, BatchSummary, RowOutcome, Created, Rejected (+10 more)

### Community 60 - "Dictionary"
Cohesion: 0.15
Nodes (12): KeycloakApiKey, KeycloakApiKeyPage, ClientRepresentation, Attributes, ClientId, Enabled, Id, Name (+4 more)

### Community 61 - "InventoryDbContext"
Cohesion: 0.06
Nodes (28): StoreDailyStockTotal, CommittedReservations, CommittedUnits, Day, StoreId, StockPushDirtyItem, LastErrorKey, MarkedOn (+20 more)

### Community 62 - "IReadOnlyDictionary"
Cohesion: 0.07
Nodes (18): EffectAudit, Observed, Calls, DomainEvents, ErrorKeys, IntegrationEvents, Rows, ObservedRow (+10 more)

### Community 63 - "V1WarehouseConnectionCreatedDomainEvent"
Cohesion: 0.16
Nodes (10): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, WarehouseProvider, Dummy (+2 more)

### Community 64 - "PolicyEvaluation"
Cohesion: 0.09
Nodes (22): ReferenceGenerators.Authorization, AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name, Holders (+14 more)

### Community 65 - "BrevoEmailGateway"
Cohesion: 0.05
Nodes (34): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+26 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.10
Nodes (13): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ProjectCompilation, LoadedProgram, WorkspaceLoader, EachItem (+5 more)

### Community 67 - "Response"
Cohesion: 0.22
Nodes (6): Inventory.Endpoints.StockLevels.v1.DailyTotals, Response, CommittedReservations, CommittedUnits, Day, Endpoint

### Community 68 - "Persistence conventions"
Cohesion: 0.08
Nodes (12): Persistence conventions, ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm (+4 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.22
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "RequestBody"
Cohesion: 0.06
Nodes (29): Inventory.Endpoints.StockLevels.v1.Adjust, Products.Endpoints.Products.v1.Update, Request, Body, Id, RequestBody, Quantity, Reason (+21 more)

### Community 71 - "Your first requests"
Cohesion: 0.40
Nodes (5): Connect a store to a warehouse system, Getting started, Queued work: accept, queue, poll, Troubleshooting, Your first requests

### Community 72 - "EffectKind"
Cohesion: 0.07
Nodes (25): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, CandidateKind, GatewayLikeInterface, HttpClientUser, MakerOfListedObjects (+17 more)

### Community 73 - "JsonApiWarehouseGateway"
Cohesion: 0.21
Nodes (6): JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 75 - "IIntegrationEventOutbox"
Cohesion: 0.05
Nodes (31): DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, IIntegrationEventOutbox, ProductImageObjectsOrphanedIntegrationEvent, StoreCreatedIntegrationEvent, StoreAccessChangedIntegrationEvent, V1StockLowThresholdCrossedDomainEventHandlers (+23 more)

### Community 76 - "ProductId"
Cohesion: 0.08
Nodes (14): Products.Endpoints.Stores.v1.My.AddProduct, Products.Endpoints.Stores.v1.AddProduct, GetProductRequest, GetProductResponse, V1ProductSkuAssignedDomainEvent, ProductId, Request, Id (+6 more)

### Community 77 - "NotificationsTelemetry"
Cohesion: 0.10
Nodes (10): SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, IPushGateway, SendSecurityAlertRequestHandler, DummyPushGateway, FirebasePushGateway (+2 more)

### Community 78 - "KeycloakOptions"
Cohesion: 0.06
Nodes (25): ProblemDetailsServiceExtensions, KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl (+17 more)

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
Cohesion: 0.05
Nodes (30): Job rows, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration, MemoryCacheSizeLimit, Redis (+22 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.03
Nodes (74): Products.Endpoints.Products.v1.ListImports, Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.WarehouseConnections.v1.My.Search, PaginationRequest, After, IncludeTotal, PageNumber, PageSize (+66 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.08
Nodes (23): Pagination and search, AuditableEntityConfiguration, JobRowConfiguration, LikePattern, TrigramIndexExtensions, DomainEventConverter, StronglyTypedIdValueConverter, ProductSummaryConfiguration (+15 more)

### Community 85 - "microsoft_extensions_logging"
Cohesion: 0.05
Nodes (28): Inventory.Infrastructure.IntegrationEventHandlers, Common.Application.Persistence.Inbox, Inventory.Domain.WarehouseConnections.Errors, Notifications.Infrastructure.Email, Inventory.Application.ProductSummaries, Inventory.Application.IntegrationEventHandlers, Notifications.Infrastructure.Alerts, Common.IntegrationEvents (+20 more)

### Community 86 - "ILogger"
Cohesion: 0.07
Nodes (7): ProjectionReconciliationJob, EventDispatcher, AuditLogRetentionJobRegistrar, AuditLogRetentionService, OutboxSaveHelper, KeycloakTokenClient, AlertRecipientsReconcileJobRegistrar

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.06
Nodes (20): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator, Name (+12 more)

### Community 89 - "SetPackageDimensions/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg (+3 more)

### Community 90 - "Dictionary"
Cohesion: 0.11
Nodes (13): SmsTemplatesOptions, Otp, StaleScenarioAudit, TestCatalog, MethodBody, Acts, BaseCalls, Calls (+5 more)

### Community 91 - "DefaultIdType"
Cohesion: 0.06
Nodes (28): IAM, Transactional outbox and inbox, IntegrationEventHandlerBase, MaxEventAge, StatelessInboxStore, Instance, ICoalescableIntegrationEvent, CoalesceKey (+20 more)

### Community 92 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.10
Nodes (11): ResultToResponseTransformer, RouteHandlerBuilderExtensions, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Setup (+3 more)

### Community 93 - "LoggerMessage"
Cohesion: 0.08
Nodes (11): DatabaseSeederOrchestrator, AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard, SeedingCompletionTracker, StoreAccessReconciliationJobRegistrar, OutboxModule, ActivitySourceNames (+3 more)

### Community 94 - "ReservationStatus"
Cohesion: 0.04
Nodes (38): Webhooks, SecretGenerator, V1StockReservationProviderStatusMirroredDomainEvent, ProviderStatusSnapshot, Active, Committed, Expired, Released (+30 more)

### Community 95 - "DefaultResponsesOperationFilter"
Cohesion: 0.23
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 96 - "Guid"
Cohesion: 0.13
Nodes (6): UserSignedInIntegrationEvent, ProductExportJobId, CsvWriter, ProductExportJobRunner, ExportPageRequest, ExportRow

### Community 97 - "InterModuleRequestHandler"
Cohesion: 0.19
Nodes (5): IInterModuleRequestHandler, InterModuleRequestHandler, GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 98 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 99 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 100 - "SendPhoneOtpRequestHandler.HandleAsync"
Cohesion: 0.24
Nodes (5): CacheKeys, For, SendPhoneOtpRequest, SendPhoneOtpResponse, SendPhoneOtpRequestHandler

### Community 101 - "ResiliencyOptions"
Cohesion: 0.14
Nodes (12): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+4 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.11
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
Cohesion: 0.03
Nodes (40): Notifications.Application.Otp, Common.Endpoints, Products.Infrastructure.Persistence.Seeding, Common.Domain.StronglyTypedIds, IAM.Infrastructure.Keycloak.Representations, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Common.Application.Caching (+32 more)

### Community 107 - "RouteGroupBuilder"
Cohesion: 0.08
Nodes (20): LogRedactionExtensions, LogRedactionMetadata, ApiKeySecretResponse, Id, Key, Setup, Endpoint, Endpoint (+12 more)

### Community 108 - "SolutionReflection"
Cohesion: 0.13
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 109 - "IKeycloakApiKeyStore"
Cohesion: 0.15
Nodes (6): IKeycloakApiKeyStore, NewKeycloakApiKey, UpdateKeycloakApiKey, ApiKeyIdRequest, Id, Endpoint

### Community 110 - "Common.Domain"
Cohesion: 0.08
Nodes (8): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1, Common.Domain

### Community 111 - "KeycloakAdminClient.CreateAsync"
Cohesion: 0.11
Nodes (10): CreatedKeycloakApiKey, ApiKeyFormat, ProtocolMapperRepresentation, Config, Id, Name, Protocol, ProtocolMapper (+2 more)

### Community 112 - "Seeder"
Cohesion: 0.19
Nodes (4): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, Seeder

### Community 113 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 114 - "Receive/Request.cs"
Cohesion: 0.21
Nodes (9): Inventory.Endpoints.StockLevels.v1.Receive, Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator (+1 more)

### Community 115 - "KeyedResiliencePipelines"
Cohesion: 0.17
Nodes (3): HttpClientKeyedExtensions, KeyedResiliencePipelines, WarehouseResiliencePipelines

### Community 116 - "IntegrationEvent"
Cohesion: 0.05
Nodes (29): Adding a module or a feature, How modules fit together, Modules, Notifications, Outbox, Localization, AlertRecipientsOptions, EmailHtmlBodyTemplate (+21 more)

### Community 117 - "ApplicationUserId"
Cohesion: 0.07
Nodes (18): IBackgroundUserContext, UserId, ApplicationUserId, IsEmpty, Value, BackgroundUserContext, UserId, CurrentUser (+10 more)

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
Nodes (7): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, Response, ClientKey, Setup, Endpoint, Setup, Endpoint

### Community 124 - "Commit/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockReservations.v1.Commit, Request, Body, Id, RequestBody, ProviderReference, RequestBodyValidator, RequestValidator

### Community 125 - "ProductsOptions"
Cohesion: 0.26
Nodes (6): GetProductsPageRequest, GetProductsPageResponse, ProductPageItem, ProductSummariesReconciliationCursor, ProductSummariesReconciliationJob, GetProductsPageRequestHandler

### Community 126 - "OptionsSource"
Cohesion: 0.06
Nodes (18): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+10 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.22
Nodes (7): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveries

### Community 128 - "Endpoint.DownloadExportAsync"
Cohesion: 0.21
Nodes (9): JobStatus, Failed, Queued, Running, Succeeded, Endpoint, FileDownload, FileReference (+1 more)

### Community 129 - "IlScanner"
Cohesion: 0.18
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.04
Nodes (28): Common.InterModuleRequests, CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, Setup (+20 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.08
Nodes (25): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+17 more)

### Community 134 - "OpenApiOptions"
Cohesion: 0.14
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "IAuditableEntity"
Cohesion: 0.15
Nodes (7): IAuditableEntity, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, ApplyAuditingInterceptor, ApplySearchLanguageInterceptor

### Community 137 - "HttpContext"
Cohesion: 0.12
Nodes (8): Rate limiting and resilience, RequestBodyLimitMetadata, MaxBodyBytes, RequestBodyLimitMiddleware, HttpContextExtensions, RateLimitPartitions, SecurityHeadersMiddleware, WarehouseOutcomeUnknownException

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "AuditableEntityResponse"
Cohesion: 0.05
Nodes (34): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, Response, Description (+26 more)

### Community 141 - "IEnumerable"
Cohesion: 0.09
Nodes (16): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant, ModuleCatalogGenerator (+8 more)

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

### Community 147 - "IApplicationBuilder"
Cohesion: 0.09
Nodes (9): Observability, LogRedaction, None, QueryString, RequestBody, ResponseBody, Setup, EnrichLogsWithUserInfoMiddleware (+1 more)

### Community 148 - "Response"
Cohesion: 0.17
Nodes (11): Inventory.Endpoints.StockReservations.v1.Get, Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId, ProviderReference, ProviderStatus (+3 more)

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.09
Nodes (19): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional, SmsMessage, NetGsmSmsGateway, SendMessageBody, Msg (+11 more)

### Community 154 - "Response"
Cohesion: 0.11
Nodes (14): Products.Endpoints.Products.v1.My.Get, V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, ProductAttribute, PackageDimensionsResponse, Response, Attributes (+6 more)

### Community 155 - "OtpOptions"
Cohesion: 0.12
Nodes (13): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+5 more)

### Community 156 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.07
Nodes (15): CaptchaOptionsValidator, InventoryOptionsValidator, KeycloakOptionsValidator, OtpOptionsValidator, SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator (+7 more)

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.09
Nodes (11): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable (+3 more)

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "InterModuleRequestOptions"
Cohesion: 0.18
Nodes (8): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestHandlerDefinition, RequestType

### Community 160 - "RealmAuthorization"
Cohesion: 0.21
Nodes (7): RealmAuthorization, DecisionStrategy, Policies, Resources, Roles, RealmResource, RealmRole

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
Nodes (54): AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, CorsOptionsValidator, FullTextSearchOptionsValidator, InterModuleRequestOptionsValidator, JobHousekeepingOptionsValidator, ModulesOptionsValidator (+46 more)

### Community 166 - "Exception"
Cohesion: 0.13
Nodes (4): GlobalExceptionHandlingMiddleware, LoginCompletion, RegistrationCompletion, NotificationsHub

### Community 167 - "Task"
Cohesion: 0.04
Nodes (19): ICurrentUser, Id, IdAsString, Roles, SessionId, OtpCacheEntry, IVariantFeatureManagerExtensions, IInboxStore (+11 more)

### Community 169 - "Response"
Cohesion: 0.17
Nodes (11): Products.Endpoints.Products.v1.Get, PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions (+3 more)

### Community 171 - "RecordFile"
Cohesion: 0.24
Nodes (5): AuditInput, RecordedScenario, RecordFile, RecordFiles, Document

### Community 172 - "Store"
Cohesion: 0.10
Nodes (18): Products, V1ProductAddedToStoreDomainEvent, ProductSnapshot, V1ProductAddedToStoreDomainEventExtensions, V1ProductImagesRemovedWithProductDomainEvent, V1ProductRemovedFromStoreDomainEvent, ProductSnapshot, V1ProductRemovedFromStoreDomainEventExtensions (+10 more)

### Community 174 - "ProductImportJob"
Cohesion: 0.14
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 175 - "Request"
Cohesion: 0.17
Nodes (12): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken (+4 more)

### Community 177 - "TokenResponseRepresentation"
Cohesion: 0.17
Nodes (11): DecisionRepresentation, Result, PermissionRepresentation, ResourceName, Scopes, TokenResponseRepresentation, AccessToken, ExpiresIn (+3 more)

### Community 179 - "AuditLogOptions"
Cohesion: 0.25
Nodes (6): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator

### Community 180 - "SmsOptions"
Cohesion: 0.08
Nodes (23): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+15 more)

### Community 181 - "RabbitMqOptions"
Cohesion: 0.17
Nodes (12): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+4 more)

### Community 182 - "ProductsOptions"
Cohesion: 0.07
Nodes (29): Projections and reconciliation, ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit (+21 more)

### Community 183 - "ProductsDbContext"
Cohesion: 0.07
Nodes (20): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+12 more)

### Community 184 - "ChunkEncodingFreeS3Client"
Cohesion: 0.16
Nodes (3): ChunkEncodingFreeS3Client, DisableChunkEncodingHandler, Setup

### Community 185 - "ReprotectWarehouseSecretsHandler"
Cohesion: 0.16
Nodes (4): WarehouseSecretsReprotectRequestedIntegrationEvent, ReprotectWarehouseSecretsHandler, WarehouseSecretReprotectSweepJobRegistrar, WarehouseSecretReprotectSweepService

### Community 186 - "Uri"
Cohesion: 0.23
Nodes (4): Products.Endpoints.Products.v1.AddImage, Response, Id, Url

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.14
Nodes (11): StockBulkAdjustRowError, AdjustmentRow, RowParser, BatchSummary, RowOutcome, Adjusted, Rejected, RowResult (+3 more)

### Community 188 - "Import/Request.cs"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 189 - "ProductTemplateId"
Cohesion: 0.07
Nodes (27): ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId, RequestBody (+19 more)

### Community 191 - "ChangeLowStockThreshold/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 192 - "StoreId"
Cohesion: 0.07
Nodes (16): Products.Endpoints.Stores.v1.Create, Products.Endpoints.Stores.v1.My.Create, V1StoreAddressUpdatedDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreDeactivatedDomainEvent, V1StoreDeactivatedWithStockOnHandDomainEvent, StoreId, Response (+8 more)

### Community 193 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 194 - "Keycloak realm as code"
Cohesion: 0.20
Nodes (10): API keys, Editing the realm, Identity audit trail, Keycloak realm as code, Model, Production, Realms that already exist, Secrets (+2 more)

### Community 195 - "PersonalDataRedaction.cs"
Cohesion: 0.11
Nodes (9): Common.Domain.DataProtection, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute (+1 more)

### Community 196 - "Response"
Cohesion: 0.29
Nodes (7): Response, Address, CreatedOn, Description, Id, Name, OwnerId

### Community 197 - "SetAttributes/Request.cs"
Cohesion: 0.29
Nodes (8): Request, AttributeItem, Name, Value, Body, Id, RequestBody, Attributes

### Community 198 - "ResiliencyOptions"
Cohesion: 0.18
Nodes (11): ResiliencyOptions, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, Keyed, MaxRetryAttempts (+3 more)

### Community 200 - "SendEmailOtpRequestHandler.HandleAsync"
Cohesion: 0.17
Nodes (8): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled, SendEmailOtpRequest, SendEmailOtpResponse, SendEmailOtpRequestHandler

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.10
Nodes (8): NoCaptchaService, ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 203 - "CachingOptions.cs"
Cohesion: 0.15
Nodes (13): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+5 more)

### Community 210 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.06
Nodes (16): AuditLogDto, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+8 more)

### Community 212 - "ResolveReadOnly/Request.cs"
Cohesion: 0.31
Nodes (6): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Request, Body, Id, RequestBodyValidator, RequestValidator

### Community 213 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 214 - "AddImage/Request.cs"
Cohesion: 0.40
Nodes (4): Request, File, Id, RequestValidator

### Community 215 - "Response"
Cohesion: 0.17
Nodes (10): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Endpoint, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent (+2 more)

### Community 216 - "ApiKeyResponse"
Cohesion: 0.17
Nodes (11): ApiKeyResponse, ActsForUserId, CreatedAt, CreatedBy, ExpiresAt, Id, LastUsedAt, Mode (+3 more)

### Community 217 - "SecretProtector"
Cohesion: 0.09
Nodes (12): Secret protection, SecretProtector, Endpoint, Endpoint, WarehouseWebhookIntake, WebhookDeliveryOutcome, Applied, Duplicate (+4 more)

### Community 218 - "IResxLocalizer"
Cohesion: 0.04
Nodes (35): Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, IAM.Endpoints.ApiKeys.v1.List, RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, Request, RequestValidator, CommonValidations (+27 more)

### Community 219 - "BulkAdjust/Request.cs"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 220 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 221 - "ReleaseReconcileOutcome"
Cohesion: 0.25
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 222 - "IdentityScheme"
Cohesion: 0.32
Nodes (6): IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator

### Community 224 - "IServiceProvider"
Cohesion: 0.06
Nodes (9): IRecurringBackgroundJobs, JobMetricsFilter, RecurringBackgroundJobsService, RecurringJobDue, RecurringJobDueGauge, SkipOverlappingRecurringJobFilter, StockJobsHousekeepingRegistrar, DeviceRegistryReconcileJobRegistrar (+1 more)

### Community 225 - "StockLevelId"
Cohesion: 0.08
Nodes (18): V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent, V1StockLowThresholdRecoveredDomainEvent, V1StockQuantityChangedDomainEvent, MovementTypeSnapshot, Adjusted, Received (+10 more)

### Community 226 - "Split-Deployment PoC"
Cohesion: 0.33
Nodes (6): Concurrent safety, Files added by this PoC, How to run, Split-Deployment PoC, What this proves, What to check

### Community 227 - "Platform building blocks"
Cohesion: 0.11
Nodes (14): Authorization, Caching, Feature flags, Inter-module requests, Options and configuration, Platform building blocks, Results and errors, FeatureFlags (+6 more)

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
Nodes (34): IInterModuleRequest, IInterModuleRequestClient, DeprovisionUserRequest, DeprovisionUserResponse, ProvisionUserRequest, ProvisionUserResponse, BindDeviceSessionRequest, BindDeviceSessionResponse (+26 more)

### Community 235 - "Request"
Cohesion: 0.25
Nodes (8): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken

### Community 236 - "Request"
Cohesion: 0.22
Nodes (8): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken, RequestValidator

### Community 237 - "HealthCheckOptions"
Cohesion: 0.33
Nodes (5): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, HealthCheckOptionsValidator

### Community 238 - "Request"
Cohesion: 0.29
Nodes (6): Request, ApiCredential, BaseUrl, Provider, StoreId, RequestValidator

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

### Community 245 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 246 - "Common.Application.DTOs"
Cohesion: 0.09
Nodes (11): Products.Endpoints.Stores.v1.GetApplication, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Endpoints.ProductTemplates.v1.Search, Products.Endpoints.Products.v1.Search, Common.Application.DTOs, Products.Endpoints.Stores.v1.Get, Products.Endpoints.Products.v1.My.Search (+3 more)

### Community 247 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 248 - "IAM.Domain"
Cohesion: 0.40
Nodes (3): IAM.Domain, Constants, IAssemblyReference

### Community 250 - "ProjectionReconciliationOptions"
Cohesion: 0.40
Nodes (4): ProjectionReconciliationOptions, MaxPages, PageSize, ProjectionReconciliationOptionsValidator

### Community 252 - "Endpoint.MapEndpoint"
Cohesion: 0.40
Nodes (3): Products.Endpoints.ProductTemplates.v1.Create, Response, Id

### Community 260 - "DatabaseOptions.cs"
Cohesion: 0.50
Nodes (3): DatabaseOptions, ConnectionString, DatabaseOptionsValidator

### Community 262 - "IOpenApiSchema"
Cohesion: 0.27
Nodes (4): FlagsEnumSchemaFilter, NullableReferenceSchemaFilter, ProblemDetailsSchemaFilter, StronglyTypedIdSchemaFilter

### Community 263 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 264 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 266 - "BulkImportOptions"
Cohesion: 0.50
Nodes (4): BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize

### Community 269 - "RouteGroupBuilder"
Cohesion: 0.05
Nodes (35): RouteHandlerBuilderExtensions, RequestBodyLimitEndpointExtensions, Endpoint, Endpoint, Setup, Endpoint, Endpoint, Endpoint (+27 more)

### Community 270 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

### Community 271 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 272 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 276 - "RouteParameters"
Cohesion: 0.50
Nodes (3): RouteParameters, ConnectionId, RouteParametersValidator

### Community 279 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 280 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 282 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 283 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 284 - "Imports/WorkbookReader.cs"
Cohesion: 0.16
Nodes (4): Products.Infrastructure.Spreadsheets, StringExtensions, WorkbookReader, FormulaGuard

### Community 285 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 288 - "ProvisionUserFailureReason"
Cohesion: 0.33
Nodes (6): ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected

### Community 289 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 293 - "Response"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Response, EmailVerificationToken, IsRegistered

### Community 294 - "WarehouseConnectionResponse"
Cohesion: 0.09
Nodes (16): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Response (+8 more)

### Community 299 - "Request"
Cohesion: 0.40
Nodes (4): Request, Body, Id, RequestValidator

### Community 300 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 304 - "Response"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, Response, IsRegistered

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

### Community 316 - "Common.Application.Jobs"
Cohesion: 0.07
Nodes (12): Products.Infrastructure.Imports, Products.Endpoints.Products.v1.Import, Products.Application.Imports, Common.Application.Jobs, Common.Infrastructure.Storage, Inventory.Application.BulkAdjustments, Inventory.Endpoints.StockLevels.v1.BulkAdjust, Common.Application.Storage (+4 more)

### Community 323 - "fluentvalidation"
Cohesion: 0.06
Nodes (38): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Products.v1.My.SetAttributes, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Inventory.Endpoints.StockReservations.v1.My.Search, IAM.Domain.Users (+30 more)

## Knowledge Gaps
- **1392 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1387 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2095 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **76 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `DatabaseOptions.cs`, `PushOptions`, `system_diagnostics`, `Common.Domain.ResultMonad`, `EmailOptions.cs`, `OutboxOptions.cs`, `ReverseProxyOptions`, `Baseline`, `ValidationContextExtensions.IsProduction`, `Host.Swagger`, `FixedWindow`, `CustomValidator`, `microsoft_entityframeworkcore`, `ObservabilityOptions`, `AuditLogOptions`, `system_text_json`, `Common.Application.Jobs`, `PersonalDataRedaction.cs`, `fluentvalidation`, `Setup.AddWarehouseGatewayInfrastructure`, `CachingOptions.cs`, `microsoft_extensions_logging`, `IResxLocalizer`, `IdentityScheme`, `SecretSettingNames`, `ResiliencyOptions`, `Common.InterModuleRequests.Contracts`, `HealthCheckOptions`, `DevicesOptions`, `ProjectionReconciliationOptions`?**
  _High betweenness centrality (0.055) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1392 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevel` be split into smaller, more focused modules?**
  _Cohesion score 0.07661290322580645 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `Endpoint.DownloadExportAsync`, `DateTimeOffset`, `KeycloakAdminClient`, `IReadOnlyCollection`, `IPrivateObjectStore`, `DomainEvent`, `Product`, `Inventory`, `NetGsmSmsGateway`, `Response`, `GrantedPermissionReader`, `Error`, `IDbContext`, `SmsOtpDispatchOutcome`, `AdminRepresentations.cs`, `Task`, `PersistenceQueryableExtensions.TagWith`, `Store`, `WarehouseHttpGateway`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `Dictionary`, `InventoryDbContext`, `ProductTemplateId`, `ProductImportJobRunner`, `StoreId`, `BrevoEmailGateway`, `Persistence conventions`, `SendEmailOtpRequestHandler.HandleAsync`, `ReCaptchaService`, `IIntegrationEventOutbox`, `NotificationsTelemetry`, `ILogger`, `SecretProtector`, `ReservationStatus`, `StockLevelId`, `InterModuleRequestHandler`, `StockBulkAdjustJobRunner`, `ApplicationUserId`, `IKeycloakApiKeyStore`, `KeycloakAdminClient.CreateAsync`, `ConstraintViolationExtensions`, `ApplicationUserId`, `NotificationPayload`?**
  _High betweenness centrality (0.037) - this node is a cross-community bridge._
- **Should `DateTimeOffset` be split into smaller, more focused modules?**
  _Cohesion score 0.049029622063329927 - nodes in this community are weakly interconnected._
- **Why does `ProductId` connect `ProductId` to `IPrivateObjectStore`, `DomainEvent`, `AuditableEntityResponse`, `Product`, `Request`, `JsonSerializerOptions`, `Inventory`, `Request`, `Response`, `CustomValidator`, `microsoft_entityframeworkcore`, `Task`, `V1ProductCreatedDomainEvent`, `Response`, `Store`, `StronglyTypedIdHelper.TryDeserialize`, `StoreId`, `Persistence conventions`, `SetAttributes/Request.cs`, `RequestBody`, `PaginationRequest`, `EntityTypeBuilder`, `AddImage/Request.cs`, `SetPackageDimensions/Request.cs`, `DefaultIdType`, `Guid`, `Products/v1/My/Update/Request.cs`, `ProductsOptions`?**
  _High betweenness centrality (0.024) - this node is a cross-community bridge._
- **Should `Common.Application.Options` be split into smaller, more focused modules?**
  _Cohesion score 0.027829709951391484 - nodes in this community are weakly interconnected._