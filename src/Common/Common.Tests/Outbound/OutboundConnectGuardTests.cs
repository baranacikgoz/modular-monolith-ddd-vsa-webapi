using System.Net;
using Common.Application.Options;
using Common.Domain.Outbound;
using Common.Infrastructure.Outbound;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace Common.Tests.Outbound;

/// <summary>
///     The outbound half of an address rule: whatever the request that took the address accepted, a host that resolves to a
///     refused address is never connected to, and a redirect never leads the server anywhere else. A resolver stands in for
///     DNS; the sockets are real, on the loopback interface.
/// </summary>
public sealed class OutboundConnectGuardTests : IDisposable
{
    private const string Host = "partner.example.com";

    private readonly FakeHostAddressResolver _resolver = new();
    private readonly List<IDisposable> _disposables = [];

    public void Dispose()
    {
        foreach (var disposable in _disposables)
        {
            disposable.Dispose();
        }

        GC.SuppressFinalize(this);
    }

    private OutboundConnectGuard GuardOf(IOutboundAddressRule rule)
    {
        return new OutboundConnectGuard(_resolver, rule);
    }

    private HttpClient ClientOf(IOutboundAddressRule rule)
    {
        // The client owns the handler and is disposed with the test.
#pragma warning disable CA2000
        var client = new HttpClient(GuardOf(rule).CreateHandler(TimeSpan.FromMinutes(1)), disposeHandler: true)
        {
            Timeout = TimeSpan.FromSeconds(20)
        };
#pragma warning restore CA2000
        _disposables.Add(client);
        return client;
    }

    private LoopbackHttpServer StartServer(string statusLine = "200 OK", string? location = null)
    {
        var server = new LoopbackHttpServer(statusLine, location);
        _disposables.Add(server);
        return server;
    }

    [Theory]
    [InlineData("10.1.2.3")]
    [InlineData("127.0.0.1")]
    [InlineData("169.254.169.254")]
    [InlineData("192.168.0.9")]
    [InlineData("::1")]
    [InlineData("fd00::5")]
    [InlineData("::ffff:10.0.0.1")]
    public async Task ResolveAllowedAsync_HostResolvingToANonPublicAddress_IsRefused(string resolved)
    {
        _resolver.Answer(Host, IPAddress.Parse(resolved));

        await Assert.ThrowsAsync<OutboundAddressRefusedException>(
            () => GuardOf(PublicAddressesOnly.Instance).ResolveAllowedAsync(Host, CancellationToken.None));
    }

    // A name that mixes a public and an internal record is not trusted: any internal answer refuses the host.
    [Fact]
    public async Task ResolveAllowedAsync_HostResolvingToPublicAndInternalAddresses_IsRefused()
    {
        _resolver.Answer(Host, IPAddress.Parse("93.184.216.34"), IPAddress.Parse("10.0.0.7"));

        await Assert.ThrowsAsync<OutboundAddressRefusedException>(
            () => GuardOf(PublicAddressesOnly.Instance).ResolveAllowedAsync(Host, CancellationToken.None));
    }

    [Fact]
    public async Task ResolveAllowedAsync_HostResolvingToPublicAddresses_ReturnsThemForTheConnectToUse()
    {
        _resolver.Answer(Host, IPAddress.Parse("93.184.216.34"), IPAddress.Parse("2606:2800:220:1::1"));

        var addresses = await GuardOf(PublicAddressesOnly.Instance).ResolveAllowedAsync(Host, CancellationToken.None);

        Assert.Equal(2, addresses.Count);
    }

    [Fact]
    public async Task ResolveAllowedAsync_NonPublicAddressLiteral_IsRefusedWithoutAskingTheResolver()
    {
        await Assert.ThrowsAsync<OutboundAddressRefusedException>(
            () => GuardOf(PublicAddressesOnly.Instance).ResolveAllowedAsync("169.254.169.254", CancellationToken.None));

        Assert.Equal(0, _resolver.Lookups);
    }

    [Fact]
    public async Task ResolveAllowedAsync_AnyAddress_AcceptsAnInternalAddress()
    {
        _resolver.Answer("stub.internal.test", IPAddress.Parse("10.0.0.7"));

        var addresses = await GuardOf(AnyAddress.Instance).ResolveAllowedAsync("stub.internal.test", CancellationToken.None);

        Assert.Equal(IPAddress.Parse("10.0.0.7"), Assert.Single(addresses));
    }

    [Fact]
    public async Task Send_HostResolvingToALoopbackAddress_NeverConnectsAndTheFailureNamesItsCause()
    {
        var server = StartServer();
        _resolver.Answer(Host, IPAddress.Loopback);

        var failure = await Assert.ThrowsAsync<HttpRequestException>(
            () => ClientOf(PublicAddressesOnly.Instance).GetAsync(new Uri($"http://{Host}:{server.Port}/")));

        Assert.True(OutboundAddressRefusedException.IsCauseOf(failure));
        Assert.Equal(0, server.Connections);
        Assert.Equal(1, _resolver.Lookups);
    }

    // The same host is connected to under the rule that allows it, at the address that was checked.
    [Fact]
    public async Task Send_AnyAddress_ConnectsToTheResolvedAddress()
    {
        var server = StartServer();
        _resolver.Answer("stub.internal.test", IPAddress.Loopback);

        using var response = await ClientOf(AnyAddress.Instance).GetAsync(new Uri($"http://stub.internal.test:{server.Port}/"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, server.Connections);
        Assert.Equal(1, _resolver.Lookups);
    }

    // The allowed server answers a redirect to an internal address: the handler does not follow it, so the second server
    // never sees a connection and the caller gets the 302.
    [Fact]
    public async Task Send_RedirectToAnInternalAddress_IsNotFollowed()
    {
        var internalServer = StartServer();
        var partner = StartServer("302 Found", $"http://internal.test:{internalServer.Port}/secret");
        _resolver.Answer("stub.internal.test", IPAddress.Loopback);
        _resolver.Answer("internal.test", IPAddress.Loopback);

        using var response = await ClientOf(AnyAddress.Instance).GetAsync(new Uri($"http://stub.internal.test:{partner.Port}/"));

        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Equal(1, partner.Connections);
        Assert.Equal(0, internalServer.Connections);
    }

    [Fact]
    public void CreateHandler_NeverFollowsRedirectsAndNeverUsesAProxy()
    {
        using var handler = GuardOf(PublicAddressesOnly.Instance).CreateHandler(TimeSpan.FromMinutes(1));

        Assert.False(handler.AllowAutoRedirect);
        Assert.False(handler.UseProxy);
        Assert.NotNull(handler.ConnectCallback);
    }

    // The registration is what a module calls: a client that asked for the guard gets it, with the rule the module chose.
    [Fact]
    public async Task GuardOutboundAddresses_RegisteredClient_IsRefusedAnInternalAddress()
    {
        var server = StartServer();
        _resolver.Answer(Host, IPAddress.Loopback);
        var services = new ServiceCollection();
        services.AddSingleton<IHostAddressResolver>(_resolver);
        services.AddSingleton(Options.Create(new ResiliencyOptions
        {
            TotalRequestTimeoutSeconds = 30,
            AttemptTimeoutSeconds = 10,
            MaxRetryAttempts = 0,
            RetryDelaySeconds = 1,
            CircuitBreakerSamplingDurationSeconds = 30,
            CircuitBreakerFailureRatio = 0.5,
            CircuitBreakerMinimumThroughput = 10,
            CircuitBreakerBreakDurationSeconds = 15,
            PooledConnectionLifetimeMinutes = 2,
            Keyed = []
        }));
        services.AddHttpClient(nameof(OutboundConnectGuardTests)).GuardOutboundAddresses(_ => PublicAddressesOnly.Instance);
        await using var provider = services.BuildServiceProvider();
        using var client = provider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(OutboundConnectGuardTests));

        var failure = await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync(new Uri($"http://{Host}:{server.Port}/")));

        Assert.True(OutboundAddressRefusedException.IsCauseOf(failure));
        Assert.Equal(0, server.Connections);
    }
}
