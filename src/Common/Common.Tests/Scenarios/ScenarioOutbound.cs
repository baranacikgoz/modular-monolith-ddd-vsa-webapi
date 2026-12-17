using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Tests.Scenarios;

/// <summary>
///     The interfaces whose calls leave the system, and the calls of each that count. It reads the lists the behavior tracer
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

    private readonly Dictionary<string, HashSet<string>> _methodsByType = new(StringComparer.Ordinal);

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
                if (!list._methodsByType.TryGetValue(item.Type, out var methods))
                {
                    list._methodsByType[item.Type] = methods = [];
                }

                methods.UnionWith(item.Methods);
            }
        }

        return list;
    }

    /// <summary>The listed methods of the type with this simple name, false when the lists do not name it.</summary>
    public bool TryGetMethods(string typeName, out HashSet<string> methods)
    {
        return _methodsByType.TryGetValue(typeName, out methods!);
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

    private sealed record Item(string Type, List<string> Methods);
}

internal static class OutboundRecording
{
    /// <summary>
    ///     Puts the recorder around every registration of a listed interface, so a call made while an act is open is noted
    ///     as <c>Interface.Method</c>. The registration it replaces moves to a key of its own, so the container still
    ///     builds the service with the lifetime, constructor and disposal it had. Call it after every other registration,
    ///     the ones a derived factory adds included: a registration added later would not be wrapped, and one that replaces
    ///     a wrapped service would remove the wrapper. A service that is asked for by a key is not wrapped: the calls made
    ///     on it directly are not in the scenarios.
    /// </summary>
    public static void Wrap(IServiceCollection services, OutboundCallList list)
    {
        var registered = services.Count;
        for (var i = 0; i < registered; i++)
        {
            var descriptor = services[i];
            var type = descriptor.ServiceType;
            if (!type.IsInterface || !list.TryGetMethods(type.Name, out var methods))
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
            services.Add(Inner(descriptor, key));
            services[i] = new ServiceDescriptor(
                type,
                provider => OutboundProxy.Wrap(
                    type, provider.GetRequiredKeyedService(type, key), provider.GetRequiredService<ScenarioLog>(), methods),
                descriptor.Lifetime);
        }
    }

    private static ServiceDescriptor Inner(ServiceDescriptor descriptor, object key)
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

/// <summary>Stands in for a listed interface: it notes each listed call while an act is open and passes every call on.</summary>
#pragma warning disable CA1852 // The proxy type that DispatchProxy builds derives from this one.
internal class OutboundProxy : DispatchProxy
#pragma warning restore CA1852
{
    private object _target = null!;
    private ScenarioLog _log = null!;
    private string _type = null!;
    private HashSet<string> _methods = null!;

    /// <summary>The service the proxy passes its calls on to.</summary>
    public object Target => _target;

    public static object Wrap(Type serviceType, object target, ScenarioLog log, HashSet<string> methods)
    {
        var proxy = (OutboundProxy)Create(serviceType, typeof(OutboundProxy));
        proxy._target = target;
        proxy._log = log;
        proxy._type = serviceType.Name;
        proxy._methods = methods;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);

        if (_methods.Contains(targetMethod.Name))
        {
            _log.NoteOutbound($"{_type}.{targetMethod.Name}");
        }

        try
        {
            return targetMethod.Invoke(_target, args);
        }
        catch (TargetInvocationException exception) when (exception.InnerException is { } inner)
        {
            ExceptionDispatchInfo.Capture(inner).Throw();
            throw;
        }
    }
}
