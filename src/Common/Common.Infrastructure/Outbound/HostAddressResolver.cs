using System.Net;

namespace Common.Infrastructure.Outbound;

/// <summary>Resolves a host name to its addresses. A seam so <see cref="OutboundConnectGuard" /> is testable without a network.</summary>
public interface IHostAddressResolver
{
    Task<IPAddress[]> ResolveAsync(string host, CancellationToken cancellationToken);
}

internal sealed class SystemHostAddressResolver : IHostAddressResolver
{
    public Task<IPAddress[]> ResolveAsync(string host, CancellationToken cancellationToken)
    {
        return Dns.GetHostAddressesAsync(host, cancellationToken);
    }
}
