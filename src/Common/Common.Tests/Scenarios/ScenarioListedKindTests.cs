using Common.Domain.ResultMonad;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     The kinds of an effect path list entry besides a plain call: a message put straight on the bus, and a factory whose
///     products are recorded as the interfaces they are.
/// </summary>
public sealed class ScenarioListedKindTests : IDisposable
{
    private const string Entry = "POST /v1/bookings/{bookingItemId}/cancel";

    private const string List = """
        { "effectPaths": [
          { "type": "IShopBus", "kind": "publishes", "methods": [ "Publish" ] },
          { "type": "IShopGateway", "kind": "calls", "methods": [ "SendAsync" ] },
          { "type": "IShopGatewayFactory", "kind": "creates", "methods": [ "Build", "BuildLater", "Make" ] } ] }
        """;

    private readonly string _root = Path.Combine(Path.GetTempPath(), "scenario-kinds-" + Guid.NewGuid().ToString("N"), "scenarios");

    public void Dispose()
    {
        var parent = Path.GetDirectoryName(_root)!;
        if (Directory.Exists(parent))
        {
            Directory.Delete(parent, recursive: true);
        }
    }

    public interface IShopBus
    {
        Task Publish(object message, CancellationToken cancellationToken);

        Task Publish<T>(T message, CancellationToken cancellationToken)
            where T : class;

        Task Publish<T>(object values, CancellationToken cancellationToken)
            where T : class;

        int Count();
    }

    public sealed record ContactResolved(string Phone);

    public sealed record SlotReleased(int Count);

    private sealed class ShopBus : IShopBus
    {
        public List<object> Sent { get; } = [];

        public Task Publish(object message, CancellationToken cancellationToken)
        {
            Sent.Add(message);
            return Task.CompletedTask;
        }

        public Task Publish<T>(T message, CancellationToken cancellationToken)
            where T : class
        {
            Sent.Add(message);
            return Task.CompletedTask;
        }

        public Task Publish<T>(object values, CancellationToken cancellationToken)
            where T : class
        {
            Sent.Add(values);
            return Task.CompletedTask;
        }

        public int Count()
        {
            return Sent.Count;
        }
    }

    public interface IShopGateway
    {
        Task SendAsync(string to);

        Task<int> CountAsync();
    }

    private sealed class ShopGateway : IShopGateway
    {
        public List<string> Sent { get; } = [];

        public Task SendAsync(string to)
        {
            Sent.Add(to);
            return Task.CompletedTask;
        }

        public Task<int> CountAsync()
        {
            return Task.FromResult(Sent.Count);
        }
    }

    public interface IShopGatewayFactory
    {
        IShopGateway Build();

        Task<IShopGateway> BuildLater();

        Result<IShopGateway> Make(bool fail);

        IShopGateway Other();
    }

    private sealed class ShopGatewayFactory(ShopGateway gateway) : IShopGatewayFactory
    {
        public IShopGateway Build()
        {
            return gateway;
        }

        public Task<IShopGateway> BuildLater()
        {
            return Task.FromResult<IShopGateway>(gateway);
        }

        public Result<IShopGateway> Make(bool fail)
        {
            return fail ? new Error { Key = "refused" } : Result<IShopGateway>.Success(gateway);
        }

        public IShopGateway Other()
        {
            return gateway;
        }
    }

    private (ScenarioLog Log, ServiceProvider Provider) Host(Action<IServiceCollection> register)
    {
        var log = new ScenarioLog(connectionString: null, new ScenarioStore(_root, update: true));
        var services = new ServiceCollection();
        services.AddSingleton(log);
        register(services);
        OutboundRecording.Wrap(services, OutboundCallList.Parse(List));
        return (log, services.BuildServiceProvider());
    }

    private Task<string> ScenarioTextAsync()
    {
        return File.ReadAllTextAsync(
            Path.Combine(_root, "Shop.Tests", ScenarioStore.FileName(Entry)), TestContext.Current.CancellationToken);
    }

    [Fact]
    public void List_WithAKindNobodyKnows_IsRefused()
    {
        var exception = Assert.Throws<InvalidDataException>(() => OutboundCallList.Parse(
            """{ "effectPaths": [ { "type": "IFoo", "kind": "teleports", "methods": [ "Go" ] } ] }"""));

        Assert.Contains("teleports", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void List_WhereATypeIsListedAsTwoKinds_IsRefused()
    {
        Assert.Throws<InvalidDataException>(() => OutboundCallList.Parse(
            """{ "effectPaths": [ { "type": "IFoo", "kind": "sends", "methods": [ "Go" ] } ] }""",
            """{ "effectPaths": [ { "type": "IFoo", "kind": "publishes", "methods": [ "Go" ] } ] }"""));
    }

    [Fact]
    public void List_OfTheRepository_NamesTheBusTheRequestClientAndTheWarehouseFactoryWithTheirKinds()
    {
        var list = OutboundCallList.OfRepository;

        Assert.True(list.TryGet("IPublishEndpoint", out var bus));
        Assert.Equal(ListedKind.Publish, bus.Kind);
        Assert.True(list.TryGet("IInterModuleRequestClient", out var client));
        Assert.Equal(ListedKind.Request, client.Kind);
        Assert.True(list.TryGet("IWarehouseGatewayFactory", out var factory));
        Assert.Equal(ListedKind.Factory, factory.Kind);
        Assert.True(list.TryGet("IWarehouseGateway", out var gateway));
        Assert.Equal(ListedKind.Call, gateway.Kind);
    }

    [Fact]
    public async Task Publish_OfAnEventInsideAnAct_IsNotedAmongTheIntegrationEventsByItsTypeAndPassedOn()
    {
        var bus = new ShopBus();
        var (log, provider) = Host(s => s.AddSingleton<IShopBus>(bus));

        using (log.Begin("Shop.Tests", "T"))
        {
            await provider.GetRequiredService<IShopBus>().Publish(new ContactResolved("1"), CancellationToken.None);
            await provider.GetRequiredService<IShopBus>().Publish(new SlotReleased(1), CancellationToken.None);
            log.NoteRequest(Entry, 204, null);
        }

        Assert.Equal(2, bus.Sent.Count);
        Assert.Empty(log.Drain());
        var text = await ScenarioTextAsync();
        Assert.Contains("""["ContactResolved","SlotReleased"]""", Compact(text), StringComparison.Ordinal);
        Assert.DoesNotContain("IShopBus", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Publish_ThroughTheGenericOverload_IsNamedByTheRuntimeTypeOfTheMessage()
    {
        var (log, provider) = Host(s => s.AddSingleton<IShopBus>(new ShopBus()));

        using (log.Begin("Shop.Tests", "T"))
        {
            await provider.GetRequiredService<IShopBus>().Publish<ContactResolved>(new ContactResolved("1"), CancellationToken.None);
            log.NoteRequest(Entry, 204, null);
        }

        Assert.Contains("ContactResolved", await ScenarioTextAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Publish_ByValues_IsNamedByTheTypeArgumentBecauseTheValuesAreNoMessage()
    {
        var (log, provider) = Host(s => s.AddSingleton<IShopBus>(new ShopBus()));

        using (log.Begin("Shop.Tests", "T"))
        {
            await provider.GetRequiredService<IShopBus>().Publish<SlotReleased>(new { Count = 1 }, CancellationToken.None);
            log.NoteRequest(Entry, 204, null);
        }

        var text = await ScenarioTextAsync();
        Assert.Contains("SlotReleased", text, StringComparison.Ordinal);
        Assert.DoesNotContain("AnonymousType", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Publish_WhileNoActIsOpen_IsPassedOnAndNotNoted()
    {
        var bus = new ShopBus();
        var (log, provider) = Host(s => s.AddSingleton<IShopBus>(bus));

        await provider.GetRequiredService<IShopBus>().Publish(new ContactResolved("1"), CancellationToken.None);

        Assert.Single(bus.Sent);
        Assert.Null(log.Current);
    }

    [Fact]
    public async Task Publish_AlongsideOutboxRows_IsWrittenAfterThemAndSorted()
    {
        var (log, provider) = Host(s => s.AddSingleton<IShopBus>(new ShopBus()));

        using (log.Begin("Shop.Tests", "T"))
        {
            await provider.GetRequiredService<IShopBus>().Publish(new SlotReleased(1), CancellationToken.None);
            await provider.GetRequiredService<IShopBus>().Publish(new ContactResolved("1"), CancellationToken.None);
            log.NoteRequest(Entry, 204, null);
        }

        Assert.Contains("""["ContactResolved","SlotReleased"]""", Compact(await ScenarioTextAsync()), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Factory_ProductOfAListedMethod_IsRecordedAsTheListedInterface()
    {
        var gateway = new ShopGateway();
        var (log, provider) = Host(s =>
        {
            s.AddSingleton(gateway);
            s.AddSingleton<IShopGatewayFactory, ShopGatewayFactory>();
        });

        using (log.Begin("Shop.Tests", "T"))
        {
            await provider.GetRequiredService<IShopGatewayFactory>().Build().SendAsync("a");
            log.NoteRequest(Entry, 204, null);
        }

        Assert.Equal(["a"], gateway.Sent);
        Assert.Contains("IShopGateway.SendAsync", await ScenarioTextAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Factory_ProductInsideATask_IsRecordedAsTheListedInterface()
    {
        var (log, provider) = Host(s =>
        {
            s.AddSingleton<ShopGateway>();
            s.AddSingleton<IShopGatewayFactory, ShopGatewayFactory>();
        });

        using (log.Begin("Shop.Tests", "T"))
        {
            var made = await provider.GetRequiredService<IShopGatewayFactory>().BuildLater();
            await made.SendAsync("a");
            log.NoteRequest(Entry, 204, null);
        }

        Assert.Contains("IShopGateway.SendAsync", await ScenarioTextAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Factory_ProductInsideASuccessfulResult_IsRecordedAsTheListedInterface()
    {
        var (log, provider) = Host(s =>
        {
            s.AddSingleton<ShopGateway>();
            s.AddSingleton<IShopGatewayFactory, ShopGatewayFactory>();
        });

        using (log.Begin("Shop.Tests", "T"))
        {
            var made = provider.GetRequiredService<IShopGatewayFactory>().Make(fail: false);
            Assert.False(made.IsFailure);
            await made.Value!.SendAsync("a");
            log.NoteRequest(Entry, 204, null);
        }

        Assert.Contains("IShopGateway.SendAsync", await ScenarioTextAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public void Factory_FailedResult_IsHandedBackAsTheFactoryBuiltIt()
    {
        var (_, provider) = Host(s =>
        {
            s.AddSingleton<ShopGateway>();
            s.AddSingleton<IShopGatewayFactory, ShopGatewayFactory>();
        });

        var made = provider.GetRequiredService<IShopGatewayFactory>().Make(fail: true);

        Assert.True(made.IsFailure);
        Assert.Equal("refused", made.Error!.Key);
    }

    [Fact]
    public async Task Factory_MethodTheListDoesNotName_HandsBackTheObjectAsItIs()
    {
        var gateway = new ShopGateway();
        var (log, provider) = Host(s =>
        {
            s.AddSingleton(gateway);
            s.AddSingleton<IShopGatewayFactory, ShopGatewayFactory>();
        });

        using (log.Begin("Shop.Tests", "T"))
        {
            var other = provider.GetRequiredService<IShopGatewayFactory>().Other();
            Assert.Same(gateway, other);
            await other.SendAsync("a");
            log.NoteRequest(Entry, 204, null);
        }

        Assert.DoesNotContain("IShopGateway", await ScenarioTextAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public void Factory_UnwrapOfTheStandIn_ReturnsTheFactoryBehindIt()
    {
        var factory = new ShopGatewayFactory(new ShopGateway());
        var (_, provider) = Host(s => s.AddSingleton<IShopGatewayFactory>(factory));

        var standIn = provider.GetRequiredService<IShopGatewayFactory>();

        Assert.NotSame(factory, standIn);
        Assert.Same(factory, ScenarioActs.Unwrap(standIn));
    }

    [Fact]
    public void Factory_ThatFails_ThrowsTheSameException()
    {
        var (_, provider) = Host(s => s.AddSingleton<IShopGatewayFactory, ThrowingFactory>());

        var exception = Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IShopGatewayFactory>().Build());

        Assert.Equal("no connection", exception.Message);
    }

    private sealed class ThrowingFactory : IShopGatewayFactory
    {
        public IShopGateway Build()
        {
            throw new InvalidOperationException("no connection");
        }

        public Task<IShopGateway> BuildLater()
        {
            throw new InvalidOperationException("no connection");
        }

        public Result<IShopGateway> Make(bool fail)
        {
            throw new InvalidOperationException("no connection");
        }

        public IShopGateway Other()
        {
            throw new InvalidOperationException("no connection");
        }
    }

    private static string Compact(string json)
    {
        return string.Concat(json.Where(c => !char.IsWhiteSpace(c)));
    }
}
