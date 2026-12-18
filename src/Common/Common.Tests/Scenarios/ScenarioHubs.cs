using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.SignalR;

namespace Common.Tests.Scenarios;

/// <summary>
///     Names the hub method that runs as the entry point of the open act and puts the recorder around the groups of the hub.
///     A hub has no pipeline that announces it, so the hub filter of the host is the one place that sees where a connect, a
///     disconnect or a call of a hub method starts and ends. A request a hub method sends, and a group it joins, belong to it.
/// </summary>
internal sealed class ScenarioHubFilter(ScenarioLog log, HubLifecycle lifecycle, OutboundCallList list) : IHubFilter
{
    public async ValueTask<object?> InvokeMethodAsync(
        HubInvocationContext invocationContext, Func<HubInvocationContext, ValueTask<object?>> next)
    {
        Record(invocationContext.Hub);
        using var entered = log.EnterEntry(EntryNames.Hub(invocationContext.Hub.GetType(), invocationContext.HubMethod.Name));
        return await next(invocationContext);
    }

    public async Task OnConnectedAsync(HubLifetimeContext context, Func<HubLifetimeContext, Task> next)
    {
        try
        {
            Record(context.Hub);
            using var entered = log.EnterEntry(EntryNames.Hub(context.Hub.GetType(), nameof(Hub.OnConnectedAsync)));
            await next(context);
        }
        finally
        {
            lifecycle.Connected();
        }
    }

    public async Task OnDisconnectedAsync(
        HubLifetimeContext context, Exception? exception, Func<HubLifetimeContext, Exception?, Task> next)
    {
        try
        {
            Record(context.Hub);
            using var entered = log.EnterEntry(EntryNames.Hub(context.Hub.GetType(), nameof(Hub.OnDisconnectedAsync)));
            await next(context, exception);
        }
        finally
        {
            lifecycle.Disconnected();
        }
    }

    /// <summary>
    ///     The groups of a hub come from SignalR and not from the container, so they are wrapped here as a registration of the
    ///     same interface is: a group the hub joins or leaves is noted as the list says.
    /// </summary>
    private void Record(Hub hub)
    {
        hub.Groups = (IGroupManager)StandIns.Wrap(typeof(IGroupManager), hub.Groups, log, list);
    }
}

/// <summary>
///     Tells a test that drives a hub connection when the hub has finished with it. A client is told that its connection is
///     open before the hub has run its connect, and a hub runs its disconnect after the client closed, so an act that ends
///     with the client call would end before the entry point does.
/// </summary>
internal sealed class HubLifecycle : IDisposable
{
    private static readonly TimeSpan _patience = TimeSpan.FromSeconds(15);

    private readonly SemaphoreSlim _connected = new(0);
    private readonly SemaphoreSlim _disconnected = new(0);

    public void Dispose()
    {
        _connected.Dispose();
        _disconnected.Dispose();
    }

    public void Connected()
    {
        _connected.Release();
    }

    public void Disconnected()
    {
        _disconnected.Release();
    }

    public Task WaitConnectedAsync(CancellationToken cancellationToken)
    {
        return WaitAsync(_connected, "connect", cancellationToken);
    }

    public Task WaitDisconnectedAsync(CancellationToken cancellationToken)
    {
        return WaitAsync(_disconnected, "disconnect", cancellationToken);
    }

    private static async Task WaitAsync(SemaphoreSlim signal, string what, CancellationToken cancellationToken)
    {
        if (!await signal.WaitAsync(_patience, cancellationToken))
        {
            throw new TimeoutException($"The hub did not finish its {what} within {_patience.TotalSeconds:0} seconds.");
        }
    }
}

/// <summary>
///     The request that carries a hub connection (the web socket of it) is the transport of the hub methods and no entry point
///     of its own: it lasts as long as the connection and ends in whichever act is open then. The negotiation is an ordinary
///     request that a test can act on.
/// </summary>
internal static class HubTransport
{
    private const string NegotiationSuffix = "/negotiate";

    public static bool Carries(RouteEndpoint endpoint)
    {
        return endpoint.Metadata.GetMetadata<HubMetadata>() is not null
               && endpoint.RoutePattern.RawText?.EndsWith(NegotiationSuffix, StringComparison.Ordinal) != true;
    }
}
