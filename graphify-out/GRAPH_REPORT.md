# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-18)

## Corpus Check
- 982 files · ~216,078 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7655 nodes · 23349 edges · 340 communities (252 shown, 88 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 2056 edges (avg confidence: 0.83)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `ea69ecac`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevel
- DateTimeOffset
- Common.Application.Options
- IReadOnlyList
- ObservabilityOptions
- DefaultIdType
- system_diagnostics
- IPrivateObjectStore
- Response
- Result
- Common.Domain.ResultMonad
- Evaluator
- ProductImage
- Response
- BrevoEmailGateway
- InventoryDbContext
- OtpOptions
- ResultToResponseTransformer.cs
- system_text
- FullTextSearchOptions
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- DomainEvent
- InventoryOptions
- Platform building blocks
- Baseline
- Endpoint.PageMovementsAsync
- KeycloakPermissionAuthorizationHandler
- Error
- EntryPoints.Of
- IDbContext
- Response
- AuditableEntityResponse
- OutboxMessage
- BackgroundJobsOptions
- ApplicationUserId
- microsoft_entityframeworkcore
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
- KeycloakAdminClient.GetUserSessionsAsync
- Cross-Module Reference Violation
- Request
- ProductImportJobRunner.SaveBatchAsync
- List
- InventoryDbContext
- Unreachable
- IIntegrationEventOutbox
- RolePolicyKind.Passing
- EmailOptions
- BehaviorTracer.Analysis
- Setup.MapStockLevelsEndpoints
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- RequestBody
- IIntegrationEventOutbox.Collect
- EffectKind
- JsonApiWarehouseGateway
- AsNoTracking Coverage Check
- InterModuleRequestOptions
- ProductId
- IEnumerable
- KeycloakOptions
- BaseDbContext
- Setup.AddModuleDbContext
- Request
- IOptions
- PaginationRequest
- EntityTypeBuilder
- system_net
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- IReadOnlyList
- Dictionary
- NotificationPayload
- Products/v1/Update/Request.cs
- OutboxModule
- ProductSummariesReconciliationJob
- Endpoint.ApplyAsync
- StoreId
- VerifyPhoneOtpResponse
- Response
- Request
- SetPackageDimensions/Request.cs
- NotificationsTelemetry
- ModuleCatalogGenerator.Generate
- Endpoint.EndpointsByScope
- Response
- Common.InterModuleRequests.Contracts
- RouteGroupBuilder
- SolutionReflection
- Result
- Common.Domain
- ICaptchaService
- AuthorizationOperationFilter.Apply
- Setup.AddCustomSwagger
- IlScanner
- KeyedResiliencePipelines
- IInterModuleRequest
- CurrentUser
- CancellationToken
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- IamModule.MapEndpoints
- BusinessGlossaryGenerator.Generate
- ProductsOptions
- OptionsSource
- WebhookDelivery
- RecordFile
- RateLimitingMiddleware.WriteTooManyRequestsToResponse
- docker-compose.yml (Base Stack)
- IServiceCollection
- ObjectStorageOptions
- OpenApiOptions
- PushOptions
- NotificationsDbContext
- HttpContext
- services
- mm.postgres
- PaginationResponse
- Type
- mm.rabbitmq
- Program.cs
- OutboxOptions.cs
- Response
- GeneratedRegex
- IApplicationBuilder
- BackgroundJobsModule.AddServices
- JsonSerializerOptions
- NotificationsModule.cs
- WarehouseAddressPolicy
- README (Boilerplate Overview)
- NetGsmSmsGateway
- Reserve/Request.cs
- StockBulkAdjustJobId
- SmsOptions
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- DomainEventConverter
- Setup.AddAuthInfrastructure
- PolicyEvaluation
- Host.Swagger
- SmsOtpDispatchOutcome
- RealmAuthorization
- CustomValidator
- NotificationsHub
- Result
- SourceComments.Render
- AuditableEntityResponse
- Notifications.Application/IAssemblyReference.cs
- AlertRecipientsReconciliationJob
- Store
- StronglyTypedIdHelper.TryDeserialize
- RequestBody
- DatabaseSeederOrchestrator
- Endpoint.ReserveSeriesAsync
- KeycloakTokenClient.RequestTokensAsync
- FlagsEnumDocumentFilter.CombinedValue
- SendPhoneOtpRequestHandler.HandleAsync
- ProductsOptions
- RabbitMqOptions
- StoreAccessReconciliationJob
- ProductsDbContext
- ChunkEncodingFreeS3Client
- InterModuleRequestHandler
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
- Setup.MapApiKeysEndpoints
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- BulkImportOptions
- Endpoint.EndpointsByScope
- ResolveReadOnly/Request.cs
- CorsOptions
- StockBulkAdjustJob
- Response
- ApiKeyResponse
- SecretProtector
- IResxLocalizer
- BulkAdjust/Request.cs
- Setup.AddNetGsm
- ReleaseReconcileOutcome
- ProductImportJob
- Observed
- IServiceProvider
- PaginationCursor
- DisableChunkEncodingHandler
- FeatureFlags
- SendForEmail/Request.cs
- Endpoint.ListSessions
- Key decisions
- ProjectionUpsertOutcome
- SearchLanguageResolver
- Approve/Request.cs
- IKeycloakAdminClient
- ProviderStatusSnapshot
- StatusSnapshot
- Endpoint.MapEndpoint
- IAM.Application.Captcha.Services
- ReferenceGenerators.Authorization
- Endpoint.MapEndpoint
- AuditLogEntryConfiguration
- Response
- Request
- IDecisionStrategy
- PathConditions.Around
- Setup.AddResilientHttpClient
- Request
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
- Response
- ConstraintViolationExtensions.SaveChangesDetectingConflictAsync
- DatabaseOptions.cs
- OutboxSaveHelper.SaveWithOutboxAsync
- WorkbookReader.ReadRows
- Inventory.Application/IAssemblyReference.cs
- Request
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- RouteGroupBuilder
- PaginationQueryableExtensions
- Response
- ProductImportJobRunner.ReadSlice
- WarehouseProvider
- ReverseProxyOptions
- Request
- ReserveSeries/Request.cs
- RecurringJobDue.Read
- WarehouseAddressRefusedException
- JobStatus
- Endpoint.MapEndpoint
- Request
- SecurityHeadersOptions.cs
- Response
- FormulaGuard
- RowParser.Parse
- Request
- CsvWriter
- ProvisionUserRequestHandler
- Request
- Request
- Request
- Endpoint.DownloadExportAsync
- Endpoint.VerifyOtp
- Response
- RowOutcome
- Request
- MovementTypeSnapshot
- Request
- Request
- Request
- Request
- ProviderSnapshot
- Inventory.Endpoints
- Response
- Infrastructure/StringExtensions.cs
- ObjectStorageRetryMode
- IResult
- KeycloakPaths
- RowOutcome
- RateLimitingConstants.cs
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
- `Adding a module or a feature` --references--> `IModule`  [INFERRED]
  docs/modules.md → src/Common/Common.Infrastructure/Modules/IModule.cs
- `Persistence conventions` --references--> `TimeProviderExtensions`  [INFERRED]
  docs/platform.md → src/Common/Common.Application/Extensions/TimeProviderExtensions.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Local Infrastructure Stack** — docker_compose_postgres, docker_compose_rabbitmq, docker_compose_redis, docker_compose_aspire_dashboard [EXTRACTED 1.00]

## Communities (340 total, 88 thin omitted)

### Community 0 - "StockLevel"
Cohesion: 0.07
Nodes (27): V1StockQuantityChangedDomainEventExtensions, StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId (+19 more)

### Community 1 - "DateTimeOffset"
Cohesion: 0.03
Nodes (64): Inventory, Webhooks, V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderEventTimeRecordedDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent, V1StockReservationProviderStatusMirroredDomainEventExtensions (+56 more)

### Community 2 - "Common.Application.Options"
Cohesion: 0.04
Nodes (49): Inventory.Application.WarehouseConnections, Notifications.Application.Otp, Notifications.Application.Sms, Common.Application.Persistence.Inbox, Notifications.Infrastructure.Email, Inventory.Application.Persistence, Inventory.Application.ProductSummaries, Inventory.Application.IntegrationEventHandlers (+41 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.09
Nodes (19): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, CardWriter, BehaviorCard, BehaviorCardsDocument, Effect (+11 more)

### Community 5 - "ObservabilityOptions"
Cohesion: 0.12
Nodes (16): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+8 more)

### Community 6 - "DefaultIdType"
Cohesion: 0.04
Nodes (46): Dirty set and lease, StockPushDueIntegrationEvent, CoalesceKey, StockPushInitialMarkRequestedIntegrationEvent, IWarehouseGateway, IWarehouseGatewayFactory, V1StockLevelCreatedDomainEvent, V1StockLowThresholdCrossedDomainEvent (+38 more)

### Community 7 - "system_diagnostics"
Cohesion: 0.09
Nodes (5): Notifications.Application.Push, BackgroundJobs.Telemetry, BackgroundJobs, LoginMethods, SessionRevokedReasons

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.07
Nodes (12): Object storage, IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore (+4 more)

### Community 9 - "Response"
Cohesion: 0.08
Nodes (21): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, ProductAttribute, Response, Attributes, AvailableQuantity, Description (+13 more)

### Community 10 - "Result"
Cohesion: 0.05
Nodes (9): IBackgroundJobs, OtpCacheEntry, FeatureFlagResultExtensions, AsyncExtensions, BackgroundJobsService, RecurringBackgroundJobsService, StockCounterWriter, StockReservationWrites (+1 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (41): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Endpoints.StockLevels.v1.Search, Products.Infrastructure.Persistence, Inventory.Application.StockReservations, Common.Application.Search, Products.Application.Exports, Products.Infrastructure.Imports (+33 more)

### Community 12 - "Evaluator"
Cohesion: 0.09
Nodes (12): Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice, ChoiceValue (+4 more)

### Community 13 - "ProductImage"
Cohesion: 0.12
Nodes (13): Products.Endpoints.Products.v1.AddImage, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage, ContentType, ObjectKey, ProductId, SizeBytes (+5 more)

### Community 14 - "Response"
Cohesion: 0.05
Nodes (40): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email (+32 more)

### Community 15 - "BrevoEmailGateway"
Cohesion: 0.12
Nodes (15): BrevoEmailGateway, SendContact, Email, Name, SendErrorBody, Code, Message, SendRequestBody (+7 more)

### Community 16 - "InventoryDbContext"
Cohesion: 0.09
Nodes (21): StoreDailyStockTotal, CommittedReservations, CommittedUnits, Day, StoreId, StockPushDirtyItem, LastErrorKey, MarkedOn (+13 more)

### Community 17 - "OtpOptions"
Cohesion: 0.06
Nodes (24): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+16 more)

### Community 18 - "ResultToResponseTransformer.cs"
Cohesion: 0.10
Nodes (7): Common.Application.EndpointFilters, ProblemResponse, ResultToAcceptedResponseTransformer, ResultToCreatedResponseTransformer, ResultToResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter

### Community 19 - "system_text"
Cohesion: 0.11
Nodes (6): Common.Endpoints.Webhooks, Products.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Spreadsheets, Products.Infrastructure.Caching, Common.InterModuleRequests.Products, RequestBodyLimitEndpointExtensions

### Community 20 - "FullTextSearchOptions"
Cohesion: 0.17
Nodes (12): Full-Text Search, Gotchas, Non-goals, The problem, What the options control, and what they do not, FullTextSearchOptions, CultureToConfig, DefaultConfig (+4 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.04
Nodes (22): Observability, LogRedaction, None, QueryString, RequestBody, ResponseBody, ImageSignature, HmacSignatureVerifier (+14 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.05
Nodes (47): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+39 more)

### Community 24 - "DomainEvent"
Cohesion: 0.06
Nodes (27): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+19 more)

### Community 25 - "InventoryOptions"
Cohesion: 0.06
Nodes (34): InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays, MaxOccurrencesPerSeries (+26 more)

### Community 26 - "Platform building blocks"
Cohesion: 0.10
Nodes (16): IAM, Authorization, Caching, Job rows, Options and configuration, Platform building blocks, Results and errors, Transactional outbox and inbox (+8 more)

### Community 27 - "Baseline"
Cohesion: 0.08
Nodes (19): ScenarioAudit, ScenarioAudit.Audits, PlatformTypes, AuditInput, AuditResult, AuditRun, Findings, Baseline (+11 more)

### Community 28 - "Endpoint.PageMovementsAsync"
Cohesion: 0.14
Nodes (9): Inter-module requests, ActorNames, MassTransitInterModuleRequestClient, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, UserDisplayCacheEntry (+1 more)

### Community 30 - "Error"
Cohesion: 0.06
Nodes (29): Inventory.Domain.StockLevels.Errors, Error, Key, ParameterName, StatusCode, SubErrors, Value, CaptchaErrors (+21 more)

### Community 31 - "EntryPoints.Of"
Cohesion: 0.10
Nodes (12): ScenarioAudit.Input, ScenarioAudit.Entries, StaleScenarioAudit, EntryNames, EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint (+4 more)

### Community 32 - "IDbContext"
Cohesion: 0.22
Nodes (4): JobClaimExtensions, IdBound, Value, ProjectionUpsertExtensions

### Community 33 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 34 - "AuditableEntityResponse"
Cohesion: 0.06
Nodes (30): StoreStatus, Active, Inactive, PendingApproval, Suspended, Endpoint, Response, Address (+22 more)

### Community 35 - "OutboxMessage"
Cohesion: 0.07
Nodes (21): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+13 more)

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.06
Nodes (23): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, BackgroundJobsOptionsValidator, RequestLoggingOptions (+15 more)

### Community 37 - "ApplicationUserId"
Cohesion: 0.06
Nodes (32): ApplicationUserId, IsEmpty, Value, BackgroundUserContext, UserId, Id, UpdateKeycloakUser, CredentialRepresentation (+24 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.05
Nodes (34): Common.Infrastructure.Persistence.Inbox, Inventory.Domain.WebhookDeliveries, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence.Seeding, Inventory.Infrastructure.IntegrationEventHandlers, Inventory.Infrastructure.InterModuleRequestHandlers, Inventory.Domain.StockCounters, Common.Application.Persistence (+26 more)

### Community 40 - "KeycloakPermissionPolicyProvider"
Cohesion: 0.23
Nodes (3): KeycloakPermissionPolicyProvider, KeycloakPermissionRequirement, Permission

### Community 41 - "Result"
Cohesion: 0.17
Nodes (4): Result, Error, IsFailure, Value

### Community 42 - "Tracer"
Cohesion: 0.11
Nodes (10): Subject, MethodBody, Tracer, Run, Effects, Stack, Suppressed, Visits (+2 more)

### Community 43 - "Endpoint.SearchAsync"
Cohesion: 0.29
Nodes (6): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, Request, ProductName, SearchProductsByTermRequestHandler

### Community 44 - "IReadOnlyList"
Cohesion: 0.18
Nodes (9): AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry, RouteRef, ScopeEntry, AuthorizationMatrixGenerator (+1 more)

### Community 45 - "OutboxOptions"
Cohesion: 0.06
Nodes (26): Adding a module or a feature, How modules fit together, Modules, Outbox, OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds (+18 more)

### Community 46 - "ProcessedMessage"
Cohesion: 0.11
Nodes (13): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, AuditableEntity, AuditableEntity, Id, CreatedBy (+5 more)

### Community 48 - "Request"
Cohesion: 0.22
Nodes (8): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord, RequestValidator

### Community 49 - "ProgramIndex"
Cohesion: 0.12
Nodes (7): HandlerEntry, Implementation, ProgramIndex, AllHandlers, Bodies, HubMethods, Persistence

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "Response"
Cohesion: 0.20
Nodes (10): Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn, StartedOn (+2 more)

### Community 52 - "CaptchaOptions"
Cohesion: 0.14
Nodes (14): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+6 more)

### Community 53 - "Setup.AddNotificationsSignalR"
Cohesion: 0.15
Nodes (5): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup, Setup, SubjectUserIdProvider

### Community 54 - "RedisFixedWindowRateLimiter"
Cohesion: 0.17
Nodes (6): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration, RetryAfterHeaderExtensions

### Community 55 - "AlertRecipientsReconciliationJob"
Cohesion: 0.35
Nodes (4): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, AlertRecipientsCursor

### Community 56 - "KeycloakAdminClient.GetUserSessionsAsync"
Cohesion: 0.15
Nodes (10): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, KeycloakUserSession, GetActiveSessionIdsRequestHandler, UserSessionRepresentation, Id, IpAddress (+2 more)

### Community 58 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 59 - "ProductImportJobRunner.SaveBatchAsync"
Cohesion: 0.20
Nodes (9): ProductImportRowError, BatchSummary, RowResult, Created, Unchanged, Updated, ProductRow, RowParser (+1 more)

### Community 60 - "List"
Cohesion: 0.06
Nodes (30): IServiceAccountTokenProvider, ApiKeyFormat, KeycloakAdminClient, RoleSummaryRepresentation, ClientRole, Composite, Name, ClientRepresentation (+22 more)

### Community 61 - "InventoryDbContext"
Cohesion: 0.11
Nodes (14): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+6 more)

### Community 62 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 63 - "IIntegrationEventOutbox"
Cohesion: 0.05
Nodes (31): Inventory.Application.StockReservations.DomainEventHandlers.v1, DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, IIntegrationEventOutbox, V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers (+23 more)

### Community 64 - "RolePolicyKind.Passing"
Cohesion: 0.18
Nodes (10): AggregatePolicyKind, Type, ClientPolicyKind, Type, IPolicyKind, Type, RolePolicyKind, RoleEntryJson (+2 more)

### Community 65 - "EmailOptions"
Cohesion: 0.09
Nodes (24): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+16 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.10
Nodes (13): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ProjectCompilation, LoadedProgram, WorkspaceLoader, EachItem (+5 more)

### Community 67 - "Setup.MapStockLevelsEndpoints"
Cohesion: 0.07
Nodes (19): Inventory.Endpoints.StockLevels.v1.DailyTotals, Setup, Response, CommittedReservations, CommittedUnits, Day, Endpoint, Endpoint (+11 more)

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.29
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "RequestBody"
Cohesion: 0.05
Nodes (39): Inventory.Endpoints.StockReservations.v1.Commit, Inventory.Endpoints.StockLevels.v1.Adjust, Request, Body, Id, RequestBody, Quantity, Reason (+31 more)

### Community 71 - "IIntegrationEventOutbox.Collect"
Cohesion: 0.07
Nodes (16): Notifications, IntegrationEvent, CreatedOn, Id, StockLowThresholdCrossedIntegrationEvent, StockLowThresholdRecoveredIntegrationEvent, StockReleaseReconcileRequestedIntegrationEvent, StockReservationCommittedIntegrationEvent (+8 more)

### Community 72 - "EffectKind"
Cohesion: 0.06
Nodes (30): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, NonEffect, NonEffectList, Entries, NonEffectDocument (+22 more)

### Community 73 - "JsonApiWarehouseGateway"
Cohesion: 0.15
Nodes (8): FormApiWarehouseGateway, HoldResult, JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 75 - "InterModuleRequestOptions"
Cohesion: 0.15
Nodes (9): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestOptionsValidator, InterModuleRequestHandlerDefinition (+1 more)

### Community 76 - "ProductId"
Cohesion: 0.09
Nodes (12): V1ProductCreatedDomainEvent, V1ProductDescriptionUpdatedDomainEvent, V1ProductNameUpdatedDomainEvent, V1ProductPriceDecreasedDomainEvent, V1ProductPriceIncreasedDomainEvent, V1ProductQuantityDecreasedDomainEvent, V1ProductQuantityIncreasedDomainEvent, V1ProductSkuAssignedDomainEvent (+4 more)

### Community 77 - "IEnumerable"
Cohesion: 0.11
Nodes (7): ConditionText, MethodResolver, Dependent, PersistenceModel, RowChange, RowChanges, ScheduledJobDiscovery

### Community 78 - "KeycloakOptions"
Cohesion: 0.05
Nodes (29): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+21 more)

### Community 79 - "BaseDbContext"
Cohesion: 0.13
Nodes (10): Persistence conventions, AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, BaseDbContext (+2 more)

### Community 80 - "Setup.AddModuleDbContext"
Cohesion: 0.10
Nodes (14): IDatabaseSeeder, Priority, IInboxCleanupTarget, ModuleName, ApplyAuditingInterceptor, ApplySearchLanguageInterceptor, Setup, InboxStore (+6 more)

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "IOptions"
Cohesion: 0.05
Nodes (41): Projections and reconciliation, IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration (+33 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.02
Nodes (81): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Products.v1.ListImports, Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, IAM.Endpoints.ApiKeys.v1.List, Inventory.Endpoints.WarehouseConnections.v1.My.Search, PaginationRequest, After (+73 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.16
Nodes (8): AuditableEntityConfiguration, JobRowConfiguration, StronglyTypedIdValueConverter, StockPushDirtyItemConfiguration, ProductConfiguration, ProductExportJobConfiguration, ProductImportJobConfiguration, StoreConfiguration

### Community 85 - "system_net"
Cohesion: 0.04
Nodes (14): IAM.Infrastructure.Auth.ApiKeys, Inventory.Domain.WarehouseConnections.Errors, IAM.Infrastructure.Keycloak.Representations, Common.Infrastructure.Storage, Inventory.Infrastructure.Gateway, IAM.Endpoints.ApiKeys, Common.Infrastructure.Resiliency, Inventory.Application.Gateway (+6 more)

### Community 86 - "ILogger"
Cohesion: 0.05
Nodes (8): AuditLogRetentionService, GlobalExceptionHandlingMiddleware, LoginCompletion, KeycloakTokenClient, StockBulkAdjustJobRunner, NotificationsHub, ProductExportJobRunner, ProductImportJobRunner

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.12
Nodes (9): ReferenceGenerators, BusinessGlossaryGenerator, Name, Options, ConfigurationsDirectory, OpenApiFile, OptionsDirectory, RealmFile (+1 more)

### Community 89 - "IReadOnlyList"
Cohesion: 0.10
Nodes (11): GrantedPermission, KeycloakUser, KeycloakUserPage, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, PermissionRepresentation, ResourceName (+3 more)

### Community 90 - "Dictionary"
Cohesion: 0.14
Nodes (10): TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames, Methods (+2 more)

### Community 91 - "NotificationPayload"
Cohesion: 0.15
Nodes (5): INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage, SignalRNotificationDispatcher

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 93 - "OutboxModule"
Cohesion: 0.13
Nodes (8): AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard, OutboxModule, ActivitySourceNames, MeterNames, Name, StartupPriority

### Community 94 - "ProductSummariesReconciliationJob"
Cohesion: 0.12
Nodes (7): ProjectionReconciliationOptions, MaxPages, PageSize, ProjectionReconciliationOptionsValidator, ProjectionReconciliationJob, ProductSummariesReconciliationJob, ProductSummariesReconciliationJobRegistrar

### Community 95 - "Endpoint.ApplyAsync"
Cohesion: 0.14
Nodes (11): DeprovisionUserRequest, DeprovisionUserResponse, VerifyEmailOtpRequest, VerifyEmailOtpResponse, VerifyEmailOtpResponseExtensions, DeprovisionUserRequestHandler, VerifyEmailOtpRequestHandler, Endpoint (+3 more)

### Community 96 - "StoreId"
Cohesion: 0.09
Nodes (10): V1StoreCreatedDomainEventHandlers, SimulateSomeBusinessHandler, StoreCreatedIntegrationEventPublishingHandler, V1StoreAddressUpdatedDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreCreatedDomainEvent, V1StoreDeactivatedDomainEvent, V1StoreDeactivatedWithStockOnHandDomainEvent (+2 more)

### Community 97 - "VerifyPhoneOtpResponse"
Cohesion: 0.21
Nodes (8): OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse, VerifyPhoneOtpResponseExtensions, VerifyPhoneOtpRequestHandler

### Community 98 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 99 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 100 - "SetPackageDimensions/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg (+3 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.09
Nodes (8): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, NotificationsTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 103 - "ModuleCatalogGenerator.Generate"
Cohesion: 0.15
Nodes (10): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant, GeneratedReference (+2 more)

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.18
Nodes (11): IAM.Endpoints.ApiKeys.v1.ListScopes, Response, Description, Endpoints, Mode, Name, Resource, ScopeEndpoint (+3 more)

### Community 105 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.05
Nodes (35): Common.Endpoints, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Common.Infrastructure.RateLimiting, Common.Application.Logging, Products.Infrastructure.RateLimiting, Common.Application.FeatureManagement, IAM.Endpoints.Otp (+27 more)

### Community 107 - "RouteGroupBuilder"
Cohesion: 0.08
Nodes (23): LogRedactionExtensions, LogRedactionMetadata, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Setup (+15 more)

### Community 108 - "SolutionReflection"
Cohesion: 0.13
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 109 - "Result"
Cohesion: 0.04
Nodes (17): CollectionExtensions, Result, Error, IsFailure, Success, SyncExtensions, ResultTelemetryExtensions, DbContextExtensions (+9 more)

### Community 110 - "Common.Domain"
Cohesion: 0.09
Nodes (8): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1, Common.Domain

### Community 111 - "ICaptchaService"
Cohesion: 0.14
Nodes (8): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, ICaptchaService, Response, ClientKey, CachedCaptchaService, DummyCaptchaService, NoCaptchaService, Setup

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.23
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "Setup.AddCustomSwagger"
Cohesion: 0.14
Nodes (5): ConfigureSwaggerOptions, FlagsEnumSchemaFilter, NullableReferenceSchemaFilter, ProblemDetailsSchemaFilter, StronglyTypedIdSchemaFilter

### Community 114 - "IlScanner"
Cohesion: 0.18
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 115 - "KeyedResiliencePipelines"
Cohesion: 0.16
Nodes (3): HttpClientKeyedExtensions, KeyedResiliencePipelines, WarehouseResiliencePipelines

### Community 116 - "IInterModuleRequest"
Cohesion: 0.18
Nodes (10): Localization, ResxLocalizationOptions, DefaultCulture, SupportedCultures, IInterModuleRequest, SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest (+2 more)

### Community 117 - "CurrentUser"
Cohesion: 0.09
Nodes (12): ApiKeyClients, CacheKeys, For, CurrentUser, BackgroundUserIdAsString, IdAsString, IsAuthenticated, Principal (+4 more)

### Community 118 - "CancellationToken"
Cohesion: 0.03
Nodes (9): IVariantFeatureManagerExtensions, IInboxStore, IEvent, CreatedOn, Id, WarehouseStockQuantity, Endpoint, HoldEnvelope (+1 more)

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
Nodes (8): IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Setup, Endpoint

### Community 124 - "BusinessGlossaryGenerator.Generate"
Cohesion: 0.15
Nodes (10): ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, BusinessGlossary, GlossaryEntry, ReferenceRun, SymbolKind, DomainEvent (+2 more)

### Community 125 - "ProductsOptions"
Cohesion: 0.29
Nodes (5): GetProductsPageRequest, GetProductsPageResponse, ProductPageItem, ProductSummariesReconciliationCursor, GetProductsPageRequestHandler

### Community 126 - "OptionsSource"
Cohesion: 0.06
Nodes (20): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+12 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "RecordFile"
Cohesion: 0.18
Nodes (8): EntryPointAudit, EntryPointCoverage, ModuleCount, Unrecorded, RecordedScenario, RecordFile, RecordFiles, Document

### Community 129 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.17
Nodes (3): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RateLimitingMiddleware

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.04
Nodes (25): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, Setup, Setup, Setup, Setup (+17 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.08
Nodes (23): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+15 more)

### Community 134 - "OpenApiOptions"
Cohesion: 0.20
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "NotificationsDbContext"
Cohesion: 0.13
Nodes (10): IntegrationEventOutbox, HasPending, AlertRecipient, Email, LastSeenOn, UserId, AlertRecipientConfiguration, NotificationsDbContext (+2 more)

### Community 137 - "HttpContext"
Cohesion: 0.10
Nodes (14): Rate limiting and resilience, CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator (+6 more)

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "PaginationResponse"
Cohesion: 0.09
Nodes (18): AuditLogDto, PaginationResponse, HasNext, HasPrevious, HasTotal, NextPageNumber, PreviousPageNumber, TotalPages (+10 more)

### Community 141 - "Type"
Cohesion: 0.16
Nodes (9): ModuleCatalogGenerator, Name, HostModel, DomainEvents, IntegrationEvents, Methods, Requests, Solution (+1 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 145 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 147 - "IApplicationBuilder"
Cohesion: 0.08
Nodes (19): Setup, IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, SecurityHeadersMiddleware (+11 more)

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "NotificationsModule.cs"
Cohesion: 0.04
Nodes (19): Common.Infrastructure.Modules, Notifications.Infrastructure.Devices, Products.Endpoints.Stores, Common.Endpoints.Versioning, Host, Notifications.Infrastructure.Telemetry, Host.Middlewares, Products.Endpoints (+11 more)

### Community 152 - "README (Boilerplate Overview)"
Cohesion: 0.26
Nodes (7): Project Instructions (CLAUDE.md), Connect a store to a warehouse system, Getting started, Queued work: accept, queue, poll, Troubleshooting, Your first requests, README (Boilerplate Overview)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.10
Nodes (18): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional, NetGsmSmsGateway, SendMessageBody, Msg, No (+10 more)

### Community 154 - "Reserve/Request.cs"
Cohesion: 0.24
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 155 - "StockBulkAdjustJobId"
Cohesion: 0.05
Nodes (18): IDbContext, AuditLog, ChangeTracker, Database, StockBulkAdjustRequestedIntegrationEvent, ProductImportRequestedIntegrationEvent, StockBulkAdjustJobId, Request (+10 more)

### Community 156 - "SmsOptions"
Cohesion: 0.05
Nodes (34): InventoryOptionsValidator, KeycloakOptionsValidator, OtpOptionsValidator, SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator, SignalROptions (+26 more)

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.20
Nodes (8): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "DomainEventConverter"
Cohesion: 0.18
Nodes (3): DomainEventConverter, IntegrationEventConverter, UtcDateTimeOffsetConverter

### Community 161 - "PolicyEvaluation"
Cohesion: 0.25
Nodes (5): Holders, PolicyEvaluation, Problems, Roles, RealmPolicy

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "RealmAuthorization"
Cohesion: 0.21
Nodes (7): RealmAuthorization, DecisionStrategy, Policies, Resources, Roles, RealmResource, RealmRole

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (73): AlertRecipientsOptionsValidator, AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator, BulkImportOptionsValidator (+65 more)

### Community 167 - "Result"
Cohesion: 0.04
Nodes (38): ICurrentUser, Id, IdAsString, Roles, SessionId, ISearchLanguageResolver, UniversalConfig, PersistenceQueryableExtensions (+30 more)

### Community 169 - "AuditableEntityResponse"
Cohesion: 0.06
Nodes (31): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, Endpoint, Response (+23 more)

### Community 171 - "AlertRecipientsReconciliationJob"
Cohesion: 0.17
Nodes (8): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, AlertRecipientsReconcileJobRegistrar, AlertRecipientsReconciliationJob

### Community 172 - "Store"
Cohesion: 0.06
Nodes (42): Products, ProductExportJob, FileName, ObjectKey, StoreId, Product, Attributes, Description (+34 more)

### Community 174 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 176 - "Endpoint.ReserveSeriesAsync"
Cohesion: 0.21
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReserveSeries, GetProductRequest, GetProductResponse, Endpoint, Response, Ids, GetProductRequestHandler

### Community 177 - "KeycloakTokenClient.RequestTokensAsync"
Cohesion: 0.08
Nodes (15): HttpContentJsonExtensions, DecisionRepresentation, Result, TokenErrorRepresentation, Error, ErrorDescription, TokenResponseRepresentation, AccessToken (+7 more)

### Community 179 - "SendPhoneOtpRequestHandler.HandleAsync"
Cohesion: 0.24
Nodes (5): SendPhoneOtpRequest, SendPhoneOtpResponse, Endpoint, Endpoint, SendPhoneOtpRequestHandler

### Community 180 - "ProductsOptions"
Cohesion: 0.14
Nodes (14): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+6 more)

### Community 181 - "RabbitMqOptions"
Cohesion: 0.14
Nodes (13): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+5 more)

### Community 182 - "StoreAccessReconciliationJob"
Cohesion: 0.17
Nodes (7): GetStoresPageRequest, GetStoresPageResponse, StorePageItem, StoreAccessReconciliationCursor, StoreAccessReconciliationJob, StoreAccessReconciliationJobRegistrar, GetStoresPageRequestHandler

### Community 183 - "ProductsDbContext"
Cohesion: 0.11
Nodes (8): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status

### Community 186 - "InterModuleRequestHandler"
Cohesion: 0.26
Nodes (5): IInterModuleRequestHandler, InterModuleRequestHandler, GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.32
Nodes (5): StockBulkAdjustRowError, BatchSummary, RowResult, Adjusted, SheetRow

### Community 188 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 189 - "ProductTemplateId"
Cohesion: 0.08
Nodes (19): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, ProductTemplate, Brand, Color, IsActive, Model (+11 more)

### Community 191 - "ChangeLowStockThreshold/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 192 - "Response"
Cohesion: 0.40
Nodes (3): Products.Endpoints.Stores.v1.Create, Response, Id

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
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, CreatedOn, Description, Id, Name, OwnerId

### Community 197 - "SetAttributes/Request.cs"
Cohesion: 0.19
Nodes (11): Products.Endpoints.Products.v1.My.SetAttributes, Request, AttributeItem, Name, Value, Body, Id, RequestBody (+3 more)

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
Cohesion: 0.18
Nodes (7): ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 203 - "CachingOptions.cs"
Cohesion: 0.15
Nodes (13): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+5 more)

### Community 205 - "Setup.MapApiKeysEndpoints"
Cohesion: 0.15
Nodes (7): ApiKeySecretResponse, Id, Key, Setup, Endpoint, Endpoint, Endpoint

### Community 210 - "BulkImportOptions"
Cohesion: 0.19
Nodes (6): ResultToResponseTransformer, RouteHandlerBuilderExtensions, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize

### Community 212 - "ResolveReadOnly/Request.cs"
Cohesion: 0.21
Nodes (9): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Request, Body, Id, RequestBody, ProviderReference, TargetStatus, RequestBodyValidator (+1 more)

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 214 - "StockBulkAdjustJob"
Cohesion: 0.17
Nodes (12): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+4 more)

### Community 215 - "Response"
Cohesion: 0.18
Nodes (9): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent, LastAccessAt (+1 more)

### Community 216 - "ApiKeyResponse"
Cohesion: 0.08
Nodes (19): ApiKeyScope, CreatedKeycloakApiKey, KeycloakApiKey, KeycloakApiKeyPage, NewKeycloakApiKey, ApiKeyMode, Platform, User (+11 more)

### Community 217 - "SecretProtector"
Cohesion: 0.15
Nodes (6): Secret protection, SecretGenerator, SecretProtector, Endpoint, RouteParameters, ConnectionId

### Community 218 - "IResxLocalizer"
Cohesion: 0.04
Nodes (48): RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, CommonValidations, Request, CaptchaToken, PhoneNumber, RequestValidator (+40 more)

### Community 219 - "BulkAdjust/Request.cs"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 220 - "Setup.AddNetGsm"
Cohesion: 0.23
Nodes (6): ISmsGateway, OtpTemplateConfiguration, DummySmsGateway, NoSmsGateway, Setup, ThrottledSmsGateway

### Community 221 - "ReleaseReconcileOutcome"
Cohesion: 0.25
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 222 - "ProductImportJob"
Cohesion: 0.15
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 223 - "Observed"
Cohesion: 0.14
Nodes (10): EffectAudit, Observed, Calls, DomainEvents, ErrorKeys, IntegrationEvents, Rows, ObservedRow (+2 more)

### Community 224 - "IServiceProvider"
Cohesion: 0.05
Nodes (16): IRecurringBackgroundJobs, DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, EventDispatcher, AuditLogRetentionJobRegistrar, RecurringJobDueGauge (+8 more)

### Community 225 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

### Community 227 - "FeatureFlags"
Cohesion: 0.29
Nodes (6): Feature flags, FeatureFlags, Checkout, IAM, Notifications, Products

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "Endpoint.ListSessions"
Cohesion: 0.32
Nodes (5): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, Endpoint, GetDeviceSessionsRequestHandler

### Community 230 - "Key decisions"
Cohesion: 0.17
Nodes (11): 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids, 8. Which entities get which layers (+3 more)

### Community 231 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 233 - "Approve/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "IKeycloakAdminClient"
Cohesion: 0.10
Nodes (18): UserSignedInIntegrationEvent, IInterModuleRequestClient, BindDeviceSessionRequest, BindDeviceSessionResponse, DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse, IKeycloakAdminClient, IKeycloakTokenClient (+10 more)

### Community 235 - "ProviderStatusSnapshot"
Cohesion: 0.29
Nodes (7): ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 236 - "StatusSnapshot"
Cohesion: 0.29
Nodes (7): StatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 237 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.AddProduct, Endpoint, Response, Id

### Community 238 - "IAM.Application.Captcha.Services"
Cohesion: 0.29
Nodes (4): IAM.Domain.Captcha, IAM.Infrastructure.Captcha.Services, IAM.Application.Captcha.Services, IAM.Infrastructure.Captcha

### Community 239 - "ReferenceGenerators.Authorization"
Cohesion: 0.25
Nodes (4): ReferenceGenerators.Authorization, ApiOperation, Route, ApiOperations

### Community 240 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.AddProduct, Endpoint, Response, Id

### Community 241 - "AuditLogEntryConfiguration"
Cohesion: 0.29
Nodes (3): AuditableEntityConfiguration, AuditLogEntryConfiguration, OutboxMessageConfig

### Community 242 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 243 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 244 - "IDecisionStrategy"
Cohesion: 0.29
Nodes (6): AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name

### Community 247 - "Request"
Cohesion: 0.22
Nodes (8): Request, Description, Name, Price, ProductTemplateId, Quantity, Sku, RequestValidator

### Community 250 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 251 - "TimeProvider"
Cohesion: 0.08
Nodes (20): BackgroundJobs, JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, ServiceAccountTokenProvider, Setup (+12 more)

### Community 252 - "ModulesOptions.cs"
Cohesion: 0.50
Nodes (3): ModulesOptions, EnabledModules, ModulesOptionsValidator

### Community 260 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 262 - "DatabaseOptions.cs"
Cohesion: 0.50
Nodes (3): DatabaseOptions, ConnectionString, DatabaseOptionsValidator

### Community 266 - "Request"
Cohesion: 0.25
Nodes (8): Request, Body, Id, RequestBody, Description, Name, Price, Quantity

### Community 269 - "RouteGroupBuilder"
Cohesion: 0.05
Nodes (37): RouteHandlerBuilderExtensions, Endpoint, Endpoint, Setup, Endpoint, Endpoint, Endpoint, Setup (+29 more)

### Community 270 - "PaginationQueryableExtensions"
Cohesion: 0.11
Nodes (8): PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie, ParameterReplacer

### Community 271 - "Response"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.Create, Endpoint, Response, Id

### Community 273 - "WarehouseProvider"
Cohesion: 0.15
Nodes (10): V1WarehouseConnectionCreatedDomainEventExtensions, WarehouseProvider, Dummy, FormApi, JsonApi, Request, ApiCredential, BaseUrl (+2 more)

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 276 - "ReserveSeries/Request.cs"
Cohesion: 0.43
Nodes (4): Request, Body, RequestBodyValidator, RequestValidator

### Community 279 - "JobStatus"
Cohesion: 0.33
Nodes (5): JobStatus, Failed, Queued, Running, Succeeded

### Community 280 - "Endpoint.MapEndpoint"
Cohesion: 0.40
Nodes (3): Products.Endpoints.ProductTemplates.v1.Create, Response, Id

### Community 281 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 282 - "SecurityHeadersOptions.cs"
Cohesion: 0.50
Nodes (3): SecurityHeadersOptions, Headers, SecurityHeadersOptionsValidator

### Community 283 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 286 - "Request"
Cohesion: 0.40
Nodes (4): Request, Id, ImageId, RequestValidator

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

### Community 292 - "Endpoint.DownloadExportAsync"
Cohesion: 0.26
Nodes (7): Endpoint, FileDownload, FileReference, FileRow, Request, Id, RequestValidator

### Community 293 - "Endpoint.VerifyOtp"
Cohesion: 0.20
Nodes (8): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, IssueVerificationTokenRequest, IssueVerificationTokenResponse, Endpoint, Response, EmailVerificationToken, IsRegistered, IssueVerificationTokenRequestHandler

### Community 294 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 295 - "RowOutcome"
Cohesion: 0.40
Nodes (5): RowOutcome, Created, Rejected, Unchanged, Updated

### Community 296 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 297 - "MovementTypeSnapshot"
Cohesion: 0.50
Nodes (4): MovementTypeSnapshot, Adjusted, Received, ReservationCommitted

### Community 298 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 299 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, ExpiresAt, Name, Scopes, RequestValidator

### Community 300 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 301 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 302 - "ProviderSnapshot"
Cohesion: 0.50
Nodes (4): ProviderSnapshot, Dummy, FormApi, JsonApi

### Community 304 - "Response"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, Response, IsRegistered

### Community 306 - "ObjectStorageRetryMode"
Cohesion: 0.67
Nodes (3): ObjectStorageRetryMode, Adaptive, Standard

### Community 309 - "RowOutcome"
Cohesion: 0.67
Nodes (3): RowOutcome, Adjusted, Rejected

### Community 316 - "Common.Domain.StronglyTypedIds"
Cohesion: 0.03
Nodes (29): Products.Endpoints.Stores.v1.GetApplication, Common.InterModuleRequests, Common.Domain.StronglyTypedIds, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Common.Infrastructure.Localization, Products.Endpoints.Products.v1.My.Get, Notifications.Infrastructure.Email.Brevo (+21 more)

### Community 323 - "fluentvalidation"
Cohesion: 0.05
Nodes (39): Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Inventory.Endpoints.StockLevels.v1.Receive, Inventory.Endpoints.StockReservations.v1.My.Search, Products.Endpoints.Stores.v1.Update, IAM.Domain.Users (+31 more)

## Knowledge Gaps
- **1394 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1389 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2096 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **88 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `DatabaseOptions.cs`, `OpenApiOptions`, `PushOptions`, `HttpContext`, `system_diagnostics`, `Common.Domain.ResultMonad`, `OutboxOptions.cs`, `ReverseProxyOptions`, `GeneratedRegex`, `system_text`, `NotificationsModule.cs`, `SecurityHeadersOptions.cs`, `SmsOptions`, `Host.Swagger`, `CustomValidator`, `microsoft_entityframeworkcore`, `Setup.ForwardedHeaders.cs`, `CaptchaOptions`, `RabbitMqOptions`, `Setup.Logger.cs`, `Common.Domain.StronglyTypedIds`, `EmailOptions`, `fluentvalidation`, `PersonalDataRedaction.cs`, `ResiliencyOptions`, `CachingOptions.cs`, `InterModuleRequestOptions`, `CorsOptions`, `system_net`, `IResxLocalizer`, `ProductSummariesReconciliationJob`, `Common.InterModuleRequests.Contracts`, `IAM.Application.Captcha.Services`, `IamModule.MapEndpoints`, `ModulesOptions.cs`?**
  _High betweenness centrality (0.056) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1394 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevel` be split into smaller, more focused modules?**
  _Cohesion score 0.06825396825396825 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `DateTimeOffset`, `ConstraintViolationExtensions.SaveChangesDetectingConflictAsync`, `DefaultIdType`, `WorkbookReader.ReadRows`, `Response`, `Result`, `IPrivateObjectStore`, `PaginationResponse`, `ProductImage`, `BrevoEmailGateway`, `ProductImportJobRunner.ReadSlice`, `OtpOptions`, `DomainEvent`, `NetGsmSmsGateway`, `StockBulkAdjustJobId`, `RowParser.Parse`, `Error`, `SmsOtpDispatchOutcome`, `Endpoint.DownloadExportAsync`, `ApplicationUserId`, `Endpoint.VerifyOtp`, `Result`, `Result`, `Endpoint.SearchAsync`, `Store`, `Endpoint.ReserveSeriesAsync`, `KeycloakTokenClient.RequestTokensAsync`, `IResult`, `SendPhoneOtpRequestHandler.HandleAsync`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `List`, `ProductTemplateId`, `ProductImportJobRunner.SaveBatchAsync`, `IIntegrationEventOutbox`, `Persistence conventions`, `ReCaptchaService`, `SecretProtector`, `NotificationPayload`, `Endpoint.ApplyAsync`, `StoreId`, `VerifyPhoneOtpResponse`, `Endpoint.ListSessions`, `IKeycloakAdminClient`, `ICaptchaService`, `CancellationToken`, `EmailOtpDispatchOutcome`?**
  _High betweenness centrality (0.035) - this node is a cross-community bridge._
- **Should `DateTimeOffset` be split into smaller, more focused modules?**
  _Cohesion score 0.030411850521826954 - nodes in this community are weakly interconnected._
- **Why does `CustomValidator` connect `CustomValidator` to `ObjectStorageOptions`, `DatabaseOptions.cs`, `OpenApiOptions`, `PushOptions`, `HttpContext`, `Response`, `OutboxOptions.cs`, `ReverseProxyOptions`, `Request`, `FullTextSearchOptions`, `ReserveSeries/Request.cs`, `WarehouseAddressPolicy`, `Request`, `SecurityHeadersOptions.cs`, `Reserve/Request.cs`, `SmsOptions`, `Request`, `Stores/v1/My/Update/Request.cs`, `Request`, `Request`, `Request`, `BackgroundJobsOptions`, `Endpoint.DownloadExportAsync`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `CaptchaOptions`, `RabbitMqOptions`, `Request`, `Request`, `ChangeLowStockThreshold/Request.cs`, `EmailOptions`, `fluentvalidation`, `SetAttributes/Request.cs`, `ResiliencyOptions`, `RequestBody`, `CachingOptions.cs`, `InterModuleRequestOptions`, `Request`, `PaginationRequest`, `ResolveReadOnly/Request.cs`, `CorsOptions`, `IResxLocalizer`, `BulkAdjust/Request.cs`, `Products/v1/Update/Request.cs`, `ProductSummariesReconciliationJob`, `Request`, `SendForEmail/Request.cs`, `SetPackageDimensions/Request.cs`, `Approve/Request.cs`, `Request`, `Request`, `IamModule.MapEndpoints`, `ModulesOptions.cs`?**
  _High betweenness centrality (0.029) - this node is a cross-community bridge._
- **Should `Common.Application.Options` be split into smaller, more focused modules?**
  _Cohesion score 0.036483093851824154 - nodes in this community are weakly interconnected._