# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-18)

## Corpus Check
- 985 files · ~218,812 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7706 nodes · 23589 edges · 333 communities (261 shown, 72 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 2081 edges (avg confidence: 0.83)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `9c420d88`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevel
- DateTimeOffset
- microsoft_extensions_logging
- IReadOnlyList
- ObservabilityOptions
- WarehouseConnectionId
- system_diagnostics
- IPrivateObjectStore
- Response
- Result
- Common.Domain.ResultMonad
- Evaluator
- ProductImage
- Response
- SendRequestBody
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
- Response
- OutboxMessage
- BackgroundJobsOptions
- ApplicationUserId
- microsoft_entityframeworkcore
- ClientRepresentation
- SmsOptions
- Result
- Tracer
- IInventoryDbContext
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
- KeyedResiliencePipelines
- AlertRecipientsReconciliationJob
- KeycloakAdminClient.GetUserSessionsAsync
- Cross-Module Reference Violation
- Request
- ProductImportJobRunner.SaveBatchAsync
- List
- InventoryDbContext
- Unreachable
- DefaultIdType
- PolicyEvaluation
- EmailOptions
- BehaviorTracer.Analysis
- Setup.MapStockLevelsEndpoints
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- RequestBody
- NotifyRoleOnCriticalAlertRaisedHandler
- EffectKind
- WarehouseHttpGateway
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
- Common.Infrastructure.Extensions
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- IReadOnlyList
- Dictionary
- NotificationPayload
- Products/v1/Update/Request.cs
- ReprotectWarehouseSecretsHandler
- ProductSummariesReconciliationJob
- IInterModuleRequestClient.SendAsync
- ProductExportJobRunner
- NotificationsTelemetry
- Response
- Request
- Store.RemoveProduct
- ScenarioAudit.Audits
- NotificationsTelemetry
- Newness
- Endpoint.EndpointsByScope
- Response
- Common.InterModuleRequests.Contracts
- RouteGroupBuilder
- SolutionReflection
- ApplicationUserId
- Common.Domain
- ICaptchaService
- AuthorizationOperationFilter.Apply
- Setup.AddCustomSwagger
- IlScanner
- ProductsDbContext
- AuditRun.Run
- CurrentUser
- CancellationToken
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- IamModule.MapEndpoints
- BulkImportOptions
- Stores/v1/Update/Request.cs
- OptionsSource
- WebhookDelivery
- RecordFile
- RateLimitingMiddleware.WriteTooManyRequestsToResponse
- docker-compose.yml (Base Stack)
- IServiceCollection
- ObjectStorageOptions
- NonEffectList
- PushOptions
- Receive/Request.cs
- HttpContext
- services
- mm.postgres
- TokenResponseRepresentation
- Type
- mm.rabbitmq
- Program.cs
- OutboxOptions.cs
- Response
- GeneratedRegex
- IApplicationBuilder
- Card
- JsonSerializerOptions
- Common.Application.Options
- Request
- README (Boilerplate Overview)
- NetGsmSmsGateway
- Reserve/Request.cs
- ProductImportJobRunner
- SmsOptions
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- Commit/Request.cs
- Setup.AddAuthInfrastructure
- Webhooks
- Host.Swagger
- SmsOtpDispatchOutcome
- RealmAuthorization
- CustomValidator
- ReservationStatus
- Result
- SourceComments.Render
- AuditableEntityResponse
- Notifications.Application/IAssemblyReference.cs
- Request
- StoreId
- StronglyTypedIdHelper.TryDeserialize
- RequestBody
- DatabaseSeederOrchestrator
- Response
- KeycloakTokenClient.RequestTokensAsync
- FlagsEnumDocumentFilter.CombinedValue
- SendEmailOtpRequestHandler.HandleAsync
- Response
- RabbitMqOptions
- StoreAccessReconciliationJob
- StockBulkAdjustJob
- ChunkEncodingFreeS3Client
- InterModuleRequestHandler
- StockBulkAdjustJobRunner.SaveBatchAsync
- Request
- Seeder
- Response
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
- ApiKeySecretResponse
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- RouteHandlerBuilderExtensions.TransformResultToNoContentResponse
- KeycloakPermissionRequirement
- ResolveReadOnly/Request.cs
- CorsOptions
- AuditLogOptions
- Response
- ApiKeyResponse
- SecretProtector
- IResxLocalizer
- BulkAdjust/Request.cs
- EntryPointAudit.Of
- ReleaseReconcileOutcome
- ProductImportJob
- Observed
- IRecurringBackgroundJobs
- PaginationCursor
- DisableChunkEncodingHandler
- FeatureFlags
- SendForEmail/Request.cs
- Endpoint.ListSessions
- Key decisions
- ProjectionUpsertOutcome
- SearchLanguageResolver
- Approve/Request.cs
- Endpoint.RegisterAsync
- ProviderStatusSnapshot
- StatusSnapshot
- Endpoint.MapEndpoint
- IAM.Application.Captcha.Services
- ReferenceGenerators.Authorization
- Endpoint.MapEndpoint
- DevicesOptions
- Response
- Request
- HealthCheckOptions
- PathConditions.Around
- PersonalDataRedaction
- Request
- IAM.Domain
- StronglyTypedIdBinder.cs
- EmailOtpDispatchOutcome
- TimeProvider
- StockReservation.ResolveReadOnly
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- Request
- Response
- DatabaseOptions.cs
- ProviderStatusResolution
- StockBulkAdjustJobRunner
- Inventory.Application/IAssemblyReference.cs
- Request
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- RouteHandlerBuilderExtensions.RequireScope
- PaginationQueryableExtensions
- Response
- Request
- WarehouseProvider
- ReverseProxyOptions
- Request
- Request
- Request
- RouteParameters
- Request
- Request
- Request
- SecurityHeadersOptions.cs
- Response
- FormulaGuard
- Request
- Request
- V1StockReservationProviderStatusMirroredDomainEventExtensions.ToMirroredSnapshot
- ProvisionUserRequestHandler
- Request
- RequestBody
- Request
- Request
- IInterModuleRequest
- Response
- SendErrorBody
- Request
- Request
- Request
- Request
- Request
- Response
- ObjectStorageRetryMode
- KeycloakPaths
- DeviceSessionConstants.cs
- StockReservations/Constants.cs
- ProductTemplates/Constants.cs
- system_text_json_serialization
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

## Communities (333 total, 72 thin omitted)

### Community 0 - "StockLevel"
Cohesion: 0.08
Nodes (26): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+18 more)

### Community 1 - "DateTimeOffset"
Cohesion: 0.04
Nodes (35): ServiceAccountTokenCache, AccessToken, ExpiresAt, V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent, V1StockReservationReleaseAttemptAbandonedDomainEvent, V1StockReservationReleaseAttemptConfirmedDomainEvent (+27 more)

### Community 2 - "microsoft_extensions_logging"
Cohesion: 0.05
Nodes (36): Inventory.Domain.WebhookDeliveries, Inventory.Application.WarehouseConnections, Common.Application.Persistence.Inbox, Inventory.Infrastructure.InterModuleRequestHandlers, Inventory.Application.Persistence, Inventory.Domain.StockCounters, Inventory.Application.ProductSummaries, Inventory.Application.IntegrationEventHandlers (+28 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.09
Nodes (21): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, ScheduledJobDiscovery, CardWriter, BehaviorCard, BehaviorCardsDocument (+13 more)

### Community 5 - "ObservabilityOptions"
Cohesion: 0.09
Nodes (16): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+8 more)

### Community 6 - "WarehouseConnectionId"
Cohesion: 0.06
Nodes (22): Dirty set and lease, StockPushDueIntegrationEvent, CoalesceKey, IWarehouseGateway, WarehouseStockQuantity, StockLevelId, WarehouseConnection, BaseUrl (+14 more)

### Community 7 - "system_diagnostics"
Cohesion: 0.05
Nodes (10): IAM.Infrastructure.Auth.ApiKeys, BackgroundJobs.Telemetry, BackgroundJobs, Common.Infrastructure.Auth.Services, IAM.Infrastructure.Auth, Notifications.Infrastructure.Hubs, Inventory.Endpoints.StockLevels.v1.BulkAdjust, Notifications.Application.Hubs (+2 more)

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.04
Nodes (17): Object storage, IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore (+9 more)

### Community 9 - "Response"
Cohesion: 0.08
Nodes (21): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, ProductAttribute, Response, Attributes, AvailableQuantity, Description (+13 more)

### Community 10 - "Result"
Cohesion: 0.04
Nodes (8): IBackgroundJobs, OtpCacheEntry, FeatureFlagResultExtensions, AsyncExtensions, SyncExtensions, BackgroundJobsService, StockCounterWriter, ProductsSearchCacheExtensions

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (40): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Endpoints.StockLevels.v1.Search, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Common.Application.Search, Products.Endpoints.Stores, IAM.Endpoints.ApiKeys.v1.RotateSecret (+32 more)

### Community 12 - "Evaluator"
Cohesion: 0.09
Nodes (13): ConditionText, Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice (+5 more)

### Community 13 - "ProductImage"
Cohesion: 0.14
Nodes (12): V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage, ContentType, ObjectKey, ProductId, SizeBytes, ProductImageId (+4 more)

### Community 14 - "Response"
Cohesion: 0.06
Nodes (38): IAM.Endpoints.Users.VersionNeutral.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email, Enabled (+30 more)

### Community 15 - "SendRequestBody"
Cohesion: 0.22
Nodes (9): SendContact, Email, Name, SendRequestBody, HtmlContent, Sender, Subject, TextContent (+1 more)

### Community 16 - "InventoryDbContext"
Cohesion: 0.08
Nodes (26): StoreDailyStockTotal, CommittedReservations, CommittedUnits, Day, StoreId, StockLevel, LastMovementSequence, LowStockThreshold (+18 more)

### Community 17 - "OtpOptions"
Cohesion: 0.08
Nodes (19): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+11 more)

### Community 18 - "ResultToResponseTransformer.cs"
Cohesion: 0.10
Nodes (7): Common.Application.EndpointFilters, ProblemResponse, ResultToAcceptedResponseTransformer, ResultToCreatedResponseTransformer, ResultToResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter

### Community 19 - "system_text"
Cohesion: 0.09
Nodes (5): Notifications.Application.Sms, Products.Infrastructure.Spreadsheets, Notifications.Infrastructure.Sms, Products.Infrastructure.Caching, Notifications.Infrastructure.Sms.NetGsm

### Community 20 - "FullTextSearchOptions"
Cohesion: 0.20
Nodes (11): Full-Text Search, Gotchas, Non-goals, The problem, What the options control, and what they do not, FullTextSearchOptions, CultureToConfig, DefaultConfig (+3 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.05
Nodes (19): Observability, LogRedaction, None, QueryString, RequestBody, ResponseBody, RequestResponseBodyLoggingMiddleware, BoundedCaptureStream (+11 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.08
Nodes (20): AlertRecipient, Email, LastSeenOn, UserId, DeviceRegistration, ClientId, DeviceId, DeviceName (+12 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.04
Nodes (60): Adding a module or a feature, CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify (+52 more)

### Community 24 - "DomainEvent"
Cohesion: 0.05
Nodes (30): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+22 more)

### Community 25 - "InventoryOptions"
Cohesion: 0.05
Nodes (36): InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays, MaxOccurrencesPerSeries (+28 more)

### Community 26 - "Platform building blocks"
Cohesion: 0.17
Nodes (8): IAM, Transactional outbox and inbox, StatelessInboxStore, Instance, ICoalescableIntegrationEvent, CoalesceKey, StoreApprovedIntegrationEvent, AssignStoreOwnerRoleOnStoreApprovedHandler

### Community 27 - "Baseline"
Cohesion: 0.16
Nodes (12): Findings, Baseline, Count, Document, Lines, Path, Section, TracerGaps (+4 more)

### Community 28 - "Endpoint.PageMovementsAsync"
Cohesion: 0.22
Nodes (6): ActorNames, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, UserDisplayCacheEntry

### Community 30 - "Error"
Cohesion: 0.05
Nodes (31): Inventory.Domain.StockLevels.Errors, Error, Key, ParameterName, StatusCode, SubErrors, Value, IResult (+23 more)

### Community 31 - "EntryPoints.Of"
Cohesion: 0.23
Nodes (4): EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint

### Community 32 - "IDbContext"
Cohesion: 0.12
Nodes (8): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, ConstraintViolationExtensions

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
Nodes (21): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, RequestLoggingOptions, ExcludedPathPrefixes (+13 more)

### Community 37 - "ApplicationUserId"
Cohesion: 0.07
Nodes (29): CredentialRepresentation, Temporary, Type, Value, ErrorRepresentation, Error, ErrorDescription, ErrorMessage (+21 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.03
Nodes (51): Common.Infrastructure.Persistence.Inbox, Products.Infrastructure.Persistence, IAM.Endpoints.Users.VersionNeutral.Search, Products.Endpoints.Stores.v1.GetApplication, Products.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Persistence.Seeding, Products.Application.Exports, Inventory.Infrastructure.IntegrationEventHandlers (+43 more)

### Community 39 - "ClientRepresentation"
Cohesion: 0.09
Nodes (20): KeycloakApiKey, KeycloakApiKeyPage, ClientRepresentation, Attributes, ClientId, Enabled, Id, Name (+12 more)

### Community 40 - "SmsOptions"
Cohesion: 0.10
Nodes (21): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+13 more)

### Community 41 - "Result"
Cohesion: 0.17
Nodes (4): Result, Error, IsFailure, Value

### Community 42 - "Tracer"
Cohesion: 0.10
Nodes (10): Subject, MethodResolver, Tracer, Run, Effects, Stack, Suppressed, Visits (+2 more)

### Community 43 - "IInventoryDbContext"
Cohesion: 0.06
Nodes (34): PaginationResponse, HasNext, HasPrevious, HasTotal, NextPageNumber, PreviousPageNumber, TotalPages, ISearchLanguageResolver (+26 more)

### Community 44 - "IReadOnlyList"
Cohesion: 0.19
Nodes (9): AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry, RouteRef, ScopeEntry, AuthorizationMatrixGenerator (+1 more)

### Community 45 - "OutboxOptions"
Cohesion: 0.05
Nodes (32): How modules fit together, Modules, Outbox, OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup (+24 more)

### Community 46 - "ProcessedMessage"
Cohesion: 0.12
Nodes (13): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, AuditableEntity, AuditableEntity, Id, CreatedBy (+5 more)

### Community 48 - "Request"
Cohesion: 0.29
Nodes (7): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord

### Community 49 - "ProgramIndex"
Cohesion: 0.10
Nodes (10): ErrorKeys, HandlerEntry, Implementation, MethodBody, ProgramIndex, AllHandlers, Bodies, Errors (+2 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "Response"
Cohesion: 0.15
Nodes (11): ProductExportJobId, Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn (+3 more)

### Community 52 - "CaptchaOptions"
Cohesion: 0.15
Nodes (13): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+5 more)

### Community 53 - "Setup.AddNotificationsSignalR"
Cohesion: 0.13
Nodes (5): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup, Setup, SubjectUserIdProvider

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.09
Nodes (8): Rate limiting and resilience, RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration, KeyedResiliencePipelines, WarehouseOutcomeUnknownException

### Community 55 - "AlertRecipientsReconciliationJob"
Cohesion: 0.27
Nodes (5): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, AlertRecipientsCursor, AlertRecipientsReconciliationJob

### Community 56 - "KeycloakAdminClient.GetUserSessionsAsync"
Cohesion: 0.16
Nodes (10): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, KeycloakUserSession, GetActiveSessionIdsRequestHandler, UserSessionRepresentation, Id, IpAddress (+2 more)

### Community 58 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 59 - "ProductImportJobRunner.SaveBatchAsync"
Cohesion: 0.12
Nodes (15): ProductImportRowError, BatchSummary, RowOutcome, Created, Rejected, Unchanged, Updated, RowResult (+7 more)

### Community 60 - "List"
Cohesion: 0.10
Nodes (7): ApiKeyFormat, KeycloakAdminClient, ClientRoleRepresentation, Attributes, Description, Id, Name

### Community 61 - "InventoryDbContext"
Cohesion: 0.11
Nodes (14): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+6 more)

### Community 62 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 63 - "DefaultIdType"
Cohesion: 0.03
Nodes (56): Inventory, Projections and reconciliation, DomainEventHandlerBase, IIntegrationEventOutbox, IntegrationEventOutbox, HasPending, IntegrationEvent, CreatedOn (+48 more)

### Community 64 - "PolicyEvaluation"
Cohesion: 0.08
Nodes (22): ReferenceGenerators.Authorization, AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name, Holders (+14 more)

### Community 65 - "EmailOptions"
Cohesion: 0.09
Nodes (24): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+16 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.09
Nodes (13): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ProjectCompilation, LoadedProgram, WorkspaceLoader, EachItem (+5 more)

### Community 67 - "Setup.MapStockLevelsEndpoints"
Cohesion: 0.06
Nodes (22): Inventory.Endpoints.StockLevels.v1.DailyTotals, Setup, Endpoint, Endpoint, Response, CommittedReservations, CommittedUnits, Day (+14 more)

### Community 68 - "Persistence conventions"
Cohesion: 0.08
Nodes (12): Persistence conventions, ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm (+4 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.09
Nodes (8): ImageSignature, HmacSignatureVerifier, WarehouseAddressPolicy, Setup, WarehouseAddressRefusedException, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "RequestBody"
Cohesion: 0.06
Nodes (29): Inventory.Endpoints.StockLevels.v1.Adjust, Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, Quantity, Reason (+21 more)

### Community 71 - "NotifyRoleOnCriticalAlertRaisedHandler"
Cohesion: 0.12
Nodes (12): Notifications, AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, StockLowThresholdCrossedIntegrationEvent (+4 more)

### Community 72 - "EffectKind"
Cohesion: 0.07
Nodes (25): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, CandidateKind, GatewayLikeInterface, HttpClientUser, MakerOfListedObjects (+17 more)

### Community 73 - "WarehouseHttpGateway"
Cohesion: 0.07
Nodes (12): HttpClientKeyedExtensions, FormApiWarehouseGateway, HoldEnvelope, HoldResult, JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody (+4 more)

### Community 75 - "InterModuleRequestOptions"
Cohesion: 0.12
Nodes (11): Inter-module requests, InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestHandlerDefinition (+3 more)

### Community 76 - "ProductId"
Cohesion: 0.05
Nodes (28): GetProductRequest, GetProductResponse, V1ProductDescriptionUpdatedDomainEvent, V1ProductNameUpdatedDomainEvent, V1ProductPriceDecreasedDomainEvent, V1ProductPriceIncreasedDomainEvent, V1ProductQuantityDecreasedDomainEvent, V1ProductQuantityIncreasedDomainEvent (+20 more)

### Community 77 - "IEnumerable"
Cohesion: 0.16
Nodes (5): Dependent, Holder, PersistenceModel, RowChange, RowChanges

### Community 78 - "KeycloakOptions"
Cohesion: 0.08
Nodes (24): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+16 more)

### Community 79 - "BaseDbContext"
Cohesion: 0.15
Nodes (9): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, BaseDbContext, AuditLog (+1 more)

### Community 80 - "Setup.AddModuleDbContext"
Cohesion: 0.10
Nodes (12): IDatabaseSeeder, Priority, IInboxCleanupTarget, ModuleName, ApplyAuditingInterceptor, ApplySearchLanguageInterceptor, Setup, InboxStore (+4 more)

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "IOptions"
Cohesion: 0.04
Nodes (34): ConcurrencyConfiguratorExtensions, IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration (+26 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.03
Nodes (76): Products.Endpoints.Products.v1.ListImports, Inventory.Endpoints.StockReservations.v1.My.Search, Products.Endpoints.Stores.v1.My.AuditLog, IAM.Endpoints.ApiKeys.v1.List, Inventory.Endpoints.WarehouseConnections.v1.My.Search, PaginationRequest, After, IncludeTotal (+68 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.15
Nodes (10): AuditableEntityConfiguration, JobRowConfiguration, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StockLevelConfiguration, StockReservationConfiguration, WarehouseConnectionConfiguration, ProductConfiguration (+2 more)

### Community 85 - "Common.Infrastructure.Extensions"
Cohesion: 0.15
Nodes (7): Common.Infrastructure.RateLimiting, Products.Infrastructure.RateLimiting, Common.Infrastructure.Extensions, IAM.Infrastructure.RateLimiting, Inventory.Infrastructure.RateLimiting, Policies, RateLimitingConstants

### Community 86 - "ILogger"
Cohesion: 0.04
Nodes (24): EventDispatcher, AuditLogRetentionJobRegistrar, AuditLogRetentionService, AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard, OutboxSaveHelper, GlobalExceptionHandlingMiddleware (+16 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.06
Nodes (24): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, CatalogModule, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator (+16 more)

### Community 89 - "IReadOnlyList"
Cohesion: 0.11
Nodes (7): KeycloakUser, KeycloakUserPage, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, Options, Options

### Community 90 - "Dictionary"
Cohesion: 0.14
Nodes (10): TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames, Methods (+2 more)

### Community 91 - "NotificationPayload"
Cohesion: 0.12
Nodes (9): SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, INotificationDispatcher, INotificationsClient, NotificationPayload, SignalRNotificationDispatcher (+1 more)

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 93 - "ReprotectWarehouseSecretsHandler"
Cohesion: 0.15
Nodes (4): WarehouseSecretsReprotectRequestedIntegrationEvent, ReprotectWarehouseSecretsHandler, WarehouseSecretReprotectSweepJobRegistrar, WarehouseSecretReprotectSweepService

### Community 94 - "ProductSummariesReconciliationJob"
Cohesion: 0.10
Nodes (11): ProjectionReconciliationOptions, MaxPages, PageSize, ProjectionReconciliationJob, GetProductsPageRequest, GetProductsPageResponse, ProductPageItem, ProductSummariesReconciliationCursor (+3 more)

### Community 95 - "IInterModuleRequestClient.SendAsync"
Cohesion: 0.11
Nodes (11): ResultTelemetryExtensions, DeprovisionUserRequest, DeprovisionUserResponse, DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse, Endpoint, Endpoint, DeprovisionUserRequestHandler (+3 more)

### Community 96 - "ProductExportJobRunner"
Cohesion: 0.25
Nodes (3): ProductExportJobRunner, ExportPageRequest, ExportRow

### Community 98 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 99 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 100 - "Store.RemoveProduct"
Cohesion: 0.14
Nodes (9): V1ProductImagesRemovedWithProductDomainEventHandlers, ProductImageObjectsOrphanedIntegrationEventPublishingHandler, ProductSnapshot, V1ProductAddedToStoreDomainEventExtensions, V1ProductImagesRemovedWithProductDomainEvent, V1ProductRemovedFromStoreDomainEvent, ProductSnapshot, V1ProductRemovedFromStoreDomainEventExtensions (+1 more)

### Community 101 - "ScenarioAudit.Audits"
Cohesion: 0.17
Nodes (5): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, StaleScenarioAudit

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.15
Nodes (7): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.12
Nodes (12): IAM.Endpoints.ApiKeys.v1.ListScopes, Endpoint, Response, Description, Endpoints, Mode, Name, Resource (+4 more)

### Community 105 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.04
Nodes (31): Notifications.Application.Otp, Common.Endpoints, Inventory.Domain.WarehouseConnections.Errors, IAM.Infrastructure.Keycloak.Representations, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Common.Application.Caching, IAM.Endpoints.Otp (+23 more)

### Community 107 - "RouteGroupBuilder"
Cohesion: 0.07
Nodes (26): LogRedactionExtensions, LogRedactionMetadata, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+18 more)

### Community 108 - "SolutionReflection"
Cohesion: 0.13
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 109 - "ApplicationUserId"
Cohesion: 0.07
Nodes (12): ApplicationUserId, IsEmpty, Value, BackgroundUserContext, UserId, Id, IKeycloakAdminClient, UpdateKeycloakUser (+4 more)

### Community 110 - "Common.Domain"
Cohesion: 0.07
Nodes (12): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Inventory.Application.StockReservations.DomainEventHandlers.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1 (+4 more)

### Community 111 - "ICaptchaService"
Cohesion: 0.12
Nodes (6): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, Response, ClientKey, CachedCaptchaService, DummyCaptchaService, NoCaptchaService

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.26
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "Setup.AddCustomSwagger"
Cohesion: 0.09
Nodes (13): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+5 more)

### Community 114 - "IlScanner"
Cohesion: 0.18
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 115 - "ProductsDbContext"
Cohesion: 0.14
Nodes (12): ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateConfiguration, ProductsDbContext (+4 more)

### Community 116 - "AuditRun.Run"
Cohesion: 0.18
Nodes (5): AuditInput, AuditResult, AuditRun, EntryNames, Report

### Community 117 - "CurrentUser"
Cohesion: 0.21
Nodes (8): ApiKeyClients, CurrentUser, BackgroundUserIdAsString, IdAsString, IsAuthenticated, Principal, Roles, SessionId

### Community 118 - "CancellationToken"
Cohesion: 0.04
Nodes (6): IVariantFeatureManagerExtensions, ApiKeyIdRequest, Id, EmailMessage, PushMessage, SmsMessage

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
Cohesion: 0.13
Nodes (8): IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Setup, Endpoint

### Community 124 - "BulkImportOptions"
Cohesion: 0.14
Nodes (9): Products.Endpoints.Products.v1.AddImage, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, Response, Id (+1 more)

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.19
Nodes (10): Products.Endpoints.Stores.v1.Update, Request, Body, Id, RequestBody, Address, Description, Name (+2 more)

### Community 126 - "OptionsSource"
Cohesion: 0.06
Nodes (20): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+12 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "RecordFile"
Cohesion: 0.31
Nodes (4): RecordedScenario, RecordFile, RecordFiles, Document

### Community 129 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.14
Nodes (4): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RetryAfterHeaderExtensions, RateLimitingMiddleware

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.04
Nodes (27): Setup, Setup, Setup, Setup, Setup, Setup, Setup, Setup (+19 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.09
Nodes (22): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+14 more)

### Community 134 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "Receive/Request.cs"
Cohesion: 0.21
Nodes (9): Inventory.Endpoints.StockLevels.v1.Receive, Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator (+1 more)

### Community 137 - "HttpContext"
Cohesion: 0.10
Nodes (14): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator, RequestBodyLimitMetadata (+6 more)

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "TokenResponseRepresentation"
Cohesion: 0.17
Nodes (11): DecisionRepresentation, Result, PermissionRepresentation, ResourceName, Scopes, TokenResponseRepresentation, AccessToken, ExpiresIn (+3 more)

### Community 141 - "Type"
Cohesion: 0.12
Nodes (15): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogRequest, ModuleCatalog, Participant, ModuleCatalogGenerator, Name (+7 more)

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
Cohesion: 0.13
Nodes (8): Setup, NotificationsModule, ActivitySourceNames, MeterNames, Name, StartupPriority, Setup, Setup

### Community 148 - "Card"
Cohesion: 0.27
Nodes (5): Card, CardEffect, CardRoute, CardsFile, Document

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "Common.Application.Options"
Cohesion: 0.02
Nodes (54): Common.Infrastructure.Modules, Common.Infrastructure.Persistence, Common.InterModuleRequests, Notifications.Infrastructure.Devices, Notifications.Application.Push, Inventory.Endpoints, Common.Endpoints.Versioning, Notifications.Infrastructure.Email (+46 more)

### Community 151 - "Request"
Cohesion: 0.29
Nodes (6): Request, ApiCredential, BaseUrl, Provider, StoreId, RequestValidator

### Community 152 - "README (Boilerplate Overview)"
Cohesion: 0.26
Nodes (7): Project Instructions (CLAUDE.md), Connect a store to a warehouse system, Getting started, Queued work: accept, queue, poll, Troubleshooting, Your first requests, README (Boilerplate Overview)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.10
Nodes (18): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional, NetGsmSmsGateway, SendMessageBody, Msg, No (+10 more)

### Community 154 - "Reserve/Request.cs"
Cohesion: 0.24
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 155 - "ProductImportJobRunner"
Cohesion: 0.11
Nodes (12): Authorization, Caching, Job rows, Options and configuration, Platform building blocks, Results and errors, IBackgroundUserContext, UserId (+4 more)

### Community 156 - "SmsOptions"
Cohesion: 0.09
Nodes (14): CaptchaOptionsValidator, InventoryOptionsValidator, KeycloakOptionsValidator, OtpOptionsValidator, SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator (+6 more)

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.16
Nodes (9): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable (+1 more)

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "Commit/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockReservations.v1.Commit, Request, Body, Id, RequestBody, ProviderReference, RequestBodyValidator, RequestValidator

### Community 160 - "Setup.AddAuthInfrastructure"
Cohesion: 0.13
Nodes (4): ApiKeyBearer, JwtBearerConfigureOptions, KeycloakPermissionPolicyProvider, Setup

### Community 161 - "Webhooks"
Cohesion: 0.24
Nodes (4): Webhooks, SecretGenerator, ProviderStatusMap, ReservationStatusTransitions

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "RealmAuthorization"
Cohesion: 0.22
Nodes (7): RealmAuthorization, DecisionStrategy, Policies, Resources, Roles, RealmResource, RealmRole

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (68): AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, FullTextSearchOptionsValidator, InterModuleRequestOptionsValidator, JobHousekeepingOptionsValidator, ModulesOptions, EnabledModules (+60 more)

### Community 166 - "ReservationStatus"
Cohesion: 0.22
Nodes (7): ReservationStatus, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 167 - "Result"
Cohesion: 0.05
Nodes (25): ICurrentUser, Id, IdAsString, Roles, SessionId, CollectionExtensions, Result, Error (+17 more)

### Community 169 - "AuditableEntityResponse"
Cohesion: 0.06
Nodes (30): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, WarehouseConnectionResponse, BaseUrl (+22 more)

### Community 171 - "Request"
Cohesion: 0.22
Nodes (8): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken, RequestValidator

### Community 172 - "StoreId"
Cohesion: 0.08
Nodes (20): Products, SimulateSomeBusinessHandler, V1ProductAddedToStoreDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreApprovedDomainEvent, V1StoreCreatedDomainEvent, V1StoreDescriptionUpdatedDomainEvent, V1StoreNameUpdatedDomainEvent (+12 more)

### Community 174 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 176 - "Response"
Cohesion: 0.06
Nodes (22): Inventory.Endpoints.StockReservations.v1.ReserveSeries, Inventory.Endpoints.StockReservations.v1.Reserve, Setup, Endpoint, Response, HasPendingReleaseAttempt, Id, IsReadOnly (+14 more)

### Community 177 - "KeycloakTokenClient.RequestTokensAsync"
Cohesion: 0.09
Nodes (10): IKeycloakPermissionClient, GrantedPermission, GrantedPermissionReader, GrantedPermissionSet, AccessTokenReader, HttpContentJsonExtensions, KeycloakPermissionClient, TokenErrorRepresentation (+2 more)

### Community 179 - "SendEmailOtpRequestHandler.HandleAsync"
Cohesion: 0.11
Nodes (12): Localization, CacheKeys, For, ResxLocalizationOptions, DefaultCulture, SupportedCultures, SendEmailOtpRequest, SendEmailOtpResponse (+4 more)

### Community 180 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 181 - "RabbitMqOptions"
Cohesion: 0.17
Nodes (12): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+4 more)

### Community 182 - "StoreAccessReconciliationJob"
Cohesion: 0.09
Nodes (21): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+13 more)

### Community 183 - "StockBulkAdjustJob"
Cohesion: 0.05
Nodes (30): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+22 more)

### Community 186 - "InterModuleRequestHandler"
Cohesion: 0.33
Nodes (4): GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler, PackageDimensionsResponse

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.14
Nodes (11): StockBulkAdjustRowError, AdjustmentRow, RowParser, BatchSummary, RowOutcome, Adjusted, Rejected, RowResult (+3 more)

### Community 188 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 189 - "Seeder"
Cohesion: 0.22
Nodes (4): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, Seeder

### Community 190 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, Description, Name, OwnerId, ProductCount, Status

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
Cohesion: 0.18
Nodes (7): PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute

### Community 196 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, CreatedOn, Description, Id, Name, OwnerId

### Community 197 - "SetAttributes/Request.cs"
Cohesion: 0.19
Nodes (11): Products.Endpoints.Products.v1.My.SetAttributes, Request, AttributeItem, Name, Value, Body, Id, RequestBody (+3 more)

### Community 198 - "ResiliencyOptions"
Cohesion: 0.07
Nodes (24): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+16 more)

### Community 199 - "Pagination and search"
Cohesion: 0.42
Nodes (3): Pagination and search, LikePattern, TrigramIndexExtensions

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.17
Nodes (7): ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 203 - "CachingOptions.cs"
Cohesion: 0.15
Nodes (13): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+5 more)

### Community 205 - "ApiKeySecretResponse"
Cohesion: 0.50
Nodes (3): ApiKeySecretResponse, Id, Key

### Community 210 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.08
Nodes (14): ResultToResponseTransformer, RouteHandlerBuilderExtensions, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+6 more)

### Community 211 - "KeycloakPermissionRequirement"
Cohesion: 0.24
Nodes (3): KeycloakPermission, KeycloakPermissionRequirement, Permission

### Community 212 - "ResolveReadOnly/Request.cs"
Cohesion: 0.31
Nodes (6): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Request, Body, Id, RequestBodyValidator, RequestValidator

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 214 - "AuditLogOptions"
Cohesion: 0.29
Nodes (6): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator

### Community 215 - "Response"
Cohesion: 0.17
Nodes (10): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Endpoint, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent (+2 more)

### Community 216 - "ApiKeyResponse"
Cohesion: 0.07
Nodes (25): ApiKeyScope, CreatedKeycloakApiKey, IKeycloakApiKeyStore, NewKeycloakApiKey, UpdateKeycloakApiKey, ApiKeyMode, Platform, User (+17 more)

### Community 217 - "SecretProtector"
Cohesion: 0.15
Nodes (8): Secret protection, SecretProtector, WebhookRoute, Endpoint, Response, Id, WebhookPath, WebhookSecret

### Community 218 - "IResxLocalizer"
Cohesion: 0.04
Nodes (46): IAM.Endpoints.Otp.VersionNeutral.SendForLogin, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, CommonValidations, Request, CaptchaToken (+38 more)

### Community 219 - "BulkAdjust/Request.cs"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 220 - "EntryPointAudit.Of"
Cohesion: 0.43
Nodes (4): EntryPointAudit, EntryPointCoverage, ModuleCount, Unrecorded

### Community 221 - "ReleaseReconcileOutcome"
Cohesion: 0.20
Nodes (8): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Endpoint, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 222 - "ProductImportJob"
Cohesion: 0.07
Nodes (25): Products.Endpoints.ProductTemplates.v1.Create, ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated (+17 more)

### Community 223 - "Observed"
Cohesion: 0.16
Nodes (9): EffectAudit, Observed, Calls, DomainEvents, ErrorKeys, IntegrationEvents, Rows, ObservedRow (+1 more)

### Community 224 - "IRecurringBackgroundJobs"
Cohesion: 0.06
Nodes (9): IRecurringBackgroundJobs, JobMetricsFilter, RecurringBackgroundJobsService, RecurringJobDue, RecurringJobDueGauge, SkipOverlappingRecurringJobFilter, StockPushSweepJobRegistrar, StockReleaseReconcileSweepJobRegistrar (+1 more)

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
Cohesion: 0.18
Nodes (9): IInterModuleRequestHandler, InterModuleRequestHandler, DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, INotificationsDbContext, AlertRecipients, DeviceRegistrations (+1 more)

### Community 230 - "Key decisions"
Cohesion: 0.17
Nodes (11): 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids, 8. Which entities get which layers (+3 more)

### Community 231 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 233 - "Approve/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "Endpoint.RegisterAsync"
Cohesion: 0.11
Nodes (16): BindDeviceSessionRequest, BindDeviceSessionResponse, OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse (+8 more)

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
Cohesion: 0.36
Nodes (3): IAM.Domain.Captcha, IAM.Infrastructure.Captcha.Services, IAM.Application.Captcha.Services

### Community 239 - "ReferenceGenerators.Authorization"
Cohesion: 0.36
Nodes (3): ApiOperation, Route, ApiOperations

### Community 240 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.AddProduct, Endpoint, Response, Id

### Community 241 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 242 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 243 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 244 - "HealthCheckOptions"
Cohesion: 0.33
Nodes (5): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, HealthCheckOptionsValidator

### Community 247 - "Request"
Cohesion: 0.22
Nodes (8): Request, Description, Name, Price, ProductTemplateId, Quantity, Sku, RequestValidator

### Community 250 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 251 - "TimeProvider"
Cohesion: 0.08
Nodes (18): BackgroundJobs, JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, StockBulkAdjustJobHousekeeping, StockJobsHousekeeping (+10 more)

### Community 260 - "Request"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 261 - "Response"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Response, EmailVerificationToken, IsRegistered

### Community 262 - "DatabaseOptions.cs"
Cohesion: 0.50
Nodes (3): DatabaseOptions, ConnectionString, DatabaseOptionsValidator

### Community 263 - "ProviderStatusResolution"
Cohesion: 0.40
Nodes (3): ProviderStatusResolution, Mapped, Unrecognized

### Community 264 - "StockBulkAdjustJobRunner"
Cohesion: 0.20
Nodes (3): StockBulkAdjustJobId, StockBulkAdjustJobRunner, Slice

### Community 266 - "Request"
Cohesion: 0.25
Nodes (8): Request, Body, Id, RequestBody, Description, Name, Price, Quantity

### Community 269 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.06
Nodes (22): AuditLogDto, RouteHandlerBuilderExtensions, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+14 more)

### Community 270 - "PaginationQueryableExtensions"
Cohesion: 0.12
Nodes (8): PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie, ParameterReplacer

### Community 271 - "Response"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.Create, Endpoint, Response, Id

### Community 272 - "Request"
Cohesion: 0.40
Nodes (4): Request, File, Id, RequestValidator

### Community 273 - "WarehouseProvider"
Cohesion: 0.16
Nodes (10): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, WarehouseProvider, Dummy (+2 more)

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 276 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 277 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 278 - "RouteParameters"
Cohesion: 0.50
Nodes (3): RouteParameters, ConnectionId, RouteParametersValidator

### Community 279 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 280 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 281 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 282 - "SecurityHeadersOptions.cs"
Cohesion: 0.50
Nodes (3): SecurityHeadersOptions, Headers, SecurityHeadersOptionsValidator

### Community 283 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 284 - "FormulaGuard"
Cohesion: 0.22
Nodes (3): StringExtensions, CsvWriter, FormulaGuard

### Community 285 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 286 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 288 - "ProvisionUserRequestHandler"
Cohesion: 0.21
Nodes (9): ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected, ProvisionUserRequest, ProvisionUserResponse (+1 more)

### Community 289 - "Request"
Cohesion: 0.67
Nodes (3): Request, ProductId, Status

### Community 290 - "RequestBody"
Cohesion: 0.67
Nodes (3): RequestBody, ProviderReference, TargetStatus

### Community 291 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 292 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 293 - "IInterModuleRequest"
Cohesion: 0.11
Nodes (12): IInterModuleRequest, IssueVerificationTokenRequest, IssueVerificationTokenResponse, VerifyEmailOtpRequest, VerifyEmailOtpResponse, EmailNormalization, VerifyEmailOtpResponseExtensions, Endpoint (+4 more)

### Community 294 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 295 - "SendErrorBody"
Cohesion: 0.67
Nodes (3): SendErrorBody, Code, Message

### Community 296 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 298 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 299 - "Request"
Cohesion: 0.29
Nodes (7): Request, Body, Id, RequestBody, ExpiresAt, Name, Scopes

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

### Community 323 - "fluentvalidation"
Cohesion: 0.05
Nodes (36): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, IAM.Domain.Users, Products.Endpoints.Products.v1.My.AuditLog, Products.Endpoints.Stores.v1.Deactivate (+28 more)

## Knowledge Gaps
- **1396 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1391 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2096 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **72 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `microsoft_extensions_logging`, `IServiceCollection`, `DatabaseOptions.cs`, `PushOptions`, `system_diagnostics`, `HttpContext`, `Common.Domain.ResultMonad`, `OutboxOptions.cs`, `ReverseProxyOptions`, `GeneratedRegex`, `system_text`, `SecurityHeadersOptions.cs`, `SmsOptions`, `Host.Swagger`, `CustomValidator`, `microsoft_entityframeworkcore`, `SmsOptions`, `Setup.Logger.cs`, `EmailOptions`, `fluentvalidation`, `PersonalDataRedaction.cs`, `Setup.AddWarehouseGatewayInfrastructure`, `ResiliencyOptions`, `CachingOptions.cs`, `CorsOptions`, `AuditLogOptions`, `Common.Infrastructure.Extensions`, `IResxLocalizer`, `ScenarioAudit.Audits`, `Common.InterModuleRequests.Contracts`, `IAM.Application.Captcha.Services`, `DevicesOptions`, `HealthCheckOptions`, `IamModule.MapEndpoints`?**
  _High betweenness centrality (0.059) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1396 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevel` be split into smaller, more focused modules?**
  _Cohesion score 0.07575757575757576 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `DateTimeOffset`, `WarehouseConnectionId`, `IPrivateObjectStore`, `StockBulkAdjustJobRunner`, `Result`, `Response`, `ProductImage`, `DomainEvent`, `NetGsmSmsGateway`, `ProductImportJobRunner`, `Error`, `IDbContext`, `SmsOtpDispatchOutcome`, `IInterModuleRequest`, `ClientRepresentation`, `Result`, `IInventoryDbContext`, `StoreId`, `KeycloakTokenClient.RequestTokensAsync`, `InterModuleRequestHandler`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `List`, `ProductImportJobRunner.SaveBatchAsync`, `DefaultIdType`, `Persistence conventions`, `WarehouseHttpGateway`, `ReCaptchaService`, `ProductId`, `ILogger`, `ApiKeyResponse`, `SecretProtector`, `IInterModuleRequestClient.SendAsync`, `NotificationsTelemetry`, `Store.RemoveProduct`, `Endpoint.EndpointsByScope`, `Endpoint.RegisterAsync`, `ApplicationUserId`, `ICaptchaService`, `ProductsDbContext`, `CancellationToken`, `EmailOtpDispatchOutcome`, `StockReservation.ResolveReadOnly`?**
  _High betweenness centrality (0.037) - this node is a cross-community bridge._
- **Should `DateTimeOffset` be split into smaller, more focused modules?**
  _Cohesion score 0.037227722772277226 - nodes in this community are weakly interconnected._
- **Why does `CustomValidator` connect `CustomValidator` to `Request`, `DatabaseOptions.cs`, `PushOptions`, `Receive/Request.cs`, `HttpContext`, `OutboxOptions.cs`, `Request`, `ReverseProxyOptions`, `Request`, `Request`, `Request`, `RouteParameters`, `Request`, `Request`, `Request`, `SecurityHeadersOptions.cs`, `Reserve/Request.cs`, `SmsOptions`, `Request`, `Request`, `Commit/Request.cs`, `Request`, `Stores/v1/My/Update/Request.cs`, `Request`, `Request`, `SmsOptions`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `Request`, `ChangeLowStockThreshold/Request.cs`, `EmailOptions`, `fluentvalidation`, `SetAttributes/Request.cs`, `ResiliencyOptions`, `RequestBody`, `CachingOptions.cs`, `Request`, `PaginationRequest`, `ResolveReadOnly/Request.cs`, `CorsOptions`, `AuditLogOptions`, `IResxLocalizer`, `BulkAdjust/Request.cs`, `Products/v1/Update/Request.cs`, `Request`, `SendForEmail/Request.cs`, `Approve/Request.cs`, `DevicesOptions`, `Request`, `HealthCheckOptions`, `Request`, `IamModule.MapEndpoints`, `Stores/v1/Update/Request.cs`?**
  _High betweenness centrality (0.031) - this node is a cross-community bridge._
- **Should `microsoft_extensions_logging` be split into smaller, more focused modules?**
  _Cohesion score 0.048347107438016526 - nodes in this community are weakly interconnected._