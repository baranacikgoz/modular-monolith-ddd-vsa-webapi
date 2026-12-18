# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-19)

## Corpus Check
- 984 files · ~202,914 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7689 nodes · 23341 edges · 332 communities (250 shown, 82 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 1846 edges (avg confidence: 0.81)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `2db25b84`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevel
- ReservationStatus
- Inventory.Application.Persistence
- IReadOnlyList
- OutboxMessage
- JsonApiWarehouseGateway
- system_diagnostics
- IPrivateObjectStore
- Response
- Result
- Common.Domain.ResultMonad
- Evaluator
- ProductImage
- IIntegrationEventOutbox
- KeycloakTokenClient
- AuditableEntity
- Endpoint.SearchAsync
- ValueTask
- Products.Domain.Stores
- ICollection
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- DomainEvent
- IOptions
- ResiliencyOptions
- Baseline
- KeycloakPermissionClient.ListPermissionsAsync
- ProductsOptions
- RouteGroupBuilder
- Setup.MapStockLevelsEndpoints
- Expression
- Response
- Response
- IDbContext
- BackgroundJobsOptions
- AdminRepresentations.cs
- microsoft_entityframeworkcore
- ApiKeyResponse
- SmsOptions
- StockBulkAdjustJobRunner
- Tracer
- DefaultIdType
- Endpoint.ApplyAsync
- OutboxOptions
- Task
- Outbox Misuse Check
- BrevoEmailGateway
- ProgramIndex
- host
- ApplicationUserId
- IamModule.MapEndpoints
- EmailOptions
- KeyedResiliencePipelines
- OtpOptions
- KeycloakAdminClient.GetUserSessionsAsync
- Cross-Module Reference Violation
- Request
- RowResult
- List
- InventoryDbContext
- Unreachable
- IIntegrationEventOutbox.Collect
- PolicyEvaluation
- ValidationContextExtensions.IsProduction
- BehaviorTracer.Analysis
- StoreAccess
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- Request
- Response
- EffectKind
- SetAttributes/Request.cs
- AsNoTracking Coverage Check
- ProductsCacheKeys
- ProductId
- IEnumerable
- KeycloakOptions
- AuditableEntityConfiguration
- IReceiveEndpointConfigurator
- Request
- DefaultIdType
- PaginationRequest
- EntityTypeBuilder
- system_net
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- AlertRecipientsReconciliationJob.FetchPageAsync
- Dictionary
- NotificationPayload
- Products/v1/Update/Request.cs
- Setup.AddNotificationsSignalR
- AlertRecipientsReconciliationJob
- Setup.AddAuthInfrastructure
- TimeProvider
- KeycloakPermissionRequirement
- Store.RemoveProduct
- Response
- Response
- JobRow
- NotificationsTelemetry
- Newness
- Endpoint.EndpointsByScope
- Response
- Common.InterModuleRequests.Contracts
- LogRedactionExtensions.RedactRequestBodyInLogs
- IInterModuleRequest
- InterModuleRequestHandler
- Common.Domain
- CaptchaOptions
- AuthorizationOperationFilter.Apply
- OpenApiOptions
- IlScanner
- GrantedPermissionReader
- Setup.Logger.cs
- ObservabilityOptions
- Setup.AddCustomSwagger
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- StockBulkAdjustJob
- GeneratedRegex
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
- RequestBody
- HttpContext
- services
- mm.postgres
- Host.Swagger
- Type
- mm.rabbitmq
- Program.cs
- RouteHandlerBuilderExtensions.TransformResultToNoContentResponse
- Response
- Response
- IModule
- InterModuleRequestOptions
- JsonSerializerOptions
- Common.Infrastructure.Extensions
- WarehouseConnectionId
- VerifyPhoneOtpResponse
- NetGsmSmsGateway
- ProcessedMessage
- Setup.AddModuleDbContext
- StronglyTypedIdHelper.TryDeserialize
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- PersonalDataRedaction
- Request
- FixedWindow
- V1WarehouseConnectionCreatedDomainEvent
- SmsOtpDispatchOutcome
- Request
- CustomValidator
- DateTimeOffset
- Task
- Endpoint.GetStockLevelSafelyAsync
- Request
- Notifications.Application/IAssemblyReference.cs
- SourceComments.Render
- StoreId
- PaginationCursor
- RequestBody
- IdentityScheme
- RouteHandlerBuilderExtensions.RequireScope
- FirebasePushGateway
- FlagsEnumDocumentFilter.CombinedValue
- OutboxOptions.cs
- WorkbookReader.ReadRows
- RabbitMqOptions
- ResolveReadOnly/Request.cs
- ProductImportJob
- FormApiWarehouseGateway
- ReleaseReconcileOutcome
- Response
- StockBulkAdjustJobRunner.SaveBatchAsync
- Response
- NotifyRoleOnCriticalAlertRaisedHandler
- ProviderStatusSnapshot
- FeatureFlags
- Request
- Response
- ProjectionReconciliationOptions
- Attribute
- Response
- EmailOtpDispatchOutcome
- KeyedResiliencePipelines
- JsonbListExtensions.HasJsonbList
- Setup
- KeycloakScopes
- ReCaptchaService
- WarehouseAddressRefusedException
- ProductImportJobRunner
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- RouteHandlerBuilderExtensions.TransformResultToNoContentResponse
- Response
- ModulesOptions.cs
- CorsOptions
- AuditLogOptions
- Response
- SecurityHeadersOptions.cs
- Request
- IResxLocalizer
- Request
- DatabaseOptions.cs
- IOtpService.StoreAsync
- ProductTemplateId
- RowOutcome
- Endpoint.ReserveSeriesAsync
- Refusals.Note
- Endpoint.MapEndpoint
- SecretProtector
- SendForEmail/Request.cs
- Endpoint.ListSessions
- FullTextSearchOptions
- ProjectionUpsertOutcome
- Response
- Approve/Request.cs
- IKeycloakAdminClient
- Response
- Request
- Response
- Error
- Endpoint.MapEndpoint
- Endpoint.MapEndpoint
- DevicesOptions
- Response
- Request
- CachingEntryDefaults
- SyntaxNode
- Request
- Request
- IAM.Domain
- StronglyTypedIdBinder.cs
- INotificationsDbContext
- BackgroundJobsModule.AddServices
- Request
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- AuditableEntityResponse
- Infrastructure/StringExtensions.cs
- Request
- StockReservation.Reserve
- StockLevelErrors.cs
- Inventory.Application/IAssemblyReference.cs
- Products/v1/My/Update/Request.cs
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- Response
- StoreStatus
- Response
- IResult
- ICoalescableIntegrationEvent
- ReverseProxyOptions
- Request
- DeviceSessionConstants.cs
- Request
- StockReservations/Constants.cs
- ProductTemplates/Constants.cs
- WarehouseOutcomeUnknownException
- Versioning/Setup.cs
- ConstraintViolationExtensions.SaveChangesDetectingConflictAsync
- Response
- ProductId
- Request
- Request
- RowParser.Parse
- WorkbookReader.ReadRows
- Request
- Response
- Request
- Request
- V1StockReservationCommittedDomainEventHandlers.cs
- Response
- Request
- IAutoMigrateMarker.cs
- RowOutcome
- Request
- Request
- Request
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

## Communities (332 total, 82 thin omitted)

### Community 0 - "StockLevel"
Cohesion: 0.08
Nodes (26): StockMovement, Quantity, QuantityOnHandAfter, Reason, ReservationId, Sequence, StockLevelId, Type (+18 more)

### Community 1 - "ReservationStatus"
Cohesion: 0.05
Nodes (32): V1StockReservationProviderStatusMirroredDomainEventExtensions, V1StockReservationReadOnlyResolvedDomainEvent, StatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation (+24 more)

### Community 2 - "Inventory.Application.Persistence"
Cohesion: 0.04
Nodes (32): Inventory.Application.WarehouseConnections, Products.Infrastructure.Spreadsheets, Inventory.Infrastructure.IntegrationEventHandlers, Common.Application.Persistence.Inbox, Inventory.Domain.WarehouseConnections.Errors, Inventory.Infrastructure.InterModuleRequestHandlers, Inventory.Application.Persistence, Inventory.Application.IntegrationEventHandlers (+24 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.06
Nodes (28): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, MethodResolver, ScheduledJobDiscovery, Run, Absorbing (+20 more)

### Community 5 - "OutboxMessage"
Cohesion: 0.04
Nodes (40): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+32 more)

### Community 6 - "JsonApiWarehouseGateway"
Cohesion: 0.16
Nodes (6): JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 7 - "system_diagnostics"
Cohesion: 0.07
Nodes (5): BackgroundJobs.Telemetry, BackgroundJobs, Inventory.Endpoints.StockLevels.v1.BulkAdjust, LoginMethods, SessionRevokedReasons

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.04
Nodes (17): IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore, S3PrivateObjectStore (+9 more)

### Community 9 - "Response"
Cohesion: 0.18
Nodes (10): Products.Endpoints.Products.v1.My.Get, PackageDimensionsResponse, Response, Attributes, Description, Name, PackageDimensions, Price (+2 more)

### Community 10 - "Result"
Cohesion: 0.05
Nodes (14): CollectionExtensions, FeatureFlagResultExtensions, Result, Result, Error, IsFailure, Value, Error (+6 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (41): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Common.Application.Search, Products.Endpoints.Stores, IAM.Endpoints.ApiKeys.v1.RotateSecret, Inventory.Endpoints.StockReservations.v1.WebhookCallback (+33 more)

### Community 12 - "Evaluator"
Cohesion: 0.10
Nodes (13): Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice, ChoiceValue (+5 more)

### Community 13 - "ProductImage"
Cohesion: 0.16
Nodes (9): V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, ProductImage, ContentType, ObjectKey, ProductId, SizeBytes, ProductImageId (+1 more)

### Community 14 - "IIntegrationEventOutbox"
Cohesion: 0.08
Nodes (14): IIntegrationEventOutbox, WarehouseSecretsReprotectRequestedIntegrationEvent, V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers, StockLowThresholdRecoveredIntegrationEventPublishingHandler, StockReservationCommittedIntegrationEventPublishingHandler, StockJobRequeueService (+6 more)

### Community 15 - "KeycloakTokenClient"
Cohesion: 0.13
Nodes (9): KeycloakTokens, KeycloakPaths, KeycloakTokenClient, TokenResponseRepresentation, AccessToken, ExpiresIn, RefreshExpiresIn, RefreshToken (+1 more)

### Community 16 - "AuditableEntity"
Cohesion: 0.10
Nodes (18): AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn, Version (+10 more)

### Community 17 - "Endpoint.SearchAsync"
Cohesion: 0.24
Nodes (7): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, Request, ProductName, ProductsSearchCacheExtensions, SearchProductsByTermRequestHandler

### Community 18 - "ValueTask"
Cohesion: 0.10
Nodes (6): Common.Application.EndpointFilters, ProblemResponse, ResultToCreatedResponseTransformer, ResultToResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter

### Community 19 - "Products.Domain.Stores"
Cohesion: 0.05
Nodes (29): Products.Infrastructure.Persistence, Products.Endpoints.Stores.v1.GetApplication, Products.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Persistence.Seeding, Products.Application.Exports, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Infrastructure.Imports (+21 more)

### Community 20 - "ICollection"
Cohesion: 0.22
Nodes (6): ActorNames, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, UserDisplayCacheEntry

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.04
Nodes (21): LogRedaction, None, QueryString, RequestBody, ResponseBody, ImageSignature, HmacSignatureVerifier, RequestResponseBodyLoggingMiddleware (+13 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.06
Nodes (37): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+29 more)

### Community 24 - "DomainEvent"
Cohesion: 0.09
Nodes (18): V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent, V1StockLowThresholdRecoveredDomainEvent, V1StockQuantityChangedDomainEvent, MovementTypeSnapshot, Adjusted, Received (+10 more)

### Community 25 - "IOptions"
Cohesion: 0.03
Nodes (48): IRecurringBackgroundJobs, ResultToAcceptedResponseTransformer, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId (+40 more)

### Community 26 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 27 - "Baseline"
Cohesion: 0.06
Nodes (24): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, CsvWriter, AuditResult, AuditRun, EntryPointAudit (+16 more)

### Community 28 - "KeycloakPermissionClient.ListPermissionsAsync"
Cohesion: 0.14
Nodes (12): IKeycloakPermissionClient, GrantedPermission, HttpContentJsonExtensions, KeycloakPermissionClient, DecisionRepresentation, Result, PermissionRepresentation, ResourceName (+4 more)

### Community 29 - "ProductsOptions"
Cohesion: 0.08
Nodes (26): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+18 more)

### Community 30 - "RouteGroupBuilder"
Cohesion: 0.06
Nodes (20): Setup, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+12 more)

### Community 31 - "Setup.MapStockLevelsEndpoints"
Cohesion: 0.06
Nodes (23): Inventory.Endpoints.StockLevels.v1.Search, Inventory.Endpoints.StockLevels.v1.DailyTotals, Setup, Endpoint, Endpoint, Response, CommittedReservations, CommittedUnits (+15 more)

### Community 32 - "Expression"
Cohesion: 0.05
Nodes (10): IBackgroundJobs, PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie (+2 more)

### Community 33 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 34 - "Response"
Cohesion: 0.29
Nodes (7): Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 35 - "IDbContext"
Cohesion: 0.14
Nodes (8): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, ProjectionUpsertExtensions

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.07
Nodes (21): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, RequestLoggingOptions, ExcludedPathPrefixes (+13 more)

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.08
Nodes (23): CredentialRepresentation, Temporary, Type, Value, ErrorRepresentation, Error, ErrorDescription, ErrorMessage (+15 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.04
Nodes (31): Common.Infrastructure.Persistence.Inbox, Inventory.Domain.WebhookDeliveries, Common.Domain.StronglyTypedIds, Inventory.Domain.StockCounters, Inventory.Application.ProductSummaries, Common.Application.Persistence, Notifications.Infrastructure.Email.Brevo, Inventory.Infrastructure.Persistence.EntityConfigurations (+23 more)

### Community 39 - "ApiKeyResponse"
Cohesion: 0.07
Nodes (20): ApiKeyResponse, ActsForUserId, CreatedAt, CreatedBy, ExpiresAt, Id, LastUsedAt, Mode (+12 more)

### Community 40 - "SmsOptions"
Cohesion: 0.10
Nodes (21): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+13 more)

### Community 42 - "Tracer"
Cohesion: 0.12
Nodes (3): Subject, Tracer, Scope

### Community 43 - "DefaultIdType"
Cohesion: 0.04
Nodes (33): IWarehouseGateway, IWarehouseGatewayFactory, WarehouseStockQuantity, StockReservationId, WarehouseConnection, BaseUrl, EncryptedApiCredential, EncryptedWebhookSecret (+25 more)

### Community 44 - "Endpoint.ApplyAsync"
Cohesion: 0.13
Nodes (14): DeprovisionUserRequest, DeprovisionUserResponse, ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected (+6 more)

### Community 45 - "OutboxOptions"
Cohesion: 0.05
Nodes (27): OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes, MaxBackoffSeconds (+19 more)

### Community 46 - "Task"
Cohesion: 0.03
Nodes (11): IVariantFeatureManagerExtensions, IInboxStore, StockPushDueIntegrationEvent, CoalesceKey, AccessTokenReader, WarehouseHttpGateway, StockLevelRowLock, StockCounterWriter (+3 more)

### Community 48 - "BrevoEmailGateway"
Cohesion: 0.07
Nodes (22): Setup, ServiceAccountTokenProvider, IEmailGateway, BrevoEmailGateway, SendContact, Email, Name, SendErrorBody (+14 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.12
Nodes (9): HandlerEntry, Implementation, MethodBody, ProgramIndex, AllHandlers, Bodies, Errors, HubMethods (+1 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "ApplicationUserId"
Cohesion: 0.07
Nodes (20): IBackgroundUserContext, UserId, CacheKeys, For, ApplicationUserId, IsEmpty, Value, BackgroundUserContext (+12 more)

### Community 52 - "IamModule.MapEndpoints"
Cohesion: 0.14
Nodes (5): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, Response, ClientKey, Setup, Endpoint

### Community 53 - "EmailOptions"
Cohesion: 0.09
Nodes (24): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+16 more)

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.16
Nodes (6): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration, KeyedResiliencePipelines

### Community 55 - "OtpOptions"
Cohesion: 0.06
Nodes (23): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+15 more)

### Community 56 - "KeycloakAdminClient.GetUserSessionsAsync"
Cohesion: 0.25
Nodes (5): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler, DeviceRegistryReconciliationService

### Community 58 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 59 - "RowResult"
Cohesion: 0.20
Nodes (9): ProductImportRowError, BatchSummary, RowResult, Created, Unchanged, Updated, ProductRow, RowParser (+1 more)

### Community 60 - "List"
Cohesion: 0.03
Nodes (53): ApiKeyScope, CreatedKeycloakApiKey, IKeycloakApiKeyStore, KeycloakApiKey, KeycloakApiKeyPage, NewKeycloakApiKey, UpdateKeycloakApiKey, KeycloakUser (+45 more)

### Community 61 - "InventoryDbContext"
Cohesion: 0.08
Nodes (22): StoreDailyStockTotal, CommittedReservations, CommittedUnits, Day, StoreId, StockPushDirtyItem, LastErrorKey, MarkedOn (+14 more)

### Community 62 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 63 - "IIntegrationEventOutbox.Collect"
Cohesion: 0.07
Nodes (20): DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, StoreAccessChangedIntegrationEvent, V1StoreAccessDomainEventHandlers, StoreApprovedAccessPublishingHandler, StoreCreatedAccessPublishingHandler, StoreDeactivatedAccessPublishingHandler (+12 more)

### Community 64 - "PolicyEvaluation"
Cohesion: 0.05
Nodes (39): ReferenceGenerators.Authorization, ApiOperation, Route, ApiOperations, AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry (+31 more)

### Community 65 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.09
Nodes (14): CaptchaOptionsValidator, InventoryOptionsValidator, KeycloakOptionsValidator, OtpOptionsValidator, SecretProtectionOptions, EncryptionKey, PreviousEncryptionKeys, SecretProtectionOptionsValidator (+6 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.09
Nodes (13): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ProjectCompilation, LoadedProgram, WorkspaceLoader, EachItem (+5 more)

### Community 67 - "StoreAccess"
Cohesion: 0.11
Nodes (13): ProjectionEntity, SourceVersion, ProductSummary, Name, ProductId, StoreId, StoreAccess, IsActive (+5 more)

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.29
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 71 - "Response"
Cohesion: 0.29
Nodes (6): Products.Endpoints.Products.v1.Search, Response, Description, Name, Price, Quantity

### Community 72 - "EffectKind"
Cohesion: 0.07
Nodes (25): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, CandidateKind, GatewayLikeInterface, HttpClientUser, MakerOfListedObjects (+17 more)

### Community 73 - "SetAttributes/Request.cs"
Cohesion: 0.19
Nodes (11): Products.Endpoints.Products.v1.My.SetAttributes, Request, AttributeItem, Name, Value, Body, Id, RequestBody (+3 more)

### Community 76 - "ProductId"
Cohesion: 0.06
Nodes (27): V1ProductNameUpdatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, V1ProductDescriptionUpdatedDomainEvent, V1ProductNameUpdatedDomainEvent, Product (+19 more)

### Community 77 - "IEnumerable"
Cohesion: 0.18
Nodes (5): Dependent, Holder, PersistenceModel, RowChange, RowChanges

### Community 78 - "KeycloakOptions"
Cohesion: 0.10
Nodes (21): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+13 more)

### Community 79 - "AuditableEntityConfiguration"
Cohesion: 0.24
Nodes (7): AuditableEntityConfiguration, AuditLogEntryConfiguration, ProcessedMessageConfiguration, StockReservationConfiguration, WarehouseConnectionConfiguration, ProductConfiguration, StoreConfiguration

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "DefaultIdType"
Cohesion: 0.03
Nodes (56): IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration, MemoryCacheSizeLimit (+48 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.02
Nodes (81): Products.Endpoints.Products.v1.ListImports, Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.WarehouseConnections.v1.Search, IAM.Endpoints.ApiKeys.v1.List, PaginationRequest, After, IncludeTotal, PageNumber (+73 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.15
Nodes (5): JobRowConfiguration, TrigramIndexExtensions, StronglyTypedIdValueConverter, ProductExportJobConfiguration, ProductImportJobConfiguration

### Community 85 - "system_net"
Cohesion: 0.06
Nodes (10): IAM.Infrastructure.Auth.ApiKeys, IAM.Infrastructure.Keycloak.Representations, Inventory.Infrastructure.Gateway, IAM.Infrastructure.Auth, Common.Infrastructure.Resiliency, Inventory.Application.Gateway, IAM.Domain.Errors, IAM.Infrastructure.Keycloak (+2 more)

### Community 86 - "ILogger"
Cohesion: 0.04
Nodes (9): AuditLogRetentionService, DatabaseSeederOrchestrator, MigrationGuard, SeedingCompletionTracker, GlobalExceptionHandlingMiddleware, StockReservationExpirySweepService, StoreAccessReconciliationJobRegistrar, NotificationsHub (+1 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.05
Nodes (26): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, AuthorizationMatrixGenerator, Name, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator (+18 more)

### Community 89 - "AlertRecipientsReconciliationJob.FetchPageAsync"
Cohesion: 0.19
Nodes (7): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot, AlertRecipientsCursor

### Community 90 - "Dictionary"
Cohesion: 0.13
Nodes (11): StaleScenarioAudit, TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames (+3 more)

### Community 91 - "NotificationPayload"
Cohesion: 0.15
Nodes (5): INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage, SignalRNotificationDispatcher

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 93 - "Setup.AddNotificationsSignalR"
Cohesion: 0.13
Nodes (5): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup, Setup, SubjectUserIdProvider

### Community 94 - "AlertRecipientsReconciliationJob"
Cohesion: 0.11
Nodes (9): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, ProjectionReconciliationJob, AlertRecipientsReconcileJobRegistrar (+1 more)

### Community 96 - "TimeProvider"
Cohesion: 0.09
Nodes (15): JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, StockBulkAdjustJobHousekeeping, StockJobsHousekeeping, MarkStockPushDirtyOnStockQuantityChangedHandler (+7 more)

### Community 97 - "KeycloakPermissionRequirement"
Cohesion: 0.14
Nodes (4): KeycloakPermission, KeycloakPermissionPolicyProvider, KeycloakPermissionRequirement, Permission

### Community 98 - "Store.RemoveProduct"
Cohesion: 0.13
Nodes (10): V1ProductImagesRemovedWithProductDomainEventHandlers, ProductImageObjectsOrphanedIntegrationEventPublishingHandler, V1ProductAddedToStoreDomainEvent, ProductSnapshot, V1ProductAddedToStoreDomainEventExtensions, V1ProductImagesRemovedWithProductDomainEvent, V1ProductRemovedFromStoreDomainEvent, ProductSnapshot (+2 more)

### Community 99 - "Response"
Cohesion: 0.17
Nodes (11): Products.Endpoints.Products.v1.Get, PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions (+3 more)

### Community 100 - "Response"
Cohesion: 0.05
Nodes (39): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email (+31 more)

### Community 101 - "JobRow"
Cohesion: 0.11
Nodes (13): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+5 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.10
Nodes (8): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, NotificationsTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.11
Nodes (12): IAM.Endpoints.ApiKeys.v1.ListScopes, Endpoint, Response, Description, Endpoints, Mode, Name, Resource (+4 more)

### Community 105 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.06
Nodes (27): Notifications.Application.Otp, Common.Endpoints, Common.InterModuleRequests, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Common.Application.Caching, Common.Application.FeatureManagement, IAM.Endpoints.Otp (+19 more)

### Community 107 - "LogRedactionExtensions.RedactRequestBodyInLogs"
Cohesion: 0.07
Nodes (25): LogRedactionExtensions, LogRedactionMetadata, Endpoint, Endpoint, Setup, Endpoint, Endpoint, Endpoint (+17 more)

### Community 108 - "IInterModuleRequest"
Cohesion: 0.14
Nodes (9): IInterModuleRequest, IssueVerificationTokenRequest, IssueVerificationTokenResponse, VerifyEmailOtpRequest, VerifyEmailOtpResponse, VerifyEmailOtpResponseExtensions, IssueVerificationTokenRequestHandler, VerifyEmailOtpRequestHandler (+1 more)

### Community 109 - "InterModuleRequestHandler"
Cohesion: 0.24
Nodes (5): IInterModuleRequestHandler, InterModuleRequestHandler, GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler

### Community 110 - "Common.Domain"
Cohesion: 0.09
Nodes (8): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1, Common.Domain

### Community 111 - "CaptchaOptions"
Cohesion: 0.12
Nodes (15): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+7 more)

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.29
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "OpenApiOptions"
Cohesion: 0.14
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 114 - "IlScanner"
Cohesion: 0.18
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 115 - "GrantedPermissionReader"
Cohesion: 0.14
Nodes (5): ApiKeyClients, IdAsString, GrantedPermissionReader, GrantedPermissionSet, KeycloakPermissionAuthorizationHandler

### Community 116 - "Setup.Logger.cs"
Cohesion: 0.11
Nodes (4): Host, Host.Middlewares, Host.Infrastructure, Program

### Community 117 - "ObservabilityOptions"
Cohesion: 0.07
Nodes (18): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+10 more)

### Community 118 - "Setup.AddCustomSwagger"
Cohesion: 0.24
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
Cohesion: 0.14
Nodes (13): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+5 more)

### Community 124 - "GeneratedRegex"
Cohesion: 0.11
Nodes (7): SecretSettingNames, SecretNames, EntryNames, EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.19
Nodes (10): Products.Endpoints.Stores.v1.Update, Request, Body, Id, RequestBody, Address, Description, Name (+2 more)

### Community 126 - "OptionsSource"
Cohesion: 0.06
Nodes (18): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+10 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.21
Nodes (8): WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration, WebhookDeliveries

### Community 128 - "IReadOnlyList"
Cohesion: 0.06
Nodes (25): RequestBody, ExpiresAt, Name, Scopes, Options, AuditInput, EffectAudit, Observed (+17 more)

### Community 129 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.15
Nodes (4): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RetryAfterHeaderExtensions, RateLimitingMiddleware

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.04
Nodes (24): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, Setup, Setup, Setup, Setup (+16 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.05
Nodes (28): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+20 more)

### Community 134 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "RequestBody"
Cohesion: 0.05
Nodes (35): Inventory.Endpoints.StockReservations.v1.Commit, Inventory.Endpoints.StockLevels.v1.Adjust, Inventory.Endpoints.StockReservations.v1.Reserve, Request, Body, Id, RequestBody, Quantity (+27 more)

### Community 137 - "HttpContext"
Cohesion: 0.24
Nodes (4): RequestBodyLimitMetadata, MaxBodyBytes, HttpContextExtensions, RateLimitPartitions

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 141 - "Type"
Cohesion: 0.07
Nodes (24): ReferenceGenerators.Catalog, CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant (+16 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.09
Nodes (16): Setup, Endpoint, Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId, ProviderReference (+8 more)

### Community 145 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 146 - "Response"
Cohesion: 0.13
Nodes (15): ProductExportJob, FileName, ObjectKey, StoreId, Response, FailureKey, FileName, FinishedOn (+7 more)

### Community 147 - "IModule"
Cohesion: 0.05
Nodes (30): RequestBodyLimitMiddleware, Setup, IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority (+22 more)

### Community 148 - "InterModuleRequestOptions"
Cohesion: 0.14
Nodes (9): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestHandlerDefinition, RequestType (+1 more)

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "Common.Infrastructure.Extensions"
Cohesion: 0.09
Nodes (11): Common.Infrastructure.RateLimiting, Products.Infrastructure.RateLimiting, Common.Infrastructure.Extensions, Notifications.Infrastructure.Hubs, Notifications.Application.Hubs, IAM.Infrastructure.RateLimiting, Inventory.Infrastructure.RateLimiting, Common.Infrastructure.Caching (+3 more)

### Community 151 - "WarehouseConnectionId"
Cohesion: 0.07
Nodes (23): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+15 more)

### Community 152 - "VerifyPhoneOtpResponse"
Cohesion: 0.21
Nodes (8): OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse, VerifyPhoneOtpResponseExtensions, VerifyPhoneOtpRequestHandler

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.07
Nodes (24): ISmsGateway, SmsCategory, CommercialIndividual, CommercialMerchant, Transactional, OtpTemplateConfiguration, DummySmsGateway, NetGsmSmsGateway (+16 more)

### Community 154 - "ProcessedMessage"
Cohesion: 0.18
Nodes (6): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, InboxStore, ModuleName

### Community 155 - "Setup.AddModuleDbContext"
Cohesion: 0.08
Nodes (13): IDatabaseSeeder, Priority, ApplyAuditingInterceptor, ApplySearchLanguageInterceptor, Setup, Setup, Setup, Setup (+5 more)

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.11
Nodes (10): ApiKeyFormat, ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled (+2 more)

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 160 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 161 - "FixedWindow"
Cohesion: 0.27
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 162 - "V1WarehouseConnectionCreatedDomainEvent"
Cohesion: 0.16
Nodes (10): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, WarehouseProvider, Dummy (+2 more)

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator, RequestValidator

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (64): AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, CachingOptionsValidator, Redis, AppName, Host, Password (+56 more)

### Community 166 - "DateTimeOffset"
Cohesion: 0.05
Nodes (31): ServiceAccountTokenCache, AccessToken, ExpiresAt, V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderEventTimeRecordedDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent (+23 more)

### Community 167 - "Task"
Cohesion: 0.04
Nodes (46): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, PaginationResponse, HasNext (+38 more)

### Community 168 - "Endpoint.GetStockLevelSafelyAsync"
Cohesion: 0.44
Nodes (3): GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 169 - "Request"
Cohesion: 0.25
Nodes (7): Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 172 - "StoreId"
Cohesion: 0.09
Nodes (14): V1StoreAddressUpdatedDomainEvent, V1StoreApplicationSubmittedDomainEvent, V1StoreDescriptionUpdatedDomainEvent, V1StoreNameUpdatedDomainEvent, V2StoreAddressUpdatedDomainEvent, Store, Address, Description (+6 more)

### Community 173 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

### Community 174 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 175 - "IdentityScheme"
Cohesion: 0.32
Nodes (6): IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator

### Community 176 - "RouteHandlerBuilderExtensions.RequireScope"
Cohesion: 0.06
Nodes (22): Products.Endpoints.Stores.v1.Create, RouteHandlerBuilderExtensions, Endpoint, Endpoint, Endpoint, Response, Id, Endpoint (+14 more)

### Community 177 - "FirebasePushGateway"
Cohesion: 0.18
Nodes (3): IPushGateway, DummyPushGateway, FirebasePushGateway

### Community 179 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 181 - "RabbitMqOptions"
Cohesion: 0.17
Nodes (12): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+4 more)

### Community 182 - "ResolveReadOnly/Request.cs"
Cohesion: 0.31
Nodes (6): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Request, Body, Id, RequestBodyValidator, RequestValidator

### Community 183 - "ProductImportJob"
Cohesion: 0.10
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 184 - "FormApiWarehouseGateway"
Cohesion: 0.36
Nodes (3): FormApiWarehouseGateway, HoldEnvelope, HoldResult

### Community 185 - "ReleaseReconcileOutcome"
Cohesion: 0.20
Nodes (8): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Endpoint, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 186 - "Response"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Response, EmailVerificationToken, IsRegistered

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.32
Nodes (5): StockBulkAdjustRowError, BatchSummary, RowResult, Adjusted, SheetRow

### Community 188 - "Response"
Cohesion: 0.29
Nodes (6): Products.Endpoints.Products.v1.My.Search, Response, Description, Name, Price, Quantity

### Community 190 - "ProviderStatusSnapshot"
Cohesion: 0.29
Nodes (7): ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 191 - "FeatureFlags"
Cohesion: 0.33
Nodes (5): FeatureFlags, Checkout, IAM, Notifications, Products

### Community 192 - "Request"
Cohesion: 0.29
Nodes (6): Request, ApiCredential, BaseUrl, Provider, StoreId, RequestValidator

### Community 193 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, QueuedOn, Reason (+6 more)

### Community 194 - "ProjectionReconciliationOptions"
Cohesion: 0.40
Nodes (4): ProjectionReconciliationOptions, MaxPages, PageSize, ProjectionReconciliationOptionsValidator

### Community 195 - "Attribute"
Cohesion: 0.16
Nodes (8): Common.Domain.DataProtection, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute

### Community 196 - "Response"
Cohesion: 0.29
Nodes (7): Response, Address, CreatedOn, Description, Id, Name, OwnerId

### Community 197 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.11
Nodes (8): NoCaptchaService, ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 205 - "ProductImportJobRunner"
Cohesion: 0.19
Nodes (3): ProductImportJobId, ProductImportJobRunner, Slice

### Community 210 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.10
Nodes (12): Products.Endpoints.Products.v1.AddImage, ResultToResponseTransformer, RouteHandlerBuilderExtensions, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions (+4 more)

### Community 211 - "Response"
Cohesion: 0.29
Nodes (7): Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 212 - "ModulesOptions.cs"
Cohesion: 0.50
Nodes (3): ModulesOptions, EnabledModules, ModulesOptionsValidator

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 214 - "AuditLogOptions"
Cohesion: 0.29
Nodes (6): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator

### Community 215 - "Response"
Cohesion: 0.18
Nodes (9): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent, LastAccessAt (+1 more)

### Community 216 - "SecurityHeadersOptions.cs"
Cohesion: 0.50
Nodes (3): SecurityHeadersOptions, Headers, SecurityHeadersOptionsValidator

### Community 217 - "Request"
Cohesion: 0.29
Nodes (7): Request, Description, Name, Price, ProductTemplateId, Quantity, Sku

### Community 218 - "IResxLocalizer"
Cohesion: 0.03
Nodes (55): Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, Inventory.Endpoints.WarehouseConnections.v1.My.Search, RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, StringExtensions, CommonValidations, Request (+47 more)

### Community 219 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 220 - "DatabaseOptions.cs"
Cohesion: 0.50
Nodes (3): DatabaseOptions, ConnectionString, DatabaseOptionsValidator

### Community 221 - "IOtpService.StoreAsync"
Cohesion: 0.19
Nodes (5): OtpCacheEntry, OtpVerificationOutcome, InvalidOtp, Success, TooManyAttempts

### Community 222 - "ProductTemplateId"
Cohesion: 0.08
Nodes (22): Products.Endpoints.ProductTemplates.v1.Create, ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId (+14 more)

### Community 223 - "RowOutcome"
Cohesion: 0.40
Nodes (5): RowOutcome, Created, Rejected, Unchanged, Updated

### Community 224 - "Endpoint.ReserveSeriesAsync"
Cohesion: 0.21
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReserveSeries, GetProductRequest, GetProductResponse, Endpoint, Response, Ids, GetProductRequestHandler

### Community 226 - "Endpoint.MapEndpoint"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.My.AddProduct, Response, Id

### Community 227 - "SecretProtector"
Cohesion: 0.14
Nodes (7): SecretProtector, WebhookRoute, Endpoint, Response, Id, WebhookPath, WebhookSecret

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "Endpoint.ListSessions"
Cohesion: 0.32
Nodes (5): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, Endpoint, GetDeviceSessionsRequestHandler

### Community 230 - "FullTextSearchOptions"
Cohesion: 0.05
Nodes (38): Project Instructions (CLAUDE.md), 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids (+30 more)

### Community 231 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 232 - "Response"
Cohesion: 0.29
Nodes (7): Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 233 - "Approve/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "IKeycloakAdminClient"
Cohesion: 0.09
Nodes (19): UserSignedInIntegrationEvent, IInterModuleRequestClient, BindDeviceSessionRequest, BindDeviceSessionResponse, DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse, ICaptchaService, IKeycloakAdminClient (+11 more)

### Community 235 - "Response"
Cohesion: 0.29
Nodes (7): Response, Address, Description, Name, OwnerId, ProductCount, Status

### Community 236 - "Request"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg (+3 more)

### Community 237 - "Response"
Cohesion: 0.33
Nodes (5): Products.Endpoints.ProductTemplates.v1.Search, Response, Brand, Color, Model

### Community 238 - "Error"
Cohesion: 0.07
Nodes (26): Error, Key, ParameterName, StatusCode, SubErrors, Value, CaptchaErrors, ApiKeyErrors (+18 more)

### Community 239 - "Endpoint.MapEndpoint"
Cohesion: 0.33
Nodes (4): Products.Endpoints.Stores.v1.My.Create, Endpoint, Response, Id

### Community 240 - "Endpoint.MapEndpoint"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.AddProduct, Response, Id

### Community 241 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 242 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 243 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 244 - "CachingEntryDefaults"
Cohesion: 0.33
Nodes (6): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration

### Community 245 - "SyntaxNode"
Cohesion: 0.15
Nodes (4): ConditionText, ErrorKeys, PathCondition, PathConditions

### Community 246 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 247 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 250 - "INotificationsDbContext"
Cohesion: 0.18
Nodes (11): ResxLocalizationOptions, DefaultCulture, SupportedCultures, SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, INotificationsDbContext (+3 more)

### Community 251 - "BackgroundJobsModule.AddServices"
Cohesion: 0.12
Nodes (3): JobMetricsFilter, RecurringJobDue, SkipOverlappingRecurringJobFilter

### Community 252 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 260 - "AuditableEntityResponse"
Cohesion: 0.33
Nodes (6): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn

### Community 262 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 266 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 269 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 270 - "StoreStatus"
Cohesion: 0.33
Nodes (5): StoreStatus, Active, Inactive, PendingApproval, Suspended

### Community 271 - "Response"
Cohesion: 0.33
Nodes (6): Response, Address, Description, Name, OwnerId, Status

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 277 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 283 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 284 - "ProductId"
Cohesion: 0.08
Nodes (13): V1ProductCreatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, ProductCreatedIntegrationEventPublishingHandler, V1ProductCreatedDomainEvent, V1ProductSkuAssignedDomainEvent, ProductId, Request, Id (+5 more)

### Community 285 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 286 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 289 - "Request"
Cohesion: 0.40
Nodes (4): Request, File, Id, RequestValidator

### Community 290 - "Response"
Cohesion: 0.50
Nodes (3): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, Response, IsRegistered

### Community 291 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 292 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 294 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 296 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 298 - "RowOutcome"
Cohesion: 0.67
Nodes (3): RowOutcome, Adjusted, Rejected

### Community 299 - "Request"
Cohesion: 0.40
Nodes (4): Request, Body, Id, RequestValidator

### Community 300 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 301 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 302 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 304 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 309 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 316 - "Common.Application.Options"
Cohesion: 0.03
Nodes (42): Common.Infrastructure.Modules, Common.Infrastructure.Persistence, Notifications.Application.Sms, Notifications.Infrastructure.Devices, Notifications.Application.Push, Inventory.Endpoints, Common.Endpoints.Versioning, Notifications.Infrastructure.Email (+34 more)

### Community 317 - "WarehouseAddressPolicy"
Cohesion: 0.39
Nodes (4): Connect a store to a warehouse system, Queued work: accept, queue, poll, Your first requests, WarehouseAddressPolicy

### Community 323 - "fluentvalidation"
Cohesion: 0.05
Nodes (39): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Inventory.Endpoints.StockLevels.v1.Receive, Inventory.Endpoints.StockReservations.v1.My.Search, IAM.Domain.Users (+31 more)

## Knowledge Gaps
- **1398 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1393 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2098 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **82 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `Inventory.Application.Persistence`, `system_diagnostics`, `Common.Domain.ResultMonad`, `Products.Domain.Stores`, `ResiliencyOptions`, `Baseline`, `microsoft_entityframeworkcore`, `SmsOptions`, `EmailOptions`, `ValidationContextExtensions.IsProduction`, `system_net`, `Common.InterModuleRequests.Contracts`, `Setup.Logger.cs`, `GeneratedRegex`, `PushOptions`, `Host.Swagger`, `Common.Infrastructure.Extensions`, `FixedWindow`, `CustomValidator`, `IdentityScheme`, `OutboxOptions.cs`, `ProjectionReconciliationOptions`, `Attribute`, `ModulesOptions.cs`, `CorsOptions`, `AuditLogOptions`, `SecurityHeadersOptions.cs`, `IResxLocalizer`, `DatabaseOptions.cs`, `DevicesOptions`, `ReverseProxyOptions`, `Setup.ForwardedHeaders.cs`, `fluentvalidation`?**
  _High betweenness centrality (0.057) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1398 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevel` be split into smaller, more focused modules?**
  _Cohesion score 0.07575757575757576 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `ReservationStatus`, `IPrivateObjectStore`, `ProductImage`, `KeycloakTokenClient`, `Endpoint.SearchAsync`, `DomainEvent`, `Expression`, `StockBulkAdjustJobRunner`, `DefaultIdType`, `Endpoint.ApplyAsync`, `Task`, `BrevoEmailGateway`, `ApplicationUserId`, `IamModule.MapEndpoints`, `OtpOptions`, `RowResult`, `List`, `IIntegrationEventOutbox.Collect`, `Persistence conventions`, `ProductId`, `NotificationPayload`, `Store.RemoveProduct`, `IInterModuleRequest`, `WarehouseConnectionId`, `VerifyPhoneOtpResponse`, `NetGsmSmsGateway`, `SmsOtpDispatchOutcome`, `DateTimeOffset`, `Task`, `StoreId`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `EmailOtpDispatchOutcome`, `ReCaptchaService`, `ProductImportJobRunner`, `ProductTemplateId`, `Endpoint.ReserveSeriesAsync`, `Refusals.Note`, `SecretProtector`, `Endpoint.ListSessions`, `IKeycloakAdminClient`, `Error`, `IResult`, `ConstraintViolationExtensions.SaveChangesDetectingConflictAsync`, `RowParser.Parse`?**
  _High betweenness centrality (0.050) - this node is a cross-community bridge._
- **Should `ReservationStatus` be split into smaller, more focused modules?**
  _Cohesion score 0.050170068027210885 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUserId` connect `ApplicationUserId` to `StockLevel`, `IPrivateObjectStore`, `KeycloakTokenClient`, `AuditableEntity`, `ICollection`, `DeviceRegistration`, `ProductsOptions`, `Response`, `microsoft_entityframeworkcore`, `ApiKeyResponse`, `Endpoint.ApplyAsync`, `Task`, `KeycloakAdminClient.GetUserSessionsAsync`, `Request`, `List`, `IIntegrationEventOutbox.Collect`, `StoreAccess`, `DefaultIdType`, `PaginationRequest`, `EntityTypeBuilder`, `ILogger`, `AlertRecipientsReconciliationJob.FetchPageAsync`, `NotificationPayload`, `Response`, `JobRow`, `InterModuleRequestHandler`, `JsonSerializerOptions`, `Task`, `StoreId`, `ProductImportJob`, `Response`, `Response`, `Endpoint.ListSessions`, `Response`, `IKeycloakAdminClient`, `Response`, `INotificationsDbContext`, `AuditableEntityResponse`, `Response`?**
  _High betweenness centrality (0.038) - this node is a cross-community bridge._
- **Should `Inventory.Application.Persistence` be split into smaller, more focused modules?**
  _Cohesion score 0.041023166023166024 - nodes in this community are weakly interconnected._