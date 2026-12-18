# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-18)

## Corpus Check
- 986 files · ~219,334 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7716 nodes · 23605 edges · 344 communities (271 shown, 73 thin omitted)
- Extraction: 91% EXTRACTED · 9% INFERRED · 0% AMBIGUOUS · INFERRED: 2089 edges (avg confidence: 0.83)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `76cc8351`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevel
- StockReservation
- microsoft_extensions_logging
- IReadOnlyList
- BaseDbContext
- IReadOnlyCollection
- system_diagnostics
- IPrivateObjectStore
- ProductAttribute
- Result
- Common.Domain.ResultMonad
- Evaluator
- ProductImage
- KeycloakTokenClient
- SendRequestBody
- AuditableEntity
- PaginationRequest
- ValueTask
- system_text_json
- IInventoryDbContext
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- DomainEvent
- InventoryOptions
- ResiliencyOptions
- Baseline
- HashSet
- ProductsOptions
- BoundedRequestCaptureStream
- EntryPoints.Of
- DateTimeOffset
- Response
- Response
- OutboxMessage
- BackgroundJobsOptions
- AdminRepresentations.cs
- microsoft_entityframeworkcore
- ApiKeyResponse
- SmsOptions
- StockBulkAdjustJobRunner
- Tracer
- DefaultIdType
- IReadOnlyList
- OutboxOptions
- RequestResponseBodyLoggingMiddleware
- Outbox Misuse Check
- EmailOptions
- ProgramIndex
- host
- Response
- IamModule.MapEndpoints
- Setup.AddKeycloakInfrastructure
- KeyedResiliencePipelines
- OtpOptions
- KeycloakAdminClient.GetUserSessionsAsync
- Cross-Module Reference Violation
- Request
- ProductImportJob
- ApplicationUserId
- InventoryDbContext
- Unreachable
- IIntegrationEventOutbox
- PolicyEvaluation
- EmailOptions
- BehaviorTracer.Analysis
- Response
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- Request
- WarehouseConnectionResponse
- EffectKind
- SetAttributes/Request.cs
- AsNoTracking Coverage Check
- InterModuleRequestOptions
- ProductId
- IEnumerable
- KeycloakOptions
- BaseDbContext
- IReceiveEndpointConfigurator
- Request
- IOptions
- PaginationRequestValidator
- EntityTypeBuilder
- KeyedResiliencePipelines.cs
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- AlertRecipientsReconciliationJob.FetchPageAsync
- Dictionary
- NotificationPayload
- Products/v1/Update/Request.cs
- VerifyPhoneOtpResponse
- AlertRecipientsReconciliationJob
- JwtBearerConfigureOptions
- ProductExportJobRunner
- KeycloakPermissionRequirement
- Request
- Response
- Response
- JobStatus
- NotificationsTelemetry
- Newness
- Endpoint.EndpointsByScope
- Response
- Common.Domain.StronglyTypedIds
- RouteGroupBuilder
- V1StoreCreatedDomainEvent
- Seeder
- Common.Domain
- CaptchaOptions
- AuthorizationOperationFilter.Apply
- OpenApiOptions
- IlScanner
- KeycloakTokenClient.RequestTokensAsync
- FullTextSearchOptions
- CurrentUser
- Setup.AddCustomSwagger
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- Request
- KeyedResilienceProfile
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
- Receive/Request.cs
- HttpContext
- services
- mm.postgres
- GetDeviceSessionsRequestHandler.HandleAsync
- Type
- mm.rabbitmq
- Program.cs
- Response
- Response
- ConfigureSwaggerOptions
- IApplicationBuilder
- ChunkEncodingFreeS3Client
- JsonSerializerOptions
- Common.Infrastructure.Extensions
- WarehouseConnectionId
- PersonalDataRedaction
- NetGsmSmsGateway
- Reserve/Request.cs
- IAuditableEntity
- SecretProtectionOptionsValidator
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- Keycloak realm as code
- Setup.AddAuthInfrastructure
- FixedWindow
- Endpoint.ReserveSeriesAsync
- SmsOtpDispatchOutcome
- Request
- CustomValidator
- ReservationStatus
- Task
- IntegrationEventConverter
- Setup.MapProductTemplatesEndpoints
- Notifications.Application/IAssemblyReference.cs
- ProcessedMessage
- Product
- StronglyTypedIdHelper.TryDeserialize
- RequestBody
- Request
- RouteGroupBuilder
- TokenResponseRepresentation
- FlagsEnumDocumentFilter.CombinedValue
- ICaptchaService
- Request
- RabbitMqOptions
- Request
- JobRow
- Request
- Response
- IInterModuleRequest
- StockBulkAdjustJobRunner.SaveBatchAsync
- DisableChunkEncodingHandler
- ProviderStatusSnapshot
- Request
- LogRedaction
- Request
- Response
- modules.md
- Attribute
- Response
- Request
- KeyedResiliencePipelines
- Pagination and search
- Setup
- KeycloakScopes
- ReCaptchaService
- WarehouseAddressRefusedException
- ProductImportJobId
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- BulkImportOptions
- Endpoint.EndpointsByScope
- ModulesOptions.cs
- CorsOptions
- AuditLogRetentionService
- Response
- SecurityHeadersOptions.cs
- SearchLanguageResolver
- IResxLocalizer
- Request
- IamModule
- Request
- ProductTemplateId
- Request
- RequestBody
- Stores/v1/AuditLog/Request.cs
- Endpoint.MapEndpoint
- SecretProtector
- SendForEmail/Request.cs
- InterModuleRequestHandler
- Key decisions
- ProjectionUpsertOutcome
- RouteParameters
- Approve/Request.cs
- IInterModuleRequestClient
- Request
- Request
- ObjectStorageRetryMode
- IAM.Application.Captcha.Services
- Endpoint.MapEndpoint
- Endpoint.MapEndpoint
- DevicesOptions
- Response
- Request
- CachingEntryDefaults
- SyntaxNode
- GetSeedUserIdsRequest
- Request
- IAM.Domain
- StronglyTypedIdBinder.cs
- SendEmailOtpRequestHandler.HandleAsync
- TimeProvider
- Request
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- Request
- ProductsModule
- ListImports/Request.cs
- Endpoint.MapEndpoint
- StockBulkAdjustJob
- Inventory.Application/IAssemblyReference.cs
- RequestBody
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- RouteHandlerBuilderExtensions.RequireScope
- PaginationQueryableExtensions
- Stores/v1/My/AuditLog/Request.cs
- List/Request.cs
- Setup.MapStockLevelsEndpoints
- ReverseProxyOptions
- Request
- Request
- Request
- Request
- ApiKeyExchangeStatus
- WarehouseOutcomeUnknownException
- InventoryModule
- RowParser.Parse
- Response
- FormulaGuard
- Request
- Request
- WorkbookReader.ReadRows
- Endpoint.ApplyAsync
- Request
- Request
- Request
- Response
- My/Create/Request.cs
- Response
- RegistrationOptions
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
- Request
- Request
- Request
- Request
- Request
- ListApplications/Request.cs
- IAM.Endpoints
- Notifications.Infrastructure
- HmacSignatureVerifier.VerifySha256
- RowOutcome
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
- `Adding a module or a feature` --references--> `IModule`  [INFERRED]
  docs/modules.md → src/Common/Common.Infrastructure/Modules/IModule.cs
- `Job rows` --references--> `IBackgroundUserContext`  [INFERRED]
  docs/platform.md → src/Common/Common.Application/Auth/IBackgroundUserContext.cs
- `Persistence conventions` --references--> `TimeProviderExtensions`  [INFERRED]
  docs/platform.md → src/Common/Common.Application/Extensions/TimeProviderExtensions.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Local Infrastructure Stack** — docker_compose_postgres, docker_compose_rabbitmq, docker_compose_redis, docker_compose_aspire_dashboard [EXTRACTED 1.00]

## Communities (344 total, 73 thin omitted)

### Community 0 - "StockLevel"
Cohesion: 0.08
Nodes (26): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+18 more)

### Community 1 - "StockReservation"
Cohesion: 0.05
Nodes (35): Inventory.Endpoints.StockReservations.v1.ReserveSeries, Inventory.Endpoints.StockReservations.v1.Reserve, V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderEventTimeRecordedDomainEvent, V1StockReservationProviderStatusUnrecognizedDomainEvent, V1StockReservationReleaseAttemptAbandonedDomainEvent (+27 more)

### Community 2 - "microsoft_extensions_logging"
Cohesion: 0.03
Nodes (59): Inventory.Domain.WebhookDeliveries, Inventory.Application.WarehouseConnections, Products.Application.Exports, Inventory.Infrastructure.IntegrationEventHandlers, Common.Application.Persistence.Inbox, Inventory.Infrastructure.InterModuleRequestHandlers, Inventory.Endpoints, Products.Infrastructure.Imports (+51 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.06
Nodes (27): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, MethodResolver, ScheduledJobDiscovery, Run, Effects (+19 more)

### Community 5 - "BaseDbContext"
Cohesion: 0.08
Nodes (18): EventDispatcher, IntegrationEventOutbox, HasPending, BaseDbContext, AuditLog, OutboxSaveHelper, INotificationsDbContext, AlertRecipients (+10 more)

### Community 6 - "IReadOnlyCollection"
Cohesion: 0.06
Nodes (12): WarehouseStockQuantity, Endpoint, FormApiWarehouseGateway, HoldEnvelope, HoldResult, JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem (+4 more)

### Community 7 - "system_diagnostics"
Cohesion: 0.05
Nodes (9): IAM.Infrastructure.Auth.ApiKeys, BackgroundJobs.Telemetry, BackgroundJobs, IAM.Infrastructure.Auth, Host.Swagger, Refusals, AccessTokenReader, LoginMethods (+1 more)

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.05
Nodes (14): Object storage, IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore (+6 more)

### Community 9 - "ProductAttribute"
Cohesion: 0.13
Nodes (12): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, ProductAttribute, Response, Attributes, Description, Name (+4 more)

### Community 10 - "Result"
Cohesion: 0.03
Nodes (35): FeatureFlagResultExtensions, Error, Key, ParameterName, StatusCode, SubErrors, Value, IResult (+27 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.05
Nodes (51): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Common.Application.Search, Products.Endpoints.Stores, IAM.Endpoints.Otp.VersionNeutral.SendForLogin, IAM.Endpoints.ApiKeys.v1.RotateSecret (+43 more)

### Community 12 - "Evaluator"
Cohesion: 0.10
Nodes (11): Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice, ChoiceValue (+3 more)

### Community 13 - "ProductImage"
Cohesion: 0.09
Nodes (17): ProductImageObjectsOrphanedIntegrationEvent, V1ProductImageRemovedDomainEventHandlers, RemovedImageObjectOrphanedIntegrationEventPublishingHandler, V1ProductImagesRemovedWithProductDomainEventHandlers, ProductImageObjectsOrphanedIntegrationEventPublishingHandler, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage (+9 more)

### Community 14 - "KeycloakTokenClient"
Cohesion: 0.14
Nodes (12): DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse, SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, Endpoint, Endpoint (+4 more)

### Community 15 - "SendRequestBody"
Cohesion: 0.22
Nodes (9): SendContact, Email, Name, SendRequestBody, HtmlContent, Sender, Subject, TextContent (+1 more)

### Community 16 - "AuditableEntity"
Cohesion: 0.10
Nodes (18): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version (+10 more)

### Community 17 - "PaginationRequest"
Cohesion: 0.08
Nodes (23): PaginationRequest, After, IncludeTotal, PageNumber, PageSize, ShouldIncludeTotal, Skip, Take (+15 more)

### Community 18 - "ValueTask"
Cohesion: 0.10
Nodes (7): Common.Application.EndpointFilters, ProblemResponse, ResultToCreatedResponseTransformer, ResultToResponseTransformer, ResultToResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter

### Community 19 - "system_text_json"
Cohesion: 0.03
Nodes (18): Common.InterModuleRequests, Products.Infrastructure.Spreadsheets, Notifications.Infrastructure.Email, Host, Common.Infrastructure.Localization, Notifications.Infrastructure.Email.Brevo, Products.Infrastructure.Caching, Host.Middlewares (+10 more)

### Community 20 - "IInventoryDbContext"
Cohesion: 0.04
Nodes (40): CollectionExtensions, PaginationResponse, HasNext, HasPrevious, HasTotal, NextPageNumber, PreviousPageNumber, TotalPages (+32 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.13
Nodes (7): ImageSignature, BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.06
Nodes (34): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+26 more)

### Community 24 - "DomainEvent"
Cohesion: 0.06
Nodes (26): DomainEvent, CreatedOn, Id, Version, DomainEventConverter, V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent (+18 more)

### Community 25 - "InventoryOptions"
Cohesion: 0.03
Nodes (47): IRecurringBackgroundJobs, ResultToAcceptedResponseTransformer, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId (+39 more)

### Community 26 - "ResiliencyOptions"
Cohesion: 0.12
Nodes (13): KeyedResilienceProfileValidator, ResiliencyOptions, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, Keyed (+5 more)

### Community 27 - "Baseline"
Cohesion: 0.06
Nodes (24): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, AuditResult, AuditRun, EntryPointAudit, EntryPointCoverage (+16 more)

### Community 28 - "HashSet"
Cohesion: 0.26
Nodes (5): PathRule, RuleSubject, ChildPrefix, Each, ValidatorRules

### Community 29 - "ProductsOptions"
Cohesion: 0.07
Nodes (25): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+17 more)

### Community 30 - "BoundedRequestCaptureStream"
Cohesion: 0.13
Nodes (6): BoundedRequestCaptureStream, CanRead, CanSeek, CanWrite, Length, Position

### Community 31 - "EntryPoints.Of"
Cohesion: 0.11
Nodes (7): SecretSettingNames, SecretNames, EntryNames, EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint

### Community 32 - "DateTimeOffset"
Cohesion: 0.05
Nodes (10): IBackgroundJobs, OtpCacheEntry, JobClaimExtensions, IdBound, Value, BackgroundJobsService, OtpVerificationOutcome, InvalidOtp (+2 more)

### Community 33 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 34 - "Response"
Cohesion: 0.04
Nodes (54): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, StoreStatus, Active (+46 more)

### Community 35 - "OutboxMessage"
Cohesion: 0.06
Nodes (26): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+18 more)

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.10
Nodes (14): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, BackgroundJobsOptionsValidator, ICoreModule (+6 more)

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.10
Nodes (19): ErrorRepresentation, Error, ErrorDescription, ErrorMessage, Field, GroupRepresentation, Id, RoleRepresentation (+11 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.05
Nodes (26): Common.Infrastructure.Persistence.Inbox, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence, Products.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Persistence.Seeding, Common.Application.Persistence, Outbox, Common.Infrastructure.Persistence.Outbox (+18 more)

### Community 39 - "ApiKeyResponse"
Cohesion: 0.10
Nodes (16): ApiKeyResponse, ActsForUserId, CreatedAt, CreatedBy, ExpiresAt, Id, LastUsedAt, Mode (+8 more)

### Community 40 - "SmsOptions"
Cohesion: 0.10
Nodes (20): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+12 more)

### Community 41 - "StockBulkAdjustJobRunner"
Cohesion: 0.28
Nodes (3): StockBulkAdjustJobId, StockBulkAdjustJobRunner, Slice

### Community 42 - "Tracer"
Cohesion: 0.12
Nodes (4): Subject, Tracer, Scope, Condition

### Community 43 - "DefaultIdType"
Cohesion: 0.06
Nodes (21): Dirty set and lease, IWarehouseGateway, IWarehouseGatewayFactory, StockLevelId, WarehouseConnectionId, Response, Outcome, Endpoint (+13 more)

### Community 44 - "IReadOnlyList"
Cohesion: 0.08
Nodes (19): ApiOperation, Route, ApiOperations, AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry (+11 more)

### Community 45 - "OutboxOptions"
Cohesion: 0.04
Nodes (37): Adding a module or a feature, How modules fit together, Modules, Outbox, OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds (+29 more)

### Community 48 - "EmailOptions"
Cohesion: 0.12
Nodes (17): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+9 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.10
Nodes (10): ErrorKeys, HandlerEntry, Implementation, MethodBody, ProgramIndex, AllHandlers, Bodies, Errors (+2 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "Response"
Cohesion: 0.20
Nodes (10): Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn, StartedOn (+2 more)

### Community 52 - "IamModule.MapEndpoints"
Cohesion: 0.15
Nodes (7): IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Setup

### Community 53 - "Setup.AddKeycloakInfrastructure"
Cohesion: 0.19
Nodes (5): ServiceAccountTokenCache, AccessToken, ExpiresAt, ServiceAccountTokenProvider, Setup

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.22
Nodes (5): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration

### Community 55 - "OtpOptions"
Cohesion: 0.20
Nodes (10): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+2 more)

### Community 56 - "KeycloakAdminClient.GetUserSessionsAsync"
Cohesion: 0.30
Nodes (4): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler

### Community 58 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 59 - "ProductImportJob"
Cohesion: 0.05
Nodes (43): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+35 more)

### Community 60 - "ApplicationUserId"
Cohesion: 0.03
Nodes (66): ApplicationUserId, IsEmpty, Value, Id, IKeycloakAdminClient, ApiKeyScope, CreatedKeycloakApiKey, IKeycloakApiKeyStore (+58 more)

### Community 61 - "InventoryDbContext"
Cohesion: 0.06
Nodes (26): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+18 more)

### Community 62 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 63 - "IIntegrationEventOutbox"
Cohesion: 0.06
Nodes (23): DomainEventHandlerBase, IIntegrationEventOutbox, ProductChangedIntegrationEvent, StoreAccessChangedIntegrationEvent, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers, StockLowThresholdRecoveredIntegrationEventPublishingHandler, StockReservationCommittedIntegrationEventPublishingHandler (+15 more)

### Community 64 - "PolicyEvaluation"
Cohesion: 0.09
Nodes (22): ReferenceGenerators.Authorization, AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name, Holders (+14 more)

### Community 65 - "EmailOptions"
Cohesion: 0.07
Nodes (18): CachingOptionsValidator, Redis, AppName, Host, Password, Port, RedisValidator, EmailOptionsValidator (+10 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.09
Nodes (14): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ProjectCompilation, UnknownValue, LoadedProgram, WorkspaceLoader (+6 more)

### Community 67 - "Response"
Cohesion: 0.22
Nodes (8): Inventory.Endpoints.StockLevels.v1.Search, Response, Id, LowStockThreshold, ProductId, ProductName, QuantityOnHand, StoreId

### Community 68 - "Persistence conventions"
Cohesion: 0.08
Nodes (12): Persistence conventions, ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm (+4 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.28
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "Request"
Cohesion: 0.25
Nodes (7): Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 71 - "WarehouseConnectionResponse"
Cohesion: 0.15
Nodes (10): Setup, Endpoint, Endpoint, Endpoint, Endpoint, WarehouseConnectionResponse, BaseUrl, Provider (+2 more)

### Community 72 - "EffectKind"
Cohesion: 0.07
Nodes (25): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, CandidateKind, GatewayLikeInterface, HttpClientUser, MakerOfListedObjects (+17 more)

### Community 73 - "SetAttributes/Request.cs"
Cohesion: 0.20
Nodes (10): Request, AttributeItem, Name, Value, Body, Id, RequestBody, Attributes (+2 more)

### Community 75 - "InterModuleRequestOptions"
Cohesion: 0.13
Nodes (10): Inter-module requests, InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestOptionsValidator (+2 more)

### Community 76 - "ProductId"
Cohesion: 0.08
Nodes (12): V1ProductCreatedDomainEvent, V1ProductDescriptionUpdatedDomainEvent, V1ProductNameUpdatedDomainEvent, V1ProductPriceDecreasedDomainEvent, V1ProductPriceIncreasedDomainEvent, V1ProductQuantityDecreasedDomainEvent, V1ProductQuantityIncreasedDomainEvent, V1ProductSkuAssignedDomainEvent (+4 more)

### Community 77 - "IEnumerable"
Cohesion: 0.17
Nodes (5): Dependent, Holder, PersistenceModel, RowChange, RowChanges

### Community 78 - "KeycloakOptions"
Cohesion: 0.10
Nodes (21): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+13 more)

### Community 79 - "BaseDbContext"
Cohesion: 0.17
Nodes (7): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, AuditLogEntryConfiguration

### Community 80 - "IReceiveEndpointConfigurator"
Cohesion: 0.22
Nodes (3): ConcurrencyConfiguratorExtensions, InterModuleRequestHandlerDefinition, RequestType

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "IOptions"
Cohesion: 0.04
Nodes (62): Inventory, Notifications, Localization, Projections and reconciliation, IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction (+54 more)

### Community 83 - "PaginationRequestValidator"
Cohesion: 0.11
Nodes (13): PaginationRequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator, RequestValidator (+5 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.13
Nodes (10): AuditableEntityConfiguration, JobRowConfiguration, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StockReservationConfiguration, WarehouseConnectionConfiguration, ProductConfiguration, ProductExportJobConfiguration (+2 more)

### Community 85 - "KeyedResiliencePipelines.cs"
Cohesion: 0.08
Nodes (6): Inventory.Domain.WarehouseConnections.Errors, Common.Infrastructure.Storage, Inventory.Infrastructure.Gateway, Common.Infrastructure.Resiliency, Inventory.Application.Gateway, HttpClientKeyedExtensions

### Community 86 - "ILogger"
Cohesion: 0.03
Nodes (18): Job rows, GlobalExceptionHandlingMiddleware, LoginCompletion, KeycloakPermissionClient, RegistrationCompletion, StockJobRequeueService, ProductSummariesReconciliationJobRegistrar, StockReservationExpirySweepService (+10 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.06
Nodes (23): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator, Name (+15 more)

### Community 89 - "AlertRecipientsReconciliationJob.FetchPageAsync"
Cohesion: 0.35
Nodes (4): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, AlertRecipientsCursor

### Community 90 - "Dictionary"
Cohesion: 0.10
Nodes (16): EmailTemplate, HtmlBody, Subject, TextBody, EmailTemplatesOptions, Otp, TestCatalog, MethodBody (+8 more)

### Community 91 - "NotificationPayload"
Cohesion: 0.11
Nodes (6): INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage, NotificationGroupName, SignalRNotificationDispatcher

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 93 - "VerifyPhoneOtpResponse"
Cohesion: 0.23
Nodes (8): OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse, VerifyPhoneOtpResponseExtensions, VerifyPhoneOtpRequestHandler

### Community 94 - "AlertRecipientsReconciliationJob"
Cohesion: 0.10
Nodes (13): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, ProjectionReconciliationOptions, MaxPages (+5 more)

### Community 95 - "JwtBearerConfigureOptions"
Cohesion: 0.20
Nodes (3): ApiKeyBearer, ApiKeyFormat, JwtBearerConfigureOptions

### Community 96 - "ProductExportJobRunner"
Cohesion: 0.08
Nodes (19): IBackgroundUserContext, UserId, BackgroundUserContext, UserId, CurrentUser, BackgroundUserIdAsString, IsAuthenticated, Principal (+11 more)

### Community 97 - "KeycloakPermissionRequirement"
Cohesion: 0.24
Nodes (3): KeycloakPermission, KeycloakPermissionRequirement, Permission

### Community 98 - "Request"
Cohesion: 0.17
Nodes (12): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken (+4 more)

### Community 99 - "Response"
Cohesion: 0.17
Nodes (10): PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions, Price (+2 more)

### Community 100 - "Response"
Cohesion: 0.05
Nodes (39): IAM.Endpoints.Users.VersionNeutral.Me.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email, Enabled (+31 more)

### Community 101 - "JobStatus"
Cohesion: 0.21
Nodes (8): JobStatus, Failed, Queued, Running, Succeeded, Endpoint, FileReference, FileRow

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.10
Nodes (8): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, NotificationsTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.18
Nodes (11): IAM.Endpoints.ApiKeys.v1.ListScopes, Response, Description, Endpoints, Mode, Name, Resource, ScopeEndpoint (+3 more)

### Community 105 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 106 - "Common.Domain.StronglyTypedIds"
Cohesion: 0.03
Nodes (47): Notifications.Application.Otp, Inventory.Domain.StockLevels.Errors, IAM.Endpoints.Users.VersionNeutral.Search, Common.Endpoints, Notifications.Application.Sms, Notifications.Infrastructure.Devices, Common.Domain.StronglyTypedIds, IAM.Infrastructure.Keycloak.Representations (+39 more)

### Community 107 - "RouteGroupBuilder"
Cohesion: 0.09
Nodes (19): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, LogRedactionExtensions, LogRedactionMetadata, ApiKeySecretResponse, Id, Key, Endpoint, Endpoint (+11 more)

### Community 108 - "V1StoreCreatedDomainEvent"
Cohesion: 0.27
Nodes (5): StoreCreatedIntegrationEvent, V1StoreCreatedDomainEventHandlers, SimulateSomeBusinessHandler, StoreCreatedIntegrationEventPublishingHandler, V1StoreCreatedDomainEvent

### Community 110 - "Common.Domain"
Cohesion: 0.08
Nodes (12): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Inventory.Application.StockReservations.DomainEventHandlers.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1 (+4 more)

### Community 111 - "CaptchaOptions"
Cohesion: 0.13
Nodes (14): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+6 more)

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.21
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "OpenApiOptions"
Cohesion: 0.20
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 114 - "IlScanner"
Cohesion: 0.18
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 115 - "KeycloakTokenClient.RequestTokensAsync"
Cohesion: 0.08
Nodes (8): IKeycloakPermissionClient, GrantedPermission, GrantedPermissionReader, KeycloakPermissionAuthorizationHandler, KeycloakPaths, TokenErrorRepresentation, Error, ErrorDescription

### Community 116 - "FullTextSearchOptions"
Cohesion: 0.17
Nodes (12): Full-Text Search, Gotchas, Non-goals, The problem, What the options control, and what they do not, FullTextSearchOptions, CultureToConfig, DefaultConfig (+4 more)

### Community 117 - "CurrentUser"
Cohesion: 0.13
Nodes (4): ApiKeyClients, IdAsString, HttpContextTargetingContextAccessor, CallerLogEnricher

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

### Community 123 - "Request"
Cohesion: 0.18
Nodes (11): Request, BirthDate, CaptchaToken, ClientId, DeviceId, DeviceName, FirstName, LastName (+3 more)

### Community 124 - "KeyedResilienceProfile"
Cohesion: 0.20
Nodes (10): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+2 more)

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.20
Nodes (9): Request, Body, Id, RequestBody, Address, Description, Name, RequestBodyValidator (+1 more)

### Community 126 - "OptionsSource"
Cohesion: 0.06
Nodes (16): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+8 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "IReadOnlyList"
Cohesion: 0.07
Nodes (22): GrantedPermissionSet, Options, AuditInput, EffectAudit, Observed, Calls, DomainEvents, ErrorKeys (+14 more)

### Community 129 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.13
Nodes (6): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RetryAfterHeaderExtensions, RateLimitingMiddleware, CreateStoreRateLimitingPolicy, OnRejected

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.02
Nodes (53): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl (+45 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.08
Nodes (23): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+15 more)

### Community 134 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "Receive/Request.cs"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator, RequestValidator

### Community 137 - "HttpContext"
Cohesion: 0.31
Nodes (3): Rate limiting and resilience, HttpContextExtensions, RateLimitPartitions

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "GetDeviceSessionsRequestHandler.HandleAsync"
Cohesion: 0.38
Nodes (4): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, GetDeviceSessionsRequestHandler

### Community 141 - "Type"
Cohesion: 0.06
Nodes (23): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant, ModuleCatalogGenerator (+15 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "Response"
Cohesion: 0.20
Nodes (10): Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId, ProviderReference, ProviderStatus, Quantity (+2 more)

### Community 145 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 147 - "IApplicationBuilder"
Cohesion: 0.06
Nodes (22): RequestLoggingOptions, ExcludedPathPrefixes, LogQueryString, LogRequestBody, LogResponseBody, RequestBodyLogLimitBytes, ResponseBodyLogLimitBytes, RequestBodyLimitMiddleware (+14 more)

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "Common.Infrastructure.Extensions"
Cohesion: 0.05
Nodes (20): Common.Infrastructure.Modules, Notifications.Application.Push, Common.Endpoints.Versioning, Common.Infrastructure.RateLimiting, Notifications.Infrastructure.Push, Products.Infrastructure.RateLimiting, Products.Endpoints.ProductTemplates, Common.Infrastructure.Extensions (+12 more)

### Community 151 - "WarehouseConnectionId"
Cohesion: 0.06
Nodes (29): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+21 more)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.06
Nodes (25): Setup, WarehouseGatewayFactory, ISmsGateway, SmsCategory, CommercialIndividual, CommercialMerchant, Transactional, DummySmsGateway (+17 more)

### Community 154 - "Reserve/Request.cs"
Cohesion: 0.22
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 155 - "IAuditableEntity"
Cohesion: 0.25
Nodes (5): IAuditableEntity, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn

### Community 156 - "SecretProtectionOptionsValidator"
Cohesion: 0.18
Nodes (9): Connect a store to a warehouse system, Getting started, Queued work: accept, queue, poll, Troubleshooting, Your first requests, SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys (+1 more)

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.25
Nodes (4): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyTokenExchanger

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "Keycloak realm as code"
Cohesion: 0.20
Nodes (10): API keys, Editing the realm, Identity audit trail, Keycloak realm as code, Model, Production, Realms that already exist, Secrets (+2 more)

### Community 161 - "FixedWindow"
Cohesion: 0.25
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 162 - "Endpoint.ReserveSeriesAsync"
Cohesion: 0.42
Nodes (3): GetProductRequest, GetProductResponse, GetProductRequestHandler

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "Request"
Cohesion: 0.22
Nodes (8): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord, RequestValidator

### Community 165 - "CustomValidator"
Cohesion: 0.05
Nodes (24): AlertRecipientsOptionsValidator, AuditLogOptionsValidator, BulkImportOptionsValidator, HealthCheckOptionsValidator, JobHousekeepingOptionsValidator, ObservabilityOptionsValidator, OutboxCleanupSettings, BatchSize (+16 more)

### Community 166 - "ReservationStatus"
Cohesion: 0.05
Nodes (36): V1StockReservationReadOnlyResolvedDomainEvent, StatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown (+28 more)

### Community 167 - "Task"
Cohesion: 0.03
Nodes (23): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, IVariantFeatureManagerExtensions, IInboxStore (+15 more)

### Community 169 - "Setup.MapProductTemplatesEndpoints"
Cohesion: 0.10
Nodes (14): Products.Endpoints.ProductTemplates.v1.Search, Setup, Endpoint, Endpoint, Endpoint, Response, Brand, Color (+6 more)

### Community 171 - "ProcessedMessage"
Cohesion: 0.18
Nodes (6): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, ProjectionUpsertExtensions, ProcessedMessageConfiguration

### Community 172 - "Product"
Cohesion: 0.04
Nodes (49): Products, ProductExportJob, FileName, ObjectKey, StoreId, Product, Attributes, Description (+41 more)

### Community 174 - "RequestBody"
Cohesion: 0.15
Nodes (13): Request, Body, RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence (+5 more)

### Community 175 - "Request"
Cohesion: 0.25
Nodes (7): Request, Body, Id, RequestBody, ProviderReference, RequestBodyValidator, RequestValidator

### Community 176 - "RouteGroupBuilder"
Cohesion: 0.06
Nodes (22): Setup, Endpoint, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+14 more)

### Community 177 - "TokenResponseRepresentation"
Cohesion: 0.17
Nodes (11): DecisionRepresentation, Result, PermissionRepresentation, ResourceName, Scopes, TokenResponseRepresentation, AccessToken, ExpiresIn (+3 more)

### Community 179 - "ICaptchaService"
Cohesion: 0.11
Nodes (11): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, SendPhoneOtpRequest, SendPhoneOtpResponse, ICaptchaService, Response, ClientKey, Endpoint, Endpoint (+3 more)

### Community 180 - "Request"
Cohesion: 0.25
Nodes (7): Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 181 - "RabbitMqOptions"
Cohesion: 0.14
Nodes (13): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+5 more)

### Community 182 - "Request"
Cohesion: 0.22
Nodes (9): Request, MaxPrice, MaxQuantity, MinPrice, MinQuantity, Name, OwnerId, SearchTerm (+1 more)

### Community 183 - "JobRow"
Cohesion: 0.17
Nodes (8): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status

### Community 184 - "Request"
Cohesion: 0.22
Nodes (8): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken, RequestValidator

### Community 185 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 186 - "IInterModuleRequest"
Cohesion: 0.11
Nodes (14): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, IInterModuleRequest, IssueVerificationTokenRequest, IssueVerificationTokenResponse, VerifyEmailOtpRequest, VerifyEmailOtpResponse, VerifyEmailOtpResponseExtensions, Endpoint (+6 more)

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.32
Nodes (5): StockBulkAdjustRowError, BatchSummary, RowResult, Adjusted, SheetRow

### Community 189 - "ProviderStatusSnapshot"
Cohesion: 0.18
Nodes (9): V1StockReservationProviderStatusMirroredDomainEvent, ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown (+1 more)

### Community 190 - "Request"
Cohesion: 0.22
Nodes (8): Request, Description, Name, Price, ProductTemplateId, Quantity, Sku, RequestValidator

### Community 191 - "LogRedaction"
Cohesion: 0.25
Nodes (6): Observability, LogRedaction, None, QueryString, RequestBody, ResponseBody

### Community 192 - "Request"
Cohesion: 0.19
Nodes (7): WarehouseAddressPolicy, Request, ApiCredential, BaseUrl, Provider, StoreId, RequestValidator

### Community 193 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 195 - "Attribute"
Cohesion: 0.16
Nodes (8): Common.Domain.DataProtection, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute

### Community 196 - "Response"
Cohesion: 0.22
Nodes (8): Endpoint, Response, Address, CreatedOn, Description, Id, Name, OwnerId

### Community 197 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator, RequestValidator

### Community 198 - "KeyedResiliencePipelines"
Cohesion: 0.08
Nodes (7): KeyedResiliencePipelines, WarehouseResiliencePipelines, IPushGateway, DummyPushGateway, FirebasePushGateway, NoPushGateway, Setup

### Community 199 - "Pagination and search"
Cohesion: 0.42
Nodes (3): Pagination and search, LikePattern, TrigramIndexExtensions

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.13
Nodes (8): RecurringJobDue, ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 205 - "ProductImportJobId"
Cohesion: 0.10
Nodes (8): IDbContext, AuditLog, ChangeTracker, Database, ProductImportRequestedIntegrationEvent, ProductImportJobId, ProductImportJobEnqueuer, ConstraintViolationExtensions

### Community 210 - "BulkImportOptions"
Cohesion: 0.12
Nodes (12): Products.Endpoints.Products.v1.AddImage, RouteHandlerBuilderExtensions, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, RequestBodyLimitMetadata (+4 more)

### Community 212 - "ModulesOptions.cs"
Cohesion: 0.50
Nodes (3): ModulesOptions, EnabledModules, ModulesOptionsValidator

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 214 - "AuditLogRetentionService"
Cohesion: 0.17
Nodes (7): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogRetentionJobRegistrar, AuditLogRetentionService

### Community 215 - "Response"
Cohesion: 0.17
Nodes (10): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Endpoint, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent (+2 more)

### Community 216 - "SecurityHeadersOptions.cs"
Cohesion: 0.50
Nodes (3): SecurityHeadersOptions, Headers, SecurityHeadersOptionsValidator

### Community 218 - "IResxLocalizer"
Cohesion: 0.12
Nodes (8): Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, Inventory.Endpoints.WarehouseConnections.v1.My.Search, RequestValidator, RequestValidator, Request, RequestValidator, Request, RequestValidator

### Community 219 - "Request"
Cohesion: 0.22
Nodes (6): Endpoint, Endpoint, Request, ClientRequestId, File, ProductTemplateId

### Community 220 - "IamModule"
Cohesion: 0.29
Nodes (6): IamModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority

### Community 221 - "Request"
Cohesion: 0.29
Nodes (6): WarehouseConnectionStatus, Active, Deactivated, Request, Status, StoreId

### Community 222 - "ProductTemplateId"
Cohesion: 0.19
Nodes (8): ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId, ProductTemplateConfiguration

### Community 223 - "Request"
Cohesion: 0.29
Nodes (7): Request, MaxPrice, MaxQuantity, MinPrice, MinQuantity, Name, SearchTerm

### Community 224 - "RequestBody"
Cohesion: 0.29
Nodes (7): RequestBody, Description, Name, Price, ProductTemplateId, Quantity, Sku

### Community 225 - "Stores/v1/AuditLog/Request.cs"
Cohesion: 0.40
Nodes (4): Products.Endpoints.Stores.v1.AuditLog, Request, Id, RequestValidator

### Community 226 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.AddProduct, Endpoint, Response, Id

### Community 227 - "SecretProtector"
Cohesion: 0.06
Nodes (24): IAM, Authorization, Caching, Feature flags, Options and configuration, Platform building blocks, Results and errors, Secret protection (+16 more)

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "InterModuleRequestHandler"
Cohesion: 0.23
Nodes (5): IInterModuleRequestHandler, InterModuleRequestHandler, GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 230 - "Key decisions"
Cohesion: 0.17
Nodes (11): 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids, 8. Which entities get which layers (+3 more)

### Community 231 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 232 - "RouteParameters"
Cohesion: 0.50
Nodes (3): RouteParameters, ConnectionId, RouteParametersValidator

### Community 233 - "Approve/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "IInterModuleRequestClient"
Cohesion: 0.15
Nodes (11): UserSignedInIntegrationEvent, IInterModuleRequestClient, BindDeviceSessionRequest, BindDeviceSessionResponse, IKeycloakTokenClient, KeycloakTokens, CreateKeycloakUser, EmailNormalization (+3 more)

### Community 235 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 236 - "Request"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg, WidthCm (+2 more)

### Community 237 - "ObjectStorageRetryMode"
Cohesion: 0.67
Nodes (3): ObjectStorageRetryMode, Adaptive, Standard

### Community 238 - "IAM.Application.Captcha.Services"
Cohesion: 0.26
Nodes (5): IAM.Domain.Captcha, IAM.Infrastructure.Captcha.Services, IAM.Application.Captcha.Services, IAM.Infrastructure.Captcha, CaptchaErrors

### Community 239 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.Create, Endpoint, Response, Id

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

### Community 244 - "CachingEntryDefaults"
Cohesion: 0.33
Nodes (6): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration

### Community 245 - "SyntaxNode"
Cohesion: 0.20
Nodes (3): ConditionText, PathCondition, PathConditions

### Community 246 - "GetSeedUserIdsRequest"
Cohesion: 0.60
Nodes (3): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler

### Community 247 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 250 - "SendEmailOtpRequestHandler.HandleAsync"
Cohesion: 0.11
Nodes (11): CacheKeys, For, EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled, SendEmailOtpRequest (+3 more)

### Community 251 - "TimeProvider"
Cohesion: 0.05
Nodes (25): BackgroundJobs, JobHousekeepingJob, DatabaseOptions, ConnectionString, DatabaseOptionsValidator, JobHousekeepingOptions, PageSize, RetentionHours (+17 more)

### Community 252 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 260 - "Request"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 261 - "ProductsModule"
Cohesion: 0.33
Nodes (6): ProductsModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority

### Community 262 - "ListImports/Request.cs"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Products.v1.ListImports, Request, RequestValidator

### Community 263 - "Endpoint.MapEndpoint"
Cohesion: 0.40
Nodes (3): Products.Endpoints.Stores.v1.Create, Response, Id

### Community 264 - "StockBulkAdjustJob"
Cohesion: 0.12
Nodes (11): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+3 more)

### Community 266 - "RequestBody"
Cohesion: 0.09
Nodes (17): RequestBodyValidator, RequestBodyValidator, Request, Body, Id, RequestBody, Description, Name (+9 more)

### Community 269 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.09
Nodes (15): RouteHandlerBuilderExtensions, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+7 more)

### Community 270 - "PaginationQueryableExtensions"
Cohesion: 0.08
Nodes (11): PaginationCursor, Payload, TaggedValue, PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item (+3 more)

### Community 271 - "Stores/v1/My/AuditLog/Request.cs"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.My.AuditLog, Request, RequestValidator

### Community 272 - "List/Request.cs"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.ApiKeys.v1.List, Request, RequestValidator

### Community 273 - "Setup.MapStockLevelsEndpoints"
Cohesion: 0.08
Nodes (14): Inventory.Endpoints.StockLevels.v1.DailyTotals, Setup, Endpoint, Endpoint, Response, CommittedReservations, CommittedUnits, Day (+6 more)

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 276 - "Request"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, PhoneNumber, RequestValidator

### Community 277 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 278 - "Request"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, PhoneNumber, RequestValidator

### Community 279 - "ApiKeyExchangeStatus"
Cohesion: 0.40
Nodes (5): ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable

### Community 281 - "InventoryModule"
Cohesion: 0.40
Nodes (5): InventoryModule, ActivitySourceNames, MeterNames, Name, StartupPriority

### Community 283 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 284 - "FormulaGuard"
Cohesion: 0.24
Nodes (3): StringExtensions, CsvWriter, FormulaGuard

### Community 285 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 286 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 288 - "Endpoint.ApplyAsync"
Cohesion: 0.14
Nodes (15): DeprovisionUserRequest, DeprovisionUserResponse, ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected (+7 more)

### Community 289 - "Request"
Cohesion: 0.40
Nodes (4): Request, File, Id, RequestValidator

### Community 290 - "Request"
Cohesion: 0.40
Nodes (5): Request, Brand, Color, Model, SearchTerm

### Community 291 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 292 - "Response"
Cohesion: 0.50
Nodes (3): Products.Endpoints.ProductTemplates.v1.Create, Response, Id

### Community 294 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 295 - "RegistrationOptions"
Cohesion: 0.50
Nodes (3): RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator

### Community 296 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 297 - "Request"
Cohesion: 0.50
Nodes (3): Request, RefreshToken, RequestValidator

### Community 298 - "Request"
Cohesion: 0.50
Nodes (3): Request, PhoneNumber, RequestValidator

### Community 299 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, ExpiresAt, Name, Scopes, RequestValidator

### Community 300 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 301 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 302 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 303 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 304 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 305 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 306 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 307 - "Request"
Cohesion: 0.50
Nodes (3): Request, StoreId, RequestValidator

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

### Community 312 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 313 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 318 - "RowOutcome"
Cohesion: 0.67
Nodes (3): RowOutcome, Adjusted, Rejected

### Community 323 - "fluentvalidation"
Cohesion: 0.03
Nodes (67): Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Products.v1.My.SetAttributes, Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Inventory.Endpoints.StockReservations.v1.Commit, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Products.Endpoints.Stores.v1.GetApplication (+59 more)

## Knowledge Gaps
- **1396 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1391 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2099 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **73 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `fluentvalidation` to `microsoft_extensions_logging`, `Attribute`, `IServiceCollection`, `Setup.AddWarehouseGatewayInfrastructure`, `microsoft_entityframeworkcore`, `PushOptions`, `system_diagnostics`, `Common.Domain.StronglyTypedIds`, `Common.Domain.ResultMonad`, `IAM.Application.Captcha.Services`, `system_text_json`, `KeyedResiliencePipelines.cs`, `Common.Infrastructure.Extensions`, `CustomRateLimitingOptions`, `EntryPoints.Of`?**
  _High betweenness centrality (0.052) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1396 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevel` be split into smaller, more focused modules?**
  _Cohesion score 0.07862903225806452 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `StockReservation`, `IReadOnlyCollection`, `IPrivateObjectStore`, `ProductAttribute`, `ProductImage`, `KeycloakTokenClient`, `IInventoryDbContext`, `WarehouseConnectionId`, `DomainEvent`, `NetGsmSmsGateway`, `RowParser.Parse`, `Endpoint.ApplyAsync`, `Endpoint.ReserveSeriesAsync`, `SmsOtpDispatchOutcome`, `ReservationStatus`, `Task`, `StockBulkAdjustJobRunner`, `DefaultIdType`, `Product`, `ICaptchaService`, `IInterModuleRequest`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `ApplicationUserId`, `ProviderStatusSnapshot`, `ProductImportJob`, `Persistence conventions`, `ReCaptchaService`, `ProductImportJobId`, `ILogger`, `Request`, `NotificationPayload`, `VerifyPhoneOtpResponse`, `ProductTemplateId`, `ProductExportJobRunner`, `JobStatus`, `IInterModuleRequestClient`, `KeycloakTokenClient.RequestTokensAsync`, `SendEmailOtpRequestHandler.HandleAsync`?**
  _High betweenness centrality (0.049) - this node is a cross-community bridge._
- **Should `StockReservation` be split into smaller, more focused modules?**
  _Cohesion score 0.04522144522144522 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUserId` connect `ApplicationUserId` to `StockLevel`, `BaseDbContext`, `IPrivateObjectStore`, `Result`, `GetDeviceSessionsRequestHandler.HandleAsync`, `KeycloakTokenClient`, `AuditableEntity`, `IInventoryDbContext`, `JsonSerializerOptions`, `DeviceRegistration`, `IAuditableEntity`, `ProductsOptions`, `Endpoint.ApplyAsync`, `DateTimeOffset`, `Response`, `Task`, `ApiKeyResponse`, `DefaultIdType`, `Product`, `Request`, `Request`, `JobRow`, `KeycloakAdminClient.GetUserSessionsAsync`, `Response`, `Request`, `InventoryDbContext`, `IIntegrationEventOutbox`, `Response`, `ProductImportJobId`, `EntityTypeBuilder`, `ILogger`, `AlertRecipientsReconciliationJob.FetchPageAsync`, `NotificationPayload`, `ProductExportJobRunner`, `SecretProtector`, `Response`, `Common.Domain.StronglyTypedIds`, `IInterModuleRequestClient`, `V1StoreCreatedDomainEvent`, `Seeder`, `KeycloakTokenClient.RequestTokensAsync`, `GetSeedUserIdsRequest`?**
  _High betweenness centrality (0.039) - this node is a cross-community bridge._
- **Should `microsoft_extensions_logging` be split into smaller, more focused modules?**
  _Cohesion score 0.0327439773516372 - nodes in this community are weakly interconnected._