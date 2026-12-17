using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Tests.Scenarios;

/// <summary>What a listed type is to the recorder, and so what it writes of a call on it.</summary>
internal enum ListedKind
{
    /// <summary>A call that leaves the system or changes another system: written as <c>Interface.Method</c>.</summary>
    Call,

    /// <summary>A message put straight on the bus: its type is written among the integration events.</summary>
    Publish,

    /// <summary>A request to another module: its type is written, or the handler it reaches is the entry.</summary>
    Request,

    /// <summary>
    ///     A type that builds objects of listed interfaces when it is asked, which no registration names: what its listed
    ///     methods return is recorded as the listed interface is.
    /// </summary>
    Factory
}

internal sealed record ListedType(ListedKind Kind, HashSet<string> Methods);

/// <summary>
///     The types whose calls leave the system, and the calls of each that count. It reads the lists the behavior tracer
///     reads (<c>tools/BehaviorTracer/effect-paths.json</c> and, beside the solution, a product's
///     <c>behavior-effect-paths.json</c>), so one list decides what a way out is. A static helper on a list is not an
///     interface and is not wrapped: what it writes shows as rows.
/// </summary>
internal sealed class OutboundCallList
{
    private const string TemplateFile = "tools/BehaviorTracer/effect-paths.json";
    private const string ProductFile = "behavior-effect-paths.json";

    private static readonly JsonSerializerOptions _options = new() { PropertyNameCaseInsensitive = true };
    private static readonly Lazy<OutboundCallList> _ofRepository = new(ReadRepository);

    private readonly Dictionary<string, ListedType> _types = new(StringComparer.Ordinal);

    /// <summary>The lists of the repository checkout.</summary>
    public static OutboundCallList OfRepository => _ofRepository.Value;

    public static OutboundCallList Parse(params string[] documents)
    {
        var list = new OutboundCallList();
        foreach (var document in documents)
        {
            var parsed = JsonSerializer.Deserialize<Document>(document, _options)
                         ?? throw new InvalidDataException("An effect path list is empty.");
            foreach (var item in parsed.EffectPaths)
            {
                list.Add(item);
            }
        }

        return list;
    }

    /// <summary>The listed methods of the type with this simple name, false when the lists do not name it.</summary>
    public bool TryGetMethods(string typeName, out HashSet<string> methods)
    {
        var found = TryGet(typeName, out var listed);
        methods = found ? listed.Methods : [];
        return found;
    }

    public bool TryGet(string typeName, out ListedType listed)
    {
        return _types.TryGetValue(typeName, out listed!);
    }

    private static readonly Dictionary<string, ListedKind> _kinds = new(StringComparer.OrdinalIgnoreCase)
    {
        ["sends"] = ListedKind.Call,
        ["stores"] = ListedKind.Call,
        ["calls"] = ListedKind.Call,
        ["upserts"] = ListedKind.Call,
        ["publishes"] = ListedKind.Publish,
        ["requests"] = ListedKind.Request,
        ["creates"] = ListedKind.Factory
    };

    private static ListedKind KindOf(Item item)
    {
        return item.Kind is not null && _kinds.TryGetValue(item.Kind, out var kind)
            ? kind
            : throw new InvalidDataException($"The kind '{item.Kind}' of {item.Type} is not one the recorder knows.");
    }

    private void Add(Item item)
    {
        var kind = KindOf(item);
        if (!_types.TryGetValue(item.Type, out var listed))
        {
            _types[item.Type] = listed = new ListedType(kind, []);
        }
        else if (listed.Kind != kind)
        {
            throw new InvalidDataException($"{item.Type} is listed as {listed.Kind} and as {kind}.");
        }

        listed.Methods.UnionWith(item.Methods);
    }

    private static OutboundCallList ReadRepository()
    {
        var documents = new List<string> { File.ReadAllText(Path.Combine(TestPaths.RepositoryRoot, TemplateFile)) };
        var product = Path.Combine(TestPaths.RepositoryRoot, ProductFile);
        if (File.Exists(product))
        {
            documents.Add(File.ReadAllText(product));
        }

        return Parse([.. documents]);
    }

    private sealed record Document(List<Item> EffectPaths);

    private sealed record Item(string Type, string? Kind, List<string> Methods);
}

/// <summary>The object a stand-in of the recorder passes its calls on to.</summary>
internal interface IStandIn
{
    object Target { get; }
}

internal static class OutboundRecording
{
    /// <summary>
    ///     Puts the recorder around every registration of a listed interface, so a call made while an act is open is noted
    ///     as the kind of its entry says (<see cref="CallNote" />). The registration it replaces moves to a key of its own,
    ///     so the container still builds the service with the lifetime, constructor and disposal it had. Call it after every
    ///     other registration, the ones a derived factory adds included: a registration added later would not be wrapped,
    ///     and one that replaces a wrapped service would remove the wrapper. A service that is asked for by a key is not
    ///     wrapped: the calls made on it directly are not in the scenarios. A request client has its own way
    ///     (<see cref="RequestRecording" />).
    /// </summary>
    public static void Wrap(IServiceCollection services, OutboundCallList list)
    {
        var registered = services.Count;
        for (var i = 0; i < registered; i++)
        {
            var descriptor = services[i];
            var type = descriptor.ServiceType;
            if (!type.IsInterface || !list.TryGet(type.Name, out var listed) || listed.Kind == ListedKind.Request)
            {
                continue;
            }

            if (descriptor.IsKeyedService)
            {
                // A decorator library moves the service it decorates to a key, and what callers get is the unkeyed registration
                // in front of it. Wrapping both would note every call twice, so only the unkeyed one is wrapped.
                continue;
            }

            var key = new InnerKey();
            services.Add(Moved(descriptor, key));
            services[i] = new ServiceDescriptor(
                type,
                provider => StandIns.Wrap(type, provider.GetRequiredKeyedService(type, key), provider.GetRequiredService<ScenarioLog>(), list),
                descriptor.Lifetime);
        }
    }

    /// <summary>The same registration under a key, so the container builds it as it did.</summary>
    public static ServiceDescriptor Moved(ServiceDescriptor descriptor, object key)
    {
        if (descriptor.ImplementationInstance is { } instance)
        {
            return new ServiceDescriptor(descriptor.ServiceType, key, instance);
        }

        if (descriptor.ImplementationFactory is { } factory)
        {
            return new ServiceDescriptor(descriptor.ServiceType, key, (provider, _) => factory(provider), descriptor.Lifetime);
        }

        return new ServiceDescriptor(descriptor.ServiceType, key, descriptor.ImplementationType!, descriptor.Lifetime);
    }

    /// <summary>The key a wrapped registration moves to. Compared by reference, so no one else can ask for it.</summary>
    private sealed class InnerKey;
}

/// <summary>Chooses the stand-in a listed type gets by what the list says it is.</summary>
internal static class StandIns
{
    /// <summary>
    ///     The stand-in of <paramref name="target" />, which is the object itself when the lists do not name its type. A
    ///     factory's stand-in also stands in for what the factory returns, through this same choice.
    /// </summary>
    public static object Wrap(Type serviceType, object target, ScenarioLog log, OutboundCallList list)
    {
        if (!list.TryGet(serviceType.Name, out var listed))
        {
            return target;
        }

        return listed.Kind == ListedKind.Factory
            ? FactoryProxy.Wrap(serviceType, target, log, list, listed.Methods)
            : OutboundProxy.Wrap(serviceType, target, log, listed);
    }

    /// <summary>Calls <paramref name="target" /> as the caller did: what it throws is what the caller sees.</summary>
    public static object? Pass(MethodInfo method, object target, object?[]? args)
    {
        try
        {
            return method.Invoke(target, args);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is { } inner)
        {
            ExceptionDispatchInfo.Capture(inner).Throw();
            throw;
        }
    }
}

/// <summary>What the recorder writes of a call on a listed type, by the kind its list entry has.</summary>
internal abstract class CallNote
{
    public static CallNote Of(ListedKind kind)
    {
        return kind == ListedKind.Publish ? PublishedEventNote.Instance : OutboundCallNote.Instance;
    }

    public abstract void Note(ScenarioLog log, string typeName, MethodInfo method, object?[]? args);
}

/// <summary>A call that leaves the system: <c>Interface.Method</c>, never the arguments, which carry personal data.</summary>
internal sealed class OutboundCallNote : CallNote
{
    public static readonly OutboundCallNote Instance = new();

    public override void Note(ScenarioLog log, string typeName, MethodInfo method, object?[]? args)
    {
        log.NoteOutbound($"{typeName}.{method.Name}");
    }
}

/// <summary>
///     A message put straight on the bus: the type of the event, as an outbox row names it. A publish by values
///     (<c>Publish&lt;T&gt;(object values)</c>) names its type by the type argument, every other overload carries the message.
/// </summary>
internal sealed class PublishedEventNote : CallNote
{
    public static readonly PublishedEventNote Instance = new();

    public override void Note(ScenarioLog log, string typeName, MethodInfo method, object?[]? args)
    {
        var byValues = method.IsGenericMethod && method.GetParameters() is [{ ParameterType: var first }, ..] && first == typeof(object);
        log.NotePublished(byValues ? method.GetGenericArguments()[0].Name : args?[0]?.GetType().Name ?? "(unnamed event)");
    }
}

/// <summary>Stands in for a listed interface: it notes each listed call while an act is open and passes every call on.</summary>
#pragma warning disable CA1852 // The proxy type that DispatchProxy builds derives from this one.
internal class OutboundProxy : DispatchProxy, IStandIn
#pragma warning restore CA1852
{
    private object _target = null!;
    private ScenarioLog _log = null!;
    private string _type = null!;
    private HashSet<string> _methods = null!;
    private CallNote _note = null!;

    /// <summary>The service the proxy passes its calls on to.</summary>
    public object Target => _target;

    public static object Wrap(Type serviceType, object target, ScenarioLog log, ListedType listed)
    {
        var proxy = (OutboundProxy)Create(serviceType, typeof(OutboundProxy));
        proxy._target = target;
        proxy._log = log;
        proxy._type = serviceType.Name;
        proxy._methods = listed.Methods;
        proxy._note = CallNote.Of(listed.Kind);
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);

        if (_methods.Contains(targetMethod.Name))
        {
            _note.Note(_log, _type, targetMethod, args);
        }

        return StandIns.Pass(targetMethod, _target, args);
    }
}
