# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-19)

## Corpus Check
- 984 files · ~202,956 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7690 nodes · 23347 edges · 319 communities (240 shown, 79 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 1846 edges (avg confidence: 0.81)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `2ea31680`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- EntryPoints.Of
- Request
- Inventory.Application.Persistence
- IReadOnlyList
- OutboxMessage
- JsonApiWarehouseGateway
- system_diagnostics
- IPrivateObjectStore
- Response
- Task
- Common.Domain.ResultMonad
- Evaluator
- system_text
- InventoryOptions
- KeycloakTokenClient
- AuditLogEntry
- Endpoint.SearchAsync
- ValueTask
- ProductImportJobRunner.cs
- ApiKeyResponse
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- StockLevelId
- IOptions
- ResiliencyOptions
- Baseline
- TokenErrorRepresentation
- ProductsOptions
- RouteGroupBuilder
- Inventory.Endpoints.StockLevels.v1.DailyTotals
- PaginationQueryableExtensions
- Response
- AuditableEntityResponse
- IDbContext
- BackgroundJobsOptions
- AdminRepresentations.cs
- microsoft_entityframeworkcore
- Setup.MapApiKeysEndpoints
- SmsOptions
- StockBulkAdjustJobRunner
- Tracer
- DefaultIdType
- IKeycloakApiKeyStore
- OutboxOptions
- Task
- Outbox Misuse Check
- BrevoEmailGateway
- ProgramIndex
- host
- ApplicationUserId
- IamModule.MapEndpoints
- SolutionReflection
- KeyedResiliencePipelines
- OtpOptions
- KeycloakAdminClient.GetUserSessionsAsync
- Cross-Module Reference Violation
- system_text_json_serialization
- RowResult
- List
- InventoryDbContext
- Unreachable
- IIntegrationEventOutbox.Collect
- RolePolicyKind.Passing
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
- ProductId
- IEnumerable
- KeycloakOptions
- PolicyEvaluation
- IReceiveEndpointConfigurator
- Request
- DefaultIdType
- PaginationRequest
- EntityTypeBuilder
- RealmAuthorization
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
- ProductExportJobRunner
- KeycloakPermissionRequirement
- ModuleCatalogGenerator.Generate
- Response
- Response
- JobRow
- NotificationsTelemetry
- Newness
- Endpoint.EndpointsByScope
- Reserve/Request.cs
- Common.InterModuleRequests.Contracts
- LogRedactionExtensions.RedactResponseBodyInLogs
- IAM.Application.Captcha.Services
- ReferenceGenerators.Authorization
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
- FullTextSearchOptions
- ChunkEncodingFreeS3Client
- Response
- IApplicationBuilder
- InterModuleRequestOptions
- JsonSerializerOptions
- Keycloak realm as code
- WarehouseConnectionId
- IDecisionStrategy
- NetGsmSmsGateway.SendAsync
- ProcessedMessage
- IAuditableEntity
- Endpoint.EndpointsByScope
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- Your first requests
- Request
- Request
- V1WarehouseConnectionCreatedDomainEvent
- SmsOtpDispatchOutcome
- Request
- CustomValidator
- DateTimeOffset
- Task
- Endpoint.GetStockLevelSafelyAsync
- Request
- Notifications.Application/IAssemblyReference.cs
- SendRequestBody
- StoreId
- PaginationCursor
- RequestBody
- DisableChunkEncodingHandler
- RouteHandlerBuilderExtensions.TransformResultToNoContentResponse
- StatusSnapshot
- FlagsEnumDocumentFilter.CombinedValue
- OutboxOptions.cs
- WorkbookReader.ReadRows
- RabbitMqOptions
- ResolveReadOnly/Request.cs
- ProductImportJob
- HoldEnvelope
- ReleaseReconcileOutcome
- ResultTelemetryExtensions
- StockBulkAdjustJobRunner.SaveBatchAsync
- JobStatus
- IIntegrationEventOutbox.Collect
- ProviderStatusSnapshot
- FeatureFlags
- Request
- Response
- ProjectionReconciliationOptions
- Attribute
- Response
- EmailOtpDispatchOutcome
- WarehouseResiliencePipelines
- IReadOnlyList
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
- Request
- ModulesOptions.cs
- CorsOptions
- AuditLogOptions
- SearchLanguageResolver
- Response
- Request
- IResxLocalizer
- Request
- ProviderSnapshot
- Request
- ProductTemplateId
- RowOutcome
- Endpoint.ReserveSeriesAsync
- Refusals.Note
- Endpoint.MapEndpoint
- SecretProtector
- SendForEmail/Request.cs
- Endpoint.ListSessions
- Key decisions
- ProjectionUpsertOutcome
- Request
- Approve/Request.cs
- IKeycloakAdminClient
- Inventory.Endpoints
- Request
- IAM.Endpoints
- Error
- Endpoint.MapEndpoint
- Endpoint.MapEndpoint
- DevicesOptions
- Products.Endpoints
- Notifications.Infrastructure
- CachingOptions.cs
- SyntaxNode
- Request
- Request
- IAM.Domain
- StronglyTypedIdBinder.cs
- ObjectStorageRetryMode
- BackgroundJobsModule.AddServices
- Request
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- KeycloakPaths
- IModule
- Request
- Inventory.Application/IAssemblyReference.cs
- Products/v1/My/Update/Request.cs
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- Response
- ReverseProxyOptions
- Request
- DeviceSessionConstants.cs
- StockReservations/Constants.cs
- ProductTemplates/Constants.cs
- Versioning/Setup.cs
- ConstraintViolationExtensions.SaveChangesDetectingConflictAsync
- ProductId
- Request
- Request
- WorkbookReader.ReadRows
- Request
- Request
- WarehouseConnectionResponse
- Setup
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
- `5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor` --references--> `FullTextSearchOptions`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Application/Options/FullTextSearchOptions.cs
- `Gotchas` --references--> `FullTextSearchOptions`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Application/Options/FullTextSearchOptions.cs
- `Full-Text Search` --references--> `ApplySearchLanguageInterceptor`  [INFERRED]
  docs/full-text-search.md → src/Common/Common.Infrastructure/Persistence/Auditing/ApplySearchLanguageInterceptor.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Local Infrastructure Stack** — docker_compose_postgres, docker_compose_rabbitmq, docker_compose_redis, docker_compose_aspire_dashboard [EXTRACTED 1.00]

## Communities (319 total, 79 thin omitted)

### Community 0 - "EntryPoints.Of"
Cohesion: 0.13
Nodes (9): AuditInput, EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint, Card, CardRoute, CardsFile (+1 more)

### Community 1 - "Request"
Cohesion: 0.29
Nodes (7): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord

### Community 2 - "Inventory.Application.Persistence"
Cohesion: 0.07
Nodes (21): Inventory.Application.WarehouseConnections, Inventory.Infrastructure.IntegrationEventHandlers, Inventory.Domain.WarehouseConnections.Errors, Inventory.Infrastructure.InterModuleRequestHandlers, Inventory.Application.Persistence, Inventory.Endpoints.StockReservations.v1.WebhookCallback, Inventory.Infrastructure.Gateway, Inventory.Domain.StockReservations (+13 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.06
Nodes (29): ConditionText, Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, ScheduledJobDiscovery, Run, Absorbing (+21 more)

### Community 5 - "OutboxMessage"
Cohesion: 0.06
Nodes (24): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+16 more)

### Community 6 - "JsonApiWarehouseGateway"
Cohesion: 0.17
Nodes (7): FormApiWarehouseGateway, JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 7 - "system_diagnostics"
Cohesion: 0.04
Nodes (11): Notifications.Application.Push, BackgroundJobs.Telemetry, BackgroundJobs, Common.Infrastructure.Auth.Services, IAM.Infrastructure.Auth, Notifications.Infrastructure.Hubs, Notifications.Application.Hubs, Notifications.Infrastructure.Push.Firebase (+3 more)

### Community 8 - "IPrivateObjectStore"
Cohesion: 0.05
Nodes (13): IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore, S3PrivateObjectStore (+5 more)

### Community 9 - "Response"
Cohesion: 0.18
Nodes (10): Products.Endpoints.Products.v1.My.Get, PackageDimensionsResponse, Response, Attributes, Description, Name, PackageDimensions, Price (+2 more)

### Community 10 - "Task"
Cohesion: 0.04
Nodes (9): IBackgroundJobs, OtpCacheEntry, FeatureFlagResultExtensions, AsyncExtensions, SyncExtensions, BackgroundJobsService, AccessTokenReader, StockCounterWriter (+1 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (48): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Application.StockReservations, Common.Application.Search, Products.Application.Exports, Products.Endpoints.Stores, Products.Domain.Products.Errors, IAM.Endpoints.ApiKeys.v1.RotateSecret (+40 more)

### Community 12 - "Evaluator"
Cohesion: 0.10
Nodes (13): Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice, ChoiceValue (+5 more)

### Community 13 - "system_text"
Cohesion: 0.11
Nodes (5): Common.Endpoints.Webhooks, Products.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Spreadsheets, Products.Infrastructure.Caching, Common.InterModuleRequests.Products

### Community 14 - "InventoryOptions"
Cohesion: 0.05
Nodes (35): InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays, MaxOccurrencesPerSeries (+27 more)

### Community 15 - "KeycloakTokenClient"
Cohesion: 0.09
Nodes (15): SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, IKeycloakPermissionClient, IServiceAccountTokenProvider, KeycloakTokenClient, TokenResponseRepresentation (+7 more)

### Community 16 - "AuditLogEntry"
Cohesion: 0.07
Nodes (19): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, IntegrationEventOutbox, HasPending (+11 more)

### Community 17 - "Endpoint.SearchAsync"
Cohesion: 0.26
Nodes (7): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, Request, ProductName, PageResponse, SearchProductsByTermRequestHandler

### Community 18 - "ValueTask"
Cohesion: 0.09
Nodes (7): Common.Application.EndpointFilters, ProblemResponse, ResultToCreatedResponseTransformer, ResultToResponseTransformer, ResultToResponseTransformer, StringLocalizerExtensions, RequestBodyLimitFilter

### Community 19 - "ProductImportJobRunner.cs"
Cohesion: 0.10
Nodes (7): Products.Infrastructure.Imports, Products.Endpoints.Products.v1.Import, Products.Application.Imports, Common.Application.Jobs, Common.Infrastructure.Storage, Inventory.Endpoints.StockLevels.v1.BulkAdjust, Common.Application.Storage

### Community 20 - "ApiKeyResponse"
Cohesion: 0.10
Nodes (17): ApiKeyScope, KeycloakApiKey, KeycloakApiKeyPage, ApiKeyMode, Platform, User, ApiKeyResponse, ActsForUserId (+9 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.05
Nodes (15): ImageSignature, HmacSignatureVerifier, RequestResponseBodyLoggingMiddleware, BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length (+7 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.05
Nodes (47): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+39 more)

### Community 24 - "StockLevelId"
Cohesion: 0.04
Nodes (50): V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent, V1StockLowThresholdRecoveredDomainEvent, V1StockQuantityChangedDomainEvent, MovementTypeSnapshot, Adjusted, Received (+42 more)

### Community 25 - "IOptions"
Cohesion: 0.05
Nodes (14): IRecurringBackgroundJobs, ResultToAcceptedResponseTransformer, AuditLogRetentionJobRegistrar, RecurringBackgroundJobsService, RecurringJobDueGauge, StockJobRequeueJobRegistrar, StockJobsHousekeepingRegistrar, ProductSummariesReconciliationJobRegistrar (+6 more)

### Community 26 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 27 - "Baseline"
Cohesion: 0.07
Nodes (22): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, CsvWriter, AuditResult, AuditRun, EntryPointAudit (+14 more)

### Community 28 - "TokenErrorRepresentation"
Cohesion: 0.22
Nodes (8): DecisionRepresentation, Result, PermissionRepresentation, ResourceName, Scopes, TokenErrorRepresentation, Error, ErrorDescription

### Community 29 - "ProductsOptions"
Cohesion: 0.08
Nodes (26): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+18 more)

### Community 30 - "RouteGroupBuilder"
Cohesion: 0.04
Nodes (55): RouteHandlerBuilderExtensions, PaginationResponse, HasNext, HasPrevious, HasTotal, NextPageNumber, PreviousPageNumber, TotalPages (+47 more)

### Community 32 - "PaginationQueryableExtensions"
Cohesion: 0.12
Nodes (8): PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie, ParameterReplacer

### Community 33 - "Response"
Cohesion: 0.07
Nodes (20): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, IAM.Endpoints.Tokens.VersionNeutral.Create, IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt (+12 more)

### Community 34 - "AuditableEntityResponse"
Cohesion: 0.03
Nodes (63): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, StoreStatus, Active (+55 more)

### Community 35 - "IDbContext"
Cohesion: 0.15
Nodes (7): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.07
Nodes (21): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, RequestLoggingOptions, ExcludedPathPrefixes (+13 more)

### Community 37 - "AdminRepresentations.cs"
Cohesion: 0.08
Nodes (25): CredentialRepresentation, Temporary, Type, Value, ErrorRepresentation, Error, ErrorDescription, ErrorMessage (+17 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.03
Nodes (39): Common.Infrastructure.Persistence.Inbox, Inventory.Domain.WebhookDeliveries, Inventory.Endpoints.StockLevels.v1.Search, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence, Products.Infrastructure.Persistence.Seeding, Common.Domain.StronglyTypedIds, Products.Endpoints.Stores.v1.Apply (+31 more)

### Community 39 - "Setup.MapApiKeysEndpoints"
Cohesion: 0.17
Nodes (7): ApiKeySecretResponse, Id, Key, Setup, Endpoint, Endpoint, Endpoint

### Community 40 - "SmsOptions"
Cohesion: 0.08
Nodes (26): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+18 more)

### Community 41 - "StockBulkAdjustJobRunner"
Cohesion: 0.24
Nodes (3): StockBulkAdjustJobId, StockBulkAdjustJobRunner, Slice

### Community 42 - "Tracer"
Cohesion: 0.12
Nodes (4): Subject, MethodResolver, Tracer, Scope

### Community 43 - "DefaultIdType"
Cohesion: 0.04
Nodes (37): ICoalescableIntegrationEvent, CoalesceKey, StockPushDueIntegrationEvent, CoalesceKey, IWarehouseGateway, IWarehouseGatewayFactory, WarehouseStockQuantity, WarehouseConnectionQueries (+29 more)

### Community 44 - "IKeycloakApiKeyStore"
Cohesion: 0.15
Nodes (7): IKeycloakApiKeyStore, NewKeycloakApiKey, UpdateKeycloakApiKey, ApiKeyIdRequest, Id, ScopeGrant, Endpoint

### Community 45 - "OutboxOptions"
Cohesion: 0.04
Nodes (33): OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes, MaxBackoffSeconds (+25 more)

### Community 46 - "Task"
Cohesion: 0.02
Nodes (13): IVariantFeatureManagerExtensions, IInboxStore, StatelessInboxStore, Instance, IEvent, CreatedOn, Id, HttpClientKeyedExtensions (+5 more)

### Community 48 - "BrevoEmailGateway"
Cohesion: 0.06
Nodes (25): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+17 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.13
Nodes (8): HandlerEntry, Implementation, ProgramIndex, AllHandlers, Bodies, Errors, HubMethods, Persistence

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "ApplicationUserId"
Cohesion: 0.06
Nodes (19): IBackgroundUserContext, UserId, ApplicationUserId, IsEmpty, Value, BackgroundUserContext, UserId, CurrentUser (+11 more)

### Community 52 - "IamModule.MapEndpoints"
Cohesion: 0.11
Nodes (10): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Response (+2 more)

### Community 53 - "SolutionReflection"
Cohesion: 0.13
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.12
Nodes (6): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration, KeyedResiliencePipelines

### Community 55 - "OtpOptions"
Cohesion: 0.05
Nodes (31): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+23 more)

### Community 56 - "KeycloakAdminClient.GetUserSessionsAsync"
Cohesion: 0.16
Nodes (10): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, KeycloakUserSession, GetActiveSessionIdsRequestHandler, UserSessionRepresentation, Id, IpAddress (+2 more)

### Community 58 - "system_text_json_serialization"
Cohesion: 0.10
Nodes (14): Common.Application.JsonConverters, Constants, Request, Body, Id, RequestBodyValidator, RequestValidator, Request (+6 more)

### Community 59 - "RowResult"
Cohesion: 0.20
Nodes (9): ProductImportRowError, BatchSummary, RowResult, Created, Unchanged, Updated, ProductRow, RowParser (+1 more)

### Community 60 - "List"
Cohesion: 0.06
Nodes (31): CreatedKeycloakApiKey, UpdateKeycloakUser, ApiKeyFormat, KeycloakAdminClient, RoleSummaryRepresentation, ClientRole, Composite, Name (+23 more)

### Community 61 - "InventoryDbContext"
Cohesion: 0.04
Nodes (43): ProjectionEntity, SourceVersion, AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy (+35 more)

### Community 62 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 63 - "IIntegrationEventOutbox.Collect"
Cohesion: 0.05
Nodes (28): DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers, StockLowThresholdRecoveredIntegrationEventPublishingHandler, V1StockReservationCommittedDomainEventHandlers, StockReservationCommittedIntegrationEventPublishingHandler (+20 more)

### Community 64 - "RolePolicyKind.Passing"
Cohesion: 0.18
Nodes (10): AggregatePolicyKind, Type, ClientPolicyKind, Type, IPolicyKind, Type, RolePolicyKind, RoleEntryJson (+2 more)

### Community 65 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.05
Nodes (26): CaptchaOptionsValidator, EmailOptionsValidator, EmailProvider, Brevo, Dummy, None, EmailTemplate, HtmlBody (+18 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.10
Nodes (13): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ProjectCompilation, LoadedProgram, WorkspaceLoader, EachItem (+5 more)

### Community 67 - "AuthorizationMatrixGenerator.Generate"
Cohesion: 0.18
Nodes (9): AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry, RouteRef, ScopeEntry, AuthorizationMatrixGenerator (+1 more)

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.29
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "Result"
Cohesion: 0.17
Nodes (4): Result, Error, IsFailure, Value

### Community 71 - "Common.Application.DTOs"
Cohesion: 0.08
Nodes (12): Products.Endpoints.Stores.v1.GetApplication, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Endpoints.ProductTemplates.v1.Search, Products.Endpoints.Products.v1.Search, Common.Application.DTOs, Products.Endpoints.Stores.v1.Get, Products.Endpoints.Products.v1.My.Search (+4 more)

### Community 72 - "EffectKind"
Cohesion: 0.07
Nodes (25): EffectPath, EffectPathList, EffectPathDocument, EffectPathItem, CandidateKind, GatewayLikeInterface, HttpClientUser, MakerOfListedObjects (+17 more)

### Community 73 - "SetAttributes/Request.cs"
Cohesion: 0.19
Nodes (11): Products.Endpoints.Products.v1.My.SetAttributes, Request, AttributeItem, Name, Value, Body, Id, RequestBody (+3 more)

### Community 76 - "ProductId"
Cohesion: 0.05
Nodes (37): V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, V1ProductDescriptionUpdatedDomainEvent, Product, Attributes, Description, Images (+29 more)

### Community 77 - "IEnumerable"
Cohesion: 0.16
Nodes (5): Dependent, Holder, PersistenceModel, RowChange, RowChanges

### Community 78 - "KeycloakOptions"
Cohesion: 0.07
Nodes (27): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+19 more)

### Community 79 - "PolicyEvaluation"
Cohesion: 0.25
Nodes (5): Holders, PolicyEvaluation, Problems, Roles, RealmPolicy

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "DefaultIdType"
Cohesion: 0.04
Nodes (58): IIntegrationEventOutbox, IntegrationEventHandlerBase, MaxEventAge, JobHousekeepingJob, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration (+50 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.02
Nodes (87): Products.Endpoints.Products.v1.ListImports, Inventory.Endpoints.StockReservations.v1.My.Search, Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, IAM.Endpoints.ApiKeys.v1.List, Inventory.Endpoints.WarehouseConnections.v1.My.Search, PaginationRequest, After (+79 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.11
Nodes (11): AuditableEntityConfiguration, JobRowConfiguration, TrigramIndexExtensions, DomainEventConverter, StronglyTypedIdValueConverter, StockBulkAdjustJobConfiguration, StockReservationConfiguration, ProductConfiguration (+3 more)

### Community 85 - "RealmAuthorization"
Cohesion: 0.21
Nodes (7): RealmAuthorization, DecisionStrategy, Policies, Resources, Roles, RealmResource, RealmRole

### Community 86 - "ILogger"
Cohesion: 0.03
Nodes (17): EventDispatcher, AuditLogRetentionService, MigrationGuard, OutboxSaveHelper, GlobalExceptionHandlingMiddleware, LoginCompletion, KeycloakPermissionClient, StockReservationExpirySweepService (+9 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.06
Nodes (22): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator, Name (+14 more)

### Community 89 - "AlertRecipientsReconciliationJob.FetchPageAsync"
Cohesion: 0.35
Nodes (4): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, AlertRecipientsCursor

### Community 90 - "Dictionary"
Cohesion: 0.14
Nodes (10): TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames, Methods (+2 more)

### Community 91 - "NotificationPayload"
Cohesion: 0.17
Nodes (5): INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage, SignalRNotificationDispatcher

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.25
Nodes (8): Request, Body, Id, RequestBody, Description, Name, Price, Quantity

### Community 93 - "Setup.AddNotificationsSignalR"
Cohesion: 0.21
Nodes (3): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup

### Community 94 - "AlertRecipientsReconciliationJob"
Cohesion: 0.10
Nodes (12): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, ProjectionReconciliationJob, INotificationsDbContext (+4 more)

### Community 96 - "ProductExportJobRunner"
Cohesion: 0.11
Nodes (11): ProductExportRequestedIntegrationEvent, ProductExportJobId, Endpoint, FileDownload, FileReference, FileRow, Request, Id (+3 more)

### Community 97 - "KeycloakPermissionRequirement"
Cohesion: 0.17
Nodes (4): KeycloakPermission, KeycloakPermissionAuthorizationHandler, KeycloakPermissionRequirement, Permission

### Community 98 - "ModuleCatalogGenerator.Generate"
Cohesion: 0.25
Nodes (6): CatalogDomainEvent, CatalogIntegrationEvent, CatalogModule, CatalogRequest, ModuleCatalog, Participant

### Community 99 - "Response"
Cohesion: 0.18
Nodes (10): PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions, Price (+2 more)

### Community 100 - "Response"
Cohesion: 0.05
Nodes (39): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email (+31 more)

### Community 101 - "JobRow"
Cohesion: 0.09
Nodes (13): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+5 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.08
Nodes (9): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, DeviceRegistryReconciliationService, NotificationsTelemetry, OutboxTelemetry (+1 more)

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.18
Nodes (11): IAM.Endpoints.ApiKeys.v1.ListScopes, Response, Description, Endpoints, Mode, Name, Resource, ScopeEndpoint (+3 more)

### Community 105 - "Reserve/Request.cs"
Cohesion: 0.19
Nodes (9): Inventory.Endpoints.StockReservations.v1.Reserve, Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator (+1 more)

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.04
Nodes (31): Notifications.Application.Otp, Common.Endpoints, IAM.Infrastructure.Auth.ApiKeys, Common.InterModuleRequests, IAM.Infrastructure.Keycloak.Representations, Common.Application.Caching, Common.Application.FeatureManagement, IAM.Endpoints.Otp (+23 more)

### Community 107 - "LogRedactionExtensions.RedactResponseBodyInLogs"
Cohesion: 0.07
Nodes (23): IAM.Endpoints.Users.VersionNeutral.SelfRegister, IAM.Endpoints.Users.VersionNeutral.CheckRegistration, IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, LogRedactionExtensions, LogRedactionMetadata, Endpoint, Response, IsRegistered (+15 more)

### Community 108 - "IAM.Application.Captcha.Services"
Cohesion: 0.29
Nodes (4): IAM.Domain.Captcha, IAM.Infrastructure.Captcha.Services, IAM.Application.Captcha.Services, IAM.Infrastructure.Captcha

### Community 109 - "ReferenceGenerators.Authorization"
Cohesion: 0.25
Nodes (4): ReferenceGenerators.Authorization, ApiOperation, Route, ApiOperations

### Community 110 - "Common.Domain"
Cohesion: 0.09
Nodes (9): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Inventory.Application.StockReservations.DomainEventHandlers.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1 (+1 more)

### Community 111 - "CaptchaOptions"
Cohesion: 0.15
Nodes (13): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+5 more)

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.29
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "OpenApiOptions"
Cohesion: 0.14
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 114 - "IlScanner"
Cohesion: 0.17
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 115 - "GrantedPermissionReader"
Cohesion: 0.14
Nodes (6): ApiKeyClients, CacheKeys, For, IdAsString, GrantedPermissionReader, GrantedPermissionSet

### Community 116 - "Setup.Logger.cs"
Cohesion: 0.08
Nodes (3): Host, Host.Infrastructure, Program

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
Cohesion: 0.17
Nodes (12): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+4 more)

### Community 124 - "GeneratedRegex"
Cohesion: 0.14
Nodes (3): SecretSettingNames, SecretNames, EntryNames

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.20
Nodes (9): Request, Body, Id, RequestBody, Address, Description, Name, RequestBodyValidator (+1 more)

### Community 126 - "OptionsSource"
Cohesion: 0.06
Nodes (20): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+12 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.09
Nodes (9): StronglyTypedIdHelper, WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration (+1 more)

### Community 128 - "IReadOnlyList"
Cohesion: 0.09
Nodes (17): EffectAudit, EntryPointCoverage, ModuleCount, Unrecorded, Observed, Calls, DomainEvents, ErrorKeys (+9 more)

### Community 129 - "RateLimitingMiddleware.WriteTooManyRequestsToResponse"
Cohesion: 0.09
Nodes (6): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RetryAfterHeaderExtensions, RateLimitingMiddleware, ApiKeyBearer, JwtBearerConfigureOptions

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.05
Nodes (24): Setup, Setup, Setup, ApplyAuditingInterceptor, ApplySearchLanguageInterceptor, Setup, Setup, Setup (+16 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.09
Nodes (22): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+14 more)

### Community 134 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "RequestBody"
Cohesion: 0.06
Nodes (28): Inventory.Endpoints.StockLevels.v1.Adjust, Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Quantity, Reason (+20 more)

### Community 137 - "HttpContext"
Cohesion: 0.17
Nodes (9): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator, HttpContextExtensions (+1 more)

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 141 - "Type"
Cohesion: 0.16
Nodes (10): CatalogJob, ModuleCatalogGenerator, Name, HostModel, DomainEvents, IntegrationEvents, Methods, Requests (+2 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "FullTextSearchOptions"
Cohesion: 0.20
Nodes (11): Full-Text Search, Gotchas, Non-goals, The problem, What the options control, and what they do not, FullTextSearchOptions, CultureToConfig, DefaultConfig (+3 more)

### Community 146 - "Response"
Cohesion: 0.20
Nodes (10): Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn, StartedOn (+2 more)

### Community 147 - "IApplicationBuilder"
Cohesion: 0.09
Nodes (11): LogRedaction, None, QueryString, RequestBody, ResponseBody, RequestBodyLimitMiddleware, Setup, SecurityHeadersMiddleware (+3 more)

### Community 148 - "InterModuleRequestOptions"
Cohesion: 0.18
Nodes (8): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestHandlerDefinition, RequestType

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "Keycloak realm as code"
Cohesion: 0.20
Nodes (10): API keys, Editing the realm, Identity audit trail, Keycloak realm as code, Model, Production, Realms that already exist, Secrets (+2 more)

### Community 151 - "WarehouseConnectionId"
Cohesion: 0.06
Nodes (26): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+18 more)

### Community 152 - "IDecisionStrategy"
Cohesion: 0.29
Nodes (6): AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name

### Community 153 - "NetGsmSmsGateway.SendAsync"
Cohesion: 0.11
Nodes (14): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional, SmsMessage, SendMessageBody, Msg, No (+6 more)

### Community 154 - "ProcessedMessage"
Cohesion: 0.12
Nodes (10): IInboxCleanupTarget, ModuleName, ProcessedMessage, ConsumerName, MessageId, ProcessedOn, ProjectionUpsertExtensions, InboxStore (+2 more)

### Community 155 - "IAuditableEntity"
Cohesion: 0.25
Nodes (5): IAuditableEntity, CreatedBy, CreatedOn, LastModifiedBy, LastModifiedOn

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.09
Nodes (12): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable (+4 more)

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "Your first requests"
Cohesion: 0.22
Nodes (6): Project Instructions (CLAUDE.md), Getting started, Queued work: accept, queue, poll, Troubleshooting, Your first requests, README (Boilerplate Overview)

### Community 160 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 161 - "Request"
Cohesion: 0.22
Nodes (8): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken, RequestValidator

### Community 162 - "V1WarehouseConnectionCreatedDomainEvent"
Cohesion: 0.25
Nodes (5): V1WarehouseConnectionCreatedDomainEventExtensions, WarehouseProvider, Dummy, FormApi, JsonApi

### Community 163 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 164 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator, RequestValidator

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (55): AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, DatabaseOptions, ConnectionString, DatabaseOptionsValidator, FullTextSearchOptionsValidator, HealthCheckOptionsValidator (+47 more)

### Community 166 - "DateTimeOffset"
Cohesion: 0.03
Nodes (61): ServiceAccountTokenCache, AccessToken, ExpiresAt, V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent, V1StockReservationProviderStatusMirroredDomainEventExtensions (+53 more)

### Community 167 - "Task"
Cohesion: 0.04
Nodes (45): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, CollectionExtensions, ISearchLanguageResolver (+37 more)

### Community 168 - "Endpoint.GetStockLevelSafelyAsync"
Cohesion: 0.42
Nodes (3): GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 169 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 171 - "SendRequestBody"
Cohesion: 0.22
Nodes (9): SendContact, Email, Name, SendRequestBody, HtmlContent, Sender, Subject, TextContent (+1 more)

### Community 172 - "StoreId"
Cohesion: 0.08
Nodes (14): V1ProductImagesRemovedWithProductDomainEventHandlers, ProductImageObjectsOrphanedIntegrationEventPublishingHandler, V1StoreCreatedDomainEventHandlers, SimulateSomeBusinessHandler, StoreCreatedIntegrationEventPublishingHandler, V1ProductImagesRemovedWithProductDomainEvent, V1ProductRemovedFromStoreDomainEvent, ProductSnapshot (+6 more)

### Community 173 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

### Community 174 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 176 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.06
Nodes (19): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Setup, Endpoint, Response, EmailVerificationToken, IsRegistered, Setup, Endpoint (+11 more)

### Community 177 - "StatusSnapshot"
Cohesion: 0.29
Nodes (7): StatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 179 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 180 - "WorkbookReader.ReadRows"
Cohesion: 0.21
Nodes (3): StringExtensions, WorkbookReader, FormulaGuard

### Community 181 - "RabbitMqOptions"
Cohesion: 0.17
Nodes (12): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+4 more)

### Community 182 - "ResolveReadOnly/Request.cs"
Cohesion: 0.21
Nodes (9): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Request, Body, Id, RequestBody, ProviderReference, TargetStatus, RequestBodyValidator (+1 more)

### Community 183 - "ProductImportJob"
Cohesion: 0.14
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 185 - "ReleaseReconcileOutcome"
Cohesion: 0.25
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 187 - "StockBulkAdjustJobRunner.SaveBatchAsync"
Cohesion: 0.23
Nodes (7): StockBulkAdjustRowError, AdjustmentRow, RowParser, BatchSummary, RowResult, Adjusted, SheetRow

### Community 188 - "JobStatus"
Cohesion: 0.33
Nodes (5): JobStatus, Failed, Queued, Running, Succeeded

### Community 189 - "IIntegrationEventOutbox.Collect"
Cohesion: 0.07
Nodes (17): IntegrationEventConverter, IntegrationEvent, CreatedOn, Id, StockBulkAdjustRequestedIntegrationEvent, StockLowThresholdCrossedIntegrationEvent, StockLowThresholdRecoveredIntegrationEvent, StockPushInitialMarkRequestedIntegrationEvent (+9 more)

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
Cohesion: 0.10
Nodes (10): Common.Domain.DataProtection, NullListElementRefusal, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute (+2 more)

### Community 196 - "Response"
Cohesion: 0.29
Nodes (7): Response, Address, CreatedOn, Description, Id, Name, OwnerId

### Community 197 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 199 - "IReadOnlyList"
Cohesion: 0.08
Nodes (13): GrantedPermission, KeycloakUser, KeycloakUserPage, RequestBody, ExpiresAt, Name, Scopes, GetUsersInRolePageRequestHandler (+5 more)

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.09
Nodes (10): CachedCaptchaService, DummyCaptchaService, NoCaptchaService, ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname (+2 more)

### Community 205 - "ProductImportJobRunner"
Cohesion: 0.22
Nodes (3): ProductImportJobId, ProductImportJobRunner, Slice

### Community 210 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.11
Nodes (13): Products.Endpoints.Products.v1.AddImage, RouteHandlerBuilderExtensions, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, RequestBodyLimitMetadata (+5 more)

### Community 211 - "Request"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 212 - "ModulesOptions.cs"
Cohesion: 0.50
Nodes (3): ModulesOptions, EnabledModules, ModulesOptionsValidator

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 214 - "AuditLogOptions"
Cohesion: 0.29
Nodes (6): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator

### Community 216 - "Response"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.Create, Response, Id

### Community 217 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 218 - "IResxLocalizer"
Cohesion: 0.04
Nodes (40): RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, CommonValidations, Request, CaptchaToken, PhoneNumber, RequestValidator (+32 more)

### Community 219 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 220 - "ProviderSnapshot"
Cohesion: 0.50
Nodes (4): ProviderSnapshot, Dummy, FormApi, JsonApi

### Community 221 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 222 - "ProductTemplateId"
Cohesion: 0.07
Nodes (25): Products.Endpoints.ProductTemplates.v1.Create, ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId (+17 more)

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
Cohesion: 0.10
Nodes (10): SecretGenerator, SecretProtector, Endpoint, RouteParameters, ConnectionId, Endpoint, Response, Id (+2 more)

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "Endpoint.ListSessions"
Cohesion: 0.13
Nodes (14): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, Endpoint, Response, ClientId, DeviceName (+6 more)

### Community 230 - "Key decisions"
Cohesion: 0.17
Nodes (11): 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids, 8. Which entities get which layers (+3 more)

### Community 231 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 232 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 233 - "Approve/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "IKeycloakAdminClient"
Cohesion: 0.05
Nodes (47): UserSignedInIntegrationEvent, IInterModuleRequest, IInterModuleRequestClient, IInterModuleRequestHandler, InterModuleRequestHandler, DeprovisionUserRequest, DeprovisionUserResponse, ProvisionUserFailureReason (+39 more)

### Community 236 - "Request"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg (+3 more)

### Community 238 - "Error"
Cohesion: 0.06
Nodes (30): Inventory.Domain.StockLevels.Errors, Error, Key, ParameterName, StatusCode, SubErrors, Value, IResult (+22 more)

### Community 239 - "Endpoint.MapEndpoint"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.My.Create, Response, Id

### Community 240 - "Endpoint.MapEndpoint"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.AddProduct, Response, Id

### Community 241 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 244 - "CachingOptions.cs"
Cohesion: 0.15
Nodes (13): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+5 more)

### Community 245 - "SyntaxNode"
Cohesion: 0.11
Nodes (5): ErrorKeys, PathCondition, PathConditions, MethodBody, SourceComments

### Community 246 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 247 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 250 - "ObjectStorageRetryMode"
Cohesion: 0.67
Nodes (3): ObjectStorageRetryMode, Adaptive, Standard

### Community 251 - "BackgroundJobsModule.AddServices"
Cohesion: 0.14
Nodes (3): JobMetricsFilter, RecurringJobDue, SkipOverlappingRecurringJobFilter

### Community 252 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 261 - "IModule"
Cohesion: 0.09
Nodes (18): IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, StringExtensions, NotificationsModule (+10 more)

### Community 262 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 266 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 269 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 284 - "ProductId"
Cohesion: 0.08
Nodes (18): V1ProductCreatedDomainEvent, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent, V1ProductSkuAssignedDomainEvent, ProductId, ProductImage, ContentType, ObjectKey (+10 more)

### Community 285 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 286 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 289 - "Request"
Cohesion: 0.40
Nodes (4): Request, File, Id, RequestValidator

### Community 291 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 294 - "WarehouseConnectionResponse"
Cohesion: 0.09
Nodes (15): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Response (+7 more)

### Community 295 - "Setup"
Cohesion: 0.11
Nodes (6): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, Setup, ModuleRegistry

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
Nodes (49): Common.Infrastructure.Modules, Notifications.Application.Sms, Notifications.Infrastructure.Devices, Common.Application.Persistence.Inbox, Common.Endpoints.Versioning, Notifications.Infrastructure.Email, Inventory.Application.IntegrationEventHandlers, Notifications.Infrastructure.Alerts (+41 more)

### Community 323 - "fluentvalidation"
Cohesion: 0.05
Nodes (38): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Inventory.Endpoints.StockReservations.v1.Commit, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Inventory.Endpoints.StockLevels.v1.Receive, Products.Endpoints.Stores.v1.Update (+30 more)

## Knowledge Gaps
- **1398 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1393 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2098 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **79 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Result` connect `Task` to `JsonApiWarehouseGateway`, `IPrivateObjectStore`, `Task`, `KeycloakTokenClient`, `Endpoint.SearchAsync`, `StockLevelId`, `AdminRepresentations.cs`, `StockBulkAdjustJobRunner`, `DefaultIdType`, `IKeycloakApiKeyStore`, `Task`, `BrevoEmailGateway`, `IamModule.MapEndpoints`, `OtpOptions`, `RowResult`, `List`, `IIntegrationEventOutbox.Collect`, `Persistence conventions`, `Result`, `ProductId`, `DefaultIdType`, `ILogger`, `NotificationPayload`, `ProductExportJobRunner`, `WarehouseConnectionId`, `NetGsmSmsGateway.SendAsync`, `SmsOtpDispatchOutcome`, `DateTimeOffset`, `Endpoint.GetStockLevelSafelyAsync`, `StoreId`, `ResultTelemetryExtensions`, `StockBulkAdjustJobRunner.SaveBatchAsync`, `EmailOtpDispatchOutcome`, `ReCaptchaService`, `ProductImportJobRunner`, `ProductTemplateId`, `Endpoint.ReserveSeriesAsync`, `Refusals.Note`, `SecretProtector`, `Endpoint.ListSessions`, `IKeycloakAdminClient`, `Error`, `ConstraintViolationExtensions.SaveChangesDetectingConflictAsync`, `ProductId`?**
  _High betweenness centrality (0.050) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1398 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `EntryPoints.Of` be split into smaller, more focused modules?**
  _Cohesion score 0.12535612535612536 - nodes in this community are weakly interconnected._
- **Why does `Common.Application.Options` connect `Common.Application.Options` to `Inventory.Application.Persistence`, `system_diagnostics`, `Common.Domain.ResultMonad`, `system_text`, `ProductImportJobRunner.cs`, `ResiliencyOptions`, `microsoft_entityframeworkcore`, `IamModule.MapEndpoints`, `ValidationContextExtensions.IsProduction`, `Common.InterModuleRequests.Contracts`, `IAM.Application.Captcha.Services`, `Setup.Logger.cs`, `GeneratedRegex`, `PushOptions`, `HttpContext`, `Host.Swagger`, `CustomValidator`, `OutboxOptions.cs`, `ProjectionReconciliationOptions`, `Attribute`, `ModulesOptions.cs`, `CorsOptions`, `AuditLogOptions`, `IResxLocalizer`, `DevicesOptions`, `CachingOptions.cs`, `ReverseProxyOptions`, `Setup`, `fluentvalidation`?**
  _High betweenness centrality (0.048) - this node is a cross-community bridge._
- **Should `Inventory.Application.Persistence` be split into smaller, more focused modules?**
  _Cohesion score 0.07239819004524888 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUserId` connect `ApplicationUserId` to `IPrivateObjectStore`, `KeycloakTokenClient`, `AuditLogEntry`, `ApiKeyResponse`, `DeviceRegistration`, `StockLevelId`, `ProductsOptions`, `AuditableEntityResponse`, `AdminRepresentations.cs`, `DefaultIdType`, `IKeycloakApiKeyStore`, `Task`, `KeycloakAdminClient.GetUserSessionsAsync`, `system_text_json_serialization`, `List`, `InventoryDbContext`, `ProductId`, `KeycloakOptions`, `DefaultIdType`, `PaginationRequest`, `EntityTypeBuilder`, `ILogger`, `AlertRecipientsReconciliationJob.FetchPageAsync`, `NotificationPayload`, `ProductExportJobRunner`, `Response`, `JobRow`, `GrantedPermissionReader`, `JsonSerializerOptions`, `WarehouseConnectionId`, `IAuditableEntity`, `ApiKeyTokenExchanger`, `Task`, `StoreId`, `ProductImportJob`, `IIntegrationEventOutbox.Collect`, `Response`, `IReadOnlyList`, `Request`, `Endpoint.ListSessions`, `IKeycloakAdminClient`, `Error`?**
  _High betweenness centrality (0.039) - this node is a cross-community bridge._
- **Should `IReadOnlyList` be split into smaller, more focused modules?**
  _Cohesion score 0.05792349726775956 - nodes in this community are weakly interconnected._