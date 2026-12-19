# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-19)

## Corpus Check
- 989 files · ~203,574 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7716 nodes · 23450 edges · 317 communities (238 shown, 79 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 1896 edges (avg confidence: 0.82)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `11c47dbe`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- IReadOnlyList
- system_diagnostics
- Inventory.Domain.WarehouseConnections
- IReadOnlyList
- OutboxMessage
- JsonApiWarehouseGateway
- Response
- IPrivateObjectStore
- List
- Task
- Common.Domain.ResultMonad
- Evaluator
- system_text
- WarehouseSecretReprotectSweepService
- TokenResponseRepresentation
- AuditLogEntry
- Endpoint.SearchAsync
- ValueTask
- S3ObjectStoreCore.cs
- ApiKeyResponse
- BoundedRequestCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- StockLevel
- IServiceProvider
- ResiliencyOptions
- Baseline
- IKeycloakAdminClient
- ProductSummariesReconciliationJob
- RouteHandlerBuilderExtensions.RequireScope
- Setup.MapStockLevelsEndpoints
- PaginationQueryableExtensions
- RouteHandlerBuilderExtensions.TransformResultTo
- AuditableEntityResponse
- IDbContext
- BackgroundJobsModule.AddServices
- AdminRepresentations.cs
- microsoft_entityframeworkcore
- OutboxProcessor
- SmsOptions
- StockBulkAdjustJobRunner
- TraceScope
- DefaultIdType
- SendEmailOtpRequestHandler.HandleAsync
- OutboxOptions
- NotificationPayload
- Outbox Misuse Check
- BrevoEmailGateway
- ProgramIndex
- host
- CurrentUser
- IamModule.MapEndpoints
- ProductJobsHousekeeping
- KeyedResiliencePipelines
- OtpOptions
- DeviceRegistryReconciliationService
- Cross-Module Reference Violation
- system_text_json_serialization
- RowResult
- ApplicationUserId
- AuditableEntity
- Unreachable
- IIntegrationEventOutbox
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
- Response
- IEnumerable
- KeycloakOptions
- StockMovement
- IReceiveEndpointConfigurator
- Request
- IOptions
- PaginationRequest
- EntityTypeBuilder
- BoundedCaptureStream
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- AlertRecipientsReconciliationJob.FetchPageAsync
- Dictionary
- DatabaseSeederOrchestrator
- Products/v1/Update/Request.cs
- Setup.AddNotificationsSignalR
- NotifyRoleOnCriticalAlertRaisedHandler
- Setup.AddAuthInfrastructure
- ProductExportJobRunner
- Result
- StoreAccessReconciliationJob
- ProductId
- Response
- ProductImportJob
- NotificationsTelemetry
- Newness
- Endpoint.EndpointsByScope
- RequestResponseBodyLoggingMiddleware
- Common.InterModuleRequests.Contracts
- Response
- IOtpService
- StoreId
- Common.Domain
- CaptchaOptions
- AuthorizationOperationFilter.Apply
- Setup.AddCustomSwagger
- system_reflection
- GrantedPermissionReader
- Response
- ObservabilityOptions
- Setup.AddCustomSwagger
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
- ProjectionUpsertExtensions.IsPrimaryKeyOf
- IAM.Application.Captcha.Services
- Setup.SignalR.cs
- IApplicationBuilder
- InterModuleRequestOptions
- JsonSerializerOptions
- SecretProtectionOptionsValidator
- WarehouseConnectionId
- ProductsOptions
- NetGsmSmsGateway
- ProcessedMessage
- IAuditableEntity
- Endpoint.EndpointsByScope
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- OpenApiOptions
- Request
- Seeder
- StockReservationId
- SmsOtpDispatchOutcome
- FixedWindow
- CustomValidator
- StockReservation
- CancellationToken
- Endpoint.GetStockLevelSafelyAsync
- Request
- Notifications.Application/IAssemblyReference.cs
- ProductSummary
- Response
- PaginationCursor
- Endpoint.PageMovementsAsync
- RateLimitingMiddleware.WriteTooManyRequestsToResponse
- Response
- RequestBody
- FlagsEnumDocumentFilter.CombinedValue
- OutboxOptions.cs
- StringExtensions
- RabbitMqOptions
- Endpoint.DownloadExportAsync
- BackgroundJobsTelemetry
- ReadOnlySpan
- ReleaseReconcileOutcome
- SendPhoneOtpRequestHandler.HandleAsync
- StockBulkAdjustJobRunner.SaveBatchAsync
- JobStatus
- IssueVerificationTokenRequestHandler
- Response
- FeatureFlags
- Response
- Response
- ServiceAccountTokenCache
- Attribute
- Uri
- ApiKeyClients.ApiKeyId
- KeyedResiliencePipelines
- GetUsersInRolePageRequestHandler
- Setup
- KeycloakScopes
- ReCaptchaService
- WarehouseAddressRefusedException
- SheetRow
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- BulkImportOptions
- Request
- ReserveSeries/Request.cs
- CorsOptions
- AuditLogOptions
- VerifyPhoneOtpResponse
- Response
- Endpoint.MapEndpoint
- IResxLocalizer
- Request
- Request
- Response
- ProductTemplateId
- Endpoint.MapEndpoint
- InventoryOptions
- Refusals.Note
- ChangeLowStockThreshold/Request.cs
- SecretProtector
- SendForEmail/Request.cs
- Endpoint.ListSessions
- FullTextSearchOptions
- ProjectionUpsertOutcome
- RecurringJobDue.Read
- Approve/Request.cs
- ProvisionUserRequestHandler
- Endpoint.MapEndpoint
- RequestBody
- KeyedRow
- Error
- Request
- Response
- DevicesOptions
- ApiKeyExchangeStatus
- FirebasePushGateway
- Response
- PathConditions
- RowParser.Parse
- Request
- IAM.Domain
- StronglyTypedIdBinder.cs
- SmsCategory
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
- SecurityHeadersOptions.cs
- ReverseProxyOptions
- Request
- ApiKeyFormat
- DeviceSessionConstants.cs
- StockReservations/Constants.cs
- Common.Infrastructure.Extensions
- Request
- Request
- WorkbookReader.ReadRows
- Setup
- Request
- MigrationGuard.EnsureNoMigrationsPending
- RowOutcome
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
- `Gotchas` --references--> `FullTextSearchOptions`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Application/Options/FullTextSearchOptions.cs
- `Troubleshooting` --references--> `SecretProtectionOptions`  [INFERRED]
  docs/getting-started.md → src/Common/Common.Application/Options/SecretProtectionOptions.cs
- `Full-Text Search` --references--> `ApplySearchLanguageInterceptor`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Infrastructure/Persistence/Auditing/ApplySearchLanguageInterceptor.cs
- `Your first requests` --references--> `ProductCreatedIntegrationEvent`  [INFERRED]
  docs/getting-started.md → src/Common/Common.IntegrationEvents/Products.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Local Infrastructure Stack** — docker_compose_postgres, docker_compose_rabbitmq, docker_compose_redis, docker_compose_aspire_dashboard [EXTRACTED 1.00]

## Communities (317 total, 79 thin omitted)

### Community 0 - "IReadOnlyList"
Cohesion: 0.06
Nodes (17): GrantedPermission, JsonbListExtensions, Options, AuditInput, EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint (+9 more)

### Community 1 - "system_diagnostics"
Cohesion: 0.05
Nodes (9): IAM.Infrastructure.Auth.ApiKeys, BackgroundJobs.Telemetry, Products.Endpoints.Products.v1.Import, BackgroundJobs, IAM.Infrastructure.Auth, Inventory.Endpoints.StockLevels.v1.BulkAdjust, AccessTokenReader, LoginMethods (+1 more)

### Community 2 - "Inventory.Domain.WarehouseConnections"
Cohesion: 0.06
Nodes (19): Inventory.Application.WarehouseConnections, Inventory.Domain.WarehouseConnections.Errors, Inventory.Endpoints.StockReservations.v1.WebhookCallback, Inventory.Infrastructure.Gateway, Inventory.Domain.StockReservations, Inventory.Domain.StockReservations.Errors, Inventory.Domain.WarehouseConnections, Common.Infrastructure.Security (+11 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.07
Nodes (23): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, MethodResolver, MethodBody, ScheduledJobDiscovery, CardWriter (+15 more)

### Community 5 - "OutboxMessage"
Cohesion: 0.05
Nodes (26): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+18 more)

### Community 6 - "JsonApiWarehouseGateway"
Cohesion: 0.15
Nodes (8): FormApiWarehouseGateway, HoldResult, JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 7 - "Response"
Cohesion: 0.29
Nodes (6): Endpoint, Response, Description, Name, Price, Quantity

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.05
Nodes (15): IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore, S3PrivateObjectStore (+7 more)

### Community 9 - "List"
Cohesion: 0.18
Nodes (11): TraceRun, Absorbing, Effects, Stack, Suppressed, Visits, PathRule, RuleSubject (+3 more)

### Community 10 - "Task"
Cohesion: 0.04
Nodes (8): IBackgroundJobs, OtpCacheEntry, FeatureFlagResultExtensions, IInboxStore, AsyncExtensions, BackgroundJobsService, StockCounterWriter, StockPushMarks

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.05
Nodes (47): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Products.Infrastructure.Persistence, Inventory.Application.StockReservations, Common.Application.Search, Products.Application.Exports, Products.Endpoints.Stores, Products.Infrastructure.Imports (+39 more)

### Community 12 - "Evaluator"
Cohesion: 0.10
Nodes (13): Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice, ChoiceValue (+5 more)

### Community 13 - "system_text"
Cohesion: 0.09
Nodes (6): Common.Endpoints.Webhooks, Products.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Caching, Common.InterModuleRequests.Products, SecretGenerator, ProductsSearchCacheExtensions

### Community 14 - "WarehouseSecretReprotectSweepService"
Cohesion: 0.22
Nodes (3): WarehouseSecretsReprotectRequestedIntegrationEvent, ReprotectWarehouseSecretsHandler, WarehouseSecretReprotectSweepService

### Community 15 - "TokenResponseRepresentation"
Cohesion: 0.17
Nodes (11): DecisionRepresentation, Result, PermissionRepresentation, ResourceName, Scopes, TokenResponseRepresentation, AccessToken, ExpiresIn (+3 more)

### Community 16 - "AuditLogEntry"
Cohesion: 0.08
Nodes (19): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, IntegrationEventOutbox, HasPending (+11 more)

### Community 17 - "Endpoint.SearchAsync"
Cohesion: 0.34
Nodes (4): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, SearchProductsByTermRequestHandler

### Community 18 - "ValueTask"
Cohesion: 0.09
Nodes (7): Common.Application.EndpointFilters, ProblemResponse, ResultToCreatedResponseTransformer, ResultToResponseTransformer, ResultToResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter

### Community 20 - "ApiKeyResponse"
Cohesion: 0.10
Nodes (16): ApiKeyResponse, ActsForUserId, CreatedAt, CreatedBy, ExpiresAt, Id, LastUsedAt, Mode (+8 more)

### Community 21 - "BoundedRequestCaptureStream"
Cohesion: 0.13
Nodes (6): BoundedRequestCaptureStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.05
Nodes (47): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+39 more)

### Community 24 - "StockLevel"
Cohesion: 0.10
Nodes (18): V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent, V1StockLowThresholdRecoveredDomainEvent, V1StockQuantityChangedDomainEvent, MovementTypeSnapshot, Adjusted, Received (+10 more)

### Community 25 - "IServiceProvider"
Cohesion: 0.05
Nodes (14): IRecurringBackgroundJobs, ResultToAcceptedResponseTransformer, AuditLogRetentionJobRegistrar, RecurringBackgroundJobsService, RecurringJobDueGauge, StockJobRequeueJobRegistrar, StockJobsHousekeepingRegistrar, StockReleaseReconcileSweepJobRegistrar (+6 more)

### Community 26 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 27 - "Baseline"
Cohesion: 0.06
Nodes (26): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, CsvWriter, AuditResult, AuditRun, EntryPointAudit (+18 more)

### Community 28 - "IKeycloakAdminClient"
Cohesion: 0.05
Nodes (27): UserSignedInIntegrationEvent, IInterModuleRequest, IInterModuleRequestClient, DeprovisionUserRequest, DeprovisionUserResponse, BindDeviceSessionRequest, BindDeviceSessionResponse, DeactivateDeviceSessionsRequest (+19 more)

### Community 29 - "ProductSummariesReconciliationJob"
Cohesion: 0.16
Nodes (7): GetProductsPageRequest, GetProductsPageResponse, ProductPageItem, ProductSummariesReconciliationCursor, ProductSummariesReconciliationJob, ProductSummariesReconciliationJobRegistrar, GetProductsPageRequestHandler

### Community 30 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.05
Nodes (30): AuditLogDto, RouteHandlerBuilderExtensions, RouteHandlerBuilderExtensions, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+22 more)

### Community 31 - "Setup.MapStockLevelsEndpoints"
Cohesion: 0.08
Nodes (18): Inventory.Endpoints.StockLevels.v1.DailyTotals, Setup, Endpoint, Endpoint, Response, CommittedReservations, CommittedUnits, Day (+10 more)

### Community 32 - "PaginationQueryableExtensions"
Cohesion: 0.16
Nodes (4): PaginationQueryableExtensions, CursorBound, Value, ParameterReplacer

### Community 33 - "RouteHandlerBuilderExtensions.TransformResultTo"
Cohesion: 0.06
Nodes (33): LogRedactionExtensions, LogRedactionMetadata, ApiKeySecretResponse, Id, Key, Endpoint, Endpoint, Endpoint (+25 more)

### Community 34 - "AuditableEntityResponse"
Cohesion: 0.03
Nodes (58): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, StoreStatus, Active (+50 more)

### Community 35 - "IDbContext"
Cohesion: 0.12
Nodes (11): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, INotificationsDbContext (+3 more)

### Community 36 - "BackgroundJobsModule.AddServices"
Cohesion: 0.06
Nodes (25): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, DatabaseOptions, ConnectionString (+17 more)

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.10
Nodes (19): ErrorRepresentation, Error, ErrorDescription, ErrorMessage, Field, GroupRepresentation, Id, RoleRepresentation (+11 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.03
Nodes (43): Common.Infrastructure.Persistence.Inbox, Inventory.Domain.WebhookDeliveries, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence.Seeding, Inventory.Infrastructure.IntegrationEventHandlers, Inventory.Infrastructure.InterModuleRequestHandlers, Common.Domain.StronglyTypedIds, Products.Endpoints.Stores.v1.Apply (+35 more)

### Community 39 - "OutboxProcessor"
Cohesion: 0.19
Nodes (5): OutboxProcessor, PublishOutcome, Failed, Published, Skipped

### Community 40 - "SmsOptions"
Cohesion: 0.10
Nodes (20): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+12 more)

### Community 41 - "StockBulkAdjustJobRunner"
Cohesion: 0.24
Nodes (3): StockBulkAdjustJobId, StockBulkAdjustJobRunner, Slice

### Community 42 - "TraceScope"
Cohesion: 0.10
Nodes (8): EffectLog, Subject, PlatformWalk, StateWrites, Subjects, Tracer, TraceScope, TraceStep

### Community 43 - "DefaultIdType"
Cohesion: 0.05
Nodes (13): IWarehouseGateway, IWarehouseGatewayFactory, WarehouseStockQuantity, Endpoint, DummyWarehouseGateway, HoldEnvelope, WarehouseHttpGateway, StockPushLease (+5 more)

### Community 44 - "SendEmailOtpRequestHandler.HandleAsync"
Cohesion: 0.16
Nodes (8): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled, SendEmailOtpRequest, SendEmailOtpResponse, SendEmailOtpRequestHandler

### Community 45 - "OutboxOptions"
Cohesion: 0.06
Nodes (24): OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes, MaxBackoffSeconds (+16 more)

### Community 46 - "NotificationPayload"
Cohesion: 0.13
Nodes (10): SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, INotificationDispatcher, INotificationsClient, NotificationPayload, NotificationGroupName (+2 more)

### Community 48 - "BrevoEmailGateway"
Cohesion: 0.06
Nodes (33): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+25 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.11
Nodes (9): ErrorKeys, HandlerEntry, Implementation, ProgramIndex, AllHandlers, Bodies, Errors, HubMethods (+1 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "CurrentUser"
Cohesion: 0.18
Nodes (11): IBackgroundUserContext, UserId, BackgroundUserContext, UserId, CurrentUser, BackgroundUserIdAsString, IsAuthenticated, Principal (+3 more)

### Community 52 - "IamModule.MapEndpoints"
Cohesion: 0.08
Nodes (15): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Response (+7 more)

### Community 53 - "ProductJobsHousekeeping"
Cohesion: 0.17
Nodes (10): JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, StockBulkAdjustJobHousekeeping, StockJobsHousekeeping, ProductExportJobHousekeeping (+2 more)

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.27
Nodes (5): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration

### Community 55 - "OtpOptions"
Cohesion: 0.14
Nodes (12): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+4 more)

### Community 56 - "DeviceRegistryReconciliationService"
Cohesion: 0.25
Nodes (5): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler, DeviceRegistryReconciliationService

### Community 58 - "system_text_json_serialization"
Cohesion: 0.06
Nodes (18): Common.Application.JsonConverters, NullListElementRefusal, PersonalDataRedaction, Constants, Request, Address, Description, Name (+10 more)

### Community 59 - "RowResult"
Cohesion: 0.17
Nodes (12): ProductImportRowError, BatchSummary, RowOutcome, Created, Rejected, Unchanged, Updated, RowResult (+4 more)

### Community 60 - "ApplicationUserId"
Cohesion: 0.03
Nodes (61): ApplicationUserId, IsEmpty, Value, Id, ApiKeyScope, CreatedKeycloakApiKey, IKeycloakApiKeyStore, KeycloakApiKey (+53 more)

### Community 61 - "AuditableEntity"
Cohesion: 0.07
Nodes (29): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version (+21 more)

### Community 62 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 63 - "IIntegrationEventOutbox"
Cohesion: 0.04
Nodes (39): Inventory.Application.StockReservations.DomainEventHandlers.v1, DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, IIntegrationEventOutbox, StoreAccessChangedIntegrationEvent, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers (+31 more)

### Community 64 - "PolicyEvaluation"
Cohesion: 0.09
Nodes (22): ReferenceGenerators.Authorization, AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name, Holders (+14 more)

### Community 65 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.05
Nodes (34): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+26 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.09
Nodes (13): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ProjectCompilation, LoadedProgram, WorkspaceLoader, EachItem (+5 more)

### Community 67 - "AuthorizationMatrixGenerator.Generate"
Cohesion: 0.09
Nodes (18): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord, RequestValidator (+10 more)

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.24
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "Result"
Cohesion: 0.14
Nodes (6): IResult, Error, Result, Error, IsFailure, Value

### Community 71 - "Common.Application.DTOs"
Cohesion: 0.08
Nodes (13): Products.Endpoints.Stores.v1.GetApplication, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Endpoints.Products.v1.My.Get, Products.Endpoints.ProductTemplates.v1.Search, Products.Endpoints.Products.v1.Search, Common.Application.DTOs, Products.Endpoints.Stores.v1.Get (+5 more)

### Community 72 - "EffectKind"
Cohesion: 0.07
Nodes (25): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, CandidateKind, GatewayLikeInterface, HttpClientUser, MakerOfListedObjects (+17 more)

### Community 73 - "SetAttributes/Request.cs"
Cohesion: 0.19
Nodes (11): Products.Endpoints.Products.v1.My.SetAttributes, Request, AttributeItem, Name, Value, Body, Id, RequestBody (+3 more)

### Community 76 - "Response"
Cohesion: 0.08
Nodes (21): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, ProductAttribute, Response, Attributes, AvailableQuantity, Description (+13 more)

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
Cohesion: 0.16
Nodes (5): ConcurrencyConfiguratorExtensions, InterModuleRequestHandlerDefinition, RequestType, RunStockBulkAdjustJobHandlerDefinition, RunProductImportJobHandlerDefinition

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "IOptions"
Cohesion: 0.04
Nodes (52): IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration, MemoryCacheSizeLimit (+44 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.02
Nodes (82): Products.Endpoints.Products.v1.ListImports, Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, IAM.Endpoints.ApiKeys.v1.List, PaginationRequest, After, IncludeTotal, PageNumber (+74 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.12
Nodes (11): AuditableEntityConfiguration, JobRowConfiguration, TrigramIndexExtensions, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StockReservationConfiguration, WarehouseConnectionConfiguration, ProductConfiguration (+3 more)

### Community 85 - "BoundedCaptureStream"
Cohesion: 0.15
Nodes (6): BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 86 - "ILogger"
Cohesion: 0.05
Nodes (14): ActorNames, EventDispatcher, AuditLogRetentionService, OutboxSaveHelper, GlobalExceptionHandlingMiddleware, LoginCompletion, KeycloakPermissionClient, RegistrationCompletion (+6 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.07
Nodes (23): ReferenceGenerators, AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry, RouteRef, ScopeEntry (+15 more)

### Community 89 - "AlertRecipientsReconciliationJob.FetchPageAsync"
Cohesion: 0.25
Nodes (5): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, AlertRecipientsCursor, AlertRecipientsReconciliationJob

### Community 90 - "Dictionary"
Cohesion: 0.14
Nodes (10): TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames, Methods (+2 more)

### Community 91 - "DatabaseSeederOrchestrator"
Cohesion: 0.16
Nodes (4): IDatabaseSeeder, Priority, DatabaseSeederOrchestrator, SeedingCompletionTracker

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 93 - "Setup.AddNotificationsSignalR"
Cohesion: 0.13
Nodes (5): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup, Setup, SubjectUserIdProvider

### Community 94 - "NotifyRoleOnCriticalAlertRaisedHandler"
Cohesion: 0.13
Nodes (9): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, CriticalAlertRaisedIntegrationEvent, NotifyRoleOnCriticalAlertRaisedHandler (+1 more)

### Community 96 - "ProductExportJobRunner"
Cohesion: 0.19
Nodes (6): ProductExportJobId, Request, Id, ProductExportJobRunner, ExportPageRequest, ExportRow

### Community 97 - "Result"
Cohesion: 0.05
Nodes (12): Result, Error, IsFailure, Success, SyncExtensions, ResultTelemetryExtensions, DbContextExtensions, DummyCaptchaService (+4 more)

### Community 98 - "StoreAccessReconciliationJob"
Cohesion: 0.10
Nodes (11): ProjectionReconciliationOptions, MaxPages, PageSize, ProjectionReconciliationJob, GetStoresPageRequest, GetStoresPageResponse, StorePageItem, StoreAccessReconciliationCursor (+3 more)

### Community 99 - "ProductId"
Cohesion: 0.04
Nodes (39): Products.Endpoints.Stores.v1.My.AddProduct, GetProductRequest, GetProductResponse, V1ProductDescriptionUpdatedDomainEvent, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, V1ProductPriceDecreasedDomainEvent, V1ProductPriceIncreasedDomainEvent (+31 more)

### Community 100 - "Response"
Cohesion: 0.05
Nodes (40): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email (+32 more)

### Community 101 - "ProductImportJob"
Cohesion: 0.04
Nodes (41): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+33 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.12
Nodes (6): RequireFeatureFilter, RouteHandlerBuilderExtensions, IamTelemetry, InventoryTelemetry, NotificationsTelemetry, ProductsTelemetry

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.18
Nodes (11): IAM.Endpoints.ApiKeys.v1.ListScopes, Response, Description, Endpoints, Mode, Name, Resource, ScopeEndpoint (+3 more)

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.05
Nodes (32): Notifications.Application.Otp, Common.Endpoints, IAM.Infrastructure.Keycloak.Representations, Common.Application.Caching, IAM.Endpoints.Otp, Notifications.Application.Persistence, Notifications.Infrastructure.Telemetry, Common.InterModuleRequests.IAM (+24 more)

### Community 107 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 108 - "IOtpService"
Cohesion: 0.16
Nodes (7): IOtpService, OtpVerificationOutcome, InvalidOtp, Success, TooManyAttempts, OtpServiceBase, RedisOtpService

### Community 109 - "StoreId"
Cohesion: 0.05
Nodes (27): V1ProductAddedToStoreDomainEvent, ProductSnapshot, V1ProductAddedToStoreDomainEventExtensions, V1ProductImagesRemovedWithProductDomainEvent, V1ProductRemovedFromStoreDomainEvent, ProductSnapshot, V1ProductRemovedFromStoreDomainEventExtensions, V1StoreAddressUpdatedDomainEvent (+19 more)

### Community 110 - "Common.Domain"
Cohesion: 0.09
Nodes (8): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1, Common.Domain

### Community 111 - "CaptchaOptions"
Cohesion: 0.14
Nodes (14): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+6 more)

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.29
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 114 - "system_reflection"
Cohesion: 0.08
Nodes (12): ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, ReferenceRun, ScannedMethod, SymbolKind, DomainEvent, IntegrationEvent (+4 more)

### Community 115 - "GrantedPermissionReader"
Cohesion: 0.13
Nodes (6): CacheKeys, For, IKeycloakPermissionClient, GrantedPermissionReader, GrantedPermissionSet, KeycloakPermissionAuthorizationHandler

### Community 116 - "Response"
Cohesion: 0.18
Nodes (9): Inventory.Endpoints.StockLevels.v1.Search, PageResponse, Response, Id, LowStockThreshold, ProductId, ProductName, QuantityOnHand (+1 more)

### Community 117 - "ObservabilityOptions"
Cohesion: 0.08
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

### Community 123 - "StockBulkAdjustJob"
Cohesion: 0.17
Nodes (12): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+4 more)

### Community 124 - "KeycloakPermissionRequirement"
Cohesion: 0.24
Nodes (3): KeycloakPermission, KeycloakPermissionRequirement, Permission

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.19
Nodes (10): Products.Endpoints.Stores.v1.Update, Request, Body, Id, RequestBody, Address, Description, Name (+2 more)

### Community 126 - "OptionsSource"
Cohesion: 0.06
Nodes (16): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+8 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "IReadOnlyList"
Cohesion: 0.10
Nodes (12): SecretSettingNames, SecretNames, EffectAudit, Observed, Calls, DomainEvents, ErrorKeys, IntegrationEvents (+4 more)

### Community 129 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.17
Nodes (3): ProblemDetailsServiceExtensions, ApiKeyBearer, JwtBearerConfigureOptions

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.07
Nodes (17): Setup, Setup, Setup, Setup, Setup, Setup, Setup, Setup (+9 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.05
Nodes (29): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+21 more)

### Community 134 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "ResolveReadOnly/Request.cs"
Cohesion: 0.31
Nodes (6): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Request, Body, Id, RequestBodyValidator, RequestValidator

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 141 - "Type"
Cohesion: 0.06
Nodes (23): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant, ModuleCatalogGenerator (+15 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 145 - "IAM.Application.Captcha.Services"
Cohesion: 0.29
Nodes (4): IAM.Domain.Captcha, IAM.Infrastructure.Captcha.Services, IAM.Application.Captcha.Services, IAM.Infrastructure.Captcha

### Community 147 - "IApplicationBuilder"
Cohesion: 0.09
Nodes (11): LogRedaction, None, QueryString, RequestBody, ResponseBody, RequestBodyLimitMiddleware, Setup, SecurityHeadersMiddleware (+3 more)

### Community 148 - "InterModuleRequestOptions"
Cohesion: 0.17
Nodes (8): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestOptionsValidator, MassTransitInterModuleRequestClient

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "SecretProtectionOptionsValidator"
Cohesion: 0.24
Nodes (6): Getting started, Troubleshooting, SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator

### Community 151 - "WarehouseConnectionId"
Cohesion: 0.06
Nodes (29): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+21 more)

### Community 152 - "ProductsOptions"
Cohesion: 0.12
Nodes (15): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+7 more)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.06
Nodes (21): Setup, ISmsGateway, OtpTemplateConfiguration, DummySmsGateway, NetGsmSmsGateway, SendMessageBody, Msg, No (+13 more)

### Community 154 - "ProcessedMessage"
Cohesion: 0.19
Nodes (7): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, InboxStore, ModuleName, ProcessedMessageConfiguration

### Community 155 - "IAuditableEntity"
Cohesion: 0.15
Nodes (8): IAuditableEntity, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, ApplyAuditingInterceptor, ApplySearchLanguageInterceptor, Setup

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.25
Nodes (4): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyTokenExchanger

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "OpenApiOptions"
Cohesion: 0.20
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 160 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 161 - "Seeder"
Cohesion: 0.20
Nodes (4): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, Seeder

### Community 162 - "StockReservationId"
Cohesion: 0.05
Nodes (22): Inventory.Endpoints.StockReservations.v1.ReserveSeries, Inventory.Endpoints.StockReservations.v1.Reserve, StronglyTypedIdHelper, V1StockReservationReservedDomainEvent, StockReservationId, V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy (+14 more)

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "FixedWindow"
Cohesion: 0.27
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (79): AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, DatabaseOptionsValidator, HealthCheckOptionsValidator, JobHousekeepingOptionsValidator, ModulesOptions, EnabledModules (+71 more)

### Community 166 - "StockReservation"
Cohesion: 0.03
Nodes (56): V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent, ProviderStatusSnapshot, Active, Committed, Expired, Released (+48 more)

### Community 167 - "CancellationToken"
Cohesion: 0.03
Nodes (46): ICurrentUser, Id, IdAsString, Roles, SessionId, PaginationResponse, HasNext, HasPrevious (+38 more)

### Community 168 - "Endpoint.GetStockLevelSafelyAsync"
Cohesion: 0.18
Nodes (6): IInterModuleRequestHandler, InterModuleRequestHandler, GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler, PackageDimensionsResponse

### Community 169 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 171 - "ProductSummary"
Cohesion: 0.10
Nodes (14): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+6 more)

### Community 172 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, CreatedOn, Description, Id, Name, OwnerId

### Community 173 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

### Community 174 - "Endpoint.PageMovementsAsync"
Cohesion: 0.19
Nodes (8): CollectionExtensions, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, Endpoint, Request, Id

### Community 175 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.21
Nodes (3): ProblemDetailsExtensions, RetryAfterHeaderExtensions, RateLimitingMiddleware

### Community 176 - "Response"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Response, EmailVerificationToken, IsRegistered

### Community 177 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 179 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 180 - "StringExtensions"
Cohesion: 0.28
Nodes (3): Products.Infrastructure.Spreadsheets, StringExtensions, FormulaGuard

### Community 181 - "RabbitMqOptions"
Cohesion: 0.14
Nodes (13): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+5 more)

### Community 182 - "Endpoint.DownloadExportAsync"
Cohesion: 0.44
Nodes (4): Endpoint, FileDownload, FileReference, FileRow

### Community 185 - "ReleaseReconcileOutcome"
Cohesion: 0.25
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 186 - "SendPhoneOtpRequestHandler.HandleAsync"
Cohesion: 0.21
Nodes (7): ResxLocalizationOptions, DefaultCulture, SupportedCultures, ResxLocalizationOptionsValidator, SendPhoneOtpRequest, SendPhoneOtpResponse, SendPhoneOtpRequestHandler

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.32
Nodes (5): StockBulkAdjustRowError, BatchSummary, RowResult, Adjusted, SheetRow

### Community 188 - "JobStatus"
Cohesion: 0.33
Nodes (5): JobStatus, Failed, Queued, Running, Succeeded

### Community 189 - "IssueVerificationTokenRequestHandler"
Cohesion: 0.43
Nodes (3): IssueVerificationTokenRequest, IssueVerificationTokenResponse, IssueVerificationTokenRequestHandler

### Community 190 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 191 - "FeatureFlags"
Cohesion: 0.33
Nodes (5): FeatureFlags, Checkout, IAM, Notifications, Products

### Community 192 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 193 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 194 - "ServiceAccountTokenCache"
Cohesion: 0.20
Nodes (5): IServiceAccountTokenProvider, ServiceAccountTokenCache, AccessToken, ExpiresAt, ServiceAccountTokenProvider

### Community 195 - "Attribute"
Cohesion: 0.16
Nodes (8): Common.Domain.DataProtection, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute

### Community 196 - "Uri"
Cohesion: 0.18
Nodes (4): Products.Endpoints.Products.v1.AddImage, Response, Id, Url

### Community 199 - "GetUsersInRolePageRequestHandler"
Cohesion: 0.39
Nodes (3): GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.11
Nodes (8): NoCaptchaService, ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 205 - "SheetRow"
Cohesion: 0.20
Nodes (4): Slice, RowParser, SheetRow, WorkbookReader

### Community 210 - "BulkImportOptions"
Cohesion: 0.18
Nodes (7): BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, RequestBodyLimitMetadata, MaxBodyBytes

### Community 211 - "Request"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 212 - "ReserveSeries/Request.cs"
Cohesion: 0.43
Nodes (4): Request, Body, RequestBodyValidator, RequestValidator

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 214 - "AuditLogOptions"
Cohesion: 0.29
Nodes (6): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator

### Community 215 - "VerifyPhoneOtpResponse"
Cohesion: 0.23
Nodes (8): OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse, VerifyPhoneOtpResponseExtensions, VerifyPhoneOtpRequestHandler

### Community 216 - "Response"
Cohesion: 0.29
Nodes (6): Endpoint, Response, Description, Name, Price, Quantity

### Community 217 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.Create, Endpoint, Response, Id

### Community 218 - "IResxLocalizer"
Cohesion: 0.03
Nodes (51): Inventory.Endpoints.WarehouseConnections.v1.My.Search, RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, CommonValidations, Request, CaptchaToken, PhoneNumber (+43 more)

### Community 219 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 220 - "Request"
Cohesion: 0.40
Nodes (5): Request, Body, Id, RequestBody, ProviderReference

### Community 221 - "Response"
Cohesion: 0.17
Nodes (10): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Endpoint, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent (+2 more)

### Community 222 - "ProductTemplateId"
Cohesion: 0.09
Nodes (18): Products.Endpoints.ProductTemplates.v1.Create, ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId (+10 more)

### Community 223 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.AddProduct, Endpoint, Response, Id

### Community 224 - "InventoryOptions"
Cohesion: 0.05
Nodes (36): InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays, MaxOccurrencesPerSeries (+28 more)

### Community 226 - "ChangeLowStockThreshold/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "Endpoint.ListSessions"
Cohesion: 0.38
Nodes (4): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, GetDeviceSessionsRequestHandler

### Community 230 - "FullTextSearchOptions"
Cohesion: 0.05
Nodes (37): Project Instructions (CLAUDE.md), 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids (+29 more)

### Community 231 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 233 - "Approve/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "ProvisionUserRequestHandler"
Cohesion: 0.21
Nodes (9): ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected, ProvisionUserRequest, ProvisionUserResponse (+1 more)

### Community 235 - "Endpoint.MapEndpoint"
Cohesion: 0.40
Nodes (3): Products.Endpoints.Stores.v1.Create, Response, Id

### Community 236 - "RequestBody"
Cohesion: 0.04
Nodes (40): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator (+32 more)

### Community 237 - "KeyedRow"
Cohesion: 0.40
Nodes (4): KeyedRow, Item, Sort, Tie

### Community 238 - "Error"
Cohesion: 0.07
Nodes (27): Inventory.Domain.StockLevels.Errors, Error, Key, ParameterName, StatusCode, SubErrors, Value, CaptchaErrors (+19 more)

### Community 239 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 240 - "Response"
Cohesion: 0.09
Nodes (15): Setup, Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId, ProviderReference, ProviderStatus (+7 more)

### Community 241 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 242 - "ApiKeyExchangeStatus"
Cohesion: 0.40
Nodes (5): ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable

### Community 244 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 245 - "PathConditions"
Cohesion: 0.20
Nodes (3): ConditionText, PathCondition, PathConditions

### Community 247 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 250 - "SmsCategory"
Cohesion: 0.40
Nodes (4): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional

### Community 252 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 260 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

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
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 269 - "Response"
Cohesion: 0.11
Nodes (16): Endpoint, Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated (+8 more)

### Community 270 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 271 - "Endpoint.MapEndpoint"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, Response, IsRegistered

### Community 273 - "SecurityHeadersOptions.cs"
Cohesion: 0.50
Nodes (3): SecurityHeadersOptions, Headers, SecurityHeadersOptionsValidator

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 281 - "Common.Infrastructure.Extensions"
Cohesion: 0.03
Nodes (32): Common.Infrastructure.Modules, Common.InterModuleRequests, Inventory.Endpoints, Common.Endpoints.Versioning, Host, Common.Infrastructure.RateLimiting, Products.Infrastructure.RateLimiting, Inventory.Endpoints.StockLevels (+24 more)

### Community 285 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 286 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 295 - "Setup"
Cohesion: 0.07
Nodes (9): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, Setup, Setup, Setup, Setup (+1 more)

### Community 296 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 297 - "MigrationGuard.EnsureNoMigrationsPending"
Cohesion: 0.39
Nodes (3): AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard

### Community 298 - "RowOutcome"
Cohesion: 0.67
Nodes (3): RowOutcome, Adjusted, Rejected

### Community 299 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, ExpiresAt, Name, Scopes, RequestValidator

### Community 302 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 304 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 316 - "Common.Application.Options"
Cohesion: 0.04
Nodes (39): Notifications.Application.Sms, Notifications.Infrastructure.Devices, Common.Application.Persistence.Inbox, Notifications.Application.Push, Notifications.Infrastructure.Email, Inventory.Application.Persistence, Inventory.Application.IntegrationEventHandlers, Notifications.Infrastructure.Alerts (+31 more)

### Community 317 - "WarehouseAddressPolicy"
Cohesion: 0.17
Nodes (10): Connect a store to a warehouse system, Queued work: accept, queue, poll, Your first requests, WarehouseAddressPolicy, Request, ApiCredential, BaseUrl, Provider (+2 more)

### Community 323 - "fluentvalidation"
Cohesion: 0.04
Nodes (41): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Inventory.Endpoints.StockReservations.v1.Commit, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Inventory.Endpoints.StockLevels.v1.Receive, Inventory.Endpoints.StockReservations.v1.My.Search (+33 more)

## Knowledge Gaps
- **1402 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1397 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2103 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **79 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `system_diagnostics`, `Inventory.Domain.WarehouseConnections`, `Common.Domain.ResultMonad`, `system_text`, `S3ObjectStoreCore.cs`, `ResiliencyOptions`, `microsoft_entityframeworkcore`, `IamModule.MapEndpoints`, `ValidationContextExtensions.IsProduction`, `Common.InterModuleRequests.Contracts`, `CaptchaOptions`, `IReadOnlyList`, `PushOptions`, `Host.Swagger`, `IAM.Application.Captcha.Services`, `Setup.SignalR.cs`, `InterModuleRequestOptions`, `OpenApiOptions`, `FixedWindow`, `CustomValidator`, `OutboxOptions.cs`, `RabbitMqOptions`, `Attribute`, `CorsOptions`, `AuditLogOptions`, `IResxLocalizer`, `DevicesOptions`, `SecurityHeadersOptions.cs`, `ReverseProxyOptions`, `Common.Infrastructure.Extensions`, `Setup`, `fluentvalidation`?**
  _High betweenness centrality (0.050) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1402 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IReadOnlyList` be split into smaller, more focused modules?**
  _Cohesion score 0.06412583182093164 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `JsonApiWarehouseGateway`, `IPrivateObjectStore`, `Task`, `Endpoint.SearchAsync`, `StockLevel`, `IKeycloakAdminClient`, `IDbContext`, `StockBulkAdjustJobRunner`, `DefaultIdType`, `SendEmailOtpRequestHandler.HandleAsync`, `BrevoEmailGateway`, `ApplicationUserId`, `IIntegrationEventOutbox`, `Persistence conventions`, `Result`, `Response`, `ProductId`, `StoreId`, `WarehouseConnectionId`, `NetGsmSmsGateway`, `SmsOtpDispatchOutcome`, `StockReservation`, `CancellationToken`, `Endpoint.GetStockLevelSafelyAsync`, `Endpoint.PageMovementsAsync`, `Endpoint.DownloadExportAsync`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `ReCaptchaService`, `SheetRow`, `VerifyPhoneOtpResponse`, `ProductTemplateId`, `Refusals.Note`, `Error`, `FirebasePushGateway`, `RowParser.Parse`?**
  _High betweenness centrality (0.049) - this node is a cross-community bridge._
- **Should `system_diagnostics` be split into smaller, more focused modules?**
  _Cohesion score 0.052597402597402594 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUserId` connect `ApplicationUserId` to `IPrivateObjectStore`, `AuditLogEntry`, `ApiKeyResponse`, `DeviceRegistration`, `IKeycloakAdminClient`, `RouteHandlerBuilderExtensions.RequireScope`, `AuditableEntityResponse`, `microsoft_entityframeworkcore`, `NotificationPayload`, `CurrentUser`, `DeviceRegistryReconciliationService`, `system_text_json_serialization`, `AuditableEntity`, `IIntegrationEventOutbox`, `StockMovement`, `IOptions`, `PaginationRequest`, `EntityTypeBuilder`, `ILogger`, `AlertRecipientsReconciliationJob.FetchPageAsync`, `ProductExportJobRunner`, `Result`, `StoreAccessReconciliationJob`, `Response`, `ProductImportJob`, `StoreId`, `GrantedPermissionReader`, `JsonSerializerOptions`, `IAuditableEntity`, `Seeder`, `CancellationToken`, `ProductSummary`, `Response`, `Endpoint.PageMovementsAsync`, `GetUsersInRolePageRequestHandler`, `Endpoint.ListSessions`, `ProvisionUserRequestHandler`?**
  _High betweenness centrality (0.039) - this node is a cross-community bridge._
- **Should `Inventory.Domain.WarehouseConnections` be split into smaller, more focused modules?**
  _Cohesion score 0.05628415300546448 - nodes in this community are weakly interconnected._