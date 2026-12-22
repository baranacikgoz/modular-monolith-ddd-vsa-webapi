# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-22)

## Corpus Check
- 998 files · ~206,127 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7807 nodes · 23738 edges · 365 communities (277 shown, 88 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 1923 edges (avg confidence: 0.82)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `4a0ef466`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockMovement
- Host.Infrastructure
- system_net
- IReadOnlyList
- OutboxMessage
- IReadOnlyCollection
- PaginationRequest
- ProductImportJobEnqueuer.EnqueueAsync
- InterModuleRequestHandlerDefinition
- Task
- Common.Domain.ResultMonad
- Evaluator
- IOtpService
- Imports/WorkbookReader.cs
- CreateStoreRateLimitingPolicy
- AuditLogEntry
- IDbContext
- ValueTask
- Common.Domain.StronglyTypedIds
- DomainEvent
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- StockLevel
- AlertRecipientsReconciliationJob
- ResiliencyOptions
- Baseline
- IInterModuleRequestClient
- Store.RemoveProduct
- RouteGroupBuilder
- RouteHandlerBuilderExtensions.RequireScope
- PaginationQueryableExtensions
- RouteGroupBuilder
- Response
- ProjectionUpsertOutcome
- BackgroundJobsModule
- AdminRepresentations.cs
- Common.IntegrationEvents
- Task
- SmsOptions
- Endpoint.SearchAsync
- TraceScope
- DefaultIdType
- SolutionReflection
- OutboxOptions
- NotifyRoleOnCriticalAlertRaisedHandler
- Outbox Misuse Check
- BrevoEmailGateway
- ProgramIndex
- host
- ProductsDbContext
- IamModule.MapEndpoints
- VerifyPhoneOtpResponse
- KeyedResiliencePipelines
- EmailOptions
- GetActiveSessionIdsRequest
- Cross-Module Reference Violation
- PersonalDataRedaction
- PolicyEvaluation
- ApiKeyResponse
- JsonApiWarehouseGateway
- ProductImportJobRunner
- IIntegrationEventOutbox.Collect
- RolePolicyKind.Passing
- ValidationContextExtensions.IsProduction
- BehaviorTracer.Analysis
- RealmAuthorization
- Persistence conventions
- SecretProtector
- Observed
- Setup.MapProductTemplatesEndpoints
- INamedTypeSymbol
- Request
- AsNoTracking Coverage Check
- UserRepresentation
- Response
- IEnumerable
- KeycloakOptions
- KeyedResiliencePipelines
- TimeProvider
- Request
- DefaultIdType
- PaginationRequestValidator
- EntityTypeBuilder
- CachingOptions.cs
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- IReadOnlyList
- Dictionary
- FixedWindow
- Products/v1/Update/Request.cs
- Setup.AddCustomSwagger
- Product
- Setup.AddAuthInfrastructure
- Response
- AuditableEntity
- ProductsOptions
- ProductImage
- Response
- JobRow
- NotificationsTelemetry
- Newness
- Endpoint.EndpointsByScope
- FullTextSearchOptions
- Common.InterModuleRequests.Contracts
- Response
- Endpoint.SendOtp
- StoreId
- Common.Domain
- CaptchaOptions
- AuthorizationOperationFilter.Apply
- Setup.AddCustomSwagger
- IlScanner
- GrantedPermissionReader
- ProductId
- HttpContextTargetingContextAccessor
- StockBulkAdjustJobId
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- HashSet
- KeycloakPermissionRequirement
- Stores/v1/Update/Request.cs
- OptionsSource
- BulkImportOptions
- Request
- ReferenceGenerators.Authorization
- docker-compose.yml (Base Stack)
- IServiceCollection
- ObjectStorageOptions
- NonEffectList
- PushOptions
- Seeder
- HttpContext
- services
- mm.postgres
- Host.Swagger
- Type
- mm.rabbitmq
- Program.cs
- Request
- EntryPoints.Of
- ScenarioAudit.Audits
- IApplicationBuilder
- InterModuleRequestOptions
- JsonSerializerOptions
- WarehouseConnectionResponse
- ProcessedMessage
- AuthorizationMatrixGenerator.Generate
- NetGsmSmsGateway
- WebhookDelivery
- Request
- AuditRun.Run
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- RequestLoggingOptions
- Request
- ProductImportJob
- V1WarehouseConnectionCreatedDomainEvent
- RequestBody
- Request
- CustomValidator
- StockReservationId
- CancellationToken
- IDecisionStrategy
- Request
- Notifications.Application/IAssemblyReference.cs
- InventoryDbContext
- Request
- SendRequestBody
- ApplicationUserId
- Endpoint.DownloadExportAsync
- Request
- RequestBody
- FlagsEnumDocumentFilter.CombinedValue
- OutboxOptions.cs
- WorkbookReader.ReadRows
- RabbitMqOptions
- OtpOptions
- DatabaseOptions.cs
- Response
- ModulesOptions.cs
- Request
- StockBulkAdjustJobRunner.SaveBatchAsync
- JobStatus
- Response
- Response
- FeatureFlags
- Response
- Request
- StronglyTypedIdHelper.TryDeserialize
- Attribute
- Setup.GuardOutboundAddresses
- StockBulkAdjustJobRunner.ReadSlice
- Endpoint.ListSessions
- RecurringJobDue.Read
- Setup
- KeycloakScopes
- ReCaptchaService
- OutboundAddressRefusedException
- ProductImportJobRunner
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- StockBulkAdjustJob
- Request
- EntryPointAudit.Of
- CorsOptions
- IAM.Domain
- AuditableEntityResponse
- AuditLogRetentionService
- Unreachable
- IResxLocalizer
- RecordFile
- Request
- Response
- ProductTemplateId
- ApiKeyTokenExchanger
- InventoryOptions
- system_diagnostics
- Request
- SecretProtector
- SendForEmail/Request.cs
- Endpoint.SendOtp
- ReservationStatus
- Request
- ResultTelemetryExtensions.StartActivityForCaller
- ListImports/Request.cs
- RouteHandlerBuilderExtensions.RequireScope
- Request
- Response
- Error
- Request
- Response
- ListBulkAdjustments/Request.cs
- List/Request.cs
- FirebasePushGateway
- Response
- PathConditions
- SourceComments.Render
- Request
- WarehouseConnections/v1/My/Search/Request.cs
- StronglyTypedIdBinder.cs
- Card
- BackgroundJobsModule.AddServices
- Request
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- IModule
- Request
- Response
- Request
- Inventory.Application/IAssemblyReference.cs
- Products/v1/My/Update/Request.cs
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- Response
- Request
- Request
- ICoalescableIntegrationEvent
- RequestBody
- ReverseProxyOptions
- Request
- List
- BackgroundJobsOptions
- Request
- Request
- ProductExportJobId
- ReferenceGenerators.Authorization
- Request
- ProductImportJobId
- AlertRecipient
- Response
- LogRedaction
- Request
- Request
- system_text_regularexpressions
- Inventory.Endpoints
- IAM.Endpoints
- Products.Endpoints
- Notifications.Infrastructure
- Request
- ReservationStatusTransitions
- DevicesOptions
- ProviderStatusSnapshot
- StatusSnapshot
- Request
- ProviderStatusResolution
- Request
- Request
- ProductsModule
- Response
- UtcDateTimeOffsetConverter
- HealthCheckOptions
- StockReservation.ResolveReadOnly
- Versioning/Setup.cs
- Host/Program.cs
- Refusals.Note
- JsonbListExtensions.HasJsonbList
- RowParser.Parse
- Request
- SmsCategory
- Common.Application.Options
- SecretProtectionOptionsValidator
- RowOutcome
- MovementTypeSnapshot
- RouteParameters
- Response
- fluentvalidation
- Request
- Request
- Request
- Common.Infrastructure.Extensions
- Request
- Request
- Request
- Request
- Request
- StockLevelErrors.cs
- V1StockReservationProviderStatusMirroredDomainEventExtensions.ToMirroredSnapshot
- IResult
- Response
- KeycloakPaths
- Request
- Request
- Request
- RowOutcome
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
2. `Common.Application.Options` - 217 edges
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

## Communities (365 total, 88 thin omitted)

### Community 0 - "StockMovement"
Cohesion: 0.07
Nodes (27): V1StockQuantityChangedDomainEventExtensions, StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId (+19 more)

### Community 2 - "system_net"
Cohesion: 0.04
Nodes (14): Common.Domain.Outbound, Inventory.Domain.WarehouseConnections.Errors, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Common.Infrastructure.Storage, IAM.Endpoints.ApiKeys, Notifications.Infrastructure.Hubs, Notifications.Application.Hubs (+6 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.05
Nodes (42): ConditionText, Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, ScheduledJobDiscovery, TraceRun, Absorbing (+34 more)

### Community 5 - "OutboxMessage"
Cohesion: 0.07
Nodes (19): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+11 more)

### Community 6 - "IReadOnlyCollection"
Cohesion: 0.05
Nodes (21): IWarehouseGateway, IWarehouseGatewayFactory, WarehouseOutcomeUnknownException, WarehouseStockQuantity, Endpoint, Request, Id, Response (+13 more)

### Community 7 - "PaginationRequest"
Cohesion: 0.09
Nodes (21): PaginationRequest, After, IncludeTotal, PageNumber, PageSize, ShouldIncludeTotal, Skip, Take (+13 more)

### Community 8 - "ProductImportJobEnqueuer.EnqueueAsync"
Cohesion: 0.07
Nodes (16): IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore, S3PrivateObjectStore, S3PublicObjectStore (+8 more)

### Community 10 - "Task"
Cohesion: 0.03
Nodes (14): IBackgroundJobs, FeatureFlagResultExtensions, Result, Result, Error, IsFailure, Value, Error (+6 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (44): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Application.WarehouseConnections, Products.Infrastructure.Persistence, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Common.Application.Search, Inventory.Infrastructure.InterModuleRequestHandlers (+36 more)

### Community 12 - "Evaluator"
Cohesion: 0.10
Nodes (12): Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice, ChoiceValue (+4 more)

### Community 13 - "IOtpService"
Cohesion: 0.13
Nodes (6): NamespacedConnectionMultiplexer, Setup, IOtpService, OtpCodeGenerator, OtpServiceBase, RedisOtpService

### Community 15 - "CreateStoreRateLimitingPolicy"
Cohesion: 0.11
Nodes (9): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RetryAfterHeaderExtensions, RateLimitingMiddleware, Policies, CreateStoreRateLimitingPolicy, OnRejected, StoreApplicationRateLimitingPolicy (+1 more)

### Community 16 - "AuditLogEntry"
Cohesion: 0.17
Nodes (7): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, AuditLogEntryConfiguration

### Community 17 - "IDbContext"
Cohesion: 0.10
Nodes (9): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, StockReservationWrites (+1 more)

### Community 19 - "Common.Domain.StronglyTypedIds"
Cohesion: 0.03
Nodes (29): Common.Infrastructure.Persistence.Inbox, Products.Infrastructure.Persistence.Seeding, Products.Application.Exports, Common.Domain.StronglyTypedIds, Inventory.Domain.StockCounters, Common.Application.Persistence, Products.Endpoints.Products.v1.Import, Products.Application.Imports (+21 more)

### Community 20 - "DomainEvent"
Cohesion: 0.06
Nodes (25): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+17 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.05
Nodes (15): ImageSignature, HmacSignatureVerifier, RequestResponseBodyLoggingMiddleware, BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length (+7 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.06
Nodes (31): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+23 more)

### Community 24 - "StockLevel"
Cohesion: 0.08
Nodes (17): Inventory.Application.StockLevels.DomainEventHandlers.v1, V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers, StockLowThresholdRecoveredIntegrationEventPublishingHandler, V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent (+9 more)

### Community 25 - "AlertRecipientsReconciliationJob"
Cohesion: 0.08
Nodes (15): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, ProjectionReconciliationOptions, MaxPages (+7 more)

### Community 26 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 27 - "Baseline"
Cohesion: 0.13
Nodes (12): Baseline, Count, Document, Lines, Path, Section, TracerGaps, UnprovenEffects (+4 more)

### Community 28 - "IInterModuleRequestClient"
Cohesion: 0.07
Nodes (25): UserSignedInIntegrationEvent, IInterModuleRequestClient, BindDeviceSessionRequest, BindDeviceSessionResponse, DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse, VerifyEmailOtpRequest, VerifyEmailOtpResponse (+17 more)

### Community 29 - "Store.RemoveProduct"
Cohesion: 0.13
Nodes (10): V1ProductImagesRemovedWithProductDomainEventHandlers, ProductImageObjectsOrphanedIntegrationEventPublishingHandler, V1ProductAddedToStoreDomainEvent, ProductSnapshot, V1ProductAddedToStoreDomainEventExtensions, V1ProductImagesRemovedWithProductDomainEvent, V1ProductRemovedFromStoreDomainEvent, ProductSnapshot (+2 more)

### Community 30 - "RouteGroupBuilder"
Cohesion: 0.10
Nodes (10): Setup, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+2 more)

### Community 31 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.05
Nodes (29): RouteHandlerBuilderExtensions, ApiKeySecretResponse, Id, Key, Setup, Endpoint, Endpoint, Endpoint (+21 more)

### Community 32 - "PaginationQueryableExtensions"
Cohesion: 0.08
Nodes (11): PaginationCursor, Payload, TaggedValue, PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item (+3 more)

### Community 33 - "RouteGroupBuilder"
Cohesion: 0.10
Nodes (15): LogRedactionExtensions, LogRedactionMetadata, Endpoint, Setup, Endpoint, Endpoint, Endpoint, Endpoint (+7 more)

### Community 34 - "Response"
Cohesion: 0.06
Nodes (31): StoreStatus, Active, Inactive, PendingApproval, Suspended, Endpoint, Request, Status (+23 more)

### Community 35 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 36 - "BackgroundJobsModule"
Cohesion: 0.15
Nodes (7): ICoreModule, BackgroundJobsModule, ActivitySourceNames, MeterNames, Name, StartupPriority, HangfireCustomAuthorizationFilter

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.08
Nodes (23): CredentialRepresentation, Temporary, Type, Value, ErrorRepresentation, Error, ErrorDescription, ErrorMessage (+15 more)

### Community 38 - "Common.IntegrationEvents"
Cohesion: 0.05
Nodes (31): Inventory.Domain.WebhookDeliveries, Inventory.Endpoints.StockLevels.v1.Search, Inventory.Infrastructure.IntegrationEventHandlers, Common.Application.Persistence.Inbox, Inventory.Application.ProductSummaries, Inventory.Application.IntegrationEventHandlers, Notifications.Infrastructure.Alerts, Common.IntegrationEvents (+23 more)

### Community 39 - "Task"
Cohesion: 0.03
Nodes (18): OtpCacheEntry, IVariantFeatureManagerExtensions, IInboxStore, StatelessInboxStore, Instance, IKeycloakApiKeyStore, UpdateKeycloakApiKey, ApiKeyIdRequest (+10 more)

### Community 40 - "SmsOptions"
Cohesion: 0.10
Nodes (20): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+12 more)

### Community 41 - "Endpoint.SearchAsync"
Cohesion: 0.18
Nodes (9): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, Endpoint, Request, ProductName, PageResponse, ProductsCacheKeys (+1 more)

### Community 42 - "TraceScope"
Cohesion: 0.14
Nodes (5): Subject, Tracer, TraceScope, TraceStep, Condition

### Community 43 - "DefaultIdType"
Cohesion: 0.04
Nodes (43): IEvent, CreatedOn, Id, IntegrationEventConverter, IntegrationEvent, CreatedOn, Id, StockLowThresholdCrossedIntegrationEvent (+35 more)

### Community 44 - "SolutionReflection"
Cohesion: 0.13
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 45 - "OutboxOptions"
Cohesion: 0.05
Nodes (27): OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes, MaxBackoffSeconds (+19 more)

### Community 46 - "NotifyRoleOnCriticalAlertRaisedHandler"
Cohesion: 0.15
Nodes (7): CriticalAlertRaisedIntegrationEvent, INotificationsDbContext, AlertRecipients, DeviceRegistrations, NotifyRoleOnCriticalAlertRaisedHandler, DeviceRegistryReconcileJobRegistrar, DeviceRegistryReconciliationService

### Community 48 - "BrevoEmailGateway"
Cohesion: 0.09
Nodes (13): Setup, IEmailGateway, BrevoEmailGateway, SendErrorBody, Code, Message, SendResponseBody, MessageId (+5 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.08
Nodes (11): ErrorKeys, MethodResolver, HandlerEntry, Implementation, MethodBody, ProgramIndex, AllHandlers, Bodies (+3 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "ProductsDbContext"
Cohesion: 0.09
Nodes (16): EventDispatcher, IntegrationEventOutbox, HasPending, BaseDbContext, AuditLog, OutboxSaveHelper, NotificationsDbContext, AlertRecipients (+8 more)

### Community 52 - "IamModule.MapEndpoints"
Cohesion: 0.11
Nodes (10): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Response (+2 more)

### Community 53 - "VerifyPhoneOtpResponse"
Cohesion: 0.23
Nodes (8): OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse, VerifyPhoneOtpResponseExtensions, VerifyPhoneOtpRequestHandler

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.22
Nodes (5): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration

### Community 55 - "EmailOptions"
Cohesion: 0.09
Nodes (23): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+15 more)

### Community 56 - "GetActiveSessionIdsRequest"
Cohesion: 0.35
Nodes (4): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler

### Community 59 - "PolicyEvaluation"
Cohesion: 0.24
Nodes (4): Holders, PolicyEvaluation, Problems, Roles

### Community 60 - "ApiKeyResponse"
Cohesion: 0.08
Nodes (19): ApiKeyScope, CreatedKeycloakApiKey, KeycloakApiKey, KeycloakApiKeyPage, NewKeycloakApiKey, ApiKeyMode, Platform, User (+11 more)

### Community 61 - "JsonApiWarehouseGateway"
Cohesion: 0.13
Nodes (11): Connect a store to a warehouse system, Queued work: accept, queue, poll, Your first requests, FormApiWarehouseGateway, HoldResult, JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem (+3 more)

### Community 62 - "ProductImportJobRunner"
Cohesion: 0.12
Nodes (8): IBackgroundUserContext, UserId, BackgroundUserContext, UserId, ProductImportRequestedIntegrationEvent, ProductExportJobRunner, ProductImportJobRunner, Slice

### Community 63 - "IIntegrationEventOutbox.Collect"
Cohesion: 0.06
Nodes (24): Inventory.Application.StockReservations.DomainEventHandlers.v1, DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, V1StockReservationCommittedDomainEventHandlers, StockReservationCommittedIntegrationEventPublishingHandler, V1ProductCreatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler (+16 more)

### Community 64 - "RolePolicyKind.Passing"
Cohesion: 0.18
Nodes (10): AggregatePolicyKind, Type, ClientPolicyKind, Type, IPolicyKind, Type, RolePolicyKind, RoleEntryJson (+2 more)

### Community 65 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.12
Nodes (10): EmailOptionsValidator, InventoryOptionsValidator, KeycloakOptionsValidator, SignalROptions, RedisConnectionString, RequireRedisBackplaneInProduction, UseRedisBackplane, SignalROptionsValidator (+2 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.08
Nodes (14): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, NuGetFolder, ProjectCompilation, LoadedProgram, WorkspaceLoader (+6 more)

### Community 67 - "RealmAuthorization"
Cohesion: 0.23
Nodes (8): RealmAuthorization, DecisionStrategy, Policies, Resources, Roles, RealmPolicy, RealmResource, RealmRole

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 69 - "SecretProtector"
Cohesion: 0.14
Nodes (4): SecretGenerator, SecretProtector, Endpoint, Endpoint

### Community 70 - "Observed"
Cohesion: 0.15
Nodes (10): EffectAudit, Observed, Calls, DomainEvents, ErrorKeys, IntegrationEvents, Rows, ObservedRow (+2 more)

### Community 71 - "Setup.MapProductTemplatesEndpoints"
Cohesion: 0.14
Nodes (8): Endpoint, Endpoint, Endpoint, Endpoint, Response, Brand, Color, Model

### Community 72 - "INamedTypeSymbol"
Cohesion: 0.08
Nodes (13): CandidateKind, GatewayLikeInterface, MakerOfMarkedObjects, WayOutTypeUser, OutboundCandidate, Why, OutboundCandidates, OutboundScan (+5 more)

### Community 73 - "Request"
Cohesion: 0.20
Nodes (10): Request, AttributeItem, Name, Value, Body, Id, RequestBody, Attributes (+2 more)

### Community 75 - "UserRepresentation"
Cohesion: 0.13
Nodes (13): KeycloakUser, KeycloakUserPage, UserRepresentation, Attributes, CreatedTimestamp, Credentials, Email, EmailVerified (+5 more)

### Community 76 - "Response"
Cohesion: 0.08
Nodes (21): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, ProductAttribute, Response, Attributes, AvailableQuantity, Description (+13 more)

### Community 77 - "IEnumerable"
Cohesion: 0.09
Nodes (12): Cascade, Database, None, Tracker, Dependent, Cascades, Holder, PersistenceModel (+4 more)

### Community 78 - "KeycloakOptions"
Cohesion: 0.06
Nodes (34): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+26 more)

### Community 79 - "KeyedResiliencePipelines"
Cohesion: 0.17
Nodes (3): HttpClientKeyedExtensions, KeyedResiliencePipelines, WarehouseResiliencePipelines

### Community 80 - "TimeProvider"
Cohesion: 0.06
Nodes (23): JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, IInboxCleanupTarget, ModuleName, IPrivateObjectStore (+15 more)

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "DefaultIdType"
Cohesion: 0.04
Nodes (46): IIntegrationEventOutbox, IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration (+38 more)

### Community 83 - "PaginationRequestValidator"
Cohesion: 0.09
Nodes (16): Products.Endpoints.Stores.v1.My.AuditLog, PaginationRequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator (+8 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.13
Nodes (11): AuditableEntityConfiguration, JobRowConfiguration, TrigramIndexExtensions, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StoreAccessConfiguration, WarehouseConnectionConfiguration, ProductConfiguration (+3 more)

### Community 85 - "CachingOptions.cs"
Cohesion: 0.15
Nodes (13): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+5 more)

### Community 86 - "ILogger"
Cohesion: 0.04
Nodes (9): DatabaseSeederOrchestrator, SeedingCompletionTracker, GlobalExceptionHandlingMiddleware, LoginCompletion, StockBulkAdjustJobRunner, StockPushRunner, StockReservationExpirySweepService, StoreAccessReconciliationJobRegistrar (+1 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.07
Nodes (21): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator, Name (+13 more)

### Community 89 - "IReadOnlyList"
Cohesion: 0.10
Nodes (10): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, KeycloakUserSession, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, AlertRecipientsCursor (+2 more)

### Community 90 - "Dictionary"
Cohesion: 0.14
Nodes (10): TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames, Methods (+2 more)

### Community 91 - "FixedWindow"
Cohesion: 0.27
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 93 - "Setup.AddCustomSwagger"
Cohesion: 0.24
Nodes (4): FlagsEnumSchemaFilter, NullableReferenceSchemaFilter, ProblemDetailsSchemaFilter, StronglyTypedIdSchemaFilter

### Community 94 - "Product"
Cohesion: 0.09
Nodes (20): V1ProductNameUpdatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, V1ProductDescriptionUpdatedDomainEvent, V1ProductNameUpdatedDomainEvent, V1ProductPriceDecreasedDomainEvent, V1ProductPriceIncreasedDomainEvent, Product, Attributes (+12 more)

### Community 95 - "Setup.AddAuthInfrastructure"
Cohesion: 0.16
Nodes (3): JwtBearerConfigureOptions, KeycloakPermissionPolicyProvider, Setup

### Community 96 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 97 - "AuditableEntity"
Cohesion: 0.12
Nodes (15): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version (+7 more)

### Community 98 - "ProductsOptions"
Cohesion: 0.07
Nodes (26): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+18 more)

### Community 99 - "ProductImage"
Cohesion: 0.09
Nodes (18): V1ProductImageRemovedDomainEventHandlers, RemovedImageObjectOrphanedIntegrationEventPublishingHandler, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage, ContentType, ObjectKey, ProductId (+10 more)

### Community 100 - "Response"
Cohesion: 0.05
Nodes (39): IAM.Endpoints.Users.VersionNeutral.Me.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email, Enabled (+31 more)

### Community 101 - "JobRow"
Cohesion: 0.09
Nodes (13): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+5 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.05
Nodes (16): RequireFeatureFilter, RouteHandlerBuilderExtensions, OpenRedisConnection, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, INotificationDispatcher, INotificationsClient (+8 more)

### Community 103 - "Newness"
Cohesion: 0.16
Nodes (4): EffectLog, Newness, Asked, PlatformWalk

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.12
Nodes (12): IAM.Endpoints.ApiKeys.v1.ListScopes, Endpoint, Response, Description, Endpoints, Mode, Name, Resource (+4 more)

### Community 105 - "FullTextSearchOptions"
Cohesion: 0.05
Nodes (37): Project Instructions (CLAUDE.md), 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids (+29 more)

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.04
Nodes (41): Notifications.Application.Otp, IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Common.Endpoints, Common.InterModuleRequests, Products.Infrastructure.InterModuleRequestHandlers, IAM.Endpoints.Tokens.VersionNeutral.Create, IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, IAM.Endpoints.Users.VersionNeutral.SelfRegister (+33 more)

### Community 107 - "Response"
Cohesion: 0.33
Nodes (5): Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 108 - "Endpoint.SendOtp"
Cohesion: 0.17
Nodes (10): OtpDispatchErrors, SendPhoneOtpRequest, SendPhoneOtpResponse, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled, Endpoint (+2 more)

### Community 109 - "StoreId"
Cohesion: 0.05
Nodes (30): V1StoreAddressUpdatedDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreDescriptionUpdatedDomainEvent, V1StoreNameUpdatedDomainEvent, V2StoreAddressUpdatedDomainEvent, Store, Address, Description (+22 more)

### Community 110 - "Common.Domain"
Cohesion: 0.09
Nodes (8): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1, Common.Domain

### Community 111 - "CaptchaOptions"
Cohesion: 0.13
Nodes (14): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+6 more)

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.23
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "Setup.AddCustomSwagger"
Cohesion: 0.12
Nodes (10): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+2 more)

### Community 114 - "IlScanner"
Cohesion: 0.18
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 115 - "GrantedPermissionReader"
Cohesion: 0.18
Nodes (4): IKeycloakPermissionClient, GrantedPermissionReader, GrantedPermissionSet, KeycloakPermissionAuthorizationHandler

### Community 116 - "ProductId"
Cohesion: 0.10
Nodes (12): GetProductRequest, GetProductResponse, V1ProductCreatedDomainEvent, V1ProductQuantityDecreasedDomainEvent, V1ProductQuantityIncreasedDomainEvent, V1ProductSkuAssignedDomainEvent, ProductId, Response (+4 more)

### Community 117 - "HttpContextTargetingContextAccessor"
Cohesion: 0.13
Nodes (4): ApiKeyClients, IdAsString, HttpContextTargetingContextAccessor, CallerLogEnricher

### Community 118 - "StockBulkAdjustJobId"
Cohesion: 0.22
Nodes (4): StockBulkAdjustRequestedIntegrationEvent, StockBulkAdjustJobId, Request, Id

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

### Community 123 - "HashSet"
Cohesion: 0.26
Nodes (5): PathRule, RuleSubject, ChildPrefix, Each, ValidatorRules

### Community 124 - "KeycloakPermissionRequirement"
Cohesion: 0.24
Nodes (3): KeycloakPermission, KeycloakPermissionRequirement, Permission

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.20
Nodes (9): Request, Body, Id, RequestBody, Address, Description, Name, RequestBodyValidator (+1 more)

### Community 126 - "OptionsSource"
Cohesion: 0.06
Nodes (16): GeneratedReference, ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks (+8 more)

### Community 127 - "BulkImportOptions"
Cohesion: 0.16
Nodes (7): RouteHandlerBuilderExtensions, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, Endpoint

### Community 128 - "Request"
Cohesion: 0.17
Nodes (12): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken (+4 more)

### Community 129 - "ReferenceGenerators.Authorization"
Cohesion: 0.36
Nodes (3): ApiOperation, Route, ApiOperations

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.04
Nodes (33): RequestTraceId, ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink (+25 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.05
Nodes (29): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+21 more)

### Community 134 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "Seeder"
Cohesion: 0.23
Nodes (4): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, Seeder

### Community 137 - "HttpContext"
Cohesion: 0.20
Nodes (4): RequestBodyLimitMetadata, MaxBodyBytes, HttpContextExtensions, RateLimitPartitions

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

### Community 144 - "Request"
Cohesion: 0.18
Nodes (11): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, FirstName, LastName (+3 more)

### Community 145 - "EntryPoints.Of"
Cohesion: 0.23
Nodes (4): EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint

### Community 146 - "ScenarioAudit.Audits"
Cohesion: 0.23
Nodes (5): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, StaleScenarioAudit

### Community 147 - "IApplicationBuilder"
Cohesion: 0.07
Nodes (13): RequestBodyLimitMiddleware, Setup, AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard, SecurityHeadersMiddleware, Setup, OutboxModule (+5 more)

### Community 148 - "InterModuleRequestOptions"
Cohesion: 0.12
Nodes (10): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestOptionsValidator, InterModuleRequestHandlerDefinition (+2 more)

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "WarehouseConnectionResponse"
Cohesion: 0.18
Nodes (8): Endpoint, Endpoint, Endpoint, WarehouseConnectionResponse, BaseUrl, Provider, Status, StoreId

### Community 151 - "ProcessedMessage"
Cohesion: 0.16
Nodes (6): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, ProjectionUpsertExtensions, ProcessedMessageConfiguration

### Community 152 - "AuthorizationMatrixGenerator.Generate"
Cohesion: 0.25
Nodes (7): AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry, RouteRef, ScopeEntry

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.12
Nodes (14): NetGsmSmsGateway, SendMessageBody, Msg, No, SendRequestBody, AppName, Encoding, IysFilter (+6 more)

### Community 154 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 155 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator, RequestValidator

### Community 156 - "AuditRun.Run"
Cohesion: 0.21
Nodes (5): AuditInput, AuditResult, AuditRun, Findings, EntryNames

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.20
Nodes (8): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "RequestLoggingOptions"
Cohesion: 0.17
Nodes (9): RequestLoggingOptions, ExcludedPathPrefixes, LogQueryString, LogRequestBody, LogResponseBody, RequestBodyLogLimitBytes, ResponseBodyLogLimitBytes, RequestLoggingOptionsValidator (+1 more)

### Community 160 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 161 - "ProductImportJob"
Cohesion: 0.14
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 162 - "V1WarehouseConnectionCreatedDomainEvent"
Cohesion: 0.14
Nodes (11): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, WarehouseProvider, Dummy (+3 more)

### Community 163 - "RequestBody"
Cohesion: 0.67
Nodes (3): RequestBody, ProviderReference, TargetStatus

### Community 164 - "Request"
Cohesion: 0.29
Nodes (7): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord

### Community 165 - "CustomValidator"
Cohesion: 0.05
Nodes (24): AlertRecipientsOptionsValidator, AuditLogOptionsValidator, BulkImportOptionsValidator, JobHousekeepingOptionsValidator, ObservabilityOptionsValidator, ProjectionReconciliationOptionsValidator, ResxLocalizationOptionsValidator, SecurityHeadersOptions (+16 more)

### Community 166 - "StockReservationId"
Cohesion: 0.04
Nodes (38): ServiceAccountTokenCache, AccessToken, ExpiresAt, V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderEventTimeRecordedDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent (+30 more)

### Community 167 - "CancellationToken"
Cohesion: 0.04
Nodes (45): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, CollectionExtensions, PaginationResponse (+37 more)

### Community 168 - "IDecisionStrategy"
Cohesion: 0.29
Nodes (6): AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name

### Community 169 - "Request"
Cohesion: 0.25
Nodes (7): Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 171 - "InventoryDbContext"
Cohesion: 0.07
Nodes (26): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+18 more)

### Community 172 - "Request"
Cohesion: 0.22
Nodes (8): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken, RequestValidator

### Community 173 - "SendRequestBody"
Cohesion: 0.15
Nodes (13): SendAttachment, Content, Name, SendContact, Email, Name, SendRequestBody, Attachments (+5 more)

### Community 174 - "ApplicationUserId"
Cohesion: 0.05
Nodes (25): CacheKeys, For, ApplicationUserId, IsEmpty, Value, ActorNames, CurrentUser, BackgroundUserIdAsString (+17 more)

### Community 175 - "Endpoint.DownloadExportAsync"
Cohesion: 0.26
Nodes (7): Endpoint, FileDownload, FileReference, FileRow, Request, Id, RequestValidator

### Community 176 - "Request"
Cohesion: 0.22
Nodes (9): Request, MaxPrice, MaxQuantity, MinPrice, MinQuantity, Name, OwnerId, SearchTerm (+1 more)

### Community 177 - "RequestBody"
Cohesion: 0.13
Nodes (14): Request, Body, RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence (+6 more)

### Community 179 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 180 - "WorkbookReader.ReadRows"
Cohesion: 0.14
Nodes (4): StringExtensions, CsvWriter, WorkbookReader, FormulaGuard

### Community 181 - "RabbitMqOptions"
Cohesion: 0.14
Nodes (13): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+5 more)

### Community 182 - "OtpOptions"
Cohesion: 0.17
Nodes (11): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+3 more)

### Community 183 - "DatabaseOptions.cs"
Cohesion: 0.50
Nodes (3): DatabaseOptions, ConnectionString, DatabaseOptionsValidator

### Community 184 - "Response"
Cohesion: 0.29
Nodes (5): Common.InterModuleRequests.Inventory, GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler, PackageDimensionsResponse

### Community 185 - "ModulesOptions.cs"
Cohesion: 0.50
Nodes (3): ModulesOptions, EnabledModules, ModulesOptionsValidator

### Community 186 - "Request"
Cohesion: 0.22
Nodes (8): Request, Description, Name, Price, ProductTemplateId, Quantity, Sku, RequestValidator

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.32
Nodes (5): StockBulkAdjustRowError, BatchSummary, RowResult, Adjusted, SheetRow

### Community 188 - "JobStatus"
Cohesion: 0.33
Nodes (5): JobStatus, Failed, Queued, Running, Succeeded

### Community 189 - "Response"
Cohesion: 0.50
Nodes (3): Response, EmailVerificationToken, IsRegistered

### Community 190 - "Response"
Cohesion: 0.33
Nodes (5): Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 191 - "FeatureFlags"
Cohesion: 0.33
Nodes (5): FeatureFlags, Checkout, IAM, Notifications, Products

### Community 192 - "Response"
Cohesion: 0.33
Nodes (5): Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 193 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator, RequestValidator

### Community 195 - "Attribute"
Cohesion: 0.07
Nodes (23): Common.Domain.DataProtection, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute (+15 more)

### Community 196 - "Setup.GuardOutboundAddresses"
Cohesion: 0.15
Nodes (7): AnyAddress, IOutboundAddressRule, PublicAddressesOnly, IHostAddressResolver, SystemHostAddressResolver, OutboundConnectGuard, Setup

### Community 198 - "Endpoint.ListSessions"
Cohesion: 0.32
Nodes (5): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, Endpoint, GetDeviceSessionsRequestHandler

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.12
Nodes (11): ICaptchaService, DummyCaptchaService, NoCaptchaService, ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname (+3 more)

### Community 205 - "ProductImportJobRunner"
Cohesion: 0.20
Nodes (9): ProductImportRowError, BatchSummary, RowResult, Created, Unchanged, Updated, ProductRow, RowParser (+1 more)

### Community 210 - "StockBulkAdjustJob"
Cohesion: 0.17
Nodes (12): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+4 more)

### Community 211 - "Request"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 212 - "EntryPointAudit.Of"
Cohesion: 0.27
Nodes (5): PlatformTypes, EntryPointAudit, EntryPointCoverage, ModuleCount, Unrecorded

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 215 - "AuditableEntityResponse"
Cohesion: 0.06
Nodes (30): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, Endpoint, Response (+22 more)

### Community 216 - "AuditLogRetentionService"
Cohesion: 0.17
Nodes (7): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogRetentionJobRegistrar, AuditLogRetentionService

### Community 217 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 218 - "IResxLocalizer"
Cohesion: 0.12
Nodes (8): RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, Request, PhoneNumber, RequestValidator, RequestValidator, RequestValidator

### Community 219 - "RecordFile"
Cohesion: 0.31
Nodes (4): RecordedScenario, RecordFile, RecordFiles, Document

### Community 220 - "Request"
Cohesion: 0.29
Nodes (6): WarehouseConnectionStatus, Active, Deactivated, Request, Status, StoreId

### Community 221 - "Response"
Cohesion: 0.18
Nodes (9): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent, LastAccessAt (+1 more)

### Community 222 - "ProductTemplateId"
Cohesion: 0.07
Nodes (26): ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId, Request (+18 more)

### Community 224 - "InventoryOptions"
Cohesion: 0.03
Nodes (51): IRecurringBackgroundJobs, ResultToAcceptedResponseTransformer, ResultToCreatedResponseTransformer, ResultToResponseTransformer, ResultToResponseTransformer, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage (+43 more)

### Community 225 - "system_diagnostics"
Cohesion: 0.10
Nodes (4): IAM.Infrastructure.Auth, AccessTokenReader, LoginMethods, SessionRevokedReasons

### Community 226 - "Request"
Cohesion: 0.25
Nodes (7): Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 227 - "SecretProtector"
Cohesion: 0.08
Nodes (20): IInterModuleRequest, IInterModuleRequestHandler, InterModuleRequestHandler, DeprovisionUserRequest, DeprovisionUserResponse, ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable (+12 more)

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "Endpoint.SendOtp"
Cohesion: 0.10
Nodes (17): ResxLocalizationOptions, DefaultCulture, SupportedCultures, EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled (+9 more)

### Community 231 - "ReservationStatus"
Cohesion: 0.22
Nodes (7): ReservationStatus, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 232 - "Request"
Cohesion: 0.29
Nodes (7): Request, MaxPrice, MaxQuantity, MinPrice, MinQuantity, Name, SearchTerm

### Community 233 - "ResultTelemetryExtensions.StartActivityForCaller"
Cohesion: 0.10
Nodes (9): ResultTelemetryExtensions, EmailNotSentIntegrationEvent, EmailRequestedIntegrationEvent, EmailSentIntegrationEvent, StoredEmailAttachment, EmailAttachment, EmailMessage, Attachments (+1 more)

### Community 234 - "ListImports/Request.cs"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Products.v1.ListImports, Request, RequestValidator

### Community 235 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.08
Nodes (11): Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+3 more)

### Community 236 - "Request"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg, WidthCm (+2 more)

### Community 237 - "Response"
Cohesion: 0.20
Nodes (10): Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn, StartedOn (+2 more)

### Community 238 - "Error"
Cohesion: 0.06
Nodes (26): Error, Key, ParameterName, StatusCode, SubErrors, Value, CaptchaErrors, ApiKeyErrors (+18 more)

### Community 239 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 240 - "Response"
Cohesion: 0.06
Nodes (21): Setup, Endpoint, Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId, ProviderReference (+13 more)

### Community 241 - "ListBulkAdjustments/Request.cs"
Cohesion: 0.50
Nodes (3): Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, Request, RequestValidator

### Community 242 - "List/Request.cs"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.ApiKeys.v1.List, Request, RequestValidator

### Community 243 - "FirebasePushGateway"
Cohesion: 0.15
Nodes (5): IPushGateway, DummyPushGateway, FirebasePushGateway, NoPushGateway, Setup

### Community 244 - "Response"
Cohesion: 0.33
Nodes (5): Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 247 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 248 - "WarehouseConnections/v1/My/Search/Request.cs"
Cohesion: 0.50
Nodes (3): Inventory.Endpoints.WarehouseConnections.v1.My.Search, Request, RequestValidator

### Community 250 - "Card"
Cohesion: 0.33
Nodes (4): Card, CardRoute, CardsFile, Document

### Community 252 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 261 - "IModule"
Cohesion: 0.09
Nodes (22): IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, IamModule, ActivitySourceNames (+14 more)

### Community 262 - "Request"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, PhoneNumber, RequestValidator

### Community 263 - "Response"
Cohesion: 0.33
Nodes (5): Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 264 - "Request"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, PhoneNumber, RequestValidator

### Community 266 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 269 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 270 - "Request"
Cohesion: 0.40
Nodes (5): Request, Brand, Color, Model, SearchTerm

### Community 271 - "Request"
Cohesion: 0.50
Nodes (3): Request, RefreshToken, RequestValidator

### Community 273 - "RequestBody"
Cohesion: 0.09
Nodes (18): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator (+10 more)

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 276 - "List"
Cohesion: 0.06
Nodes (26): UpdateKeycloakUser, ApiKeyFormat, KeycloakAdminClient, ClientRepresentation, Attributes, ClientId, Enabled, Id (+18 more)

### Community 277 - "BackgroundJobsOptions"
Cohesion: 0.25
Nodes (7): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, BackgroundJobsOptionsValidator

### Community 278 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 279 - "Request"
Cohesion: 0.25
Nodes (7): Request, Body, Id, RequestBody, ProviderReference, RequestBodyValidator, RequestValidator

### Community 280 - "ProductExportJobId"
Cohesion: 0.25
Nodes (4): ProductExportJobId, Request, Id, RequestValidator

### Community 281 - "ReferenceGenerators.Authorization"
Cohesion: 0.25
Nodes (3): ReferenceGenerators.Authorization, AuthorizationMatrixGenerator, Name

### Community 282 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 283 - "ProductImportJobId"
Cohesion: 0.25
Nodes (4): ProductImportJobId, Request, Id, RequestValidator

### Community 284 - "AlertRecipient"
Cohesion: 0.29
Nodes (5): AlertRecipient, Email, LastSeenOn, UserId, AlertRecipientConfiguration

### Community 285 - "Response"
Cohesion: 0.25
Nodes (7): Endpoint, Response, Address, Description, Name, OwnerId, Status

### Community 286 - "LogRedaction"
Cohesion: 0.29
Nodes (5): LogRedaction, None, QueryString, RequestBody, ResponseBody

### Community 287 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 294 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 296 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 297 - "ProviderStatusSnapshot"
Cohesion: 0.29
Nodes (7): ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 298 - "StatusSnapshot"
Cohesion: 0.29
Nodes (7): StatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 299 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, ExpiresAt, Name, Scopes, RequestValidator

### Community 300 - "ProviderStatusResolution"
Cohesion: 0.29
Nodes (4): ProviderStatusResolution, Mapped, Unrecognized, RequestValidator

### Community 301 - "Request"
Cohesion: 0.29
Nodes (6): Request, ApiCredential, BaseUrl, Provider, StoreId, RequestValidator

### Community 302 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 303 - "ProductsModule"
Cohesion: 0.29
Nodes (6): ProductsModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority

### Community 304 - "Response"
Cohesion: 0.33
Nodes (5): Inventory.Endpoints.WarehouseConnections.v1.Create, Response, Id, WebhookPath, WebhookSecret

### Community 306 - "HealthCheckOptions"
Cohesion: 0.33
Nodes (5): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, HealthCheckOptionsValidator

### Community 314 - "Request"
Cohesion: 0.40
Nodes (4): Request, File, Id, RequestValidator

### Community 315 - "SmsCategory"
Cohesion: 0.40
Nodes (4): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional

### Community 316 - "Common.Application.Options"
Cohesion: 0.03
Nodes (50): Common.Infrastructure.Modules, Common.Infrastructure.Persistence, Notifications.Application.Sms, IAM.Infrastructure.Auth.ApiKeys, Notifications.Infrastructure.Devices, Notifications.Application.Push, Products.Endpoints.Stores, IAM.Infrastructure.Keycloak.Representations (+42 more)

### Community 317 - "SecretProtectionOptionsValidator"
Cohesion: 0.24
Nodes (6): Getting started, Troubleshooting, SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator

### Community 318 - "RowOutcome"
Cohesion: 0.40
Nodes (5): RowOutcome, Created, Rejected, Unchanged, Updated

### Community 319 - "MovementTypeSnapshot"
Cohesion: 0.50
Nodes (4): MovementTypeSnapshot, Adjusted, Received, ReservationCommitted

### Community 320 - "RouteParameters"
Cohesion: 0.50
Nodes (3): RouteParameters, ConnectionId, RouteParametersValidator

### Community 322 - "Response"
Cohesion: 0.50
Nodes (3): Response, WebhookPath, WebhookSecret

### Community 323 - "fluentvalidation"
Cohesion: 0.03
Nodes (81): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Products.v1.My.SetAttributes, Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Inventory.Endpoints.StockReservations.v1.Commit, Products.Endpoints.Stores.v1.Suspend, IAM.Endpoints.Users.VersionNeutral.Search (+73 more)

### Community 324 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 325 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 326 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 327 - "Common.Infrastructure.Extensions"
Cohesion: 0.17
Nodes (9): Common.Infrastructure.RateLimiting, Products.Infrastructure.RateLimiting, Common.Infrastructure.Extensions, IAM.Infrastructure.RateLimiting, Inventory.Infrastructure.RateLimiting, Policies, WebhookRoute, Constants (+1 more)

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
Nodes (3): Request, Id, RequestValidator

### Community 338 - "Request"
Cohesion: 0.67
Nodes (3): Request, ProductId, Status

### Community 339 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 340 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 341 - "RowOutcome"
Cohesion: 0.67
Nodes (3): RowOutcome, Adjusted, Rejected

## Knowledge Gaps
- **1419 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1414 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2128 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **88 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `Host.Infrastructure`, `system_net`, `Common.Domain.ResultMonad`, `CreateStoreRateLimitingPolicy`, `Common.Domain.StronglyTypedIds`, `ResiliencyOptions`, `Common.IntegrationEvents`, `IamModule.MapEndpoints`, `CachingOptions.cs`, `FixedWindow`, `ProductsOptions`, `Common.InterModuleRequests.Contracts`, `PushOptions`, `Host.Swagger`, `CustomValidator`, `OutboxOptions.cs`, `DatabaseOptions.cs`, `Attribute`, `IResxLocalizer`, `system_diagnostics`, `Setup.Logger.cs`, `BackgroundJobsOptions`, `system_text_regularexpressions`, `DevicesOptions`, `Host/Program.cs`, `Setup.Observability.cs`, `fluentvalidation`, `Common.Infrastructure.Extensions`?**
  _High betweenness centrality (0.051) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1419 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockMovement` be split into smaller, more focused modules?**
  _Cohesion score 0.07058823529411765 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUserId` connect `ApplicationUserId` to `StockMovement`, `ProductImportJobEnqueuer.EnqueueAsync`, `DomainEvent`, `DeviceRegistration`, `IInterModuleRequestClient`, `Response`, `Task`, `DefaultIdType`, `GetActiveSessionIdsRequest`, `ApiKeyResponse`, `ProductImportJobRunner`, `IIntegrationEventOutbox.Collect`, `UserRepresentation`, `DefaultIdType`, `EntityTypeBuilder`, `ILogger`, `IReadOnlyList`, `AuditableEntity`, `ProductsOptions`, `Response`, `JobRow`, `NotificationsTelemetry`, `StoreId`, `StockBulkAdjustJobId`, `Seeder`, `JsonSerializerOptions`, `ProductImportJob`, `StockReservationId`, `CancellationToken`, `InventoryDbContext`, `Request`, `StronglyTypedIdHelper.TryDeserialize`, `Endpoint.ListSessions`, `AuditableEntityResponse`, `SecretProtector`, `Endpoint.SendOtp`, `List`, `Request`, `AlertRecipient`, `Response`, `Request`?**
  _High betweenness centrality (0.046) - this node is a cross-community bridge._
- **Should `system_net` be split into smaller, more focused modules?**
  _Cohesion score 0.04251469923111714 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Task` to `IReadOnlyCollection`, `ProductImportJobEnqueuer.EnqueueAsync`, `IDbContext`, `DomainEvent`, `StockLevel`, `IInterModuleRequestClient`, `Store.RemoveProduct`, `Task`, `Endpoint.SearchAsync`, `DefaultIdType`, `BrevoEmailGateway`, `IamModule.MapEndpoints`, `VerifyPhoneOtpResponse`, `JsonApiWarehouseGateway`, `ProductImportJobRunner`, `IIntegrationEventOutbox.Collect`, `Persistence conventions`, `SecretProtector`, `UserRepresentation`, `Response`, `Product`, `ProductImage`, `Endpoint.SendOtp`, `StoreId`, `GrantedPermissionReader`, `StockBulkAdjustJobId`, `NetGsmSmsGateway`, `StockReservationId`, `CancellationToken`, `ApplicationUserId`, `Endpoint.DownloadExportAsync`, `Response`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `StockBulkAdjustJobRunner.ReadSlice`, `Endpoint.ListSessions`, `ReCaptchaService`, `ProductImportJobRunner`, `ProductTemplateId`, `SecretProtector`, `Endpoint.SendOtp`, `ResultTelemetryExtensions.StartActivityForCaller`, `Error`, `FirebasePushGateway`, `List`, `StockReservation.ResolveReadOnly`, `Refusals.Note`, `RowParser.Parse`, `IResult`?**
  _High betweenness centrality (0.043) - this node is a cross-community bridge._
- **Should `IReadOnlyList` be split into smaller, more focused modules?**
  _Cohesion score 0.04895104895104895 - nodes in this community are weakly interconnected._