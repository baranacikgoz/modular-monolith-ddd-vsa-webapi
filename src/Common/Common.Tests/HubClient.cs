using Common.Tests.Scenarios;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Tests;

/// <summary>
///     A real SignalR connection from a test to a hub of the test host, so the connect, a call of a hub method and the
///     disconnect run through the hub as a client makes them. The connection opens with the web socket directly, with no
///     negotiation request, so what the test does is one hub entry point and no request beside it.
///     <para>
///         <see cref="ConnectAsync" /> returns when the hub has finished its connect, and <see cref="DisconnectAsync" /> when it has
///         finished its disconnect, so a call between <c>using (Act())</c> braces ends with the entry point and not before it.
///         A test that connects arranges outside an act for a disconnect act and the other way round, and disposes the client
///         after its act so that its disconnect does not end inside a later one.
///     </para>
/// </summary>
public sealed class HubClient : IAsyncDisposable
{
    private readonly HubLifecycle _lifecycle;
    private bool _open;

    private HubClient(HubConnection connection, HubLifecycle lifecycle)
    {
        Connection = connection;
        _lifecycle = lifecycle;
    }

    /// <summary>The connection of the client, for a test that calls a hub method or listens to what the hub sends.</summary>
    public HubConnection Connection { get; }

    /// <param name="factory">The test host.</param>
    /// <param name="path">The route of the hub, <c>/hubs/notifications</c>.</param>
    /// <param name="headers">What the test authentication reads (<see cref="TestAuthHandler" />) to tell who connects.</param>
    public static async Task<HubClient> ConnectAsync(
        IntegrationTestFactory factory, string path, IReadOnlyDictionary<string, string> headers, CancellationToken cancellationToken = default)
    {
        var lifecycle = factory.Services.GetRequiredService<HubLifecycle>();
        var connection = new HubConnectionBuilder()
            .WithUrl(new Uri(factory.Server.BaseAddress, path), options =>
            {
                options.Transports = HttpTransportType.WebSockets;
                options.SkipNegotiation = true;
                options.WebSocketFactory = async (context, token) =>
                {
                    var socket = factory.Server.CreateWebSocketClient();
                    socket.ConfigureRequest = request =>
                    {
                        foreach (var (name, value) in headers)
                        {
                            request.Headers[name] = value;
                        }
                    };
                    return await socket.ConnectAsync(context.Uri, token);
                };
            })
            .Build();

        var client = new HubClient(connection, lifecycle);
        await connection.StartAsync(cancellationToken);
        client._open = true;
        await lifecycle.WaitConnectedAsync(cancellationToken);
        return client;
    }

    /// <summary>Closes the connection and returns when the hub has finished its disconnect. Does nothing when it is closed.</summary>
    public async Task DisconnectAsync(CancellationToken cancellationToken = default)
    {
        if (!_open)
        {
            return;
        }

        _open = false;
        await Connection.StopAsync(cancellationToken);
        await _lifecycle.WaitDisconnectedAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await DisconnectAsync();
        await Connection.DisposeAsync();
    }
}
