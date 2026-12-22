using System.Net;
using Common.Infrastructure.Outbound;

namespace Common.Tests.Outbound;

/// <summary>Stands in for DNS: a host resolves to what the test says it does, and to nothing otherwise.</summary>
public sealed class FakeHostAddressResolver : IHostAddressResolver
{
    private readonly Dictionary<string, IPAddress[]> _answers = new(StringComparer.OrdinalIgnoreCase);
    private int _lookups;

    public int Lookups => Volatile.Read(ref _lookups);

    public void Answer(string host, params IPAddress[] addresses)
    {
        _answers[host] = addresses;
    }

    public Task<IPAddress[]> ResolveAsync(string host, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _lookups);
        return Task.FromResult(_answers.TryGetValue(host, out var addresses) ? addresses : []);
    }
}
