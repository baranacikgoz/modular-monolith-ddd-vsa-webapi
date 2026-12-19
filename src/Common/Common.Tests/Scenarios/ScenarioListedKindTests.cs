using Common.Domain.Outbound;
using Common.Domain.ResultMonad;
using Common.InterModuleRequests.Contracts;
using Inventory.Application.Gateway;
using MassTransit;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     The kinds of a mark besides a plain call: a message put straight on the bus, and a factory whose products are
///     recorded as the interfaces they are.
/// </summary>
public sealed class ScenarioListedKindTests : IDisposable
{
    private const string Entry = "POST /v1/bookings/{bookingItemId}/cancel";

    private readonly string _root = Path.Combine(Path.GetTempPath(), "scenario-kinds-" + Guid.NewGuid().ToString("N"), "scenarios");

    public void Dispose()
    {
        var parent = Path.GetDirectoryName(_root)!;
        if (Directory.Exists(parent))
        {
            Directory.Delete(parent, recursive: true);
        }
    }

    [Outbound(OutboundKind.Publishes)]
    public interface IShopBus
    {
        Task Publish(object message, CancellationToken cancellationToken);

        Task Publish<T>(T message, CancellationToken cancellationToken)
            where T : class;

        Task Publish<T>(object values, CancellationToken cancellationToken)
            where T : class;

        [StaysInProcess("Answers from what the fake holds.")]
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

    [Outbound(OutboundKind.Calls)]
    public interface IShopGateway
    {
        Task SendAsync(string to);

        [StaysInProcess("Answers from what the fake holds.")]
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

    [OutboundFactory]
    public interface IShopGatewayFactory
    {
        IShopGateway Build();

        Task<IShopGateway> BuildLater();

        Result<IShopGateway> Make(bool fail);

        [StaysInProcess("Answers from what the fake holds.")]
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
        OutboundRecording.Wrap(services, OutboundTypes.Read());
        return (log, services.BuildServiceProvider());
    }

    private Task<string> ScenarioTextAsync()
    {
        return File.ReadAllTextAsync(
            Path.Combine(_root, "Shop.Tests", ScenarioStore.FileName(Entry)), TestContext.Current.CancellationToken);
    }

    [Fact]
    public void Of_EveryKindOfMark_HasARecorderKind()
    {
        Assert.All(Enum.GetValues<OutboundKind>(), kind => Assert.NotNull(MarkedKind.Of(kind)));
    }

    [Theory]
    [InlineData(typeof(IPublishEndpoint), "NotedCalls")]
    [InlineData(typeof(IGroupManager), "NotedCalls")]
    [InlineData(typeof(IInterModuleRequestClient<,>), "RequestClientKind")]
    [InlineData(typeof(IWarehouseGatewayFactory), "FactoryKind")]
    [InlineData(typeof(IWarehouseGateway), "NotedCalls")]
    public void Read_MarksOfTheRepository_GiveEachWayOutItsKind(Type type, string kind)
    {
        Assert.True(OutboundTypes.Read().TryGet(type, out var marked));
        Assert.Equal(kind, marked.ToString());
    }

    [Fact]
    public void Read_TheBus_IsAPublishAndTheGroupsAreACall()
    {
        var types = OutboundTypes.Read();

        Assert.True(types.TryGet(typeof(IPublishEndpoint), out var bus));
        Assert.Same(MarkedKind.Publish, bus);
        Assert.True(types.TryGet(typeof(IGroupManager), out var groups));
        Assert.Same(MarkedKind.Call, groups);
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
    public async Task Factory_ProductOfAMethod_IsRecordedAsTheMarkedInterface()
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
    public async Task Factory_ProductInsideATask_IsRecordedAsTheMarkedInterface()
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
    public async Task Factory_ProductInsideASuccessfulResult_IsRecordedAsTheMarkedInterface()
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
    public async Task Factory_MethodThatStaysInTheProcess_HandsBackTheObjectAsItIs()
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
