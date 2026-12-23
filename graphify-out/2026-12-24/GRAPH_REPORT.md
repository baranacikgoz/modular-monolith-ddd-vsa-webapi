# Graph Report - modular-monolith-ddd-vsa-webapi  (2026-12-23)

## Corpus Check
- 1003 files · ~207,127 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 7837 nodes · 23853 edges · 331 communities (251 shown, 80 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 1931 edges (avg confidence: 0.82)
- Token cost: 0 input · 196,367 output

## Graph Freshness
- Built from commit: `c7b1901b`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StockLevelId
- NotificationPayload
- IReadOnlyList
- OutboxMessage
- WarehouseHttpGateway
- Common.InterModuleRequests.Contracts
- CancellationToken
- InterModuleRequestHandlerDefinition
- Task
- Common.Domain.ResultMonad
- Evaluator
- Setup.AddNotificationsSignalR
- Common.Domain.Outbound
- GlobalExceptionHandlingMiddleware
- AuditLogEntry
- DateTimeOffset
- ValueTask
- Common.Domain.StronglyTypedIds
- DomainEvent
- BoundedCaptureStream
- DeviceRegistration
- CustomRateLimitingOptions
- INotificationsDbContext
- ProjectionReconciliationJob
- ResiliencyOptions
- Baseline
- IKeycloakAdminClient
- RecordFile
- RouteHandlerBuilderExtensions.TransformResultToNoContentResponse
- RouteGroupBuilder
- PaginationQueryableExtensions
- RouteGroupBuilder
- ObservabilityOptions
- ProjectionUpsertOutcome
- RequestLoggingOptions
- UserSessionRepresentation
- microsoft_entityframeworkcore
- Result
- InterModuleRequestHandler
- Endpoint.SearchAsync
- TraceScope
- Response
- SolutionReflection
- OutboxOptions
- ReprotectWarehouseSecretsHandler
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
- AuthorizationMatrixGenerator.Generate
- ApiKeyResponse
- JsonApiWarehouseGateway
- ProductImportJobRunner
- StoreId
- Setup.AddModuleDbContext
- ValidationContextExtensions.IsProduction
- BehaviorTracer.Analysis
- Observed
- Persistence conventions
- SecretProtector
- EntryPoints.Of
- ProductImportJob
- INamedTypeSymbol
- Request
- AsNoTracking Coverage Check
- Result
- Response
- IEnumerable
- KeycloakOptions
- KeyedResiliencePipelines
- IPrivateObjectStore
- Request
- DefaultIdType
- PaginationRequest
- EntityTypeBuilder
- PolicyEvaluation
- ILogger
- ReferenceRun.ExecuteAsync
- Configuration-Driven Module Registration
- AlertRecipientsReconciliationJob
- Dictionary
- FixedWindow
- Products/v1/Update/Request.cs
- Setup.AddCustomSwagger
- Product
- Setup.AddAuthInfrastructure
- Response
- PolicyEvaluation.PolicyEvaluation
- StoreAccessReconciliationJob
- ProductId
- Response
- JobRow
- ActivitySource
- Newness
- Endpoint.EndpointsByScope
- FullTextSearchOptions
- system_text
- Response
- SendPhoneOtp.cs
- Response
- Common.Domain
- CaptchaOptions
- AuthorizationOperationFilter.Apply
- Setup.AddCustomSwagger
- IlScanner
- GrantedPermissionReader
- Response
- HttpContextTargetingContextAccessor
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
- ProductSummariesReconciliationJob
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
- Host.Swagger
- Type
- mm.rabbitmq
- Program.cs
- ProvisionUserRequestHandler
- ProductsOptions
- Response
- IModule
- InterModuleRequestOptions
- JsonSerializerOptions
- WarehouseConnectionResponse
- IOtpService.VerifyThenRemoveAsync
- Request
- NetGsmSmsGateway
- NotificationsTelemetry
- Request
- ReplaceCredentials/Request.cs
- ApiKeyTokenExchanger
- Stores/v1/My/Update/Request.cs
- GetDeviceSessionsRequestHandler.HandleAsync
- Request
- GetUsersInRolePageRequestHandler
- StockReservationId
- IDecisionStrategy
- Request
- CustomValidator
- StockReservation
- IOtpService
- Endpoint.EndpointsByScope
- HttpClient
- Notifications.Application/IAssemblyReference.cs
- InventoryDbContext
- Request
- SendRequestBody
- ActorNames.ResolveAsync
- JobStatus
- MigrationGuard.EnsureNoMigrationsPending
- RequestBody
- FlagsEnumDocumentFilter.CombinedValue
- GetSeedUserIdsRequest
- WorkbookReader.ReadRows
- RabbitMqOptions
- OtpOptions
- DatabaseOptions.cs
- Response
- RequestBody
- Request
- StockBulkAdjustJobId
- ICollection
- IssueVerificationTokenRequestHandler
- Response
- FeatureFlags
- Response
- RequestBody
- EmailOtpDispatchOutcome
- Attribute
- Setup.GuardOutboundAddresses
- Response
- Response
- IServiceProvider
- Setup
- KeycloakScopes
- ReCaptchaService
- OutboundAddressRefusedException
- ProductImportJobRunner.SaveBatchAsync
- IntegrationEvents (Async Cross-Module)
- IAM Module
- Notifications Module
- Products Module
- Response
- Request
- ConstraintViolationExtensions.SaveChangesDetectingConflictAsync
- CorsOptions
- IAM.Domain
- AuditableEntityResponse
- AuditLogOptions
- Unreachable
- Request
- ResultTelemetryExtensions
- HttpStatusCode
- Response
- ProductTemplateId
- Response
- InventoryOptions
- system_diagnostics
- Request
- Response
- SendForEmail/Request.cs
- SendEmailOtpRequestHandler.HandleAsync
- Uri
- Response
- ApiKeySecretResponse
- EmailMessage
- Request
- Response
- Request
- Response
- Error
- Request
- Response
- RouteParameters
- Request
- Response
- Response
- PathConditions
- ProvisionUserResponseExtensions.ToResult
- Request
- Request
- StronglyTypedIdBinder.cs
- Request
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
- StockLevelErrors.cs
- ReferenceGenerators.Authorization
- IReadOnlyCollection
- RequestBody
- ReverseProxyOptions
- ReleaseReconcileOutcome
- ApplicationUserId
- Infrastructure/StringExtensions.cs
- ProjectionReconciliationOptions
- Request
- ProductExportJobRunner
- Setup.MapStockReservationsEndpoints
- IResult
- Request
- AlertContact
- CursorBound
- ICoalescableIntegrationEvent
- GetUsersRequestHandler.FetchAndCacheAsync
- ProductsCacheKeys
- system_text_regularexpressions
- microsoft_extensions_dependencyinjection
- DeviceSessionConstants.cs
- StockReservations/Constants.cs
- ProductTemplates/Constants.cs
- Request
- DevicesOptions
- Request
- Request
- HealthCheckOptions
- Refusals.Note
- Common.Application.Options
- fluentvalidation
- Common.Infrastructure.Extensions
- Request
- Request
- Request
- StockBulkAdjustJobRunner.Apply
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
2. `Common.Application.Options` - 219 edges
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

## Communities (331 total, 80 thin omitted)

### Community 0 - "StockLevelId"
Cohesion: 0.05
Nodes (45): V1StockLevelCreatedDomainEvent, V1StockLowThresholdChangedDomainEvent, V1StockLowThresholdCrossedDomainEvent, V1StockLowThresholdRecoveredDomainEvent, V1StockQuantityChangedDomainEvent, MovementTypeSnapshot, Adjusted, Received (+37 more)

### Community 2 - "NotificationPayload"
Cohesion: 0.15
Nodes (5): INotificationDispatcher, INotificationsClient, NotificationPayload, PushMessage, SignalRNotificationDispatcher

### Community 3 - "IReadOnlyList"
Cohesion: 0.08
Nodes (27): Conventions, DiscoveredEntries, EntryDiscovery, EntryPoint, ScheduledJobDiscovery, TraceRun, Absorbing, Effects (+19 more)

### Community 5 - "OutboxMessage"
Cohesion: 0.05
Nodes (26): IOutboxMessage, CreatedOn, Event, Id, IsProcessed, ProcessedOn, OutboxMessage, CreatedOn (+18 more)

### Community 6 - "WarehouseHttpGateway"
Cohesion: 0.18
Nodes (3): HttpClientKeyedExtensions, WarehouseOutcomeUnknownException, WarehouseHttpGateway

### Community 7 - "Common.InterModuleRequests.Contracts"
Cohesion: 0.04
Nodes (29): Common.Endpoints, IAM.Infrastructure.Auth.ApiKeys, IAM.Infrastructure.Keycloak.Representations, Products.Endpoints.Stores.v1.Apply, Products.Domain.Stores.Errors, Common.Application.FeatureManagement, IAM.Endpoints.Otp, Common.InterModuleRequests.IAM (+21 more)

### Community 8 - "CancellationToken"
Cohesion: 0.02
Nodes (17): IVariantFeatureManagerExtensions, IPrivateObjectStore, IPublicObjectStore, ObjectListItem, ObjectListPage, ObjectMetadata, UploadObjectRequest, S3ObjectStoreCore (+9 more)

### Community 9 - "InterModuleRequestHandlerDefinition"
Cohesion: 0.19
Nodes (4): ConcurrencyConfiguratorExtensions, PushStockToWarehouseHandlerDefinition, RunProductExportJobHandlerDefinition, RunProductImportJobHandlerDefinition

### Community 10 - "Task"
Cohesion: 0.04
Nodes (10): IBackgroundJobs, IRecurringBackgroundJobs, FeatureFlagResultExtensions, AsyncExtensions, SyncExtensions, BackgroundJobsService, RecurringBackgroundJobsService, StockCounterWriter (+2 more)

### Community 11 - "Common.Domain.ResultMonad"
Cohesion: 0.06
Nodes (46): Inventory.Application.StockLevels, IAM.Endpoints.Captcha.VersionNeutral, Common.Endpoints.Webhooks, Inventory.Application.StockReservations, Products.Infrastructure.InterModuleRequestHandlers, Common.Application.Search, Products.Endpoints.Stores, Products.Domain.Products.Errors (+38 more)

### Community 12 - "Evaluator"
Cohesion: 0.09
Nodes (13): ConditionText, Evaluator, Frame, Locals, Subject, ThisType, Variables, Choice (+5 more)

### Community 13 - "Setup.AddNotificationsSignalR"
Cohesion: 0.13
Nodes (5): NamespacedConnectionMultiplexer, OpenRedisConnection, Setup, Setup, SubjectUserIdProvider

### Community 14 - "Common.Domain.Outbound"
Cohesion: 0.07
Nodes (8): Common.Domain.Outbound, Inventory.Domain.WarehouseConnections.Errors, Common.Infrastructure.Outbound, Inventory.Infrastructure.Gateway, Notifications.Infrastructure.Hubs, Common.Infrastructure.Resiliency, Notifications.Application.Hubs, Inventory.Application.Gateway

### Community 15 - "GlobalExceptionHandlingMiddleware"
Cohesion: 0.11
Nodes (6): ProblemDetailsExtensions, ProblemDetailsServiceExtensions, RetryAfterHeaderExtensions, GlobalExceptionHandlingMiddleware, RateLimitingMiddleware, OnRejected

### Community 16 - "AuditLogEntry"
Cohesion: 0.17
Nodes (7): AuditLogEntry, AggregateId, AggregateType, Event, EventType, Version, AuditLogEntryConfiguration

### Community 17 - "DateTimeOffset"
Cohesion: 0.07
Nodes (9): JobClaimExtensions, IdBound, Value, IDbContext, AuditLog, ChangeTracker, Database, DbContextExtensions (+1 more)

### Community 18 - "ValueTask"
Cohesion: 0.11
Nodes (5): ResultToAcceptedResponseTransformer, ResultToCreatedResponseTransformer, RequestTraceId, RequestBodyLimitEndpointExtensions, RequestBodyLimitFilter

### Community 19 - "Common.Domain.StronglyTypedIds"
Cohesion: 0.03
Nodes (33): Products.Endpoints.Stores.v1.GetApplication, Common.InterModuleRequests, Common.Domain.StronglyTypedIds, Products.Endpoints.Stores.v1.Search, Products.Endpoints.Stores.v1.ListAll, Common.Infrastructure.Localization, Products.Endpoints.Products.v1.My.Get, Notifications.Infrastructure.Email.Brevo (+25 more)

### Community 20 - "DomainEvent"
Cohesion: 0.04
Nodes (40): AggregateRoot, Events, Id, Version, IAggregateRoot, Events, Id, Version (+32 more)

### Community 21 - "BoundedCaptureStream"
Cohesion: 0.05
Nodes (15): ImageSignature, HmacSignatureVerifier, RequestResponseBodyLoggingMiddleware, BoundedCaptureStream, CanRead, CanSeek, CanWrite, Length (+7 more)

### Community 22 - "DeviceRegistration"
Cohesion: 0.13
Nodes (12): DeviceRegistration, ClientId, DeviceId, DeviceName, IsActive, LastReconciledOn, PushToken, PushTokenUpdatedOn (+4 more)

### Community 23 - "CustomRateLimitingOptions"
Cohesion: 0.05
Nodes (42): CustomRateLimitingOptions, CheckRegistration, CreateStore, Email, ExemptPathPrefixes, Global, OtpVerify, Register (+34 more)

### Community 24 - "INotificationsDbContext"
Cohesion: 0.09
Nodes (15): AlertRecipientsOptions, EmailHtmlBodyTemplate, EmailSubjectTemplate, EmailTextBodyTemplate, ReconcileCron, RoleName, CriticalAlertRaisedIntegrationEvent, INotificationsDbContext (+7 more)

### Community 26 - "ResiliencyOptions"
Cohesion: 0.09
Nodes (23): KeyedResilienceProfile, AttemptTimeoutSeconds, CircuitBreakerBreakDurationSeconds, CircuitBreakerFailureRatio, CircuitBreakerMinimumThroughput, CircuitBreakerSamplingDurationSeconds, RateLimitFailOpen, RateLimitPermits (+15 more)

### Community 27 - "Baseline"
Cohesion: 0.10
Nodes (15): ScenarioAudit, ScenarioAudit.Audits, Findings, Baseline, Count, Document, Lines, Path (+7 more)

### Community 28 - "IKeycloakAdminClient"
Cohesion: 0.06
Nodes (24): IInterModuleRequest, IInterModuleRequestClient, DeprovisionUserRequest, DeprovisionUserResponse, BindDeviceSessionRequest, BindDeviceSessionResponse, DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse (+16 more)

### Community 29 - "RecordFile"
Cohesion: 0.11
Nodes (13): ScenarioAudit.Input, ScenarioAudit.Entries, AuditInput, AuditResult, AuditRun, EntryPointAudit, EntryPointCoverage, ModuleCount (+5 more)

### Community 30 - "RouteHandlerBuilderExtensions.TransformResultToNoContentResponse"
Cohesion: 0.08
Nodes (14): ResultToResponseTransformer, RouteHandlerBuilderExtensions, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint (+6 more)

### Community 31 - "RouteGroupBuilder"
Cohesion: 0.04
Nodes (52): RouteHandlerBuilderExtensions, Setup, Endpoint, Endpoint, Endpoint, Endpoint, Endpoint, Setup (+44 more)

### Community 32 - "PaginationQueryableExtensions"
Cohesion: 0.14
Nodes (6): PaginationQueryableExtensions, KeyedRow, Item, Sort, Tie, ParameterReplacer

### Community 33 - "RouteGroupBuilder"
Cohesion: 0.06
Nodes (28): IAM.Endpoints.Users.VersionNeutral.CheckRegistration, LogRedactionExtensions, LogRedactionMetadata, Endpoint, Endpoint, Endpoint, Setup, Endpoint (+20 more)

### Community 34 - "ObservabilityOptions"
Cohesion: 0.09
Nodes (16): ObservabilityOptions, AppName, AppVersion, ElasticsearchUrl, EnableMetrics, EnableTracing, LogSink, MinimumLevel (+8 more)

### Community 35 - "ProjectionUpsertOutcome"
Cohesion: 0.40
Nodes (4): ProjectionUpsertOutcome, Inserted, Stale, Updated

### Community 36 - "RequestLoggingOptions"
Cohesion: 0.07
Nodes (21): BackgroundJobsOptions, DashboardPath, IsServer, MaxPoolSize, PollingFrequencyInSeconds, WorkerCount, RequestLoggingOptions, ExcludedPathPrefixes (+13 more)

### Community 37 - "UserSessionRepresentation"
Cohesion: 0.40
Nodes (5): UserSessionRepresentation, Id, IpAddress, LastAccess, Start

### Community 38 - "microsoft_entityframeworkcore"
Cohesion: 0.05
Nodes (30): Common.Infrastructure.Persistence.Inbox, Inventory.Domain.WebhookDeliveries, Inventory.Application.WarehouseConnections, Products.Application.Exports, Inventory.Infrastructure.IntegrationEventHandlers, Inventory.Infrastructure.InterModuleRequestHandlers, Inventory.Domain.StockCounters, Products.Application.Imports (+22 more)

### Community 39 - "Result"
Cohesion: 0.03
Nodes (55): AuditLogDto, ICurrentUser, Id, IdAsString, Roles, SessionId, CollectionExtensions, PaginationResponse (+47 more)

### Community 40 - "InterModuleRequestHandler"
Cohesion: 0.06
Nodes (30): ResxLocalizationOptions, DefaultCulture, SupportedCultures, ResxLocalizationOptionsValidator, SmsOptions, AppName, AttemptTimeoutSeconds, BaseUrl (+22 more)

### Community 41 - "Endpoint.SearchAsync"
Cohesion: 0.34
Nodes (4): SearchProductsByTermRequest, SearchProductsByTermResponse, Endpoint, SearchProductsByTermRequestHandler

### Community 42 - "TraceScope"
Cohesion: 0.10
Nodes (8): EffectLog, Subject, MethodResolver, PlatformWalk, Tracer, TraceScope, TraceStep, Condition

### Community 43 - "Response"
Cohesion: 0.20
Nodes (9): Inventory.Endpoints.StockLevels.v1.Search, PageResponse, Response, Id, LowStockThreshold, ProductId, ProductName, QuantityOnHand (+1 more)

### Community 44 - "SolutionReflection"
Cohesion: 0.15
Nodes (6): SolutionReflection, Assemblies, HostLoadContext, Modules, Problems, Types

### Community 45 - "OutboxOptions"
Cohesion: 0.05
Nodes (27): OutboxOptions, BaseBackoffSeconds, BatchSize, ClaimLeaseSeconds, Cleanup, IsProcessor, LagThresholdMinutes, MaxBackoffSeconds (+19 more)

### Community 46 - "ReprotectWarehouseSecretsHandler"
Cohesion: 0.22
Nodes (3): WarehouseSecretsReprotectRequestedIntegrationEvent, ReprotectWarehouseSecretsHandler, WarehouseSecretReprotectSweepService

### Community 48 - "BrevoEmailGateway"
Cohesion: 0.11
Nodes (12): IEmailGateway, DefaultCultureTemplate, BrevoEmailGateway, SendErrorBody, Code, Message, SendResponseBody, MessageId (+4 more)

### Community 49 - "ProgramIndex"
Cohesion: 0.09
Nodes (10): ErrorKeys, HandlerEntry, Implementation, MethodBody, ProgramIndex, AllHandlers, Bodies, Errors (+2 more)

### Community 50 - "host"
Cohesion: 0.18
Nodes (11): context, dockerfile, build, container_name, environment, image, networks, ports (+3 more)

### Community 51 - "ProductsDbContext"
Cohesion: 0.12
Nodes (8): ProjectionUpsertExtensions, EventDispatcher, BaseDbContext, AuditLog, OutboxSaveHelper, NotificationsDbContext, AlertRecipients, DeviceRegistrations

### Community 52 - "IamModule.MapEndpoints"
Cohesion: 0.10
Nodes (10): IAM.Endpoints.Captcha.VersionNeutral.ClientKey.Get, IdentityScheme, Email, PhoneNumber, IdentitySchemeOptions, Scheme, IdentitySchemeOptionsValidator, Response (+2 more)

### Community 53 - "VerifyPhoneOtpResponse"
Cohesion: 0.21
Nodes (8): OtpVerificationFailureReason, InvalidOtp, None, TooManyAttempts, VerifyPhoneOtpRequest, VerifyPhoneOtpResponse, VerifyPhoneOtpResponseExtensions, VerifyPhoneOtpRequestHandler

### Community 54 - "KeyedResiliencePipelines"
Cohesion: 0.22
Nodes (5): RedisFixedWindowRateLimiter, FixedWindowLease, IsAcquired, MetadataNames, IdleDuration

### Community 55 - "EmailOptions"
Cohesion: 0.09
Nodes (23): EmailOptions, ApiKey, AttemptTimeoutSeconds, BaseUrl, MaxPerAddressPerDay, MaxPerDay, Provider, SenderEmail (+15 more)

### Community 56 - "GetActiveSessionIdsRequest"
Cohesion: 0.38
Nodes (4): GetActiveSessionIdsRequest, GetActiveSessionIdsResponse, UserSessionIds, GetActiveSessionIdsRequestHandler

### Community 59 - "AuthorizationMatrixGenerator.Generate"
Cohesion: 0.18
Nodes (9): AuthorizationMatrix, HeldBy, MatrixSources, PermissionEntry, RoleEntry, RouteRef, ScopeEntry, AuthorizationMatrixGenerator (+1 more)

### Community 60 - "ApiKeyResponse"
Cohesion: 0.18
Nodes (11): ApiKeyResponse, ActsForUserId, CreatedAt, CreatedBy, ExpiresAt, Id, LastUsedAt, Mode (+3 more)

### Community 61 - "JsonApiWarehouseGateway"
Cohesion: 0.12
Nodes (11): Connect a store to a warehouse system, Queued work: accept, queue, poll, Your first requests, FormApiWarehouseGateway, HoldResult, JsonApiWarehouseGateway, ErrorResponseBody, PushStockItem (+3 more)

### Community 62 - "ProductImportJobRunner"
Cohesion: 0.17
Nodes (4): ProductImportRequestedIntegrationEvent, ProductImportJobId, ProductImportJobRunner, Slice

### Community 63 - "StoreId"
Cohesion: 0.04
Nodes (35): Inventory.Application.StockReservations.DomainEventHandlers.v1, DomainEventHandlerBase, IEventHandler, IEventHandlerWrapper, StoreAccessChangedIntegrationEvent, V1StockLowThresholdCrossedDomainEventHandlers, StockLowThresholdCrossedIntegrationEventPublishingHandler, StockLowThresholdRecoveredIntegrationEventPublishingHandler (+27 more)

### Community 64 - "Setup.AddModuleDbContext"
Cohesion: 0.10
Nodes (13): IDatabaseSeeder, Priority, IInboxCleanupTarget, ModuleName, ApplyAuditingInterceptor, ApplySearchLanguageInterceptor, Setup, InboxStore (+5 more)

### Community 65 - "ValidationContextExtensions.IsProduction"
Cohesion: 0.05
Nodes (32): CachingEntryDefaults, Duration, FactoryHardTimeout, FactorySoftTimeout, FailSafeMaxDuration, FailSafeThrottleDuration, CachingOptionsValidator, Redis (+24 more)

### Community 66 - "BehaviorTracer.Analysis"
Cohesion: 0.08
Nodes (14): BehaviorTracer.Analysis, BehaviorTracer, BehaviorTracer.Model, ReferenceGenerators.Settings, ProjectCompilation, Options, LoadedProgram, WorkspaceLoader (+6 more)

### Community 67 - "Observed"
Cohesion: 0.15
Nodes (10): EffectAudit, Observed, Calls, DomainEvents, ErrorKeys, IntegrationEvents, Rows, ObservedRow (+2 more)

### Community 68 - "Persistence conventions"
Cohesion: 0.09
Nodes (10): ValueObject, V1ProductPackageDimensionsChangedDomainEvent, DimensionsSnapshot, V1ProductPackageDimensionsChangedDomainEventExtensions, PackageDimensions, HeightCm, LengthCm, VolumeCm3 (+2 more)

### Community 69 - "SecretProtector"
Cohesion: 0.16
Nodes (3): SecretProtector, Endpoint, Endpoint

### Community 70 - "EntryPoints.Of"
Cohesion: 0.14
Nodes (8): EntryPoints, EntryPointSet, NamedEntryPoint, RouteEntryPoint, Card, CardRoute, CardsFile, Document

### Community 71 - "ProductImportJob"
Cohesion: 0.10
Nodes (19): ProductImportJob, ClientRequestId, FileName, LastProcessedRow, ObjectKey, ProductsCreated, ProductsUpdated, ProductTemplateId (+11 more)

### Community 72 - "INamedTypeSymbol"
Cohesion: 0.05
Nodes (28): CandidateKind, GatewayLikeInterface, MakerOfMarkedObjects, WayOutTypeUser, OutboundCandidate, Why, OutboundCandidates, OutboundScan (+20 more)

### Community 73 - "Request"
Cohesion: 0.19
Nodes (11): Products.Endpoints.Products.v1.My.SetAttributes, Request, AttributeItem, Name, Value, Body, Id, RequestBody (+3 more)

### Community 75 - "Result"
Cohesion: 0.17
Nodes (4): Result, Error, IsFailure, Value

### Community 76 - "Response"
Cohesion: 0.18
Nodes (10): PackageDimensionsResponse, Response, Attributes, AvailableQuantity, Description, Name, PackageDimensions, Price (+2 more)

### Community 77 - "IEnumerable"
Cohesion: 0.08
Nodes (13): Cascade, Database, None, Tracker, Dependent, Cascades, Holder, PersistenceModel (+5 more)

### Community 78 - "KeycloakOptions"
Cohesion: 0.09
Nodes (22): KeycloakOptions, ApiKeyFailedAttemptsPerMinute, ApiKeyPrefix, ApiKeyTokenCacheSeconds, AttemptTimeoutSeconds, Authority, BaseUrl, DecisionCacheMaxDurationSeconds (+14 more)

### Community 80 - "IPrivateObjectStore"
Cohesion: 0.12
Nodes (12): JobHousekeepingJob, JobHousekeepingOptions, PageSize, RetentionHours, StaleAfterMinutes, JobHousekeepingOptionsValidator, StockBulkAdjustJobHousekeeping, ProductExportJobHousekeeping (+4 more)

### Community 81 - "Request"
Cohesion: 0.17
Nodes (11): Request, Email, EmailVerificationToken, FirstName, LastName, Password, PhoneNumber, StoreAddress (+3 more)

### Community 82 - "DefaultIdType"
Cohesion: 0.04
Nodes (51): IntegrationEventHandlerBase, MaxEventAge, CachingOptions, AllowInMemoryOnlyInProduction, EntryDefaults, IdempotencyKeyDuration, IdempotencyL1Duration, MemoryCacheSizeLimit (+43 more)

### Community 83 - "PaginationRequest"
Cohesion: 0.03
Nodes (80): Products.Endpoints.Products.v1.ListImports, Products.Endpoints.Stores.v1.My.AuditLog, Inventory.Endpoints.StockLevels.v1.ListBulkAdjustments, PaginationRequest, After, IncludeTotal, PageNumber, PageSize (+72 more)

### Community 84 - "EntityTypeBuilder"
Cohesion: 0.06
Nodes (23): ProcessedMessage, ConsumerName, MessageId, ProcessedOn, AuditableEntityConfiguration, JobRowConfiguration, TrigramIndexExtensions, ProcessedMessageConfiguration (+15 more)

### Community 85 - "PolicyEvaluation"
Cohesion: 0.27
Nodes (5): Holders, PolicyEvaluation, Problems, Roles, RealmPolicy

### Community 86 - "ILogger"
Cohesion: 0.04
Nodes (12): AuditLogRetentionJobRegistrar, AuditLogRetentionService, LoginCompletion, NoCaptchaService, KeycloakTokenClient, RegistrationCompletion, StockBulkAdjustJobRunner, ProductSummariesReconciliationJobRegistrar (+4 more)

### Community 87 - "ReferenceRun.ExecuteAsync"
Cohesion: 0.05
Nodes (23): ReferenceGenerators, ReferenceGenerators.Glossary, ReferenceGenerators.Reflection, ReferenceGenerators.Catalog, BusinessGlossary, GlossaryEntry, BusinessGlossaryGenerator, Name (+15 more)

### Community 89 - "AlertRecipientsReconciliationJob"
Cohesion: 0.30
Nodes (5): GetUsersInRolePageRequest, GetUsersInRolePageResponse, RoleUserSummary, AlertRecipientsCursor, AlertRecipientsReconciliationJob

### Community 90 - "Dictionary"
Cohesion: 0.08
Nodes (20): SmsTemplatesOptions, CriticalAlert, Otp, ProtocolMapperRepresentation, Config, Id, Name, Protocol (+12 more)

### Community 91 - "FixedWindow"
Cohesion: 0.27
Nodes (7): CustomRateLimitingOptionsValidator, FixedWindow, FailOpen, Limit, PeriodInMs, QueueLimit, FixedWindowValidator

### Community 92 - "Products/v1/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 93 - "Setup.AddCustomSwagger"
Cohesion: 0.26
Nodes (4): FlagsEnumSchemaFilter, NullableReferenceSchemaFilter, ProblemDetailsSchemaFilter, StronglyTypedIdSchemaFilter

### Community 94 - "Product"
Cohesion: 0.04
Nodes (41): V1ProductImagesRemovedWithProductDomainEventHandlers, ProductImageObjectsOrphanedIntegrationEventPublishingHandler, V1ProductAttributesReplacedDomainEvent, AttributeSnapshot, V1ProductAttributesReplacedDomainEventExtensions, V1ProductDescriptionUpdatedDomainEvent, V1ProductNameUpdatedDomainEvent, Product (+33 more)

### Community 95 - "Setup.AddAuthInfrastructure"
Cohesion: 0.16
Nodes (3): JwtBearerConfigureOptions, KeycloakPermissionPolicyProvider, Setup

### Community 96 - "Response"
Cohesion: 0.09
Nodes (18): BulkImportOptions, MaxFileBytes, MaxRows, SaveChunkSize, Response, FailureKey, FileName, FinishedOn (+10 more)

### Community 97 - "PolicyEvaluation.PolicyEvaluation"
Cohesion: 0.17
Nodes (10): AggregatePolicyKind, Type, ClientPolicyKind, Type, IPolicyKind, Type, RolePolicyKind, RoleEntryJson (+2 more)

### Community 98 - "StoreAccessReconciliationJob"
Cohesion: 0.26
Nodes (6): GetStoresPageRequest, GetStoresPageResponse, StorePageItem, StoreAccessReconciliationCursor, StoreAccessReconciliationJob, GetStoresPageRequestHandler

### Community 99 - "ProductId"
Cohesion: 0.05
Nodes (25): GetProductRequest, GetProductResponse, V1ProductCreatedDomainEventHandlers, ProductChangedIntegrationEventPublishingHandler, ProductCreatedIntegrationEventPublishingHandler, V1ProductCreatedDomainEvent, V1ProductImageAddedDomainEvent, V1ProductImageRemovedDomainEvent (+17 more)

### Community 100 - "Response"
Cohesion: 0.05
Nodes (39): IAM.Endpoints.Users.VersionNeutral.Search, IAM.Endpoints.Users.VersionNeutral.Get, DayBoundsUtc, TimeProviderExtensions, Response, BirthDate, CreatedOn, Email (+31 more)

### Community 101 - "JobRow"
Cohesion: 0.10
Nodes (12): JobRow, FailureKey, FinishedOn, Progress, QueuedOn, RequestedBy, StartedOn, Status (+4 more)

### Community 102 - "ActivitySource"
Cohesion: 0.16
Nodes (7): RequireFeatureFilter, RouteHandlerBuilderExtensions, BackgroundJobsTelemetry, IamTelemetry, InventoryTelemetry, OutboxTelemetry, ProductsTelemetry

### Community 104 - "Endpoint.EndpointsByScope"
Cohesion: 0.18
Nodes (11): IAM.Endpoints.ApiKeys.v1.ListScopes, Response, Description, Endpoints, Mode, Name, Resource, ScopeEndpoint (+3 more)

### Community 105 - "FullTextSearchOptions"
Cohesion: 0.05
Nodes (38): Project Instructions (CLAUDE.md), 1. Per-row authored language, not a fixed column language, 2. Two-layer vector: a universal layer plus a per-language prose layer, 3. Generated column with an `IMMUTABLE` wrapper function (not a trigger), 4. Accent folding via custom `*_unaccent` configs, 5. Language resolved from request culture, never from a query parameter, and stamped by an interceptor, 6. No language filter on read, 7. Cross-module search returns a bounded list of ids (+30 more)

### Community 106 - "system_text"
Cohesion: 0.05
Nodes (7): Products.Infrastructure.Spreadsheets, Host, Products.Infrastructure.Caching, Host.Middlewares, Host.Infrastructure, SecretGenerator, Program

### Community 107 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegister, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 108 - "SendPhoneOtp.cs"
Cohesion: 0.28
Nodes (6): OtpDispatchErrors, SendPhoneOtpResponse, SmsOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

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
Cohesion: 0.12
Nodes (9): OpenApiOptions, ContactEmail, ContactName, Description, EnableSwagger, LicenseName, LicenseUrl, Title (+1 more)

### Community 114 - "IlScanner"
Cohesion: 0.16
Nodes (3): ScannedMethod, IlFacts, IlScanner

### Community 115 - "GrantedPermissionReader"
Cohesion: 0.04
Nodes (31): CacheKeys, For, IKeycloakPermissionClient, IServiceAccountTokenProvider, GrantedPermission, GrantedPermissionReader, GrantedPermissionSet, AccessTokenReader (+23 more)

### Community 116 - "Response"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.My.AddProduct, Response, Id

### Community 117 - "HttpContextTargetingContextAccessor"
Cohesion: 0.10
Nodes (10): ApiKeyClients, CurrentUser, BackgroundUserIdAsString, IdAsString, IsAuthenticated, Principal, Roles, SessionId (+2 more)

### Community 118 - "PaginationCursor"
Cohesion: 0.36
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
Cohesion: 0.24
Nodes (3): KeycloakPermission, KeycloakPermissionRequirement, Permission

### Community 125 - "Stores/v1/Update/Request.cs"
Cohesion: 0.19
Nodes (10): Products.Endpoints.Stores.v1.Update, Request, Body, Id, RequestBody, Address, Description, Name (+2 more)

### Community 126 - "OptionsSource"
Cohesion: 0.05
Nodes (21): ConfigurationFiles, KeyNode, Children, OptionsSource, SettingMember, TypeText, SecretMarks, RuleEntry (+13 more)

### Community 127 - "ApiKeyTokenExchanger"
Cohesion: 0.12
Nodes (4): ApiKeyTokenExchanger, IPushGateway, DummyPushGateway, FirebasePushGateway

### Community 128 - "ProductSummariesReconciliationJob"
Cohesion: 0.28
Nodes (6): GetProductsPageRequest, GetProductsPageResponse, ProductPageItem, ProductSummariesReconciliationCursor, ProductSummariesReconciliationJob, GetProductsPageRequestHandler

### Community 129 - "ReferenceGenerators.Authorization"
Cohesion: 0.36
Nodes (3): ApiOperation, Route, ApiOperations

### Community 130 - "docker-compose.yml (Base Stack)"
Cohesion: 0.25
Nodes (10): Observability (OpenTelemetry), Aspire Dashboard Service (mm.aspire-dashboard), Host Service (mm.host), external, name, networks, local_shared_network, Postgres Service (mm.postgres) (+2 more)

### Community 131 - "IServiceCollection"
Cohesion: 0.05
Nodes (23): Setup, Setup, Setup, Setup, Setup, Setup, Setup, Setup (+15 more)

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
Cohesion: 0.22
Nodes (7): RealmAuthorization, DecisionStrategy, Policies, Resources, Roles, RealmResource, RealmRole

### Community 137 - "HttpContext"
Cohesion: 0.17
Nodes (6): RequestBodyLimitMetadata, MaxBodyBytes, RequestBodyLimitMiddleware, HttpContextExtensions, RateLimitPartitions, SecurityHeadersMiddleware

### Community 138 - "services"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, services, mm.aspire-dashboard

### Community 139 - "mm.postgres"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.postgres

### Community 141 - "Type"
Cohesion: 0.09
Nodes (19): InterModuleRequestHandlerDefinition, RequestType, CatalogDomainEvent, CatalogIntegrationEvent, CatalogJob, CatalogModule, CatalogRequest, ModuleCatalog (+11 more)

### Community 142 - "mm.rabbitmq"
Cohesion: 0.25
Nodes (8): container_name, environment, image, networks, ports, restart, volumes, mm.rabbitmq

### Community 144 - "ProvisionUserRequestHandler"
Cohesion: 0.19
Nodes (9): ProvisionUserFailureReason, EmailAlreadyRegistered, IdentityProviderUnavailable, None, PhoneNumberAlreadyRegistered, Rejected, ProvisionUserRequest, ProvisionUserResponse (+1 more)

### Community 145 - "ProductsOptions"
Cohesion: 0.14
Nodes (14): ProductsOptions, ExportJobConcurrentMessageLimit, ExportMaxRows, ExportPageSize, ImageMaxFileBytes, ImportBatchesPerMessage, ImportJobConcurrentMessageLimit, ImportMaxStoredRowErrors (+6 more)

### Community 146 - "Response"
Cohesion: 0.14
Nodes (14): Response, FailureKey, FileName, FinishedOn, JobId, ProcessedRows, ProductsCreated, ProductsUpdated (+6 more)

### Community 147 - "IModule"
Cohesion: 0.06
Nodes (28): LogRedaction, None, QueryString, RequestBody, ResponseBody, Setup, IModule, ActivitySourceNames (+20 more)

### Community 148 - "InterModuleRequestOptions"
Cohesion: 0.20
Nodes (7): InterModuleRequestOptions, DependencyUnavailableRetryAfterSeconds, HandlerConcurrentMessageLimit, HandlerPrefetchCount, Timeouts, TimeoutSeconds, MassTransitInterModuleRequestClient

### Community 149 - "JsonSerializerOptions"
Cohesion: 0.12
Nodes (9): StrictDateTimeOffsetJsonConverter, StronglyTypedIdListReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdReadOnlyJsonConverter, StronglyTypedIdWriteOnlyJsonConverter, UnknownDomainEvent, IStronglyTypedId, Value (+1 more)

### Community 150 - "WarehouseConnectionResponse"
Cohesion: 0.29
Nodes (6): Endpoint, WarehouseConnectionResponse, BaseUrl, Provider, Status, StoreId

### Community 151 - "IOtpService.VerifyThenRemoveAsync"
Cohesion: 0.24
Nodes (5): OtpCacheEntry, OtpVerificationOutcome, InvalidOtp, Success, TooManyAttempts

### Community 152 - "Request"
Cohesion: 0.10
Nodes (15): Request, ClientRequestId, File, Reason, RequestValidator, Request, File, Id (+7 more)

### Community 153 - "NetGsmSmsGateway"
Cohesion: 0.10
Nodes (18): SmsCategory, CommercialIndividual, CommercialMerchant, Transactional, NetGsmSmsGateway, SendMessageBody, Msg, No (+10 more)

### Community 155 - "Request"
Cohesion: 0.21
Nodes (9): Inventory.Endpoints.StockLevels.v1.Receive, Request, Body, Id, RequestBody, Quantity, Reason, RequestBodyValidator (+1 more)

### Community 156 - "ReplaceCredentials/Request.cs"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.WarehouseConnections.v1.ReplaceCredentials, Request, Body, Id, RequestBody, ApiCredential, RequestBodyValidator, RequestValidator

### Community 157 - "ApiKeyTokenExchanger"
Cohesion: 0.15
Nodes (9): ApiKeyFormat, ApiKeyTokenCache, CachedApiKeyToken, ApiKeyExchange, ApiKeyExchangeStatus, Exchanged, Rejected, Throttled (+1 more)

### Community 158 - "Stores/v1/My/Update/Request.cs"
Cohesion: 0.33
Nodes (5): Request, Address, Description, Name, RequestValidator

### Community 159 - "GetDeviceSessionsRequestHandler.HandleAsync"
Cohesion: 0.38
Nodes (4): DeviceSession, GetDeviceSessionsRequest, GetDeviceSessionsResponse, GetDeviceSessionsRequestHandler

### Community 160 - "Request"
Cohesion: 0.20
Nodes (9): Request, ClientId, DeviceId, DeviceName, Email, EmailVerificationToken, Password, PushToken (+1 more)

### Community 161 - "GetUsersInRolePageRequestHandler"
Cohesion: 0.40
Nodes (3): GetUsersInRolePageRequestHandler, RoleMember, RoleMembersSnapshot

### Community 162 - "StockReservationId"
Cohesion: 0.05
Nodes (25): StronglyTypedIdHelper, V1StockReservationReservedDomainEvent, StockReservationId, V1WarehouseConnectionCreatedDomainEvent, ProviderSnapshot, Dummy, FormApi, JsonApi (+17 more)

### Community 163 - "IDecisionStrategy"
Cohesion: 0.29
Nodes (6): AffirmativeStrategy, Name, IDecisionStrategy, Name, UnanimousStrategy, Name

### Community 164 - "Request"
Cohesion: 0.22
Nodes (8): Request, DeliveryId, OccurredOn, ProviderReference, ReservationId, Status, StatusWord, RequestValidator

### Community 165 - "CustomValidator"
Cohesion: 0.02
Nodes (66): AlertRecipientsOptionsValidator, BackgroundJobsOptionsValidator, BulkImportOptionsValidator, FullTextSearchOptionsValidator, InterModuleRequestOptionsValidator, ModulesOptions, EnabledModules, ModulesOptionsValidator (+58 more)

### Community 166 - "StockReservation"
Cohesion: 0.03
Nodes (58): V1StockReservationCommitConflictDetectedDomainEvent, V1StockReservationCommittedDomainEvent, V1StockReservationExpiredDomainEvent, V1StockReservationProviderStatusMirroredDomainEvent, ProviderStatusSnapshot, Active, Committed, Expired (+50 more)

### Community 167 - "IOtpService"
Cohesion: 0.28
Nodes (3): IOtpService, OtpServiceBase, RedisOtpService

### Community 171 - "InventoryDbContext"
Cohesion: 0.04
Nodes (52): ProjectionEntity, SourceVersion, AuditableEntity, AuditableEntity, Id, CreatedBy, CreatedOn, LastModifiedBy (+44 more)

### Community 172 - "Request"
Cohesion: 0.22
Nodes (8): Request, ClientId, DeviceId, DeviceName, Otp, PhoneNumber, PushToken, RequestValidator

### Community 173 - "SendRequestBody"
Cohesion: 0.15
Nodes (13): SendAttachment, Content, Name, SendContact, Email, Name, SendRequestBody, Attachments (+5 more)

### Community 174 - "ActorNames.ResolveAsync"
Cohesion: 0.32
Nodes (5): ActorNames, GetUsersRequest, GetUsersResponse, UserSummary, GetUsersRequestHandler

### Community 175 - "JobStatus"
Cohesion: 0.21
Nodes (8): JobStatus, Failed, Queued, Running, Succeeded, Endpoint, FileReference, FileRow

### Community 176 - "MigrationGuard.EnsureNoMigrationsPending"
Cohesion: 0.39
Nodes (3): AutoMigrateMarker, IAutoMigrateMarker, MigrationGuard

### Community 177 - "RequestBody"
Cohesion: 0.20
Nodes (10): RequestBody, FirstDeadline, IntervalDays, OccurrenceCount, ProductId, QuantityPerOccurrence, WarehouseAllocation, Quantity (+2 more)

### Community 179 - "GetSeedUserIdsRequest"
Cohesion: 0.43
Nodes (3): GetSeedUserIdsRequest, GetSeedUserIdsResponse, GetSeedUserIdsRequestHandler

### Community 180 - "WorkbookReader.ReadRows"
Cohesion: 0.14
Nodes (4): StringExtensions, CsvWriter, WorkbookReader, FormulaGuard

### Community 181 - "RabbitMqOptions"
Cohesion: 0.17
Nodes (12): RabbitMqOptions, DefaultConcurrentMessageLimit, DefaultPrefetchCount, Host, Password, Port, RetryIntervalDeltaMs, RetryLimit (+4 more)

### Community 182 - "OtpOptions"
Cohesion: 0.15
Nodes (11): OtpOptions, DummyCode, EmailQuotaWindowMinutes, ExpirationInMinutes, Length, MaxSendsPerEmailPerWindow, MaxSendsPerPhonePerWindow, PhoneQuotaWindowMinutes (+3 more)

### Community 183 - "DatabaseOptions.cs"
Cohesion: 0.50
Nodes (3): DatabaseOptions, ConnectionString, DatabaseOptionsValidator

### Community 184 - "Response"
Cohesion: 0.42
Nodes (3): GetStockLevelRequest, GetStockLevelResponse, GetStockLevelRequestHandler

### Community 185 - "RequestBody"
Cohesion: 0.29
Nodes (7): RequestBody, Description, Name, Price, ProductTemplateId, Quantity, Sku

### Community 186 - "Request"
Cohesion: 0.22
Nodes (8): Request, Description, Name, Price, ProductTemplateId, Quantity, Sku, RequestValidator

### Community 187 - "StockBulkAdjustJobId"
Cohesion: 0.08
Nodes (11): StockBulkAdjustRequestedIntegrationEvent, StockBulkAdjustJobId, StockBulkAdjustRowError, Request, Id, RowParser, StockBulkAdjustJobEnqueuer, BatchSummary (+3 more)

### Community 188 - "ICollection"
Cohesion: 0.33
Nodes (3): Inventory.Endpoints.StockReservations.v1.ReserveSeries, Response, Ids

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

### Community 193 - "RequestBody"
Cohesion: 0.07
Nodes (24): Inventory.Endpoints.StockReservations.v1.ResolveReadOnly, Inventory.Endpoints.StockLevels.v1.Adjust, Request, Body, Id, RequestBody, Quantity, Reason (+16 more)

### Community 194 - "EmailOtpDispatchOutcome"
Cohesion: 0.33
Nodes (5): EmailOtpDispatchErrors, EmailOtpDispatchOutcome, ProviderUnavailable, Sent, Throttled

### Community 195 - "Attribute"
Cohesion: 0.08
Nodes (22): PublicSettingAttribute, Reason, SecretSettingAttribute, BusinessTermAttribute, Name, PiiDataAttribute, SensitiveDataAttribute, OutboundAttribute (+14 more)

### Community 196 - "Setup.GuardOutboundAddresses"
Cohesion: 0.10
Nodes (14): AnyAddress, IOutboundAddressRule, PublicAddressesOnly, IHostAddressResolver, SystemHostAddressResolver, OutboundConnectGuard, Setup, WarehouseAddressRule (+6 more)

### Community 197 - "Response"
Cohesion: 0.40
Nodes (4): IAM.Endpoints.Otp.VersionNeutral.VerifyEmail, Response, EmailVerificationToken, IsRegistered

### Community 198 - "Response"
Cohesion: 0.20
Nodes (9): IAM.Endpoints.Tokens.VersionNeutral.Sessions.List, Response, ClientId, DeviceName, Id, IpAddress, IsCurrent, LastAccessAt (+1 more)

### Community 199 - "IServiceProvider"
Cohesion: 0.06
Nodes (10): ResultToResponseTransformer, RecurringJobDue, RecurringJobDueGauge, StockJobsHousekeepingRegistrar, StockReservationExpirySweepJobRegistrar, WarehouseSecretReprotectSweepJobRegistrar, WebhookDeliveryRetentionJobRegistrar, AlertRecipientsReconcileJobRegistrar (+2 more)

### Community 201 - "KeycloakScopes"
Cohesion: 0.15
Nodes (12): KeycloakScopes, ApiKeys, Devices, Hangfire, Products, ProductTemplates, Sessions, StockLevels (+4 more)

### Community 202 - "ReCaptchaService"
Cohesion: 0.17
Nodes (7): ReCaptchaService, ReCaptchaResponse, ChallengeTs, ErrorCodes, Hostname, Score, Success

### Community 205 - "ProductImportJobRunner.SaveBatchAsync"
Cohesion: 0.15
Nodes (14): ProductImportRowError, BatchSummary, RowOutcome, Created, Rejected, Unchanged, Updated, RowResult (+6 more)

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
Nodes (63): AuditableEntityResponse, CreatedBy, CreatedOn, Id, LastModifiedBy, LastModifiedOn, StoreStatus, Active (+55 more)

### Community 216 - "AuditLogOptions"
Cohesion: 0.29
Nodes (6): AuditLogOptions, PerSchemaRetentionDays, PurgeBatchSize, RetentionCron, RetentionDays, AuditLogOptionsValidator

### Community 217 - "Unreachable"
Cohesion: 0.25
Nodes (4): Unreachable, Count, Entry, Listed

### Community 218 - "Request"
Cohesion: 0.04
Nodes (46): IAM.Endpoints.ApiKeys.v1.List, Inventory.Endpoints.WarehouseConnections.v1.My.Search, RegistrationOptions, MinimumAgeYears, RegistrationOptionsValidator, Request, RequestValidator, CommonValidations (+38 more)

### Community 221 - "Response"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.Create, Response, Id

### Community 222 - "ProductTemplateId"
Cohesion: 0.15
Nodes (9): ProductTemplate, Brand, Color, IsActive, Model, Products, ProductTemplateId, ProductTemplateConfiguration (+1 more)

### Community 223 - "Response"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.My.Create, Response, Id

### Community 224 - "InventoryOptions"
Cohesion: 0.04
Nodes (42): IIntegrationEventOutbox, InventoryOptions, AllowPrivateWarehouseAddresses, BulkAdjustBatchesPerMessage, BulkAdjustJobConcurrentMessageLimit, BulkAdjustMaxStoredRowErrors, BusinessTimeZoneId, DailyTotalsMaxRangeDays (+34 more)

### Community 225 - "system_diagnostics"
Cohesion: 0.08
Nodes (7): BackgroundJobs.Telemetry, Products.Endpoints.Products.v1.Import, BackgroundJobs, Inventory.Endpoints.StockLevels.v1.BulkAdjust, Products.Endpoints.Products.v1.Export, LoginMethods, SessionRevokedReasons

### Community 226 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockLevels.v1.ChangeLowStockThreshold, Request, Body, Id, RequestBody, Threshold, RequestBodyValidator, RequestValidator

### Community 227 - "Response"
Cohesion: 0.50
Nodes (3): Products.Endpoints.ProductTemplates.v1.Create, Response, Id

### Community 228 - "SendForEmail/Request.cs"
Cohesion: 0.40
Nodes (4): Request, CaptchaToken, Email, RequestValidator

### Community 229 - "SendEmailOtpRequestHandler.HandleAsync"
Cohesion: 0.39
Nodes (3): SendEmailOtpRequest, SendEmailOtpResponse, SendEmailOtpRequestHandler

### Community 230 - "Uri"
Cohesion: 0.15
Nodes (4): Products.Endpoints.Products.v1.AddImage, Response, Id, Url

### Community 231 - "Response"
Cohesion: 0.50
Nodes (3): Products.Endpoints.Stores.v1.AddProduct, Response, Id

### Community 232 - "ApiKeySecretResponse"
Cohesion: 0.50
Nodes (3): ApiKeySecretResponse, Id, Key

### Community 233 - "EmailMessage"
Cohesion: 0.24
Nodes (4): EmailAttachment, EmailMessage, Attachments, SenderName

### Community 234 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 235 - "Response"
Cohesion: 0.20
Nodes (9): PackageDimensionsResponse, Response, Attributes, Description, Name, PackageDimensions, Price, Quantity (+1 more)

### Community 236 - "Request"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.SetPackageDimensions, Request, Body, Id, RequestBody, HeightCm, LengthCm, WeightKg (+3 more)

### Community 237 - "Response"
Cohesion: 0.20
Nodes (10): Response, FailureKey, FileName, FinishedOn, JobId, ProductsWritten, QueuedOn, StartedOn (+2 more)

### Community 238 - "Error"
Cohesion: 0.08
Nodes (23): Error, Key, ParameterName, StatusCode, SubErrors, Value, CaptchaErrors, ApiKeyErrors (+15 more)

### Community 239 - "Request"
Cohesion: 0.40
Nodes (4): Request, Email, Otp, RequestValidator

### Community 240 - "Response"
Cohesion: 0.20
Nodes (10): Response, HasPendingReleaseAttempt, Id, IsReadOnly, ProductId, ProviderReference, ProviderStatus, Quantity (+2 more)

### Community 241 - "RouteParameters"
Cohesion: 0.50
Nodes (3): RouteParameters, ConnectionId, RouteParametersValidator

### Community 242 - "Request"
Cohesion: 0.50
Nodes (3): Request, PushToken, RequestValidator

### Community 243 - "Response"
Cohesion: 0.33
Nodes (5): Inventory.Endpoints.StockLevels.v1.DailyTotals, Response, CommittedReservations, CommittedUnits, Day

### Community 244 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 247 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 248 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 250 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 252 - "Request"
Cohesion: 0.29
Nodes (6): Request, ActsForUserId, ExpiresAt, Name, Scopes, RequestValidator

### Community 260 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 261 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 262 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 263 - "Response"
Cohesion: 0.29
Nodes (6): IAM.Endpoints.Tokens.VersionNeutral.Refresh, Response, AccessToken, AccessTokenExpiresAt, RefreshToken, RefreshTokenExpiresAt

### Community 264 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 266 - "Products/v1/My/Update/Request.cs"
Cohesion: 0.18
Nodes (11): Products.Endpoints.Products.v1.My.Update, Request, Body, Id, RequestBody, Description, Name, Price (+3 more)

### Community 269 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 272 - "IReadOnlyCollection"
Cohesion: 0.10
Nodes (9): IWarehouseGateway, WarehouseStockQuantity, DummyWarehouseGateway, WarehouseGatewayFactory, StockPushLease, PushedMark, StockPushRunner, DirtyStock (+1 more)

### Community 273 - "RequestBody"
Cohesion: 0.24
Nodes (8): Request, Body, RequestBody, ProductId, Quantity, ReservationDeadline, RequestBodyValidator, RequestValidator

### Community 274 - "ReverseProxyOptions"
Cohesion: 0.29
Nodes (5): ReverseProxyOptions, ForwardLimit, IsEnabled, TrustedNetworks, ReverseProxyOptionsValidator

### Community 275 - "ReleaseReconcileOutcome"
Cohesion: 0.25
Nodes (7): Inventory.Endpoints.StockReservations.v1.ReconcileRelease, Response, Outcome, ReleaseReconcileOutcome, AlreadyReleased, NotReleased, Released

### Community 276 - "ApplicationUserId"
Cohesion: 0.03
Nodes (69): ApplicationUserId, IsEmpty, Value, Id, ApiKeyScope, CreatedKeycloakApiKey, IKeycloakApiKeyStore, KeycloakApiKey (+61 more)

### Community 278 - "ProjectionReconciliationOptions"
Cohesion: 0.67
Nodes (3): ProjectionReconciliationOptions, MaxPages, PageSize

### Community 279 - "Request"
Cohesion: 0.24
Nodes (8): Inventory.Endpoints.StockReservations.v1.Commit, Request, Body, Id, RequestBody, ProviderReference, RequestBodyValidator, RequestValidator

### Community 280 - "ProductExportJobRunner"
Cohesion: 0.14
Nodes (8): IBackgroundUserContext, UserId, BackgroundUserContext, UserId, ProductExportRequestedIntegrationEvent, ProductExportJobId, ProductExportJobRunner, RunProductExportJobHandler

### Community 281 - "Setup.MapStockReservationsEndpoints"
Cohesion: 0.15
Nodes (7): Inventory.Endpoints.StockReservations.v1.Reserve, Setup, Endpoint, Endpoint, Response, Id, Endpoint

### Community 283 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 284 - "AlertContact"
Cohesion: 0.32
Nodes (3): AlertContact, Email, PhoneNumber

### Community 289 - "system_text_regularexpressions"
Cohesion: 0.13
Nodes (4): SecretSettingNames, AlertTemplate, SecretNames, EntryNames

### Community 290 - "microsoft_extensions_dependencyinjection"
Cohesion: 0.03
Nodes (39): Common.Infrastructure.Modules, Common.Infrastructure.Persistence, Products.Infrastructure.Persistence, Products.Infrastructure.Persistence.Seeding, Notifications.Infrastructure.Devices, Inventory.Endpoints, Common.Endpoints.Versioning, Common.Application.Persistence (+31 more)

### Community 294 - "Request"
Cohesion: 0.29
Nodes (6): Request, Address, Description, Name, OwnerId, RequestValidator

### Community 296 - "DevicesOptions"
Cohesion: 0.33
Nodes (5): DevicesOptions, AllowedClientIds, ReconcileBatchSize, ReconcileCron, DevicesOptionsValidator

### Community 299 - "Request"
Cohesion: 0.22
Nodes (8): Request, Body, Id, RequestBody, ExpiresAt, Name, Scopes, RequestValidator

### Community 302 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 306 - "HealthCheckOptions"
Cohesion: 0.33
Nodes (5): HealthCheckOptions, EnableHealthChecks, ReadinessTimeoutInSeconds, StartupTimeoutInSeconds, HealthCheckOptionsValidator

### Community 316 - "Common.Application.Options"
Cohesion: 0.05
Nodes (36): Notifications.Application.Otp, Notifications.Application.Sms, Common.Application.Persistence.Inbox, Notifications.Application.Push, Notifications.Infrastructure.Email, Products.Infrastructure.Imports, Inventory.Application.Persistence, Inventory.Application.ProductSummaries (+28 more)

### Community 323 - "fluentvalidation"
Cohesion: 0.05
Nodes (37): Products.Endpoints.Stores.v1.AuditLog, Products.Endpoints.Stores.v1.My.Update, Products.Endpoints.Products.v1.GetImport, Products.Endpoints.Stores.v1.Suspend, Inventory.Endpoints.StockLevels.v1.GetBulkAdjustment, Inventory.Endpoints.StockReservations.v1.My.Search, IAM.Domain.Users, IAM.Endpoints.Otp.VersionNeutral.SendForLogin (+29 more)

### Community 327 - "Common.Infrastructure.Extensions"
Cohesion: 0.09
Nodes (12): Common.Infrastructure.RateLimiting, Products.Infrastructure.RateLimiting, Common.Application.EndpointFilters, Common.Infrastructure.Extensions, IAM.Infrastructure.RateLimiting, Inventory.Infrastructure.RateLimiting, ProblemResponse, StringLocalizerExtensions (+4 more)

### Community 328 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 339 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 340 - "Request"
Cohesion: 0.50
Nodes (3): Request, Id, RequestValidator

### Community 341 - "StockBulkAdjustJobRunner.Apply"
Cohesion: 0.24
Nodes (6): AdjustmentRow, RowOutcome, Adjusted, Rejected, RowResult, Adjusted

## Knowledge Gaps
- **1421 isolated node(s):** `UserId`, `Id`, `IdAsString`, `Roles`, `SessionId` (+1416 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 2132 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **80 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Common.Application.Options` connect `Common.Application.Options` to `Setup.ForwardedHeaders.cs`, `Common.InterModuleRequests.Contracts`, `Common.Domain.ResultMonad`, `Common.Domain.Outbound`, `Common.Domain.StronglyTypedIds`, `ResiliencyOptions`, `microsoft_entityframeworkcore`, `InterModuleRequestHandler`, `IamModule.MapEndpoints`, `EmailOptions`, `ValidationContextExtensions.IsProduction`, `IPrivateObjectStore`, `FixedWindow`, `system_text`, `PushOptions`, `Host.Swagger`, `CustomValidator`, `DatabaseOptions.cs`, `Attribute`, `CorsOptions`, `AuditLogOptions`, `Request`, `ReverseProxyOptions`, `system_text_regularexpressions`, `microsoft_extensions_dependencyinjection`, `DevicesOptions`, `HealthCheckOptions`, `fluentvalidation`, `Common.Infrastructure.Extensions`?**
  _High betweenness centrality (0.045) - this node is a cross-community bridge._
- **What connects `UserId`, `Id`, `IdAsString` to the rest of the system?**
  _1421 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StockLevelId` be split into smaller, more focused modules?**
  _Cohesion score 0.045134575569358175 - nodes in this community are weakly interconnected._
- **Why does `Result` connect `Result` to `StockLevelId`, `NotificationPayload`, `WarehouseHttpGateway`, `CancellationToken`, `Task`, `DateTimeOffset`, `DomainEvent`, `IKeycloakAdminClient`, `Endpoint.SearchAsync`, `BrevoEmailGateway`, `VerifyPhoneOtpResponse`, `ProductImportJobRunner`, `StoreId`, `Persistence conventions`, `SecretProtector`, `Result`, `ILogger`, `Product`, `ProductId`, `SendPhoneOtp.cs`, `GrantedPermissionReader`, `Request`, `NetGsmSmsGateway`, `StockReservation`, `JobStatus`, `Response`, `StockBulkAdjustJobId`, `EmailOtpDispatchOutcome`, `ReCaptchaService`, `ProductImportJobRunner.SaveBatchAsync`, `ConstraintViolationExtensions.SaveChangesDetectingConflictAsync`, `ResultTelemetryExtensions`, `ProductTemplateId`, `EmailMessage`, `Error`, `ProvisionUserResponseExtensions.ToResult`, `IReadOnlyCollection`, `ApplicationUserId`, `IResult`, `Refusals.Note`?**
  _High betweenness centrality (0.036) - this node is a cross-community bridge._
- **Should `IReadOnlyList` be split into smaller, more focused modules?**
  _Cohesion score 0.07535460992907801 - nodes in this community are weakly interconnected._
- **Why does `ApplicationUserId` connect `ApplicationUserId` to `StockLevelId`, `NotificationPayload`, `CancellationToken`, `DomainEvent`, `DeviceRegistration`, `INotificationsDbContext`, `IKeycloakAdminClient`, `Result`, `InterModuleRequestHandler`, `GetActiveSessionIdsRequest`, `ApiKeyResponse`, `StoreId`, `ProductImportJob`, `DefaultIdType`, `PaginationRequest`, `EntityTypeBuilder`, `ILogger`, `AlertRecipientsReconciliationJob`, `Product`, `StoreAccessReconciliationJob`, `Response`, `JobRow`, `Response`, `GrantedPermissionReader`, `HttpContextTargetingContextAccessor`, `ProvisionUserRequestHandler`, `JsonSerializerOptions`, `GetDeviceSessionsRequestHandler.HandleAsync`, `GetUsersInRolePageRequestHandler`, `CustomValidator`, `InventoryDbContext`, `ActorNames.ResolveAsync`, `GetSeedUserIdsRequest`, `StockBulkAdjustJobId`, `AuditableEntityResponse`, `ProvisionUserResponseExtensions.ToResult`, `ProductExportJobRunner`, `GetUsersRequestHandler.FetchAndCacheAsync`, `Request`?**
  _High betweenness centrality (0.035) - this node is a cross-community bridge._
- **Should `OutboxMessage` be split into smaller, more focused modules?**
  _Cohesion score 0.050241545893719805 - nodes in this community are weakly interconnected._