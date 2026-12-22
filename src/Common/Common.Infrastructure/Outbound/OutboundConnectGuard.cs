using System.Net;
using System.Net.Sockets;
using Common.Domain.Outbound;

namespace Common.Infrastructure.Outbound;

/// <summary>
///     The outbound half of <see cref="IOutboundAddressRule" />, for an HTTP client that calls an address a caller typed in.
///     The check of the request that took the address is not enough alone: a host name can point at an internal address by
///     the time it is called, or change its answer between two lookups. This resolves the host itself, refuses the connection
///     when the rule refuses any resolved address, and connects to one of the addresses it just checked, so the lookup that
///     was checked is the one that is used. Its handler follows no redirect and uses no proxy, so nothing the host answers
///     can lead the server elsewhere.
/// </summary>
public sealed class OutboundConnectGuard(IHostAddressResolver resolver, IOutboundAddressRule rule)
{
    /// <summary>
    ///     The only handler that may carry such a client: a redirect would lead to any address, and a proxy would resolve the
    ///     name itself, so the check would see the proxy instead of the target.
    /// </summary>
    public SocketsHttpHandler CreateHandler(TimeSpan pooledConnectionLifetime)
    {
        return new SocketsHttpHandler
        {
            PooledConnectionLifetime = pooledConnectionLifetime,
            AllowAutoRedirect = false,
            UseProxy = false,
            ConnectCallback = ConnectAsync
        };
    }

    private async ValueTask<Stream> ConnectAsync(SocketsHttpConnectionContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);

        var endpoint = context.DnsEndPoint;
        var addresses = await ResolveAllowedAsync(endpoint.Host, cancellationToken);

        SocketException? lastFailure = null;
        foreach (var address in addresses)
        {
            // Owned by the returned stream on success and disposed on every failure path below.
#pragma warning disable CA2000
            var socket = new Socket(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
#pragma warning restore CA2000
            try
            {
                await socket.ConnectAsync(new IPEndPoint(address, endpoint.Port), cancellationToken);
                return new NetworkStream(socket, ownsSocket: true);
            }
            catch (SocketException ex)
            {
                socket.Dispose();
                lastFailure = ex;
            }
            catch
            {
                socket.Dispose();
                throw;
            }
        }

        throw lastFailure ?? new SocketException((int)SocketError.HostNotFound);
    }

    /// <summary>
    ///     The addresses of <paramref name="host" /> (the host itself when it is an address literal), or
    ///     <see cref="OutboundAddressRefusedException" /> when the rule refuses any of them. One refused answer refuses the
    ///     whole host: a name that mixes public and internal records is not trusted.
    /// </summary>
    internal async Task<IReadOnlyList<IPAddress>> ResolveAllowedAsync(string host, CancellationToken cancellationToken)
    {
        var addresses = IPAddress.TryParse(host, out var literal)
            ? [literal]
            : await resolver.ResolveAsync(host, cancellationToken);

        if (addresses.Length == 0)
        {
            throw new SocketException((int)SocketError.HostNotFound);
        }

        if (!addresses.All(rule.AllowsAddress))
        {
            throw OutboundAddressRefusedException.ForHost(host);
        }

        return addresses;
    }
}
