# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-24)

## Corpus Check
- 1011 files · ~208,824 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7897 nodes · 24041 edges · 340 communities (259 shown, 81 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 1949 edges (avg confidence: 0.82)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `5dbed16e`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevelId
- NotificationPayload
- IReadOnlyList
- OutboxMessage
- WarehouseOutcomeUnknownException
- Common.InterModuleRequests.Contracts
- CancellationToken
- InterModuleRequestHandlerDefinition
- Task
- Common.Domain.ResultMonad
- Evaluator
- Setup.AddNotificationsSignalR
- Inventory.Application.Gateway
- GlobalExceptionHandlingMiddleware
- AuditLogEntry
- StoreId
- ValueTask
- Common.Domain.StronglyTypedIds
- DomainEvent
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- ApplicationUserId
- AlertRecipientsReconciliationJob
- ResiliencyOptions
- IReadOnlyDictionary
- IKeycloakAdminClient
- IKeycloakApiKeyStore
- RouteHandlerBuilderExtensions.TransformResultToNoContentResponse
- RouteGroupBuilder
- PaginationQueryableExtensions
- RouteGroupBuilder
- ObservabilityOptions
- ProjectionUpsertOutcome
- BackgroundJobsModule
- UserRepresentation
- microsoft_entityframeworkcore
- Result
- SmsOptions
- IInventoryDbContext
- TraceScope
- InventoryDbContext
- SolutionReflection
- OutboxOptions
- ReprotectWarehouseSecretsHandler
- Outbox Misuse Check
- BrevoEmailGateway
- ProgramIndex
- host
- ProductsDbContext
- IamModule.MapEndpoints
- StockMovement
- KeyedResiliencePipelines
- EmailOptions
- GetActiveSessionIdsRequest
- Cross-Module Reference Violation
- WarehouseConnectionId
- AuthorizationMatrixGenerator.Generate
- ApiKeyResponse
- JsonApiWarehouseGateway
- ProductImportJobRunner
- StoreId
- Setup.AddModuleDbContext
- fluentvalidation
- BehaviorTracer.Analysis
- SendPhoneOtpRequestHandler.HandleAsync
- Persistence conventions
- SecretProtector
- CachingOptions.cs
- ProductImportJob
- INamedTypeSymbol
- Request
- AsNoTracking Coverage Check
- Result
- Response
- IEnumerable
- KeycloakOptions
- KeyedResiliencePipelines
- TimeProvider
- Request
- IOptions
- PaginationRequest
- EntityTypeBuilder
- PolicyEvaluation
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- GetUsersInRolePageRequestHandler
- Dictionary
- CustomRateLimitingOptions.cs
- Products/v1/Update/Request.cs
- Setup.AddCustomSwagger
- Product
- Setup.AddAuthInfrastructure
- Response
- PolicyEvaluation.PolicyEvaluation
- ProductsOptions
- ProductId
- Response
- JobRow
- ActivitySource
- Newness
- Endpoint.EndpointsByScope
- FullTextSearchOptions
- Common.InterModuleRequests.Products
- Response
- SendPhoneOtp.cs
- Response
- Common.Domain
- CaptchaOptions
- AuthorizationOperationFilter.Apply
- Setup.AddCustomSwagger
- IlScanner
- KeycloakTokenClient
- Response
- CurrentUser
- PaginationCursor
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- DatabaseSeederOrchestrator
- KeycloakPermissionRequirement
- Stores/v1/Update/Request.cs
- OptionsSource
- ApiKeyTokenExchanger
- KeycloakAdminClient.CreateAsync
- ReferenceGenerators.Authorization
- docker-compose.yml (Base Stack)
- IServiceCollection
- ObjectStorageOptions
- NonEffectList
- PushOptions
- RealmAuthorization
- HttpContext
- services
- mm.postgres
- system_diagnostics
- Type
- mm.rabbitmq
- Program.cs
- ProvisionUserRequestHandler
- v1/AddProduct/Request.cs
- Response
- IApplicationBuilder
- InterModuleRequestOptions
- JsonSerializerOptions
- Store.RemoveProduct
- IOtpService.VerifyThenRemoveAsync
- BulkAdjust/Request.cs
- NetGsmSmsGateway
- NotificationsTelemetry
- InventoryModule.AddServices
- ReplaceCredentials/Request.cs
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- GetDeviceSessionsRequestHandler.HandleAsync
- FormApiWarehouseGateway
- OutboxProcessor
- V1WarehouseConnectionCreatedDomainEvent
- IDecisionStrategy
- Request
- microsoft_aspnetcore_mvc
- DateTimeOffset
- BoundedRequestCaptureStream
- Endpoint.EndpointsByScope
- HttpClient
- Notifications.Application/IAssemblyReference.cs
- StoreAccess
- AuditableEntity
- Setup.MapProductTemplatesEndpoints
- ActorNames.ResolveAsync
- Endpoint.DownloadExportAsync
- MigrationGuard.EnsureNoMigrationsPending
- RequestBody
- FlagsEnumDocumentFilter.CombinedValue
- ModuleCatalogGenerator.Generate
- WorkbookReader.ReadRows
- RabbitMqOptions
- OtpOptions
- RequestResponseBodyLoggingMiddleware
- Response
- StronglyTypedIdHelper.TryDeserialize
- WebhookDelivery
- StockBulkAdjustJobId
- Request
- ProductsModule
- Response
- FeatureFlags
- Response
- RequestBody
- EmailOtpDispatchOutcome
- Attribute
- Setup.GuardOutboundAddresses
- Setup.MapOtpEndpoints
- Response
- RequestLoggingOptions
- Setup
- KeycloakScopes
- ReCaptchaService
- OutboundAddressRefusedException
- RowResult
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- Response
- Request
- ConstraintViolationExtensions.IsUniqueViolation
- CorsOptions
- IAM.Domain
- AuditableEntityResponse
- AuditLogOptions
- Unreachable
- Request
- ResultTelemetryExtensions
- StockPushDirtyItem
- Response
- ProductTemplateId
- Response
- InventoryOptions
- ICaptchaService.GetClientKey
- OutboxOptions.cs
- ReservationStatus
- ResolveReadOnly/Request.cs
- SecretProtectionOptionsValidator
- Response
- Request
- StoreDailyStockTotal
- Request
- ProductImportJobRunner.SaveBatchAsync
- Request
- Response
- Error
- Setup.UseHttpRequestLogging
- Response
- RouteParameters
- Request
- StockBulkAdjustJobRunner.ReadSlice
- Response
- PathConditions
- SendForLogin/Request.cs
- Request
- RemoveImage/Request.cs
- ReservationStatusTransitions
- SecurityHeadersMiddleware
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
- Request
- Request
- Response
- Request
- Inventory.Application/IAssemblyReference.cs
- Products/v1/My/Update/Request.cs
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- Request
- IamModule
- ReferenceGenerators.Authorization
- IReadOnlyCollection
- RequestBody
- ReverseProxyOptions
- ReleaseReconcileOutcome
- List
- IModule
- ProviderStatusSnapshot
- Request
- DefaultIdType
- Response
- StatusSnapshot
- ProviderStatusResolution
- NotificationsDbContext
- Options
- ICoalescableIntegrationEvent
- GetBulkAdjustment/Request.cs
- ProductsCacheKeys
- system_text_regularexpressions
- microsoft_extensions_dependencyinjection
- JobStatus
- BackgroundJobsOptions
- StockReservation.ResolveReadOnly
- Request
- JsonbListExtensions.HasJsonbList
- DevicesOptions
- RowOutcome
- WorkbookReader.ReadRows
- Request
- Response
- BulkImportOptions
- RowParser.Parse
- V1StockReservationProviderStatusMirroredDomainEventExtensions.ToMirroredSnapshot
- HmacSignatureVerifier.VerifySha256
- KeycloakPaths
- Request
- RequestBody
- Refusals.Note
- Common.Application.Options
- common_application_localization_resources
- Common.Application.Options
- Request
- Request
- Request
- StockBulkAdjustJobRunner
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
1. `Result` - 349 edges
2. `Common.Application.Options` - 220 edges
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

## Communities (340 total, 81 thin omitted)

### Community 0 - "StockLevelId"
Cohesion: 0.07
Nodes (26): V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent, V1StockLowThresholdRecoveredDomainEvent, V1StockQuantityChangedDomainEvent, MovementTypeSnapshot, Adjusted, Received (+18 more)

### Community 2 - "NotificationPayload"
Cohesion: 0.15
Nodes (5): INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage, SignalRNotificationDispatcher

### Community 3 - "IReadOnlyList"
Cohesion: 0.09
Nodes (21): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, MethodBody, CardWriter, BehaviorCard, BehaviorCardsDocument (+13 more)

### Community 5 - "OutboxMessage"
Cohesion: 0.06
Nodes (25): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+17 more)

### Community 7 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.04
Nodes (33): Common.Domain.Outbound, Notifications.Application.Otp, Common.Endpoints, IAM.Infrastructure.Keycloak.Representations, Common.Application.Caching, Common.Application.FeatureManagement, IAM.Endpoints.Otp, Notifications.Application.Persistence (+25 more)

### Community 8 - "CancellationToken"
Cohesion: 0.03
Nodes (14): IVariantFeatureManagerExtensions, IInboxStore, IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest (+6 more)

### Community 10 - "Task"
Cohesion: 0.05
Nodes (8): IBackgroundJobs, IRecurringBackgroundJobs, AsyncExtensions, BackgroundJobsService, RecurringBackgroundJobsService, StockCounterWriter, StockReservationWrites, ProductsSearchCacheExtensions

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (45): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Application.StockReservations, Common.Application.Search, Products.Application.Exports, Inventory.Application.Persistence, Products.Domain.Products.Errors, IAM.Endpoints.ApiKeys.v1.RotateSecret (+37 more)

### Community 12 - "Evaluator"
Cohesion: 0.08
Nodes (15): ConditionText, Evaluator, Frame, Locals, Subject, ThisType, Variables, ScheduledJobDiscovery (+7 more)

### Community 13 - "Setup.AddNotificationsSignalR"
Cohesion: 0.17
Nodes (3): NamespacedConnectionMultiplexer, Setup, RedisSendQuota

### Community 14 - "Inventory.Application.Gateway"
Cohesion: 0.13
Nodes (6): Inventory.Domain.WarehouseConnections.Errors, Common.Infrastructure.Outbound, Inventory.Infrastructure.Gateway, Common.Infrastructure.Resiliency, Inventory.Application.Gateway, Setup

### Community 15 - "GlobalExceptionHandlingMiddleware"
Cohesion: 0.12
Nodes (6): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RetryAfterHeaderExtensions, RateLimitingMiddleware, CreateStoreRateLimitingPolicy, OnRejected

### Community 16 - "AuditLogEntry"
Cohesion: 0.16
Nodes (8): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, AuditLog, AuditLogEntryConfiguration

### Community 17 - "StoreId"
Cohesion: 0.08
Nodes (17): V1StoreAddressUpdatedDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreDescriptionUpdatedDomainEvent, V1StoreNameUpdatedDomainEvent, V2StoreAddressUpdatedDomainEvent, Store, Address, Description (+9 more)

### Community 18 - "ValueTask"
Cohesion: 0.10
Nodes (6): ProblemResponse, ResultToAcceptedResponseTransformer, ResultToCreatedResponseTransformer, StringLocalizerExtensions, RequestTraceId, RequestBodyLimitFilter

### Community 19 - "Common.Domain.StronglyTypedIds"
Cohesion: 0.03
Nodes (30): Common.Endpoints.Webhooks, Products.Endpoints.Stores.v1.GetApplication, Common.InterModuleRequests, Common.Domain.StronglyTypedIds, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors (+22 more)

### Community 20 - "DomainEvent"
Cohesion: 0.06
Nodes (28): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+20 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.12
Nodes (7): ImageSignature, BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (11): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+3 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.06
Nodes (36): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+28 more)

### Community 24 - "ApplicationUserId"
Cohesion: 0.10
Nodes (13): ApplicationUserId, IsEmpty, Value, BackgroundUserContext, UserId, Id, UpdateKeycloakUser, ErrorRepresentation (+5 more)

### Community 25 - "AlertRecipientsReconciliationJob"
Cohesion: 0.11
Nodes (9): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, ProjectionReconciliationJob, AlertRecipientsReconcileJobRegistrar (+1 more)

### Community 26 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 27 - "IReadOnlyDictionary"
Cohesion: 0.03
Nodes (48): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, AuditInput, AuditResult, AuditRun, EffectAudit (+40 more)

### Community 28 - "IKeycloakAdminClient"
Cohesion: 0.04
Nodes (43): IInterModuleRequest, IInterModuleRequestClient, IInterModuleRequestHandler, InterModuleRequestHandler, DeprovisionUserRequest, DeprovisionUserResponse, BindDeviceSessionRequest, BindDeviceSessionResponse (+35 more)

### Community 29 - "IKeycloakApiKeyStore"
Cohesion: 0.09
Nodes (8): IKeycloakApiKeyStore, NewKeycloakApiKey, UpdateKeycloakApiKey, ApiKeyIdRequest, Id, ScopeGrant, Endpoint, AccessTokenReader

### Community 30 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.09
Nodes (14): ResultToResponseTransformer, RouteHandlerBuilderExtensions, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+6 more)

### Community 31 - "RouteGroupBuilder"
Cohesion: 0.05
Nodes (34): RouteHandlerBuilderExtensions, RequestBodyLimitEndpointExtensions, RequestBodyLimitMetadata, MaxBodyBytes, Setup, Endpoint, Endpoint, Endpoint (+26 more)

### Community 32 - "PaginationQueryableExtensions"
Cohesion: 0.12
Nodes (8): PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie, ParameterReplacer

### Community 33 - "RouteGroupBuilder"
Cohesion: 0.06
Nodes (31): LogRedactionExtensions, LogRedactionMetadata, ApiKeySecretResponse, Id, Key, Endpoint, Endpoint, Setup (+23 more)

### Community 34 - "ObservabilityOptions"
Cohesion: 0.08
Nodes (17): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+9 more)

### Community 35 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 36 - "BackgroundJobsModule"
Cohesion: 0.15
Nodes (7): ICoreModule, BackgroundJobsModule, ActivitySourceNames, MeterNames, Name, StartupPriority, HangfireCustomAuthorizationFilter

### Community 37 - "UserRepresentation"
Cohesion: 0.07
Nodes (29): CredentialRepresentation, Temporary, Type, Value, GroupRepresentation, Id, RoleRepresentation, Id (+21 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.04
Nodes (33): Common.Infrastructure.Persistence.Inbox, Inventory.Domain.WebhookDeliveries, Inventory.Endpoints.StockLevels.v1.Search, Inventory.Application.WarehouseConnections, Inventory.Infrastructure.InterModuleRequestHandlers, Inventory.Domain.StockCounters, Inventory.Infrastructure.Persistence.EntityConfigurations, Notifications.Domain.Devices (+25 more)

### Community 39 - "Result"
Cohesion: 0.03
Nodes (37): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, CollectionExtensions, FeatureFlagResultExtensions (+29 more)

### Community 40 - "SmsOptions"
Cohesion: 0.09
Nodes (24): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MsgHeader, Password (+16 more)

### Community 41 - "IInventoryDbContext"
Cohesion: 0.06
Nodes (24): SearchProductsByTermRequest, SearchProductsByTermResponse, IInventoryDbContext, ProductSummaries, StockBulkAdjustJobs, StockLevels, StockMovements, StockPushDirtyItems (+16 more)

### Community 42 - "TraceScope"
Cohesion: 0.08
Nodes (15): EffectLog, Subject, MethodResolver, PlatformWalk, StateWrites, Subjects, Tracer, TraceRun (+7 more)

### Community 43 - "InventoryDbContext"
Cohesion: 0.07
Nodes (25): IntegrationEventOutbox, HasPending, BaseDbContext, StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey (+17 more)

### Community 44 - "SolutionReflection"
Cohesion: 0.12
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 45 - "OutboxOptions"
Cohesion: 0.06
Nodes (25): OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes, MaxBackoffSeconds (+17 more)

### Community 46 - "ReprotectWarehouseSecretsHandler"
Cohesion: 0.23
Nodes (3): WarehouseSecretsReprotectRequestedIntegrationEvent, ReprotectWarehouseSecretsHandler, WarehouseSecretReprotectSweepService

### Community 48 - "BrevoEmailGateway"
Cohesion: 0.06
Nodes (28): EmailNotSentIntegrationEvent, EmailRequestedIntegrationEvent, EmailSentIntegrationEvent, StoredEmailAttachment, UserSignedInIntegrationEvent, EmailAttachment, EmailMessage, Attachments (+20 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.10
Nodes (9): ErrorKeys, HandlerEntry, Implementation, ProgramIndex, AllHandlers, Bodies, Errors, HubMethods (+1 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 53 - "StockMovement"
Cohesion: 0.08
Nodes (26): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+18 more)

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.22
Nodes (5): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration

### Community 55 - "EmailOptions"
Cohesion: 0.09
Nodes (20): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, Provider, SenderEmail (+12 more)

### Community 56 - "GetActiveSessionIdsRequest"
Cohesion: 0.25
Nodes (5): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler, DeviceRegistryReconciliationService

### Community 58 - "WarehouseConnectionId"
Cohesion: 0.12
Nodes (4): StockPushDueIntegrationEvent, CoalesceKey, WarehouseConnectionId, StockPushLease

### Community 59 - "AuthorizationMatrixGenerator.Generate"
Cohesion: 0.25
Nodes (7): AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry, RouteRef, ScopeEntry

### Community 60 - "ApiKeyResponse"
Cohesion: 0.08
Nodes (22): ApiKeyScope, KeycloakApiKey, KeycloakApiKeyPage, ApiKeyMode, Platform, User, ApiKeyResponse, ActsForUserId (+14 more)

### Community 61 - "JsonApiWarehouseGateway"
Cohesion: 0.18
Nodes (6): JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 62 - "ProductImportJobRunner"
Cohesion: 0.12
Nodes (6): ProductImportJobId, Request, Id, ProductImportJobEnqueuer, ProductImportJobRunner, Slice

### Community 63 - "StoreId"
Cohesion: 0.05
Nodes (38): Inventory.Application.StockReservations.DomainEventHandlers.v1, DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, IIntegrationEventOutbox, StoreAccessChangedIntegrationEvent, V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler (+30 more)

### Community 64 - "Setup.AddModuleDbContext"
Cohesion: 0.12
Nodes (10): IDatabaseSeeder, Priority, ApplyAuditingInterceptor, ApplySearchLanguageInterceptor, Setup, Setup, Setup, ProductsDatabaseSeeder (+2 more)

### Community 65 - "fluentvalidation"
Cohesion: 0.03
Nodes (56): Inventory.Endpoints.StockLevels.v1.Receive, Common.Application.Validation, AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, CaptchaOptionsValidator, DatabaseOptions, ConnectionString (+48 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.08
Nodes (14): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, NuGetFolder, ProjectCompilation, LoadedProgram, WorkspaceLoader (+6 more)

### Community 67 - "SendPhoneOtpRequestHandler.HandleAsync"
Cohesion: 0.13
Nodes (6): SendQuotaPlace, SmsMessage, InProcessSendQuota, Counter, Taken, Until

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 70 - "CachingOptions.cs"
Cohesion: 0.09
Nodes (20): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+12 more)

### Community 71 - "ProductImportJob"
Cohesion: 0.15
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 72 - "INamedTypeSymbol"
Cohesion: 0.06
Nodes (27): CandidateKind, GatewayLikeInterface, MakerOfMarkedObjects, WayOutTypeUser, OutboundCandidate, Why, OutboundCandidates, OutboundScan (+19 more)

### Community 73 - "Request"
Cohesion: 0.19
Nodes (11): Products.Endpoints.Products.v1.My.SetAttributes, Request, AttributeItem, Name, Value, Body, Id, RequestBody (+3 more)

### Community 75 - "Result"
Cohesion: 0.14
Nodes (6): IResult, Error, Result, Error, IsFailure, Value

### Community 76 - "Response"
Cohesion: 0.08
Nodes (21): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, ProductAttribute, Response, Attributes, AvailableQuantity, Description (+13 more)

### Community 77 - "IEnumerable"
Cohesion: 0.10
Nodes (12): Cascade, Database, None, Tracker, Dependent, Cascades, Holder, PersistenceModel (+4 more)

### Community 78 - "KeycloakOptions"
Cohesion: 0.08
Nodes (23): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+15 more)

### Community 79 - "KeyedResiliencePipelines"
Cohesion: 0.13
Nodes (4): HttpClientKeyedExtensions, KeyedResiliencePipelines, WarehouseHttpGateway, WarehouseResiliencePipelines

### Community 80 - "TimeProvider"
Cohesion: 0.06
Nodes (21): IBackgroundUserContext, UserId, JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, Endpoint (+13 more)

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "IOptions"
Cohesion: 0.05
Nodes (46): IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration, MemoryCacheSizeLimit (+38 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.03
Nodes (69): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Products.v1.ListImports, Products.Endpoints.Stores.v1.My.AuditLog, Products.Endpoints.Products.v1.My.AuditLog, Inventory.Endpoints.WarehouseConnections.v1.Search, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, IAM.Endpoints.ApiKeys.v1.List, Products.Endpoints.Products.v1.AuditLog (+61 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.13
Nodes (11): AuditableEntityConfiguration, JobRowConfiguration, TrigramIndexExtensions, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StockReservationConfiguration, DeviceRegistrationConfiguration, ProductConfiguration (+3 more)

### Community 85 - "PolicyEvaluation"
Cohesion: 0.24
Nodes (4): Holders, PolicyEvaluation, Problems, Roles

### Community 86 - "ILogger"
Cohesion: 0.04
Nodes (13): AuditLogRetentionService, GlobalExceptionHandlingMiddleware, LoginCompletion, NoCaptchaService, RegistrationCompletion, StockReservationExpirySweepService, StoreAccessReconciliationJobRegistrar, DummyEmailGateway (+5 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.07
Nodes (17): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator, Name, GeneratedReference (+9 more)

### Community 89 - "GetUsersInRolePageRequestHandler"
Cohesion: 0.18
Nodes (7): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, AlertRecipientsCursor

### Community 90 - "Dictionary"
Cohesion: 0.13
Nodes (10): TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames, Methods (+2 more)

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 93 - "Setup.AddCustomSwagger"
Cohesion: 0.26
Nodes (4): FlagsEnumSchemaFilter, NullableReferenceSchemaFilter, ProblemDetailsSchemaFilter, StronglyTypedIdSchemaFilter

### Community 94 - "Product"
Cohesion: 0.06
Nodes (29): Products.Endpoints.Products.v1.AddImage, V1ProductDescriptionUpdatedDomainEvent, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, V1ProductNameUpdatedDomainEvent, Product, Attributes, Description (+21 more)

### Community 95 - "Setup.AddAuthInfrastructure"
Cohesion: 0.09
Nodes (7): OpenRedisConnection, HttpContextTargetingContextAccessor, IKeycloakPermissionClient, KeycloakPermissionAuthorizationHandler, Setup, Setup, SubjectUserIdProvider

### Community 96 - "Response"
Cohesion: 0.05
Nodes (29): Inventory.Endpoints.StockLevels.v1.DailyTotals, Setup, Endpoint, Response, FailureKey, FileName, FinishedOn, JobId (+21 more)

### Community 97 - "PolicyEvaluation.PolicyEvaluation"
Cohesion: 0.18
Nodes (10): AggregatePolicyKind, Type, ClientPolicyKind, Type, IPolicyKind, Type, RolePolicyKind, RoleEntryJson (+2 more)

### Community 98 - "ProductsOptions"
Cohesion: 0.08
Nodes (26): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+18 more)

### Community 99 - "ProductId"
Cohesion: 0.11
Nodes (8): GetProductRequest, GetProductResponse, V1ProductCreatedDomainEvent, V1ProductQuantityDecreasedDomainEvent, V1ProductQuantityIncreasedDomainEvent, V1ProductSkuAssignedDomainEvent, ProductId, GetProductRequestHandler

### Community 100 - "Response"
Cohesion: 0.05
Nodes (39): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email (+31 more)

### Community 101 - "JobRow"
Cohesion: 0.11
Nodes (8): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status

### Community 102 - "ActivitySource"
Cohesion: 0.16
Nodes (7): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.18
Nodes (11): IAM.Endpoints.ApiKeys.v1.ListScopes, Response, Description, Endpoints, Mode, Name, Resource, ScopeEndpoint (+3 more)

### Community 105 - "FullTextSearchOptions"
Cohesion: 0.05
Nodes (38): Project Instructions (CLAUDE.md), 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids (+30 more)

### Community 106 - "Common.InterModuleRequests.Products"
Cohesion: 0.31
Nodes (3): Products.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Caching, Common.InterModuleRequests.Products

### Community 107 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 108 - "SendPhoneOtp.cs"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 109 - "Response"
Cohesion: 0.29
Nodes (7): Response, Address, CreatedOn, Description, Id, Name, OwnerId

### Community 110 - "Common.Domain"
Cohesion: 0.09
Nodes (8): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1, Common.Domain

### Community 111 - "CaptchaOptions"
Cohesion: 0.14
Nodes (14): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+6 more)

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.23
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "Setup.AddCustomSwagger"
Cohesion: 0.13
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 114 - "IlScanner"
Cohesion: 0.18
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 115 - "KeycloakTokenClient"
Cohesion: 0.07
Nodes (23): SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, GrantedPermission, HttpContentJsonExtensions, KeycloakPermissionClient, KeycloakTokenClient (+15 more)

### Community 116 - "Response"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.AddProduct, Endpoint, Response, Id

### Community 117 - "CurrentUser"
Cohesion: 0.09
Nodes (12): ApiKeyClients, CacheKeys, For, CurrentUser, BackgroundUserIdAsString, IdAsString, IsAuthenticated, Principal (+4 more)

### Community 118 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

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

### Community 124 - "KeycloakPermissionRequirement"
Cohesion: 0.14
Nodes (4): KeycloakPermission, KeycloakPermissionPolicyProvider, KeycloakPermissionRequirement, Permission

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.19
Nodes (10): Products.Endpoints.Stores.v1.Update, Request, Body, Id, RequestBody, Address, Description, Name (+2 more)

### Community 126 - "OptionsSource"
Cohesion: 0.05
Nodes (21): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+13 more)

### Community 127 - "ApiKeyTokenExchanger"
Cohesion: 0.15
Nodes (4): IPushGateway, DummyPushGateway, FirebasePushGateway, IDeadPushTokens

### Community 128 - "KeycloakAdminClient.CreateAsync"
Cohesion: 0.10
Nodes (16): CreatedKeycloakApiKey, ApiKeyFormat, ClientRepresentation, Attributes, ClientId, Enabled, Id, Name (+8 more)

### Community 129 - "ReferenceGenerators.Authorization"
Cohesion: 0.36
Nodes (3): ApiOperation, Route, ApiOperations

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.07
Nodes (14): Setup, Setup, Setup, Setup, Setup, Setup, Setup, Setup (+6 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.05
Nodes (28): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+20 more)

### Community 134 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "RealmAuthorization"
Cohesion: 0.23
Nodes (8): RealmAuthorization, DecisionStrategy, Policies, Resources, Roles, RealmPolicy, RealmResource, RealmRole

### Community 137 - "HttpContext"
Cohesion: 0.23
Nodes (7): FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, HttpContextExtensions, RateLimitPartitions

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "system_diagnostics"
Cohesion: 0.09
Nodes (5): IAM.Infrastructure.Auth.ApiKeys, IAM.Infrastructure.Auth, Host.Swagger, LoginMethods, SessionRevokedReasons

### Community 141 - "Type"
Cohesion: 0.15
Nodes (9): ModuleCatalogGenerator, Name, HostModel, DomainEvents, IntegrationEvents, Methods, Requests, Solution (+1 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "ProvisionUserRequestHandler"
Cohesion: 0.18
Nodes (10): ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected, ProvisionUserRequest, ProvisionUserResponse (+2 more)

### Community 145 - "v1/AddProduct/Request.cs"
Cohesion: 0.11
Nodes (16): Constants, Request, MaxPrice, MaxQuantity, MinPrice, MinQuantity, Name, OwnerId (+8 more)

### Community 146 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 147 - "IApplicationBuilder"
Cohesion: 0.11
Nodes (6): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, Setup, ModuleRegistry

### Community 148 - "InterModuleRequestOptions"
Cohesion: 0.14
Nodes (9): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestHandlerDefinition, RequestType (+1 more)

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "Store.RemoveProduct"
Cohesion: 0.16
Nodes (8): V1ProductAddedToStoreDomainEvent, ProductSnapshot, V1ProductAddedToStoreDomainEventExtensions, V1ProductImagesRemovedWithProductDomainEvent, V1ProductRemovedFromStoreDomainEvent, ProductSnapshot, V1ProductRemovedFromStoreDomainEventExtensions, V1StoreEmptiedDomainEvent

### Community 151 - "IOtpService.VerifyThenRemoveAsync"
Cohesion: 0.24
Nodes (5): OtpCacheEntry, OtpVerificationOutcome, InvalidOtp, Success, TooManyAttempts

### Community 152 - "BulkAdjust/Request.cs"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.11
Nodes (18): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional, NetGsmSmsGateway, SendMessageBody, Msg, No (+10 more)

### Community 155 - "InventoryModule.AddServices"
Cohesion: 0.11
Nodes (8): Setup, WarehouseGatewayFactory, Setup, Setup, Setup, Setup, Setup, Setup

### Community 156 - "ReplaceCredentials/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.16
Nodes (9): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable (+1 more)

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.29
Nodes (6): Products.Endpoints.Stores.v1.My.Update, Request, Address, Description, Name, RequestValidator

### Community 159 - "GetDeviceSessionsRequestHandler.HandleAsync"
Cohesion: 0.38
Nodes (4): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, GetDeviceSessionsRequestHandler

### Community 160 - "FormApiWarehouseGateway"
Cohesion: 0.18
Nodes (6): Connect a store to a warehouse system, Queued work: accept, queue, poll, Your first requests, FormApiWarehouseGateway, HoldEnvelope, HoldResult

### Community 161 - "OutboxProcessor"
Cohesion: 0.19
Nodes (5): OutboxProcessor, PublishOutcome, Failed, Published, Skipped

### Community 162 - "V1WarehouseConnectionCreatedDomainEvent"
Cohesion: 0.16
Nodes (10): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, WarehouseProvider, Dummy (+2 more)

### Community 163 - "IDecisionStrategy"
Cohesion: 0.29
Nodes (6): AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name

### Community 164 - "Request"
Cohesion: 0.29
Nodes (7): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord

### Community 165 - "microsoft_aspnetcore_mvc"
Cohesion: 0.03
Nodes (44): Products.Endpoints.Products.v1.GetImport, Inventory.Endpoints.StockReservations.v1.My.Search, Inventory.Endpoints.WarehouseConnections.v1.Deactivate, Products.Endpoints.Products.v1.GetExport, Common.Application.ModelBinders, Products.Endpoints.Stores.v1.RemoveProduct, StronglyTypedIdBinder, Request (+36 more)

### Community 166 - "DateTimeOffset"
Cohesion: 0.03
Nodes (41): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, V1StockReservationCommitConflictDetectedDomainEvent (+33 more)

### Community 167 - "BoundedRequestCaptureStream"
Cohesion: 0.13
Nodes (6): BoundedRequestCaptureStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 169 - "HttpClient"
Cohesion: 0.13
Nodes (7): Setup, IServiceAccountTokenProvider, ServiceAccountTokenCache, AccessToken, ExpiresAt, ServiceAccountTokenProvider, Setup

### Community 171 - "StoreAccess"
Cohesion: 0.10
Nodes (14): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+6 more)

### Community 172 - "AuditableEntity"
Cohesion: 0.12
Nodes (13): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, AuditableEntity, AuditableEntity, Id, CreatedBy (+5 more)

### Community 173 - "Setup.MapProductTemplatesEndpoints"
Cohesion: 0.12
Nodes (12): Endpoint, Endpoint, Endpoint, Response, Brand, Color, Model, Endpoint (+4 more)

### Community 174 - "ActorNames.ResolveAsync"
Cohesion: 0.16
Nodes (9): Inventory.Endpoints.StockReservations.v1.ReserveSeries, ActorNames, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, UserDisplayCacheEntry, Response (+1 more)

### Community 175 - "Endpoint.DownloadExportAsync"
Cohesion: 0.44
Nodes (4): Endpoint, FileDownload, FileReference, FileRow

### Community 176 - "MigrationGuard.EnsureNoMigrationsPending"
Cohesion: 0.39
Nodes (3): AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard

### Community 177 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 179 - "ModuleCatalogGenerator.Generate"
Cohesion: 0.22
Nodes (7): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant

### Community 180 - "WorkbookReader.ReadRows"
Cohesion: 0.18
Nodes (3): StringExtensions, CsvWriter, FormulaGuard

### Community 181 - "RabbitMqOptions"
Cohesion: 0.14
Nodes (13): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+5 more)

### Community 182 - "OtpOptions"
Cohesion: 0.08
Nodes (19): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+11 more)

### Community 184 - "Response"
Cohesion: 0.33
Nodes (4): GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler, PackageDimensionsResponse

### Community 186 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 187 - "StockBulkAdjustJobId"
Cohesion: 0.13
Nodes (3): StockBulkAdjustJobId, StockBulkAdjustJobEnqueuer, StockJobRequeueService

### Community 188 - "Request"
Cohesion: 0.17
Nodes (12): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken (+4 more)

### Community 189 - "ProductsModule"
Cohesion: 0.18
Nodes (9): ProductsModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, Policies, StoreApplicationRateLimitingPolicy (+1 more)

### Community 190 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 191 - "FeatureFlags"
Cohesion: 0.33
Nodes (5): FeatureFlags, Checkout, IAM, Notifications, Products

### Community 192 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 193 - "RequestBody"
Cohesion: 0.08
Nodes (21): Inventory.Endpoints.StockLevels.v1.Adjust, Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Quantity, Reason (+13 more)

### Community 194 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 195 - "Attribute"
Cohesion: 0.06
Nodes (25): Common.Domain.DataProtection, NullListElementRefusal, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute (+17 more)

### Community 196 - "Setup.GuardOutboundAddresses"
Cohesion: 0.15
Nodes (7): AnyAddress, IOutboundAddressRule, PublicAddressesOnly, IHostAddressResolver, SystemHostAddressResolver, OutboundConnectGuard, Setup

### Community 197 - "Setup.MapOtpEndpoints"
Cohesion: 0.11
Nodes (12): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Setup (+4 more)

### Community 198 - "Response"
Cohesion: 0.17
Nodes (10): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Endpoint, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent (+2 more)

### Community 199 - "RequestLoggingOptions"
Cohesion: 0.20
Nodes (8): RequestLoggingOptions, ExcludedPathPrefixes, LogQueryString, LogRequestBody, LogResponseBody, RequestBodyLogLimitBytes, ResponseBodyLogLimitBytes, RequestLoggingPathPostConfigure

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.17
Nodes (7): ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 205 - "RowResult"
Cohesion: 0.38
Nodes (5): RowResult, Created, Unchanged, Updated, ProductRow

### Community 210 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 211 - "Request"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 215 - "AuditableEntityResponse"
Cohesion: 0.03
Nodes (63): Products.Endpoints.Products.v1.Search, AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, StoreStatus (+55 more)

### Community 216 - "AuditLogOptions"
Cohesion: 0.29
Nodes (6): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator

### Community 217 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 218 - "Request"
Cohesion: 0.04
Nodes (35): Inventory.Endpoints.WarehouseConnections.v1.My.Search, IAM.Endpoints.Otp.VersionNeutral.SendForRegistration, RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, Request, CaptchaToken, PhoneNumber (+27 more)

### Community 220 - "StockPushDirtyItem"
Cohesion: 0.18
Nodes (10): StockPushDirtyItem, LastErrorKey, MarkedOn, MarkVersion, ProductId, PushAttempts, StockLevelId, StoreId (+2 more)

### Community 221 - "Response"
Cohesion: 0.40
Nodes (3): Products.Endpoints.Stores.v1.Create, Response, Id

### Community 222 - "ProductTemplateId"
Cohesion: 0.05
Nodes (39): Products.Endpoints.ProductTemplates.v1.Create, GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, ProductExportJob, FileName, ObjectKey, StoreId (+31 more)

### Community 223 - "Response"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.Create, Endpoint, Response, Id

### Community 224 - "InventoryOptions"
Cohesion: 0.03
Nodes (47): ResultToResponseTransformer, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays (+39 more)

### Community 225 - "ICaptchaService.GetClientKey"
Cohesion: 0.20
Nodes (4): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, Response, ClientKey, DummyCaptchaService

### Community 226 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 227 - "ReservationStatus"
Cohesion: 0.22
Nodes (7): ReservationStatus, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 228 - "ResolveReadOnly/Request.cs"
Cohesion: 0.31
Nodes (6): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Request, Body, Id, RequestBodyValidator, RequestValidator

### Community 229 - "SecretProtectionOptionsValidator"
Cohesion: 0.33
Nodes (4): SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator

### Community 231 - "Response"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.AddProduct, Endpoint, Response, Id

### Community 232 - "Request"
Cohesion: 0.22
Nodes (7): WarehouseAddressRule, Request, ApiCredential, BaseUrl, Provider, StoreId, RequestValidator

### Community 233 - "StoreDailyStockTotal"
Cohesion: 0.25
Nodes (7): StoreDailyStockTotal, CommittedReservations, CommittedUnits, Day, StoreId, StoreDailyStockTotalConfiguration, StoreDailyStockTotals

### Community 234 - "Request"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.StockReservations.v1.Release, Request, Id, RequestValidator

### Community 235 - "ProductImportJobRunner.SaveBatchAsync"
Cohesion: 0.50
Nodes (3): ProductImportRowError, BatchSummary, SheetRow

### Community 236 - "Request"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg (+3 more)

### Community 237 - "Response"
Cohesion: 0.20
Nodes (10): Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn, StartedOn (+2 more)

### Community 238 - "Error"
Cohesion: 0.07
Nodes (27): Inventory.Domain.StockLevels.Errors, Error, Key, ParameterName, StatusCode, SubErrors, Value, CaptchaErrors (+19 more)

### Community 239 - "Setup.UseHttpRequestLogging"
Cohesion: 0.25
Nodes (5): LogRedaction, None, QueryString, RequestBody, ResponseBody

### Community 240 - "Response"
Cohesion: 0.20
Nodes (10): Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId, ProviderReference, ProviderStatus, Quantity (+2 more)

### Community 241 - "RouteParameters"
Cohesion: 0.33
Nodes (4): Constants, RouteParameters, ConnectionId, RouteParametersValidator

### Community 242 - "Request"
Cohesion: 0.40
Nodes (4): Notifications.Infrastructure.Devices.UpdateCurrentPushToken, Request, PushToken, RequestValidator

### Community 244 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 246 - "SendForLogin/Request.cs"
Cohesion: 0.33
Nodes (5): IAM.Endpoints.Otp.VersionNeutral.SendForLogin, Request, CaptchaToken, PhoneNumber, RequestValidator

### Community 247 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Products.v1.DownloadExport, Request, Id, RequestValidator

### Community 248 - "RemoveImage/Request.cs"
Cohesion: 0.33
Nodes (5): Products.Endpoints.Products.v1.RemoveImage, Request, Id, ImageId, RequestValidator

### Community 251 - "BackgroundJobsModule.AddServices"
Cohesion: 0.12
Nodes (4): JobMetricsFilter, RecurringJobDue, RecurringJobDueGauge, SkipOverlappingRecurringJobFilter

### Community 252 - "Request"
Cohesion: 0.25
Nodes (7): IAM.Endpoints.ApiKeys.v1.Create, Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 260 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.Approve, Request, Id, RequestValidator

### Community 261 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.Deactivate, Request, Id, RequestValidator

### Community 262 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.ProductTemplates.v1.Activate, Request, Id, RequestValidator

### Community 263 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 264 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.ProductTemplates.v1.Deactivate, Request, Id, RequestValidator

### Community 266 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 269 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.My.RemoveProduct, Request, Id, RequestValidator

### Community 270 - "IamModule"
Cohesion: 0.29
Nodes (6): IamModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority

### Community 271 - "ReferenceGenerators.Authorization"
Cohesion: 0.25
Nodes (3): ReferenceGenerators.Authorization, AuthorizationMatrixGenerator, Name

### Community 272 - "IReadOnlyCollection"
Cohesion: 0.12
Nodes (8): IWarehouseGateway, IWarehouseGatewayFactory, WarehouseStockQuantity, Endpoint, PushedMark, StockPushRunner, DirtyStock, PushTarget

### Community 273 - "RequestBody"
Cohesion: 0.24
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "ReleaseReconcileOutcome"
Cohesion: 0.25
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 276 - "List"
Cohesion: 0.10
Nodes (8): KeycloakUser, KeycloakUserPage, KeycloakUserSession, KeycloakAdminClient, EventRepresentation, Time, ServiceAccountRepresentation, Id

### Community 277 - "IModule"
Cohesion: 0.12
Nodes (12): IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, StringExtensions, NotificationsModule (+4 more)

### Community 278 - "ProviderStatusSnapshot"
Cohesion: 0.29
Nodes (7): ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 279 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockReservations.v1.Commit, Request, Body, Id, RequestBody, ProviderReference, RequestBodyValidator, RequestValidator

### Community 280 - "DefaultIdType"
Cohesion: 0.05
Nodes (22): StatelessInboxStore, Instance, IEvent, CreatedOn, Id, CommittedTransactions, InboxStore, IsSaved (+14 more)

### Community 281 - "Response"
Cohesion: 0.50
Nodes (3): Inventory.Endpoints.StockReservations.v1.Reserve, Response, Id

### Community 282 - "StatusSnapshot"
Cohesion: 0.29
Nodes (7): StatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 283 - "ProviderStatusResolution"
Cohesion: 0.29
Nodes (4): ProviderStatusResolution, Mapped, Unrecognized, RequestValidator

### Community 284 - "NotificationsDbContext"
Cohesion: 0.12
Nodes (12): AlertContact, Email, PhoneNumber, AlertRecipient, Email, LastSeenOn, PhoneNumber, UserId (+4 more)

### Community 285 - "Options"
Cohesion: 0.33
Nodes (5): Options, ConfigurationsDirectory, OpenApiFile, OptionsDirectory, RealmFile

### Community 287 - "GetBulkAdjustment/Request.cs"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Request, Id, RequestValidator

### Community 289 - "system_text_regularexpressions"
Cohesion: 0.17
Nodes (4): ReferenceGenerators.Catalog, SecretSettingNames, AlertTemplate, SecretNames

### Community 290 - "microsoft_extensions_dependencyinjection"
Cohesion: 0.04
Nodes (21): Common.Infrastructure.Persistence, Products.Infrastructure.Persistence, Products.Infrastructure.Persistence.Seeding, Common.Application.Persistence, Outbox, Common.Application.BackgroundJobs, Common.Infrastructure.Persistence.Outbox, BackgroundJobs.Telemetry (+13 more)

### Community 291 - "JobStatus"
Cohesion: 0.33
Nodes (5): JobStatus, Failed, Queued, Running, Succeeded

### Community 292 - "BackgroundJobsOptions"
Cohesion: 0.33
Nodes (6): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount

### Community 294 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 296 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 297 - "RowOutcome"
Cohesion: 0.40
Nodes (5): RowOutcome, Created, Rejected, Unchanged, Updated

### Community 299 - "Request"
Cohesion: 0.20
Nodes (9): IAM.Endpoints.ApiKeys.v1.Update, Request, Body, Id, RequestBody, ExpiresAt, Name, Scopes (+1 more)

### Community 300 - "Response"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, Response, IsRegistered

### Community 301 - "BulkImportOptions"
Cohesion: 0.50
Nodes (4): BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize

### Community 306 - "Request"
Cohesion: 0.67
Nodes (3): Request, ProductId, Status

### Community 307 - "RequestBody"
Cohesion: 0.67
Nodes (3): RequestBody, ProviderReference, TargetStatus

### Community 316 - "Common.Application.Options"
Cohesion: 0.05
Nodes (23): Products.Infrastructure.Spreadsheets, Inventory.Infrastructure.IntegrationEventHandlers, Common.Application.Persistence.Inbox, Products.Infrastructure.Imports, Inventory.Application.ProductSummaries, Inventory.Application.IntegrationEventHandlers, Notifications.Infrastructure.Alerts, Common.IntegrationEvents (+15 more)

### Community 323 - "common_application_localization_resources"
Cohesion: 0.04
Nodes (40): IAM.Domain.Users, Common.Domain.Extensions, IAM.Endpoints.Tokens.VersionNeutral.Sessions.Revoke, Common.Domain.Devices, IAM.Endpoints.Otp.VersionNeutral.SendForEmail, IAM.Endpoints.Common.Validations, DeviceSessionConstants, Constants (+32 more)

### Community 327 - "Common.Application.Options"
Cohesion: 0.03
Nodes (46): Common.Infrastructure.Modules, Notifications.Application.Sms, Notifications.Infrastructure.Devices, Notifications.Application.Push, Inventory.Endpoints, Products.Endpoints.Stores, Common.Endpoints.Versioning, Notifications.Infrastructure.Email (+38 more)

### Community 328 - "Request"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.Get, Request, Id, RequestValidator

### Community 339 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.Reinstate, Request, Id, RequestValidator

### Community 340 - "Request"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.Suspend, Request, Id, RequestValidator

### Community 341 - "StockBulkAdjustJobRunner"
Cohesion: 0.18
Nodes (11): StockBulkAdjustRowError, AdjustmentRow, RowParser, StockBulkAdjustJobRunner, BatchSummary, RowOutcome, Adjusted, Rejected (+3 more)

## Knowledge Gaps
- **1423 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1418 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2142 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **81 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `Setup.ForwardedHeaders.cs`, `Common.InterModuleRequests.Contracts`, `Common.Domain.ResultMonad`, `Inventory.Application.Gateway`, `Common.Domain.StronglyTypedIds`, `ResiliencyOptions`, `microsoft_entityframeworkcore`, `fluentvalidation`, `CachingOptions.cs`, `CustomRateLimitingOptions.cs`, `Common.InterModuleRequests.Products`, `PushOptions`, `system_diagnostics`, `RabbitMqOptions`, `Attribute`, `Setup.MapOtpEndpoints`, `CorsOptions`, `AuditLogOptions`, `Request`, `OutboxOptions.cs`, `SecretProtectionOptionsValidator`, `ReverseProxyOptions`, `system_text_regularexpressions`, `microsoft_extensions_dependencyinjection`, `DevicesOptions`, `Common.Application.Options`, `common_application_localization_resources`?**
  _High betweenness centrality (0.052) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1423 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevelId` be split into smaller, more focused modules?**
  _Cohesion score 0.07171717171717172 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `StockLevelId`, `NotificationPayload`, `CancellationToken`, `Task`, `StoreId`, `DomainEvent`, `ApplicationUserId`, `IKeycloakAdminClient`, `IKeycloakApiKeyStore`, `IInventoryDbContext`, `BrevoEmailGateway`, `JsonApiWarehouseGateway`, `ProductImportJobRunner`, `StoreId`, `SendPhoneOtpRequestHandler.HandleAsync`, `Persistence conventions`, `Result`, `Response`, `IEnumerable`, `KeyedResiliencePipelines`, `TimeProvider`, `ILogger`, `Product`, `SendPhoneOtp.cs`, `KeycloakTokenClient`, `ProvisionUserRequestHandler`, `Store.RemoveProduct`, `NetGsmSmsGateway`, `DateTimeOffset`, `Endpoint.DownloadExportAsync`, `Response`, `StockBulkAdjustJobId`, `EmailOtpDispatchOutcome`, `ReCaptchaService`, `ResultTelemetryExtensions`, `ProductTemplateId`, `ICaptchaService.GetClientKey`, `ProductImportJobRunner.SaveBatchAsync`, `Error`, `StockBulkAdjustJobRunner.ReadSlice`, `IReadOnlyCollection`, `List`, `StockReservation.ResolveReadOnly`, `RowParser.Parse`, `Refusals.Note`, `StockBulkAdjustJobRunner`?**
  _High betweenness centrality (0.051) - this node is a cross-community bridge._
- **Should `IReadOnlyList` be split into smaller, more focused modules?**
  _Cohesion score 0.09090909090909091 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUserId` connect `ApplicationUserId` to `NotificationPayload`, `StoreId`, `DomainEvent`, `DeviceRegistration`, `IKeycloakAdminClient`, `IKeycloakApiKeyStore`, `Result`, `IInventoryDbContext`, `BrevoEmailGateway`, `StockMovement`, `GetActiveSessionIdsRequest`, `ApiKeyResponse`, `ProductImportJobRunner`, `StoreId`, `TimeProvider`, `EntityTypeBuilder`, `ILogger`, `GetUsersInRolePageRequestHandler`, `ProductsOptions`, `Response`, `JobRow`, `Response`, `KeycloakTokenClient`, `CurrentUser`, `ProvisionUserRequestHandler`, `v1/AddProduct/Request.cs`, `JsonSerializerOptions`, `GetDeviceSessionsRequestHandler.HandleAsync`, `microsoft_aspnetcore_mvc`, `StoreAccess`, `AuditableEntity`, `ActorNames.ResolveAsync`, `StronglyTypedIdHelper.TryDeserialize`, `StockBulkAdjustJobId`, `AuditableEntityResponse`, `ProductTemplateId`, `List`, `DefaultIdType`, `NotificationsDbContext`, `Request`?**
  _High betweenness centrality (0.050) - this node is a cross-community bridge._
- **Should `OutboxMessage` be split into smaller, more focused modules?**
  _Cohesion score 0.05574912891986063 - nodes in this community are weakly interconnected._