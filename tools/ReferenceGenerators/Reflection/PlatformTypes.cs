namespace ReferenceGenerators.Reflection;

/// <summary>
///     The platform types the generators look for, by full name. The host's assemblies are read in a context of their own, so a
///     type is never compared with a type of this tool: a name is. They live here and nowhere else, so a rename in the
///     template is one edit.
/// </summary>
internal static class PlatformTypes
{
    public const string Module = "Common.Infrastructure.Modules.IModule";

    public const string CoreModule = "Common.Infrastructure.Modules.ICoreModule";

    public const string DomainEvent = "Common.Domain.Events.DomainEvent";

    public const string DomainEventHandler = "Common.Application.EventBus.IEventHandler`1";

    public const string IntegrationEvent = "Common.IntegrationEvents.IntegrationEvent";

    public const string CoalescableIntegrationEvent = "Common.IntegrationEvents.ICoalescableIntegrationEvent";

    public const string MessageConsumer = "MassTransit.IConsumer`1";

    public const string InterModuleRequest = "Common.InterModuleRequests.Contracts.IInterModuleRequest`1";

    public const string InterModuleRequestHandler = "Common.InterModuleRequests.Contracts.IInterModuleRequestHandler`2";

    public const string BusinessTerm = "Common.Domain.BusinessTermAttribute";

    /// <summary>A call named <see cref="RecurringRegistrationMethod" /> on one of these types registers a recurring job.</summary>
    public static readonly IReadOnlySet<string> RecurringRegistrars = new HashSet<string>(StringComparer.Ordinal)
    {
        "Common.Application.BackgroundJobs.IRecurringBackgroundJobs",
        "Hangfire.IRecurringJobManager",
        "Hangfire.IRecurringJobManagerV2",
        "Hangfire.RecurringJobManagerExtensions"
    };

    public const string RecurringRegistrationMethod = "AddOrUpdate";

    /// <summary>The assemblies of the solution: the shared kernel, and any assembly that refers to it.</summary>
    public const string SharedKernelPrefix = "Common.";
}
