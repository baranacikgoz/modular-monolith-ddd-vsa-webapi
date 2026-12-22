# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-19)

## Corpus Check
- 992 files · ~204,711 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7757 nodes · 23551 edges · 323 communities (244 shown, 79 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 1897 edges (avg confidence: 0.82)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `977b7b87`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- EntryPoints.Of
- system_diagnostics
- Common.Domain.Outbound
- IReadOnlyList
- OutboxMessage
- JsonApiWarehouseGateway
- Response
- CancellationToken
- KeycloakAdminClient.GetUserSessionsAsync
- Task
- Common.Domain.ResultMonad
- Evaluator
- StatusSnapshot
- ProductImportJobRunner.cs
- HashSet
- DomainEvent
- DateTimeOffset
- ValueTask
- microsoft_extensions_logging
- ApiKeyResponse
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- StockLevelId
- AlertRecipientsReconciliationJob
- ResiliencyOptions
- RecordFile
- IKeycloakAdminClient
- Common.Application.DTOs
- RouteHandlerBuilderExtensions.TransformResultToNoContentResponse
- Response
- PaginationQueryableExtensions
- RouteHandlerBuilderExtensions.TransformResultTo
- AuditableEntityResponse
- ProjectionUpsertExtensions.UpsertIfNewerAsync
- BackgroundJobsOptions
- UserRepresentation
- microsoft_entityframeworkcore
- Seeder
- SmsOptions
- Endpoint.SearchAsync
- TraceScope
- DefaultIdType
- SolutionReflection
- OutboxOptions
- NotificationPayload
- Outbox Misuse Check
- BrevoEmailGateway
- ProgramIndex
- host
- Response
- IamModule.MapEndpoints
- StoreAccessReconciliationJob
- KeyedResiliencePipelines
- EmailOptions
- DeviceRegistryReconciliationService
- Cross-Module Reference Violation
- PersonalDataRedaction
- RowResult
- ApplicationUserId
- ValidatorRules.Chain
- Unreachable
- IIntegrationEventOutbox.Collect
- PolicyEvaluation
- ValidationContextExtensions.IsProduction
- BehaviorTracer.Analysis
- RealmAuthorization
- Persistence conventions
- Setup.AddWarehouseGatewayInfrastructure
- Result
- Setup.MapProductTemplatesEndpoints
- INamedTypeSymbol
- RequestBody
- AsNoTracking Coverage Check
- ProductsCacheKeys
- Response
- IEnumerable
- KeycloakOptions
- Response
- IOptions
- Request
- DefaultIdType
- PaginationRequest
- EntityTypeBuilder
- Response
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- AlertRecipientsReconciliationJob.FetchPageAsync
- Dictionary
- FixedWindow
- Products/v1/Update/Request.cs
- SourceComments.Render
- V1ProductCreatedDomainEvent
- Setup.AddAuthInfrastructure
- NotificationsHub.OnConnectedAsync
- ReleaseReconcileOutcome
- ProductsOptions
- ProductId
- DateOnly
- JobRow
- NotificationsTelemetry
- Newness
- Endpoint.EndpointsByScope
- Request
- Common.InterModuleRequests.Contracts
- Response
- OtpOptions
- StoreId
- Common.Domain
- CaptchaOptions
- AuthorizationOperationFilter.Apply
- Setup.AddCustomSwagger
- IlScanner
- GrantedPermissionReader
- Response
- CurrentUser
- ClientRepresentation
- depends_on
- healthcheck
- mm.keycloak
- mm.redis
- IOutboxMessage
- KeycloakPermissionRequirement
- Stores/v1/Update/Request.cs
- OptionsSource
- WebhookDelivery
- IReadOnlyList
- SendPhoneOtpRequestHandler.HandleAsync
- docker-compose.yml (Base Stack)
- IServiceCollection
- ObjectStorageOptions
- NonEffectList
- PushOptions
- IntegrationEventConverter
- HttpContext
- services
- mm.postgres
- Host.Swagger
- Type
- mm.rabbitmq
- Program.cs
- ReserveSeries/Request.cs
- WarehouseHttpGateway
- Request
- IApplicationBuilder
- InterModuleRequestOptions
- JsonSerializerOptions
- WarehouseConnectionResponse
- IAggregateRoot
- IReadOnlyList
- NetGsmSmsGateway
- IOutboxDbContext
- ProjectionReconciliationOptions
- EmailOtpDispatchOutcome
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- SmsOtpDispatchOutcome
- Request
- ProductImportJobRunner
- WarehouseConnectionId
- ProductImportJob
- ApiKeyMode
- CustomValidator
- StockReservationId
- CancellationToken
- Endpoint.GetStockLevelSafelyAsync
- Request
- Notifications.Application/IAssemblyReference.cs
- InventoryDbContext
- StockReservationCommittedIntegrationEventPublishingHandler
- PaginationCursor
- IInterModuleRequest
- GlobalExceptionHandlingMiddleware
- Response
- RequestBody
- FlagsEnumDocumentFilter.CombinedValue
- OutboxOptions.cs
- StringExtensions
- RabbitMqOptions
- ConstraintViolationExtensions.SaveChangesDetectingConflictAsync
- DatabaseOptions.cs
- Response
- ModulesOptions.cs
- SendEmailOtpRequestHandler.HandleAsync
- StockBulkAdjustJob
- JobStatus
- IOtpService
- Response
- FeatureFlags
- Response
- Request
- Request
- Attribute
- ResxLocalizationOptions
- KeyedResiliencePipelines
- AuditLogRetentionService
- Setup
- KeycloakScopes
- ReCaptchaService
- WarehouseAddressRefusedException
- ProductImportJobRunner.SaveBatchAsync
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- Response
- Request
- WorkbookReader.ReadRows
- CorsOptions
- IAM.Domain
- Response
- Response
- OutboxDbContext
- IResxLocalizer
- Request
- IEvent
- Response
- ProductTemplateId
- ApiKeyFormat
- InventoryOptions
- Refusals.Note
- ChangeLowStockThreshold/Request.cs
- SecretProtector
- SendForEmail/Request.cs
- Endpoint.ListSessions
- FullTextSearchOptions
- Request
- DomainEventConverter
- Approve/Request.cs
- ProvisionUserFailureReason
- RouteGroupBuilder
- Request
- RouteParameters
- Error
- Request
- Response
- DevicesOptions
- Request
- FirebasePushGateway
- Response
- PathConditions
- Request
- Request
- DeviceSessionConstants.cs
- StronglyTypedIdBinder.cs
- StockReservations/Constants.cs
- BackgroundJobsModule.AddServices
- Request
- Products.Domain/IAssemblyReference.cs
- IAM.Application/IAssemblyReference.cs
- Products.Infrastructure/IAssemblyReference.cs
- Products.Application/IAssemblyReference.cs
- Common.Infrastructure/IAssemblyReference.cs
- Notifications.Domain/IAssemblyReference.cs
- IAM.Infrastructure/IAssemblyReference.cs
- ProductTemplates/Constants.cs
- IModule
- Response
- Inventory.Application/IAssemblyReference.cs
- Products/v1/My/Update/Request.cs
- Inventory.Infrastructure/IAssemblyReference.cs
- Inventory.Domain/IAssemblyReference.cs
- Response
- Response
- ICoalescableIntegrationEvent
- RequestBody
- ReverseProxyOptions
- Request
- List
- Request
- Request
- SecretSettingNames
- ProviderStatusSnapshot
- Request
- HealthCheckOptions
- Request
- Request
- Request
- Request
- Request
- CsvWriter
- Common.Application.Options
- WarehouseAddressPolicy
- RowOutcome
- fluentvalidation
- Common.Infrastructure.Extensions
- Request
- Request
- Request
- Request
- Request
- StockLevelErrors.cs
- IResult
- KeycloakPaths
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
2. `Common.Application.Options` - 215 edges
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

## Communities (323 total, 79 thin omitted)

### Community 0 - "EntryPoints.Of"
Cohesion: 0.14
Nodes (8): EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint, Card, CardRoute, CardsFile, Document

### Community 1 - "system_diagnostics"
Cohesion: 0.06
Nodes (6): Host, Host.Middlewares, Host.Infrastructure, Program, LoginMethods, SessionRevokedReasons

### Community 2 - "Common.Domain.Outbound"
Cohesion: 0.04
Nodes (14): Common.Domain.Outbound, Inventory.Domain.WarehouseConnections.Errors, Common.Infrastructure.Storage, Inventory.Infrastructure.Gateway, Common.Infrastructure.Auth.Services, IAM.Infrastructure.Auth, Notifications.Infrastructure.Hubs, Common.Infrastructure.Resiliency (+6 more)

### Community 3 - "IReadOnlyList"
Cohesion: 0.09
Nodes (21): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, ScheduledJobDiscovery, CardWriter, BehaviorCard, BehaviorCardsDocument (+13 more)

### Community 5 - "OutboxMessage"
Cohesion: 0.12
Nodes (11): OutboxMessage, CreatedOn, Event, FailedOn, Id, IsProcessed, NextRetryAt, ParentSpanId (+3 more)

### Community 6 - "JsonApiWarehouseGateway"
Cohesion: 0.13
Nodes (8): FormApiWarehouseGateway, HoldResult, JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem, PushStockRequestBody, ReleaseRequestBody, ReleaseResponseBody

### Community 7 - "Response"
Cohesion: 0.29
Nodes (6): Products.Endpoints.Products.v1.My.Search, Response, Description, Name, Price, Quantity

### Community 8 - "CancellationToken"
Cohesion: 0.03
Nodes (22): IVariantFeatureManagerExtensions, IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore (+14 more)

### Community 9 - "KeycloakAdminClient.GetUserSessionsAsync"
Cohesion: 0.29
Nodes (6): KeycloakUserSession, UserSessionRepresentation, Id, IpAddress, LastAccess, Start

### Community 10 - "Task"
Cohesion: 0.05
Nodes (5): IBackgroundJobs, FeatureFlagResultExtensions, AsyncExtensions, SyncExtensions, BackgroundJobsService

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.05
Nodes (47): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Inventory.Application.StockReservations, Common.Application.Search, Products.Application.Exports, Products.Endpoints.Stores, Products.Domain.Products.Errors, IAM.Endpoints.ApiKeys.v1.RotateSecret (+39 more)

### Community 12 - "Evaluator"
Cohesion: 0.10
Nodes (13): Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice, ChoiceValue (+5 more)

### Community 13 - "StatusSnapshot"
Cohesion: 0.29
Nodes (7): StatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 14 - "ProductImportJobRunner.cs"
Cohesion: 0.08
Nodes (10): Common.Endpoints.Webhooks, Products.Infrastructure.InterModuleRequestHandlers, Products.Infrastructure.Spreadsheets, Products.Infrastructure.Imports, Products.Application.Imports, Common.Application.Jobs, Products.Infrastructure.Caching, Common.InterModuleRequests.Products (+2 more)

### Community 15 - "HashSet"
Cohesion: 0.16
Nodes (8): Subject, TraceRun, Absorbing, Effects, Stack, Suppressed, Visits, TraceStep

### Community 16 - "DomainEvent"
Cohesion: 0.07
Nodes (20): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, DomainEvent, CreatedOn (+12 more)

### Community 17 - "DateTimeOffset"
Cohesion: 0.05
Nodes (25): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, ServiceAccountTokenCache (+17 more)

### Community 19 - "microsoft_extensions_logging"
Cohesion: 0.05
Nodes (39): Inventory.Domain.WebhookDeliveries, Inventory.Application.WarehouseConnections, Inventory.Infrastructure.IntegrationEventHandlers, Common.Application.Persistence.Inbox, Inventory.Infrastructure.InterModuleRequestHandlers, Inventory.Application.Persistence, Inventory.Domain.StockCounters, Inventory.Application.ProductSummaries (+31 more)

### Community 20 - "ApiKeyResponse"
Cohesion: 0.08
Nodes (19): ApiKeyResponse, ActsForUserId, CreatedAt, CreatedBy, ExpiresAt, Id, LastUsedAt, Mode (+11 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.05
Nodes (15): ImageSignature, HmacSignatureVerifier, RequestResponseBodyLoggingMiddleware, BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length (+7 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.08
Nodes (20): AlertRecipient, Email, LastSeenOn, UserId, DeviceRegistration, ClientId, DeviceId, DeviceName (+12 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.06
Nodes (33): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+25 more)

### Community 24 - "StockLevelId"
Cohesion: 0.03
Nodes (55): Inventory.Endpoints.StockLevels.v1.Search, V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler, V1StockLowThresholdRecoveredDomainEventHandlers, StockLowThresholdRecoveredIntegrationEventPublishingHandler, V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent (+47 more)

### Community 25 - "AlertRecipientsReconciliationJob"
Cohesion: 0.08
Nodes (14): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, ProjectionReconciliationJob, INotificationsDbContext (+6 more)

### Community 26 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 27 - "RecordFile"
Cohesion: 0.06
Nodes (26): ScenarioAudit.Input, ScenarioAudit, ScenarioAudit.Entries, ScenarioAudit.Audits, AuditInput, AuditResult, AuditRun, EntryPointAudit (+18 more)

### Community 28 - "IKeycloakAdminClient"
Cohesion: 0.04
Nodes (47): UserSignedInIntegrationEvent, IInterModuleRequest, IInterModuleRequestClient, IInterModuleRequestHandler, InterModuleRequestHandler, DeprovisionUserRequest, DeprovisionUserResponse, ProvisionUserRequest (+39 more)

### Community 29 - "Common.Application.DTOs"
Cohesion: 0.09
Nodes (11): Products.Endpoints.Stores.v1.GetApplication, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Products.Endpoints.Products.v1.My.Get, Products.Endpoints.ProductTemplates.v1.Search, Common.Application.DTOs, Products.Endpoints.Stores.v1.Get, Products.Endpoints.ProductTemplates.v1.Get (+3 more)

### Community 30 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.08
Nodes (15): ResultToResponseTransformer, RouteHandlerBuilderExtensions, BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, RequestBodyLimitEndpointExtensions, Endpoint (+7 more)

### Community 31 - "Response"
Cohesion: 0.33
Nodes (5): Inventory.Endpoints.StockLevels.v1.DailyTotals, Response, CommittedReservations, CommittedUnits, Day

### Community 32 - "PaginationQueryableExtensions"
Cohesion: 0.10
Nodes (8): PaginationQueryableExtensions, CursorBound, Value, KeyedRow, Item, Sort, Tie, ParameterReplacer

### Community 33 - "RouteHandlerBuilderExtensions.TransformResultTo"
Cohesion: 0.06
Nodes (25): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, LogRedaction, None, QueryString, RequestBody, ResponseBody, LogRedactionExtensions, LogRedactionMetadata (+17 more)

### Community 34 - "AuditableEntityResponse"
Cohesion: 0.04
Nodes (49): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, StoreStatus, Active (+41 more)

### Community 35 - "ProjectionUpsertExtensions.UpsertIfNewerAsync"
Cohesion: 0.20
Nodes (5): ProjectionUpsertExtensions, ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 36 - "BackgroundJobsOptions"
Cohesion: 0.07
Nodes (21): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, RequestLoggingOptions, ExcludedPathPrefixes (+13 more)

### Community 37 - "UserRepresentation"
Cohesion: 0.06
Nodes (30): UpdateKeycloakUser, CredentialRepresentation, Temporary, Type, Value, ErrorRepresentation, Error, ErrorDescription (+22 more)

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.04
Nodes (22): Common.Infrastructure.Persistence.Inbox, Products.Infrastructure.Persistence.Seeding, Common.Domain.StronglyTypedIds, Products.Endpoints.Products.v1.Import, Inventory.Infrastructure.Persistence.EntityConfigurations, Notifications.Domain.Devices, Outbox.Persistence, Common.Application.JsonConverters (+14 more)

### Community 39 - "Seeder"
Cohesion: 0.19
Nodes (4): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler, Seeder

### Community 40 - "SmsOptions"
Cohesion: 0.10
Nodes (21): SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl, MaxPerDay, MaxPerPhoneNumberPerDay, MaxRetryAttempts, MsgHeader (+13 more)

### Community 41 - "Endpoint.SearchAsync"
Cohesion: 0.24
Nodes (8): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, Endpoint, Request, ProductName, PageResponse, SearchProductsByTermRequestHandler

### Community 42 - "TraceScope"
Cohesion: 0.11
Nodes (7): EffectLog, MethodResolver, PlatformWalk, StateWrites, Subjects, Tracer, TraceScope

### Community 43 - "DefaultIdType"
Cohesion: 0.07
Nodes (12): IWarehouseGateway, IWarehouseGatewayFactory, WarehouseStockQuantity, Endpoint, DummyWarehouseGateway, WarehouseGatewayFactory, StockPushLease, PushedMark (+4 more)

### Community 44 - "SolutionReflection"
Cohesion: 0.13
Nodes (7): ModuleInfo, SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 45 - "OutboxOptions"
Cohesion: 0.05
Nodes (31): OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes, MaxBackoffSeconds (+23 more)

### Community 46 - "NotificationPayload"
Cohesion: 0.12
Nodes (10): SecurityAlertType, SessionRevokedTokenReuse, SendSecurityAlertRequest, SendSecurityAlertResponse, INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage (+2 more)

### Community 48 - "BrevoEmailGateway"
Cohesion: 0.13
Nodes (15): BrevoEmailGateway, SendContact, Email, Name, SendErrorBody, Code, Message, SendRequestBody (+7 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.12
Nodes (8): HandlerEntry, Implementation, ProgramIndex, AllHandlers, Bodies, Errors, HubMethods, Persistence

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "Response"
Cohesion: 0.17
Nodes (11): IAM.Endpoints.Users.VersionNeutral.Get, Response, BirthDate, CreatedOn, Email, Enabled, FirstName, Id (+3 more)

### Community 52 - "IamModule.MapEndpoints"
Cohesion: 0.10
Nodes (12): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Response (+4 more)

### Community 53 - "StoreAccessReconciliationJob"
Cohesion: 0.26
Nodes (6): GetStoresPageRequest, GetStoresPageResponse, StorePageItem, StoreAccessReconciliationCursor, StoreAccessReconciliationJob, GetStoresPageRequestHandler

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.22
Nodes (5): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration

### Community 55 - "EmailOptions"
Cohesion: 0.09
Nodes (24): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, MaxRetryAttempts, Provider (+16 more)

### Community 56 - "DeviceRegistryReconciliationService"
Cohesion: 0.38
Nodes (4): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler

### Community 59 - "RowResult"
Cohesion: 0.38
Nodes (5): RowResult, Created, Unchanged, Updated, ProductRow

### Community 60 - "ApplicationUserId"
Cohesion: 0.05
Nodes (16): ApplicationUserId, IsEmpty, Value, IKeycloakApiKeyStore, KeycloakApiKey, KeycloakApiKeyPage, NewKeycloakApiKey, UpdateKeycloakApiKey (+8 more)

### Community 61 - "ValidatorRules.Chain"
Cohesion: 0.27
Nodes (5): PathRule, RuleSubject, ChildPrefix, Each, ValidatorRules

### Community 62 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 63 - "IIntegrationEventOutbox.Collect"
Cohesion: 0.07
Nodes (18): DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, StockPushDueIntegrationEvent, CoalesceKey, StoreAccessChangedIntegrationEvent, MarkStockPushDirtyOnStockQuantityChangedHandler, V1StoreAccessDomainEventHandlers (+10 more)

### Community 64 - "PolicyEvaluation"
Cohesion: 0.08
Nodes (22): ReferenceGenerators.Authorization, AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name, Holders (+14 more)

### Community 65 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.06
Nodes (26): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+18 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.08
Nodes (14): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, NuGetFolder, ProjectCompilation, LoadedProgram, WorkspaceLoader (+6 more)

### Community 67 - "RealmAuthorization"
Cohesion: 0.11
Nodes (15): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord, RequestValidator (+7 more)

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 69 - "Setup.AddWarehouseGatewayInfrastructure"
Cohesion: 0.29
Nodes (4): Setup, IWarehouseHostResolver, SystemWarehouseHostResolver, WarehouseConnectGuard

### Community 70 - "Result"
Cohesion: 0.17
Nodes (4): Result, Error, IsFailure, Value

### Community 71 - "Setup.MapProductTemplatesEndpoints"
Cohesion: 0.18
Nodes (7): Endpoint, Endpoint, Endpoint, Response, Brand, Color, Model

### Community 72 - "INamedTypeSymbol"
Cohesion: 0.06
Nodes (27): CandidateKind, GatewayLikeInterface, MakerOfMarkedObjects, WayOutTypeUser, OutboundCandidate, Why, OutboundCandidates, OutboundScan (+19 more)

### Community 73 - "RequestBody"
Cohesion: 0.05
Nodes (38): Products.Endpoints.Products.v1.My.SetAttributes, Inventory.Endpoints.StockLevels.v1.Adjust, Request, Body, Id, RequestBody, Quantity, Reason (+30 more)

### Community 76 - "Response"
Cohesion: 0.20
Nodes (9): PackageDimensionsResponse, Response, Attributes, Description, Name, PackageDimensions, Price, Quantity (+1 more)

### Community 77 - "IEnumerable"
Cohesion: 0.13
Nodes (10): Cascade, Database, None, Tracker, Dependent, Cascades, Holder, PersistenceModel (+2 more)

### Community 78 - "KeycloakOptions"
Cohesion: 0.10
Nodes (21): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+13 more)

### Community 79 - "Response"
Cohesion: 0.17
Nodes (11): IAM.Endpoints.Users.VersionNeutral.Search, Response, BirthDate, CreatedOn, Email, Enabled, FirstName, Id (+3 more)

### Community 80 - "IOptions"
Cohesion: 0.04
Nodes (38): ConcurrencyConfiguratorExtensions, JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, IInboxCleanupTarget, ModuleName (+30 more)

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "DefaultIdType"
Cohesion: 0.04
Nodes (43): IIntegrationEventOutbox, IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration (+35 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.02
Nodes (79): Products.Endpoints.Products.v1.ListImports, Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, IAM.Endpoints.ApiKeys.v1.List, PaginationRequest, After, IncludeTotal, PageNumber (+71 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.09
Nodes (15): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, AuditableEntityConfiguration, JobRowConfiguration, TrigramIndexExtensions, ProcessedMessageConfiguration (+7 more)

### Community 85 - "Response"
Cohesion: 0.18
Nodes (11): Response, BirthDate, CreatedOn, Email, FirstName, Id, LastName, Permissions (+3 more)

### Community 86 - "ILogger"
Cohesion: 0.04
Nodes (14): EventDispatcher, DatabaseSeederOrchestrator, OutboxSaveHelper, SeedingCompletionTracker, LoginCompletion, NoCaptchaService, RegistrationCompletion, StockBulkAdjustJobRunner (+6 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.06
Nodes (22): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, AuthorizationMatrixGenerator, Name, BusinessGlossaryGenerator, Name (+14 more)

### Community 89 - "AlertRecipientsReconciliationJob.FetchPageAsync"
Cohesion: 0.14
Nodes (9): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, KeycloakUser, KeycloakUserPage, GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot (+1 more)

### Community 90 - "Dictionary"
Cohesion: 0.14
Nodes (10): TestCatalog, MethodBody, Acts, BaseCalls, Calls, TypeEntry, BaseNames, Methods (+2 more)

### Community 91 - "FixedWindow"
Cohesion: 0.27
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, Description, Name, Price, Quantity (+2 more)

### Community 94 - "V1ProductCreatedDomainEvent"
Cohesion: 0.14
Nodes (7): V1ProductCreatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, ProductCreatedIntegrationEventPublishingHandler, V1ProductNameUpdatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, V1ProductCreatedDomainEvent, V1ProductNameUpdatedDomainEvent

### Community 95 - "Setup.AddAuthInfrastructure"
Cohesion: 0.16
Nodes (3): JwtBearerConfigureOptions, KeycloakPermissionPolicyProvider, Setup

### Community 97 - "ReleaseReconcileOutcome"
Cohesion: 0.25
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 98 - "ProductsOptions"
Cohesion: 0.11
Nodes (20): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+12 more)

### Community 99 - "ProductId"
Cohesion: 0.04
Nodes (31): Products.Endpoints.Stores.v1.My.AddProduct, Products.Endpoints.Products.v1.AddImage, Products.Endpoints.Stores.v1.AddProduct, GetProductRequest, GetProductResponse, V1ProductImageRemovedDomainEventHandlers, RemovedImageObjectOrphanedIntegrationEventPublishingHandler, V1ProductImagesRemovedWithProductDomainEventHandlers (+23 more)

### Community 101 - "JobRow"
Cohesion: 0.09
Nodes (13): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+5 more)

### Community 102 - "NotificationsTelemetry"
Cohesion: 0.09
Nodes (8): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, NotificationsTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.12
Nodes (12): IAM.Endpoints.ApiKeys.v1.ListScopes, Endpoint, Response, Description, Endpoints, Mode, Name, Resource (+4 more)

### Community 105 - "Request"
Cohesion: 0.40
Nodes (4): Request, Id, ImageId, RequestValidator

### Community 106 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.04
Nodes (40): Notifications.Application.Otp, Common.Endpoints, IAM.Infrastructure.Auth.ApiKeys, Common.InterModuleRequests, IAM.Infrastructure.Keycloak.Representations, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Common.Application.Caching (+32 more)

### Community 107 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 108 - "OtpOptions"
Cohesion: 0.12
Nodes (11): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+3 more)

### Community 109 - "StoreId"
Cohesion: 0.03
Nodes (60): Products.Endpoints.Stores.v1.My.Create, V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, V1ProductDescriptionUpdatedDomainEvent, Product, Attributes, Description (+52 more)

### Community 110 - "Common.Domain"
Cohesion: 0.08
Nodes (8): Products.Domain.Products.DomainEvents.v1, Inventory.Domain.StockReservations.DomainEvents.v1, Common.Domain.Events, Products.Domain.Stores.DomainEvents.v2, Inventory.Domain.WarehouseConnections.DomainEvents.v1, Products.Domain.Stores.DomainEvents.v1, Inventory.Domain.StockLevels.DomainEvents.v1, Common.Domain

### Community 111 - "CaptchaOptions"
Cohesion: 0.14
Nodes (14): CaptchaOptions, AttemptTimeoutSeconds, BaseUrl, CaptchaEndpoint, ClientKey, Provider, ScoreThreshold, SecretKey (+6 more)

### Community 112 - "AuthorizationOperationFilter.Apply"
Cohesion: 0.21
Nodes (3): AuthorizationOperationFilter, DefaultResponsesOperationFilter, SwaggerDefaultValues

### Community 113 - "Setup.AddCustomSwagger"
Cohesion: 0.12
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 114 - "IlScanner"
Cohesion: 0.18
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 115 - "GrantedPermissionReader"
Cohesion: 0.10
Nodes (13): IKeycloakPermissionClient, GrantedPermission, GrantedPermissionReader, KeycloakPermissionAuthorizationHandler, KeycloakPermissionClient, DecisionRepresentation, Result, PermissionRepresentation (+5 more)

### Community 116 - "Response"
Cohesion: 0.21
Nodes (6): Inventory.Endpoints.StockReservations.v1.ReserveSeries, Inventory.Endpoints.StockReservations.v1.Reserve, Response, Id, Response, Ids

### Community 117 - "CurrentUser"
Cohesion: 0.09
Nodes (11): ApiKeyClients, CurrentUser, BackgroundUserIdAsString, Id, IdAsString, IsAuthenticated, Principal, Roles (+3 more)

### Community 118 - "ClientRepresentation"
Cohesion: 0.11
Nodes (18): ClientRepresentation, Attributes, ClientId, Enabled, Id, Name, Other, ProtocolMappers (+10 more)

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

### Community 123 - "IOutboxMessage"
Cohesion: 0.25
Nodes (6): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn

### Community 124 - "KeycloakPermissionRequirement"
Cohesion: 0.24
Nodes (3): KeycloakPermission, KeycloakPermissionRequirement, Permission

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.19
Nodes (10): Products.Endpoints.Stores.v1.Update, Request, Body, Id, RequestBody, Address, Description, Name (+2 more)

### Community 126 - "OptionsSource"
Cohesion: 0.07
Nodes (15): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+7 more)

### Community 127 - "WebhookDelivery"
Cohesion: 0.10
Nodes (9): StronglyTypedIdHelper, WebhookDelivery, ConnectionId, DeliveryId, ReceivedOn, ReservationId, WebhookDeliveryId, WebhookDeliveryConfiguration (+1 more)

### Community 128 - "IReadOnlyList"
Cohesion: 0.10
Nodes (14): EffectAudit, Observed, Calls, DomainEvents, ErrorKeys, IntegrationEvents, Rows, ObservedRow (+6 more)

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.03
Nodes (44): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+36 more)

### Community 132 - "ObjectStorageOptions"
Cohesion: 0.05
Nodes (28): ObjectStorageOptions, AccessKey, AdditionalTransientStatusCodes, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds (+20 more)

### Community 134 - "NonEffectList"
Cohesion: 0.24
Nodes (5): NonEffect, NonEffectList, Entries, NonEffectDocument, NonEffectItem

### Community 135 - "PushOptions"
Cohesion: 0.10
Nodes (21): FirebaseServiceAccountOptions, ClientEmail, ClientId, PrivateKey, PrivateKeyId, ProjectId, TokenUri, Type (+13 more)

### Community 136 - "IntegrationEventConverter"
Cohesion: 0.29
Nodes (3): AuditableEntityConfiguration, IntegrationEventConverter, OutboxMessageConfig

### Community 137 - "HttpContext"
Cohesion: 0.16
Nodes (6): RequestBodyLimitMetadata, MaxBodyBytes, RequestBodyLimitMiddleware, HttpContextExtensions, RateLimitPartitions, SecurityHeadersMiddleware

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 140 - "Host.Swagger"
Cohesion: 0.16
Nodes (5): Host.Swagger, FlagsEnumSchemaFilter, NullableReferenceSchemaFilter, ProblemDetailsSchemaFilter, StronglyTypedIdSchemaFilter

### Community 141 - "Type"
Cohesion: 0.09
Nodes (16): CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog, Participant, ModuleCatalogGenerator (+8 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "ReserveSeries/Request.cs"
Cohesion: 0.43
Nodes (4): Request, Body, RequestBodyValidator, RequestValidator

### Community 146 - "Request"
Cohesion: 0.29
Nodes (6): Request, ApiCredential, BaseUrl, Provider, StoreId, RequestValidator

### Community 147 - "IApplicationBuilder"
Cohesion: 0.13
Nodes (7): Setup, AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard, Setup, Setup, Setup

### Community 148 - "InterModuleRequestOptions"
Cohesion: 0.14
Nodes (9): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, InterModuleRequestHandlerDefinition, RequestType (+1 more)

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.11
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "WarehouseConnectionResponse"
Cohesion: 0.29
Nodes (6): Endpoint, WarehouseConnectionResponse, BaseUrl, Provider, Status, StoreId

### Community 151 - "IAggregateRoot"
Cohesion: 0.18
Nodes (9): IAggregateRoot, Events, Id, Version, IAuditableEntity, CreatedBy, CreatedOn, LastModifiedBy (+1 more)

### Community 152 - "IReadOnlyList"
Cohesion: 0.08
Nodes (20): RequestBody, ExpiresAt, Name, Scopes, GrantedPermissionSet, Options, ApiOperation, Route (+12 more)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.07
Nodes (24): ISmsGateway, SmsCategory, CommercialIndividual, CommercialMerchant, Transactional, OtpTemplateConfiguration, DummySmsGateway, NetGsmSmsGateway (+16 more)

### Community 154 - "IOutboxDbContext"
Cohesion: 0.33
Nodes (3): Common.Application.Persistence.Outbox, IOutboxDbContext, OutboxMessages

### Community 155 - "ProjectionReconciliationOptions"
Cohesion: 0.40
Nodes (4): ProjectionReconciliationOptions, MaxPages, PageSize, ProjectionReconciliationOptionsValidator

### Community 156 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.20
Nodes (8): ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled, Unavailable

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "SmsOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): OtpDispatchErrors, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 160 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 161 - "ProductImportJobRunner"
Cohesion: 0.15
Nodes (8): IBackgroundUserContext, UserId, BackgroundUserContext, UserId, ProductImportRequestedIntegrationEvent, ProductImportJobId, ProductImportJobRunner, Slice

### Community 162 - "WarehouseConnectionId"
Cohesion: 0.07
Nodes (24): V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi, V1WarehouseConnectionCreatedDomainEventExtensions, V1WarehouseConnectionCredentialsReplacedDomainEvent, V1WarehouseConnectionDeactivatedDomainEvent (+16 more)

### Community 163 - "ProductImportJob"
Cohesion: 0.15
Nodes (13): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+5 more)

### Community 164 - "ApiKeyMode"
Cohesion: 0.33
Nodes (4): ApiKeyScope, ApiKeyMode, Platform, User

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (58): AlertRecipientsOptionsValidator, AuditLogOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, FullTextSearchOptionsValidator, InterModuleRequestOptionsValidator, JobHousekeepingOptionsValidator, ObjectStorageOptionsValidator (+50 more)

### Community 166 - "StockReservationId"
Cohesion: 0.03
Nodes (54): AggregateRoot, Events, Id, Version, V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderEventTimeRecordedDomainEvent (+46 more)

### Community 167 - "CancellationToken"
Cohesion: 0.04
Nodes (36): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, PaginationResponse, HasNext (+28 more)

### Community 168 - "Endpoint.GetStockLevelSafelyAsync"
Cohesion: 0.42
Nodes (3): GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 169 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 171 - "InventoryDbContext"
Cohesion: 0.04
Nodes (45): ProjectionEntity, SourceVersion, AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy (+37 more)

### Community 172 - "StockReservationCommittedIntegrationEventPublishingHandler"
Cohesion: 0.40
Nodes (3): Inventory.Application.StockReservations.DomainEventHandlers.v1, V1StockReservationCommittedDomainEventHandlers, StockReservationCommittedIntegrationEventPublishingHandler

### Community 173 - "PaginationCursor"
Cohesion: 0.29
Nodes (3): PaginationCursor, Payload, TaggedValue

### Community 174 - "IInterModuleRequest"
Cohesion: 0.15
Nodes (11): CollectionExtensions, ActorNames, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler, UserDisplayCacheEntry, Endpoint (+3 more)

### Community 175 - "GlobalExceptionHandlingMiddleware"
Cohesion: 0.10
Nodes (7): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RequestTraceId, RetryAfterHeaderExtensions, GlobalExceptionHandlingMiddleware, RateLimitingMiddleware, OnRejected

### Community 176 - "Response"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Response, EmailVerificationToken, IsRegistered

### Community 177 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 179 - "OutboxOptions.cs"
Cohesion: 0.27
Nodes (7): OutboxCleanupSettings, BatchSize, CronSchedule, Enabled, RetentionDays, OutboxCleanupSettingsValidator, OutboxOptionsValidator

### Community 181 - "RabbitMqOptions"
Cohesion: 0.14
Nodes (13): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+5 more)

### Community 183 - "DatabaseOptions.cs"
Cohesion: 0.50
Nodes (3): DatabaseOptions, ConnectionString, DatabaseOptionsValidator

### Community 184 - "Response"
Cohesion: 0.18
Nodes (10): PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions, Price (+2 more)

### Community 185 - "ModulesOptions.cs"
Cohesion: 0.50
Nodes (3): ModulesOptions, EnabledModules, ModulesOptionsValidator

### Community 186 - "SendEmailOtpRequestHandler.HandleAsync"
Cohesion: 0.18
Nodes (5): CacheKeys, For, SendEmailOtpRequest, SendEmailOtpResponse, SendEmailOtpRequestHandler

### Community 187 - "StockBulkAdjustJob"
Cohesion: 0.05
Nodes (39): StockBulkAdjustJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, Reason, RequeueCount, RowErrors (+31 more)

### Community 188 - "JobStatus"
Cohesion: 0.33
Nodes (5): JobStatus, Failed, Queued, Running, Succeeded

### Community 189 - "IOtpService"
Cohesion: 0.12
Nodes (10): OtpCacheEntry, IssueVerificationTokenRequest, IssueVerificationTokenResponse, IOtpService, OtpVerificationOutcome, InvalidOtp, Success, TooManyAttempts (+2 more)

### Community 190 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 191 - "FeatureFlags"
Cohesion: 0.33
Nodes (5): FeatureFlags, Checkout, IAM, Notifications, Products

### Community 192 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Create, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 193 - "Request"
Cohesion: 0.40
Nodes (5): Request, Body, Id, RequestBody, ProviderReference

### Community 194 - "Request"
Cohesion: 0.40
Nodes (4): Request, Id, ProductId, RequestValidator

### Community 195 - "Attribute"
Cohesion: 0.07
Nodes (23): Common.Domain.DataProtection, PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute (+15 more)

### Community 197 - "ResxLocalizationOptions"
Cohesion: 0.40
Nodes (4): ResxLocalizationOptions, DefaultCulture, SupportedCultures, ResxLocalizationOptionsValidator

### Community 198 - "KeyedResiliencePipelines"
Cohesion: 0.17
Nodes (3): HttpClientKeyedExtensions, KeyedResiliencePipelines, WarehouseResiliencePipelines

### Community 199 - "AuditLogRetentionService"
Cohesion: 0.17
Nodes (7): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogRetentionJobRegistrar, AuditLogRetentionService

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.09
Nodes (11): Setup, IServiceAccountTokenProvider, ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score (+3 more)

### Community 205 - "ProductImportJobRunner.SaveBatchAsync"
Cohesion: 0.31
Nodes (4): ProductImportRowError, BatchSummary, RowParser, SheetRow

### Community 210 - "Response"
Cohesion: 0.15
Nodes (11): ProductExportJobId, Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn (+3 more)

### Community 211 - "Request"
Cohesion: 0.33
Nodes (5): Request, Brand, Color, Model, RequestValidator

### Community 213 - "CorsOptions"
Cohesion: 0.25
Nodes (7): CorsOptions, AllowCredentials, AllowedHeaders, AllowedMethods, AllowedOrigins, MaxAgeInSeconds, CorsOptionsValidator

### Community 215 - "Response"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.Create, Response, Id

### Community 216 - "Response"
Cohesion: 0.29
Nodes (6): Products.Endpoints.Products.v1.Search, Response, Description, Name, Price, Quantity

### Community 218 - "IResxLocalizer"
Cohesion: 0.03
Nodes (51): Inventory.Endpoints.WarehouseConnections.v1.My.Search, RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, CommonValidations, Request, CaptchaToken, PhoneNumber (+43 more)

### Community 219 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, ProductTemplateId, RequestValidator

### Community 220 - "IEvent"
Cohesion: 0.50
Nodes (3): IEvent, CreatedOn, Id

### Community 221 - "Response"
Cohesion: 0.20
Nodes (9): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent, LastAccessAt (+1 more)

### Community 222 - "ProductTemplateId"
Cohesion: 0.07
Nodes (25): Products.Endpoints.ProductTemplates.v1.Create, ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId (+17 more)

### Community 224 - "InventoryOptions"
Cohesion: 0.03
Nodes (51): IRecurringBackgroundJobs, ResultToAcceptedResponseTransformer, ResultToCreatedResponseTransformer, ResultToResponseTransformer, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit (+43 more)

### Community 226 - "ChangeLowStockThreshold/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 227 - "SecretProtector"
Cohesion: 0.15
Nodes (3): SecretProtector, Endpoint, Endpoint

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "Endpoint.ListSessions"
Cohesion: 0.38
Nodes (4): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, GetDeviceSessionsRequestHandler

### Community 230 - "FullTextSearchOptions"
Cohesion: 0.05
Nodes (38): Project Instructions (CLAUDE.md), 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids (+30 more)

### Community 231 - "Request"
Cohesion: 0.50
Nodes (4): Request, From, StoreId, To

### Community 233 - "Approve/Request.cs"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 234 - "ProvisionUserFailureReason"
Cohesion: 0.29
Nodes (6): ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected

### Community 235 - "RouteGroupBuilder"
Cohesion: 0.04
Nodes (46): RouteHandlerBuilderExtensions, Endpoint, Endpoint, Setup, Endpoint, Endpoint, Endpoint, Endpoint (+38 more)

### Community 236 - "Request"
Cohesion: 0.18
Nodes (10): Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg, WidthCm (+2 more)

### Community 237 - "RouteParameters"
Cohesion: 0.50
Nodes (3): RouteParameters, ConnectionId, RouteParametersValidator

### Community 238 - "Error"
Cohesion: 0.07
Nodes (24): Error, Key, ParameterName, StatusCode, SubErrors, Value, ApiKeyErrors, IdentityErrors (+16 more)

### Community 239 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 240 - "Response"
Cohesion: 0.08
Nodes (17): Setup, Endpoint, Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId, ProviderReference (+9 more)

### Community 241 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 242 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 243 - "FirebasePushGateway"
Cohesion: 0.18
Nodes (5): IPushGateway, DummyPushGateway, FirebasePushGateway, NoPushGateway, Setup

### Community 244 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 245 - "PathConditions"
Cohesion: 0.12
Nodes (5): ConditionText, ErrorKeys, PathCondition, PathConditions, MethodBody

### Community 246 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 247 - "Request"
Cohesion: 0.33
Nodes (5): Request, ClientRequestId, File, Reason, RequestValidator

### Community 252 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 261 - "IModule"
Cohesion: 0.07
Nodes (28): IModule, ActivitySourceNames, MeterNames, Name, RateLimitingPolicies, StartupPriority, IamModule, ActivitySourceNames (+20 more)

### Community 263 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 266 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 269 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 270 - "Response"
Cohesion: 0.40
Nodes (4): Inventory.Endpoints.WarehouseConnections.v1.RotateWebhookSecret, Response, WebhookPath, WebhookSecret

### Community 273 - "RequestBody"
Cohesion: 0.24
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 276 - "List"
Cohesion: 0.10
Nodes (7): CreatedKeycloakApiKey, KeycloakAdminClient, ClientRoleRepresentation, Attributes, Description, Id, Name

### Community 283 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 286 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 291 - "ProviderStatusSnapshot"
Cohesion: 0.29
Nodes (7): ProviderStatusSnapshot, Active, Committed, Expired, Released, RequiresReconciliation, Unknown

### Community 294 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 295 - "HealthCheckOptions"
Cohesion: 0.33
Nodes (5): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, HealthCheckOptionsValidator

### Community 296 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 299 - "Request"
Cohesion: 0.40
Nodes (4): Request, Body, Id, RequestValidator

### Community 302 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 304 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 314 - "Request"
Cohesion: 0.40
Nodes (4): Request, File, Id, RequestValidator

### Community 316 - "Common.Application.Options"
Cohesion: 0.03
Nodes (36): Common.Infrastructure.Persistence, Products.Infrastructure.Persistence, Notifications.Application.Sms, Notifications.Infrastructure.Devices, Notifications.Application.Push, Notifications.Infrastructure.Email, Common.Application.Persistence, Outbox (+28 more)

### Community 317 - "WarehouseAddressPolicy"
Cohesion: 0.39
Nodes (4): Connect a store to a warehouse system, Queued work: accept, queue, poll, Your first requests, WarehouseAddressPolicy

### Community 318 - "RowOutcome"
Cohesion: 0.40
Nodes (5): RowOutcome, Created, Rejected, Unchanged, Updated

### Community 323 - "fluentvalidation"
Cohesion: 0.05
Nodes (42): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Inventory.Endpoints.StockReservations.v1.Commit, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Inventory.Endpoints.StockLevels.v1.Receive (+34 more)

### Community 327 - "Common.Infrastructure.Extensions"
Cohesion: 0.06
Nodes (30): Common.Infrastructure.Modules, Inventory.Endpoints, Common.Endpoints.Versioning, Common.Infrastructure.RateLimiting, Products.Infrastructure.RateLimiting, Inventory.Endpoints.StockLevels, IAM.Endpoints, Common.Infrastructure.Extensions (+22 more)

### Community 328 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 330 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 331 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 339 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 340 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

## Knowledge Gaps
- **1414 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1409 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2120 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **79 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `system_diagnostics`, `Common.Domain.Outbound`, `Common.Domain.ResultMonad`, `ProductImportJobRunner.cs`, `microsoft_extensions_logging`, `ResiliencyOptions`, `microsoft_entityframeworkcore`, `SmsOptions`, `IamModule.MapEndpoints`, `EmailOptions`, `ValidationContextExtensions.IsProduction`, `FixedWindow`, `Common.InterModuleRequests.Contracts`, `CaptchaOptions`, `PushOptions`, `ProjectionReconciliationOptions`, `CustomValidator`, `OutboxOptions.cs`, `RabbitMqOptions`, `DatabaseOptions.cs`, `ModulesOptions.cs`, `Attribute`, `ResxLocalizationOptions`, `CorsOptions`, `IResxLocalizer`, `DevicesOptions`, `ReverseProxyOptions`, `SecretSettingNames`, `HealthCheckOptions`, `fluentvalidation`, `Common.Infrastructure.Extensions`?**
  _High betweenness centrality (0.055) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1414 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `EntryPoints.Of` be split into smaller, more focused modules?**
  _Cohesion score 0.14 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `CancellationToken` to `CancellationToken`, `Task`, `DomainEvent`, `DateTimeOffset`, `StockLevelId`, `IKeycloakAdminClient`, `PaginationQueryableExtensions`, `UserRepresentation`, `Endpoint.SearchAsync`, `DefaultIdType`, `NotificationPayload`, `BrevoEmailGateway`, `ApplicationUserId`, `Persistence conventions`, `Result`, `ProductId`, `StoreId`, `GrantedPermissionReader`, `SendPhoneOtpRequestHandler.HandleAsync`, `WarehouseHttpGateway`, `NetGsmSmsGateway`, `EmailOtpDispatchOutcome`, `SmsOtpDispatchOutcome`, `ProductImportJobRunner`, `WarehouseConnectionId`, `StockReservationId`, `Endpoint.GetStockLevelSafelyAsync`, `IInterModuleRequest`, `ConstraintViolationExtensions.SaveChangesDetectingConflictAsync`, `StockBulkAdjustJob`, `ReCaptchaService`, `ProductImportJobRunner.SaveBatchAsync`, `ProductTemplateId`, `Refusals.Note`, `SecretProtector`, `Error`, `List`, `IResult`?**
  _High betweenness centrality (0.052) - this node is a cross-community bridge._
- **Should `system_diagnostics` be split into smaller, more focused modules?**
  _Cohesion score 0.06219512195121951 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUserId` connect `ApplicationUserId` to `CancellationToken`, `KeycloakAdminClient.GetUserSessionsAsync`, `DateTimeOffset`, `ApiKeyResponse`, `DeviceRegistration`, `StockLevelId`, `IKeycloakAdminClient`, `AuditableEntityResponse`, `UserRepresentation`, `microsoft_entityframeworkcore`, `Seeder`, `NotificationPayload`, `Response`, `StoreAccessReconciliationJob`, `DeviceRegistryReconciliationService`, `IIntegrationEventOutbox.Collect`, `Response`, `DefaultIdType`, `PaginationRequest`, `EntityTypeBuilder`, `Response`, `ILogger`, `AlertRecipientsReconciliationJob.FetchPageAsync`, `NotificationsHub.OnConnectedAsync`, `JobRow`, `StoreId`, `GrantedPermissionReader`, `CurrentUser`, `JsonSerializerOptions`, `IAggregateRoot`, `ProductImportJobRunner`, `CancellationToken`, `InventoryDbContext`, `IInterModuleRequest`, `StockBulkAdjustJob`, `Endpoint.ListSessions`, `List`, `Request`?**
  _High betweenness centrality (0.034) - this node is a cross-community bridge._
- **Should `Common.Domain.Outbound` be split into smaller, more focused modules?**
  _Cohesion score 0.0406885758998435 - nodes in this community are weakly interconnected._