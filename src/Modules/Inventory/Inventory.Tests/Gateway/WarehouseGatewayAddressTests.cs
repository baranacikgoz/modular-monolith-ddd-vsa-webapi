using System.Net;
using Common.Domain.Outbound;
using Common.Infrastructure.Outbound;
using Common.Tests.Helpers;
using Common.Tests.Outbound;
using Inventory.Application.Gateway;
using Inventory.Domain.StockReservations;
using Inventory.Domain.WarehouseConnections;
using Inventory.Infrastructure.Gateway;
using Inventory.Tests.Support;
using Xunit;

namespace Inventory.Tests.Gateway;

/// <summary>
///     What the gateway answers when the outbound guard steps in. Which addresses are refused is covered by
///     <c>PublicAddressesOnlyTests</c> and <c>OutboundConnectGuardTests</c>.
/// </summary>
public sealed class WarehouseGatewayAddressTests : IDisposable
{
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

    private JsonApiWarehouseGateway GatewayOf(bool allowPrivateAddresses, Uri baseUrl)
    {
        var rule = WarehouseAddressRule.Of(TestInventoryOptions.Create(configure: o => o.AllowPrivateWarehouseAddresses = allowPrivateAddresses));

        // The client owns the handler and is disposed with the test.
#pragma warning disable CA2000
        var client = new HttpClient(new OutboundConnectGuard(_resolver, rule).CreateHandler(TimeSpan.FromMinutes(1)), disposeHandler: true)
        {
            Timeout = TimeSpan.FromSeconds(20)
        };
#pragma warning restore CA2000
        _disposables.Add(client);

        var connection = TestWarehouseResilience.Connection(WarehouseProvider.JsonApi, baseUrl: baseUrl);
        return new JsonApiWarehouseGateway(client, baseUrl, "credential", TestWarehouseResilience.Pipelines().For(connection));
    }

    private LoopbackHttpServer StartServer(string statusLine = "200 OK", string? location = null)
    {
        var server = new LoopbackHttpServer(statusLine, location);
        _disposables.Add(server);
        return server;
    }

    [Fact]
    public void TheRule_IsPublicAddressesUnlessTheSwitchForALocalStubIsOn()
    {
        Assert.Same(PublicAddressesOnly.Instance, WarehouseAddressRule.Of(TestInventoryOptions.Create()));
        Assert.Same(AnyAddress.Instance, WarehouseAddressRule.Of(TestInventoryOptions.Create(configure: o => o.AllowPrivateWarehouseAddresses = true)));
    }

    [Fact]
    public async Task Send_HostResolvingToALoopbackAddress_NeverConnectsAndTheGatewayAnswersAddressNotAllowed()
    {
        var server = StartServer();
        _resolver.Answer("warehouse.example.com", IPAddress.Loopback);
        var gateway = GatewayOf(allowPrivateAddresses: false, new Uri($"http://warehouse.example.com:{server.Port}/api/"));

        var result = await gateway.RequestReleaseAsync(new StockReservationId(TestIds.Next()), "product-1", 1, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("WarehouseGatewayAddressNotAllowed", result.Error!.Key);
        Assert.Equal(HttpStatusCode.BadGateway, result.Error.StatusCode);
        Assert.Equal(0, server.Connections);
        Assert.Equal(1, _resolver.Lookups);
    }

    // The switch is for a developer's stub on the local machine: the same host is then connected to, at the address that was checked.
    [Fact]
    public async Task Send_AllowPrivateAddresses_ConnectsToTheResolvedAddress()
    {
        var server = StartServer();
        _resolver.Answer("stub.internal.test", IPAddress.Loopback);
        var gateway = GatewayOf(allowPrivateAddresses: true, new Uri($"http://stub.internal.test:{server.Port}/api/"));

        var result = await gateway.RequestReleaseAsync(new StockReservationId(TestIds.Next()), "product-1", 1, CancellationToken.None);

        Assert.Equal("WarehouseGatewayMalformedResponse", result.Error!.Key); // the stub answered 200 with no reference
        Assert.Equal(1, server.Connections);
        Assert.Equal(1, _resolver.Lookups);
    }

    // The redirect is not followed, so the caller gets the 302 as a failed call.
    [Fact]
    public async Task Send_RedirectToAnInternalAddress_IsNotFollowed()
    {
        var internalServer = StartServer();
        var warehouse = StartServer("302 Found", $"http://internal.test:{internalServer.Port}/secret");
        _resolver.Answer("stub.internal.test", IPAddress.Loopback);
        _resolver.Answer("internal.test", IPAddress.Loopback);
        var gateway = GatewayOf(allowPrivateAddresses: true, new Uri($"http://stub.internal.test:{warehouse.Port}/api/"));

        var result = await gateway.RequestReleaseAsync(new StockReservationId(TestIds.Next()), "product-1", 1, CancellationToken.None);

        Assert.Equal("WarehouseGatewayCallFailed", result.Error!.Key);
        Assert.Equal(302, result.Error.Value);
        Assert.Equal(1, warehouse.Connections);
        Assert.Equal(0, internalServer.Connections);
    }
}
