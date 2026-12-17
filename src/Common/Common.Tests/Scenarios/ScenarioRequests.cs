using Common.InterModuleRequests.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Tests.Scenarios;

/// <summary>
///     The names an act gives its entry point when it is not an endpoint, in one place so that every way to reach the same
///     handler writes the same name, and so the same scenario file.
/// </summary>
internal static class EntryNames
{
    public static string Consume(Type handler)
    {
        return $"consume {handler.FullName}";
    }

    public static string Handle(Type handler)
    {
        return $"handle {handler.FullName}";
    }

    public static string Sweep(Type service, string method)
    {
        return $"sweep {service.FullName}.{method}";
    }
}

/// <summary>
///     Puts the recorder in front of the request client. A request that code sends inside an entry point is one of that
///     entry point's effects and goes into its record; a request that the test itself sends as its act is the call of the
///     handler that answers it, and that handler is the entry point (<see cref="ScenarioLog.NoteSent" />).
/// </summary>
internal static class RequestRecording
{
    /// <summary>The key the registrations of the client move to. A constant, because an attribute can only name a constant.</summary>
    public const string InnerKey = "ScenarioRecorder.RequestClient";

    private const string ListedName = "IInterModuleRequestClient";

    /// <summary>
    ///     Moves every registration of the client under a key (the open generic one of the host and the closed ones a test
    ///     factory adds for a module that is not active) and puts one open generic recorder in front of them. Does nothing
    ///     when the lists do not name the client as a request, or the host has no client. Call it after every other
    ///     registration, like <see cref="OutboundRecording.Wrap" />.
    /// </summary>
    public static void Wrap(IServiceCollection services, OutboundCallList list)
    {
        if (!list.TryGet(ListedName, out var listed) || listed.Kind != ListedKind.Request)
        {
            return;
        }

        var moved = false;
        for (var i = 0; i < services.Count; i++)
        {
            var descriptor = services[i];
            if (descriptor.IsKeyedService || !IsClient(descriptor.ServiceType))
            {
                continue;
            }

            services[i] = OutboundRecording.Moved(descriptor, InnerKey);
            moved = true;
        }

        if (!moved)
        {
            return;
        }

        services.AddSingleton(RequestHandlers.Of(services));
        services.AddTransient(typeof(IInterModuleRequestClient<,>), typeof(RecordingRequestClient<,>));
    }

    private static bool IsClient(Type type)
    {
        return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IInterModuleRequestClient<,>);
    }
}

/// <summary>The handler that answers each request, read from what the host registered.</summary>
internal sealed class RequestHandlers
{
    private readonly Dictionary<Type, Type> _byRequest = [];

    public static RequestHandlers Of(IServiceCollection services)
    {
        var handlers = new RequestHandlers();
        foreach (var descriptor in services)
        {
            var type = descriptor.ServiceType is { IsClass: true, IsAbstract: false } ? descriptor.ServiceType : descriptor.ImplementationType;
            if (type is { IsAbstract: false, IsGenericTypeDefinition: false } && RequestOf(type) is { } request)
            {
                handlers._byRequest.TryAdd(request, type);
            }
        }

        return handlers;
    }

    /// <summary>The entry point a request reaches, null when no handler of the host answers it.</summary>
    public string? EntryOf(Type request)
    {
        return _byRequest.TryGetValue(request, out var handler) ? EntryNames.Handle(handler) : null;
    }

    private static Type? RequestOf(Type handler)
    {
        for (var current = handler.BaseType; current is not null; current = current.BaseType)
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(InterModuleRequestHandler<,>))
            {
                return current.GetGenericArguments()[0];
            }
        }

        return null;
    }
}

/// <summary>Stands in front of the request client of one request: it notes the request while an act is open and passes it on.</summary>
internal sealed class RecordingRequestClient<TRequest, TResponse>(
    [FromKeyedServices(RequestRecording.InnerKey)] IInterModuleRequestClient<TRequest, TResponse> inner,
    ScenarioLog log,
    RequestHandlers handlers) : IInterModuleRequestClient<TRequest, TResponse>, IStandIn
    where TRequest : class, IInterModuleRequest<TResponse>
    where TResponse : class
{
    /// <summary>The client the recorder passes the request on to.</summary>
    public object Target => inner;

    public async Task<TResponse> SendAsync(TRequest request, CancellationToken cancellationToken)
    {
        using var sent = log.NoteSent(typeof(TRequest).Name, () => handlers.EntryOf(typeof(TRequest)));
        return await inner.SendAsync(request, cancellationToken);
    }
}
