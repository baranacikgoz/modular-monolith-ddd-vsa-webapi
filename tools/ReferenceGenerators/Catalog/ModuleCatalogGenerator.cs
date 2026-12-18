using System.Reflection;
using System.Text.RegularExpressions;
using ReferenceGenerators.Reflection;

namespace ReferenceGenerators.Catalog;

/// <summary>
///     The modules of the host and what each takes part in, read from the compiled assemblies: the domain events with the
///     aggregates that raise them and the handlers inside the save, the integration events with who creates them and who
///     consumes them, the inter-module requests with who asks and who answers, and the recurring jobs a registration names.
///     Each carries the business term it is given in the code.
/// </summary>
internal sealed partial class ModuleCatalogGenerator(Lazy<HostModel> host) : IReferenceGenerator
{
    private static readonly string[] _notes =
    [
        "Producers, raisers and callers are the types that create the event or the request. Reflection sees the creation, not the publish call, and a type that is created by reflection or deserialized is not seen.",
        "A domain event handler runs in the save transaction of the module that raised the event. An integration event consumer runs on the bus, in its own transaction.",
        "A recurring job is listed when a method calls the recurring job registration. The cron expression is a setting read at run time and is not in the catalog (settings-reference names the options class).",
        "An empty list says that reflection found none, not that none exists."
    ];

    public string Name => "module-catalog";

    public GeneratedReference Generate()
    {
        var model = host.Value;
        var solution = model.Solution;
        var concrete = solution.Types.Where(TypeFacts.IsConcreteClass).ToList();

        var catalog = new ModuleCatalog(
            1,
            _notes,
            solution.Modules.Select(m => new CatalogModule(m.Name, m.StartupPriority, m.Core ? "core" : "optional", m.Assemblies)).ToList(),
            DomainEventsOf(model, concrete),
            IntegrationEventsOf(model, concrete),
            RequestsOf(model, concrete),
            JobsOf(model));

        var summary =
            $"{catalog.Modules.Count} modules, {catalog.DomainEvents.Count} domain events, {catalog.IntegrationEvents.Count} integration events ({catalog.IntegrationEvents.Count(e => e.Consumers.Count == 0)} with no consumer), {catalog.InterModuleRequests.Count} inter-module requests, {catalog.ScheduledJobs.Count} recurring jobs.";

        return new GeneratedReference(catalog, solution.Problems, summary);
    }

    private static List<CatalogDomainEvent> DomainEventsOf(HostModel model, List<Type> concrete)
    {
        var handlers = HandlersOf(model, concrete, PlatformTypes.DomainEventHandler);
        return model.DomainEvents
            .Select(type => new CatalogDomainEvent(
                TypeFacts.DisplayName(type),
                type.Name,
                model.Solution.ModuleOf(type),
                AggregateOf(type),
                VersionOf(type),
                TypeFacts.BusinessTerm(type),
                Participants(model, model.CreatedBy(type)),
                handlers.GetValueOrDefault(type) ?? []))
            .ToList();
    }

    private static List<CatalogIntegrationEvent> IntegrationEventsOf(HostModel model, List<Type> concrete)
    {
        var consumers = HandlersOf(model, concrete, PlatformTypes.MessageConsumer);
        return model.IntegrationEvents
            .Select(type => new CatalogIntegrationEvent(
                TypeFacts.DisplayName(type),
                type.Name,
                TypeFacts.BusinessTerm(type),
                TypeFacts.Implements(type, PlatformTypes.CoalescableIntegrationEvent),
                Participants(model, model.CreatedBy(type)),
                consumers.GetValueOrDefault(type) ?? []))
            .ToList();
    }

    private static List<CatalogRequest> RequestsOf(HostModel model, List<Type> concrete)
    {
        var handlers = concrete
            .SelectMany(handler => TypeFacts.ImplementedArguments(handler, PlatformTypes.InterModuleRequestHandler)
                .Select(arguments => (Request: arguments[0], Handler: handler)))
            .GroupBy(pair => pair.Request)
            .ToDictionary(group => group.Key, group => Participants(model, group.Select(pair => pair.Handler)));

        return model.Requests
            .Select(type => new CatalogRequest(
                TypeFacts.DisplayName(type),
                type.Name,
                TypeFacts.ImplementedArguments(type, PlatformTypes.InterModuleRequest).First()[0].Name,
                TypeFacts.BusinessTerm(type),
                handlers.GetValueOrDefault(type) ?? [],
                Participants(model, model.CreatedBy(type))))
            .ToList();
    }

    // Handlers of a message type, by the message type: IEventHandler<T> for a domain event, IConsumer<T> for a message on the bus.
    private static Dictionary<Type, List<Participant>> HandlersOf(HostModel model, List<Type> concrete, string openInterface)
    {
        return concrete
            .SelectMany(handler => TypeFacts.ImplementedArguments(handler, openInterface).Select(arguments => (Message: arguments[0], Handler: handler)))
            .GroupBy(pair => pair.Message)
            .ToDictionary(group => group.Key, group => Participants(model, group.Select(pair => pair.Handler)));
    }

    private static List<CatalogJob> JobsOf(HostModel model)
    {
        var jobs = new List<CatalogJob>();
        foreach (var method in model.Methods)
        {
            // The arguments of a registration are loaded after the registration before it and before its own call.
            var windowStart = 0;
            for (var index = 0; index < method.Facts.Calls.Count; index++)
            {
                if (!IsRecurringRegistration(method.Facts.Calls[index]))
                {
                    continue;
                }

                var (jobType, jobMethod) = JobTarget(model, method.Facts.Calls[index], method.Facts.TokensBetween(windowStart, index));
                var jobId = JobIdOf(method.Facts.StringsBetween(windowStart, index));
                windowStart = index + 1;

                // A wrapper that passes the job type on (the recurring jobs service of the platform) registers nothing of its own.
                if (jobType is null or { IsGenericParameter: true })
                {
                    continue;
                }

                var registeredBy = TypeFacts.Root(method.Owner);
                jobs.Add(new CatalogJob(
                    TypeFacts.DisplayName(registeredBy),
                    model.Solution.ModuleOf(registeredBy),
                    TypeFacts.DisplayName(jobType),
                    jobMethod,
                    jobId));
            }
        }

        return jobs
            .DistinctBy(job => (job.RegisteredBy, job.Job, job.Method, job.JobId))
            .OrderBy(job => job.Module, StringComparer.Ordinal)
            .ThenBy(job => job.RegisteredBy, StringComparer.Ordinal)
            .ThenBy(job => job.JobId, StringComparer.Ordinal)
            .ToList();
    }

    private static bool IsRecurringRegistration(MethodBase call)
    {
        return call.Name == PlatformTypes.RecurringRegistrationMethod
               && call.DeclaringType is { } declaring
               && PlatformTypes.RecurringRegistrars.Contains(TypeFacts.FullNameOf(declaring));
    }

    // AddOrUpdate<Job>(...) names its job in the type argument. A registration with no type argument names it in the
    // method the expression tree takes the token of.
    private static (Type? Type, string? Method) JobTarget(HostModel model, MethodBase call, IEnumerable<MethodBase> tokens)
    {
        var jobType = call.IsGenericMethod ? call.GetGenericArguments().FirstOrDefault() : null;
        var token = tokens
            .Where(t => !t.IsConstructor && t.DeclaringType is not null)
            .FirstOrDefault(t => jobType is null
                ? model.Solution.Assemblies.Contains(t.DeclaringType!.Assembly)
                : t.DeclaringType == jobType || jobType.IsAssignableTo(t.DeclaringType));

        return (jobType ?? token?.DeclaringType, token?.Name);
    }

    // The first text of the registration that is written like an id, and so not a message or the name of a lambda parameter.
    private static string? JobIdOf(IEnumerable<string> strings) => strings.FirstOrDefault(text => IdText().IsMatch(text));

    private static List<Participant> Participants(HostModel model, IEnumerable<Type> types)
    {
        return types
            .Select(type => TypeFacts.Root(type))
            .Distinct()
            .Select(type => new Participant(TypeFacts.DisplayName(type), model.Solution.ModuleOf(type)))
            .OrderBy(p => p.Module, StringComparer.Ordinal)
            .ThenBy(p => p.Type, StringComparer.Ordinal)
            .ToList();
    }

    private static string? AggregateOf(Type type)
    {
        var match = AggregateFolder().Match(type.Namespace ?? string.Empty);
        return match.Success ? match.Groups["aggregate"].Value : null;
    }

    private static int? VersionOf(Type type)
    {
        var match = VersionPrefix().Match(type.Name);
        return match.Success ? int.Parse(match.Groups["version"].Value, System.Globalization.CultureInfo.InvariantCulture) : null;
    }

    [GeneratedRegex(@"\.Domain\.(?<aggregate>[^.]+)\.DomainEvents")]
    private static partial Regex AggregateFolder();

    [GeneratedRegex(@"^V(?<version>\d+)")]
    private static partial Regex VersionPrefix();

    [GeneratedRegex(@"^[a-z0-9][a-z0-9\-_.:]*$")]
    private static partial Regex IdText();
}
