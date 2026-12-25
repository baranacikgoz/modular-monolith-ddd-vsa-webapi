using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.ExceptionServices;
using Common.Domain.Outbound;
using Common.Domain.ResultMonad;
using Common.Infrastructure.Resiliency;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Tests.Scenarios;

/// <summary>
///     What a marked type is to the recorder: how the recorder gets in front of its objects and what it writes of a call on
///     them. Every kind is its own type, so the recorder asks the kind and never branches on it.
/// </summary>
internal abstract class MarkedKind
{
    /// <summary>A call that leaves the system or changes another system: written as <c>Interface.Method</c>.</summary>
    public static readonly MarkedKind Call = new NotedCalls(OutboundCallNote.Instance);

    /// <summary>A message put straight on the bus: its type is written among the integration events.</summary>
    public static readonly MarkedKind Publish = new NotedCalls(PublishedEventNote.Instance);

    /// <summary>The request client: the request is written, or the handler it reaches is the entry point.</summary>
    public static readonly MarkedKind Request = new RequestClientKind();

    /// <summary>
    ///     A type that builds objects of marked interfaces when it is asked, which no registration names: what its methods
    ///     return is recorded as the marked interface is.
    /// </summary>
    public static readonly MarkedKind Factory = new FactoryKind();

    private static readonly Dictionary<OutboundKind, MarkedKind> _ofMarks = new()
    {
        [OutboundKind.Sends] = Call,
        [OutboundKind.Stores] = Call,
        [OutboundKind.Calls] = Call,
        [OutboundKind.Upserts] = Call,
        [OutboundKind.Publishes] = Publish,
        [OutboundKind.Requests] = Request
    };

    public static MarkedKind Of(OutboundKind kind)
    {
        return _ofMarks[kind];
    }

    /// <summary>Puts the recorder in front of the registrations of the marked types of this kind.</summary>
    public virtual void Record(IServiceCollection services, IReadOnlyCollection<Type> marked, OutboundTypes types)
    {
        OutboundRecording.WrapRegistrations(services, marked, types);
    }

    /// <summary>The stand-in of an object of the marked type, which is the object itself when the kind needs none.</summary>
    public abstract object StandIn(Type serviceType, object target, ScenarioLog log, OutboundTypes types);

    public override string ToString()
    {
        return GetType().Name;
    }

    /// <summary>A kind whose objects get a stand-in that notes each call that leaves in the way <paramref name="note" /> says.</summary>
    private sealed class NotedCalls(CallNote note) : MarkedKind
    {
        public override object StandIn(Type serviceType, object target, ScenarioLog log, OutboundTypes types)
        {
            return OutboundProxy.Wrap(serviceType, target, log, note);
        }
    }

    /// <summary>The request client is generic and has its own recorder (<see cref="RequestRecording" />) instead of a stand-in.</summary>
    private sealed class RequestClientKind : MarkedKind
    {
        public override void Record(IServiceCollection services, IReadOnlyCollection<Type> marked, OutboundTypes types)
        {
            RequestRecording.Wrap(services);
        }

        public override object StandIn(Type serviceType, object target, ScenarioLog log, OutboundTypes types)
        {
            return target;
        }
    }

    private sealed class FactoryKind : MarkedKind
    {
        public override object StandIn(Type serviceType, object target, ScenarioLog log, OutboundTypes types)
        {
            return FactoryProxy.Wrap(serviceType, target, log, types);
        }
    }
}

/// <summary>
///     The types whose calls leave the system, read from the marks in the code (<c>Common.Domain.Outbound</c>), the same
///     marks the behavior tracer reads. A static helper that is marked is not an interface and is not wrapped: what it
///     writes shows as rows.
/// </summary>
internal sealed class OutboundTypes
{
    private readonly Dictionary<Type, OutboundKind> _ofLibraries;

    private OutboundTypes(Dictionary<Type, OutboundKind> ofLibraries)
    {
        _ofLibraries = ofLibraries;
    }

    /// <summary>The marks of the application's assemblies.</summary>
    public static OutboundTypes Read()
    {
        var ofLibraries = new Dictionary<Type, OutboundKind>();
        foreach (var mark in ApplicationAssemblies().SelectMany(a => a.GetCustomAttributes<OutboundLibraryTypeAttribute>()))
        {
            ofLibraries[mark.Type] = mark.Kind;
        }

        return new OutboundTypes(ofLibraries);
    }

    public bool TryGet(Type type, [NotNullWhen(true)] out MarkedKind? kind)
    {
        var definition = type.IsGenericType ? type.GetGenericTypeDefinition() : type;
        if (definition.IsDefined(typeof(OutboundFactoryAttribute), inherit: false))
        {
            kind = MarkedKind.Factory;
            return true;
        }

        var declared = definition.GetCustomAttribute<OutboundAttribute>(inherit: false)?.Kind;
        if (declared is null && _ofLibraries.TryGetValue(definition, out var ofLibrary))
        {
            declared = ofLibrary;
        }

        kind = declared is { } mark ? MarkedKind.Of(mark) : null;
        return kind is not null;
    }

    /// <summary>Whether a call of the method leaves the system: its type is marked and the method does not say otherwise.</summary>
    public bool Leaves(MethodInfo method)
    {
        return TryGet(method.DeclaringType!, out _) && !method.IsDefined(typeof(StaysInProcessAttribute), inherit: false);
    }

    // Read from the files beside the application, as the host finds its modules: nothing names a module in code, so
    // which of them are loaded depends on what ran before. A mark can only sit in an assembly that refers to the one
    // that declares the marks.
    private static IEnumerable<Assembly> ApplicationAssemblies()
    {
        var marks = typeof(OutboundAttribute).Assembly.GetName().Name!;
        return Directory.EnumerateFiles(AppContext.BaseDirectory, "*.dll")
            .Where(file => RefersTo(file, marks))
            .Select(file => Assembly.Load(AssemblyName.GetAssemblyName(file)));
    }

    private static bool RefersTo(string file, string assembly)
    {
        using var image = new PEReader(File.OpenRead(file));
        if (!image.HasMetadata)
        {
            return false;
        }

        var metadata = image.GetMetadataReader();
        return metadata.AssemblyReferences.Any(r => metadata.StringComparer.Equals(metadata.GetAssemblyReference(r).Name, assembly));
    }
}

/// <summary>The object a stand-in of the recorder passes its calls on to.</summary>
internal interface IStandIn
{
    object Target { get; }
}

internal static class OutboundRecording
{
    /// <summary>
    ///     Puts the recorder around every registration of a marked interface, in the way the kind of its mark says
    ///     (<see cref="MarkedKind" />). Call it after every other registration, the ones a derived factory adds included: a
    ///     registration added later would not be wrapped, and one that replaces a wrapped service would remove the wrapper.
    /// </summary>
    public static void Wrap(IServiceCollection services, OutboundTypes types)
    {
        var marked = new List<(Type Type, MarkedKind Kind)>();
        foreach (var type in services.Select(d => d.ServiceType).Where(t => t.IsInterface).Distinct())
        {
            if (types.TryGet(type, out var kind))
            {
                marked.Add((type, kind));
            }
        }

        foreach (var ofKind in marked.GroupBy(m => m.Kind, m => m.Type))
        {
            ofKind.Key.Record(services, [.. ofKind], types);
        }
    }

    /// <summary>
    ///     Puts a stand-in around every registration of the interfaces, so a call made while an act is open is noted as the
    ///     kind of the mark says (<see cref="CallNote" />). The registration it replaces moves to a key of its own, so the
    ///     container still builds the service with the lifetime, constructor and disposal it had. A service that is asked for
    ///     by a key is not wrapped: the calls made on it directly are not in the scenarios.
    /// </summary>
    public static void WrapRegistrations(IServiceCollection services, IReadOnlyCollection<Type> marked, OutboundTypes types)
    {
        var registered = services.Count;
        for (var i = 0; i < registered; i++)
        {
            var descriptor = services[i];
            var type = descriptor.ServiceType;
            if (!marked.Contains(type))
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
                provider => StandIns.Wrap(type, provider.GetRequiredKeyedService(type, key), provider.GetRequiredService<ScenarioLog>(), types),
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

/// <summary>Gives an object the stand-in the kind of its type's mark makes.</summary>
internal static class StandIns
{
    /// <summary>
    ///     The stand-in of <paramref name="target" />, which is the object itself when its type is not marked. A factory's
    ///     stand-in also stands in for what the factory returns, through this same choice.
    /// </summary>
    public static object Wrap(Type serviceType, object target, ScenarioLog log, OutboundTypes types)
    {
        return types.TryGet(serviceType, out var kind) ? kind.StandIn(serviceType, target, log, types) : target;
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

/// <summary>What the recorder writes of a call on a marked type: the kind of the mark chooses the note.</summary>
internal abstract class CallNote
{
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

/// <summary>Stands in for a marked interface: it notes each call that leaves while an act is open and passes every call on.</summary>
#pragma warning disable CA1852 // The proxy type that DispatchProxy builds derives from this one.
internal class OutboundProxy : DispatchProxy, IStandIn
#pragma warning restore CA1852
{
    private object _target = null!;
    private ScenarioLog _log = null!;
    private Type _type = null!;
    private CallNote _note = null!;

    /// <summary>The service the proxy passes its calls on to.</summary>
    public object Target => _target;

    public static object Wrap(Type serviceType, object target, ScenarioLog log, CallNote note)
    {
        var proxy = (OutboundProxy)Create(serviceType, typeof(OutboundProxy));
        proxy._target = target;
        proxy._log = log;
        proxy._type = serviceType;
        proxy._note = note;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);

        // A method the type inherits from another interface is not a call the mark speaks of.
        if (targetMethod.DeclaringType == _type && !targetMethod.IsDefined(typeof(StaysInProcessAttribute), inherit: false))
        {
            _note.Note(_log, _type.Name, targetMethod, args);
        }

        return HeardAnswers.Hear(StandIns.Pass(targetMethod, _target, args), targetMethod.ReturnType, _log);
    }
}

/// <summary>
///     Notes the refusal that a call on a stand-in answers with: a failed result, or the error an outage carries out as an
///     exception. A test makes the failed result its fake answers with while it arranges, so the act only hears it.
/// </summary>
internal static class HeardAnswers
{
    /// <summary>The answer the caller gets: the same one, or a task that completes once the refusal in it is noted.</summary>
    public static object? Hear(object? answer, Type declared, ScenarioLog log)
    {
        if (answer is IResult result)
        {
            Note(result, log);
            return answer;
        }

        if (answer is null)
        {
            return answer;
        }

        if (declared == typeof(Task))
        {
            return Awaited((Task)answer, log);
        }

        if (declared == typeof(ValueTask))
        {
            return new ValueTask(Awaited(((ValueTask)answer).AsTask(), log));
        }

        if (!declared.IsGenericType)
        {
            return answer;
        }

        var shape = declared.GetGenericTypeDefinition();
        if (shape == typeof(Task<>))
        {
            return Listening(nameof(AwaitedAnswer), declared).Invoke(null, [answer, log]);
        }

        return shape == typeof(ValueTask<>)
            ? Listening(nameof(AwaitedValue), declared).Invoke(null, [answer, log])
            : answer;
    }

    private static MethodInfo Listening(string name, Type declared) =>
        typeof(HeardAnswers).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static)!
            .MakeGenericMethod(declared.GenericTypeArguments);

    private static async Task Awaited(Task answer, ScenarioLog log)
    {
        try
        {
            await answer;
        }
        catch (DependencyOutageException outage)
        {
            log.NoteRefusal(outage.Answer.Key);
            throw;
        }
    }

    private static async Task<T> AwaitedAnswer<T>(Task<T> answer, ScenarioLog log)
    {
        await Awaited(answer, log);
        var value = await answer;
        Note(value as IResult, log);
        return value;
    }

    private static ValueTask<T> AwaitedValue<T>(ValueTask<T> answer, ScenarioLog log) =>
        new(AwaitedAnswer(answer.AsTask(), log));

    private static void Note(IResult? result, ScenarioLog log)
    {
        if (result?.Error is { } error)
        {
            log.NoteRefusal(error.Key);
        }
    }
}
