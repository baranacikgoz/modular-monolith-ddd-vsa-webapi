namespace ReferenceGenerators.Catalog;

/// <summary>
///     What the catalog holds: the modules and what each takes part in. A fact that reflection cannot see is left out and
///     named in <see cref="Notes" />, so a reader never takes an empty list for "none".
/// </summary>
internal sealed record ModuleCatalog(
    int Version,
    IReadOnlyList<string> Notes,
    IReadOnlyList<CatalogModule> Modules,
    IReadOnlyList<CatalogDomainEvent> DomainEvents,
    IReadOnlyList<CatalogIntegrationEvent> IntegrationEvents,
    IReadOnlyList<CatalogRequest> InterModuleRequests,
    IReadOnlyList<CatalogJob> ScheduledJobs);

/// <param name="Kind"><c>core</c> loads in every process, <c>optional</c> only when <c>ModulesOptions.EnabledModules</c> names it.</param>
internal sealed record CatalogModule(string Name, int StartupPriority, string Kind, IReadOnlyList<string> Assemblies);

/// <summary>A type that takes part in something, and the module it lives in (null for the shared kernel).</summary>
internal sealed record Participant(string Type, string? Module);

/// <param name="Aggregate">The folder of the domain project the event lives in (<c>Stores</c> for <c>Products.Domain.Stores.DomainEvents.v1</c>).</param>
/// <param name="RaisedBy">The types that create the event, which are the ones that raise it.</param>
/// <param name="Handlers">The handlers that run inside the save of the aggregate that raised it.</param>
internal sealed record CatalogDomainEvent(
    string Symbol,
    string Name,
    string? Module,
    string? Aggregate,
    int? Version,
    string? BusinessTerm,
    IReadOnlyList<Participant> RaisedBy,
    IReadOnlyList<Participant> Handlers);

/// <param name="Producers">The types that create the event. The event is published through the outbox of the save that creates it.</param>
/// <param name="Consumers">The message consumers of the event.</param>
internal sealed record CatalogIntegrationEvent(
    string Symbol,
    string Name,
    string? BusinessTerm,
    bool Coalescable,
    IReadOnlyList<Participant> Producers,
    IReadOnlyList<Participant> Consumers);

/// <param name="Response">The type the handler answers with.</param>
/// <param name="Callers">The types that create the request, which are the ones that ask.</param>
internal sealed record CatalogRequest(
    string Symbol,
    string Name,
    string Response,
    string? BusinessTerm,
    IReadOnlyList<Participant> Handlers,
    IReadOnlyList<Participant> Callers);

/// <param name="RegisteredBy">The type whose code registers the recurring job.</param>
/// <param name="Job">The type the job runs.</param>
/// <param name="Method">The method of the job type the registration calls.</param>
/// <param name="JobId">The id of the registration: the first text of the registration that is written like an id. Null when none is, for an id built at run time.</param>
internal sealed record CatalogJob(string RegisteredBy, string? Module, string Job, string? Method, string? JobId);
