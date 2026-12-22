using System.Net;

namespace Common.Domain.Outbound;

/// <summary>Every address, the server's own network included: only for a developer's stub on the local machine, never in Production.</summary>
public sealed class AnyAddress : IOutboundAddressRule
{
    public static readonly AnyAddress Instance = new();

    private AnyAddress()
    {
    }

    public bool AllowsHost(Uri url) => true;

    public bool AllowsAddress(IPAddress address) => true;
}
