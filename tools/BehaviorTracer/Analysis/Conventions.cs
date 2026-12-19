using BehaviorTracer.Model;

namespace BehaviorTracer.Analysis;

/// <summary>
///     The names the template's code uses for the things the tracer follows. They live here and nowhere else, so a
///     rename in the template is one edit.
/// </summary>
internal static class Conventions
{
    public static readonly IReadOnlyDictionary<string, EntryKind> HandlerBases = new Dictionary<string, EntryKind>(StringComparer.Ordinal)
    {
        ["DomainEventHandlerBase"] = EntryKind.DomainEventHandler,
        ["IntegrationEventHandlerBase"] = EntryKind.IntegrationEventHandler,
        ["InterModuleRequestHandler"] = EntryKind.RequestHandler
    };

    public static readonly IReadOnlySet<string> HandlerMethods = new HashSet<string>(StringComparer.Ordinal) { "HandleAsync", "ProcessAsync" };

    public static readonly IReadOnlyDictionary<string, string> RouteMethods = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["MapGet"] = "GET",
        ["MapPost"] = "POST",
        ["MapPut"] = "PUT",
        ["MapPatch"] = "PATCH",
        ["MapDelete"] = "DELETE"
    };

    /// <summary>A call of this name on one of these types registers a recurring job: <c>AddOrUpdate&lt;Job&gt;(id, job => job.Run(), () => cron)</c>.</summary>
    public const string RecurringRegistrationMethod = "AddOrUpdate";

    public static readonly IReadOnlySet<string> RecurringRegistrationTypes =
        new HashSet<string>(StringComparer.Ordinal) { "IRecurringBackgroundJobs", "IRecurringJobManager", "RecurringJobManagerExtensions" };

    /// <summary>A type of this kind of name holds the refusals (<c>BookingGroupErrors.ItemNotFound</c>).</summary>
    public const string ErrorHolderSuffix = "Errors";

    public const string ErrorTypeName = "Error";

    public const string RequestInterface = "IInterModuleRequest";

    /// <summary>The property of an error that names the refusal to the caller.</summary>
    public const string ErrorKeyProperty = "Key";

    public const string RaiseMethod = "RaiseEvent";

    public const string CollectMethod = "Collect";

    /// <summary>A class derived from this one, in this namespace, is a SignalR hub: each public method it declares can be called by a client.</summary>
    public const string HubBase = "Hub";

    public const string HubNamespace = "Microsoft.AspNetCore.SignalR";

    public const string DbSetType = "DbSet";

    /// <summary>The object-relational mapper, whose builders and configuration interface the persistence model is read from.</summary>
    public const string MapperNamespace = "Microsoft.EntityFrameworkCore";

    public const string EntityConfigurationInterface = "IEntityTypeConfiguration";

    public const string EntityMethod = "Entity";

    public const string OwnsOne = "OwnsOne";

    public const string OwnsMany = "OwnsMany";
    public const string ComplexProperty = "ComplexProperty";

    /// <summary>The call that names a property of an entity, and the one that stores a value of it as another type (a column of json, for one).</summary>
    public const string PropertyMethod = "Property";

    public const string ConversionMethod = "HasConversion";

    /// <summary>The call of the mapper that names a property a set-based update writes.</summary>
    public const string SetProperty = "SetProperty";

    /// <summary>The calls that delete rows past the change tracker.</summary>
    public static readonly IReadOnlySet<string> SetBasedDeletes =
        new HashSet<string>(StringComparer.Ordinal) { "ExecuteDelete", "ExecuteDeleteAsync" };

    /// <summary>The calls that update rows past the change tracker.</summary>
    public static readonly IReadOnlySet<string> SetBasedUpdates =
        new HashSet<string>(StringComparer.Ordinal) { "ExecuteUpdate", "ExecuteUpdateAsync" };

    /// <summary>
    ///     SQL written by hand. In module code it is a statement of the module. The platform's own is its plumbing, as the
    ///     insert of the outbox messages is, and is not listed.
    /// </summary>
    public static readonly IReadOnlySet<string> RawSql = new HashSet<string>(StringComparer.Ordinal)
    {
        "ExecuteSql", "ExecuteSqlAsync", "ExecuteSqlRaw", "ExecuteSqlRawAsync", "ExecuteSqlInterpolated", "ExecuteSqlInterpolatedAsync",
        "ExecuteNonQuery", "ExecuteNonQueryAsync"
    };

    public const string HasOne = "HasOne";

    public const string HasMany = "HasMany";

    public const string WithOne = "WithOne";

    public const string WithMany = "WithMany";

    public const string HasForeignKey = "HasForeignKey";

    public const string IsRequired = "IsRequired";

    public const string OnDelete = "OnDelete";

    public const string DatabaseCascade = "Cascade";

    public static readonly IReadOnlySet<string> TrackerCascades = new HashSet<string>(StringComparer.Ordinal) { "ClientCascade" };

    public static readonly IReadOnlySet<string> CollectionAdders =
        new HashSet<string>(StringComparer.Ordinal) { "Add", "AddRange", "Insert", "InsertRange", "UnionWith" };

    /// <summary>Platform code (the result helpers, the outbox, the base DbContext) is never walked into: it holds no business effect.</summary>
    public const string PlatformProjectPrefix = "Common.";

    public static readonly IReadOnlyList<string> NoiseTypeSuffixes = ["Telemetry", "Metrics"];

    public const string DomainNamespacePart = ".Domain";

    public static readonly IReadOnlySet<string> CollectionMutators = new HashSet<string>(StringComparer.Ordinal)
    {
        "Add", "AddRange", "Insert", "InsertRange", "UnionWith",
        "Remove", "RemoveAt", "RemoveAll", "RemoveRange", "RemoveWhere", "ExceptWith", "IntersectWith", "Clear"
    };

    /// <summary>An interface whose name ends like this is taken to be a way out of the system until a list says it is not.</summary>
    public static readonly IReadOnlyList<string> GatewayInterfaceSuffixes =
        ["Sender", "Gateway", "Client", "Store", "Dispatcher", "Publisher", "Notifier", "Uploader", "Mailer"];

    /// <summary>The types of the framework that call over the network or push to a client.</summary>
    public static readonly IReadOnlySet<string> NetworkTypes = new HashSet<string>(StringComparer.Ordinal)
    {
        "System.Net.Http.HttpClient", "System.Net.Http.HttpMessageInvoker", "System.Net.Http.IHttpClientFactory",
        "System.Net.Sockets.Socket", "System.Net.Sockets.TcpClient", "System.Net.Sockets.UdpClient",
        "System.Net.WebSockets.ClientWebSocket", "System.Net.Mail.SmtpClient", "System.Net.WebRequest",
        "System.Net.WebClient", "System.Net.Dns",
        "Microsoft.AspNetCore.SignalR.IHubContext", "Microsoft.AspNetCore.SignalR.IHubClients",
        "Microsoft.AspNetCore.SignalR.IHubCallerClients"
    };

    /// <summary>The marks of <c>Common.Domain.Outbound</c>, by the name of their attribute class.</summary>
    public const string MarkAttribute = "OutboundAttribute";

    public const string FactoryMarkAttribute = "OutboundFactoryAttribute";

    public const string StaysInProcessAttribute = "StaysInProcessAttribute";

    public const string LibraryMarkAttribute = "OutboundLibraryTypeAttribute";
}
