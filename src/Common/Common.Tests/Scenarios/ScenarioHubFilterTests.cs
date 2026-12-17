using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Routing.Patterns;
using Microsoft.AspNetCore.SignalR;
using NSubstitute;
using Xunit;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     The hub filter of the recorder: the hub method that runs is the entry point of the open act, the groups it uses are
///     recorded as the effect path list says, and a test that drives a connection is told when the hub has finished.
/// </summary>
public sealed class ScenarioHubFilterTests : IDisposable
{
    private const string Project = "Shop.Tests";

    private const string List = """
        { "effectPaths": [ { "type": "IGroupManager", "kind": "stores", "methods": [ "AddToGroupAsync", "RemoveFromGroupAsync" ] } ] }
        """;

    private readonly string _root = Path.Combine(Path.GetTempPath(), "scenario-hubs-" + Guid.NewGuid().ToString("N"), "scenarios");
    private readonly ScenarioLog _log;
    private readonly HubLifecycle _lifecycle = new();
    private readonly ScenarioHubFilter _filter;
    private readonly HubCallerContext _caller = Substitute.For<HubCallerContext>();

    public ScenarioHubFilterTests()
    {
        _log = new ScenarioLog(connectionString: null, new ScenarioStore(_root, update: true));
        _filter = new ScenarioHubFilter(_log, _lifecycle, OutboundCallList.Parse(List));
    }

    public void Dispose()
    {
        _lifecycle.Dispose();
        var parent = Path.GetDirectoryName(_root)!;
        if (Directory.Exists(parent))
        {
            Directory.Delete(parent, recursive: true);
        }
    }

    public sealed class ShopHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            await Groups.AddToGroupAsync("connection", "shoppers");
            await base.OnConnectedAsync();
        }

        public async Task Leave()
        {
            await Groups.RemoveFromGroupAsync("connection", "shoppers");
        }
    }

    public sealed class FailingHub : Hub
    {
        public override Task OnConnectedAsync()
        {
            throw new HubException("refused");
        }
    }

    private sealed class FakeGroups : IGroupManager
    {
        public List<string> Calls { get; } = [];

        public Task AddToGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default)
        {
            Calls.Add($"add {groupName}");
            return Task.CompletedTask;
        }

        public Task RemoveFromGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default)
        {
            Calls.Add($"remove {groupName}");
            return Task.CompletedTask;
        }
    }

    private static T Hub<T>(FakeGroups groups) where T : Hub, new()
    {
        return new T { Groups = groups };
    }

    private Task<string> ScenarioTextAsync(string entry)
    {
        return File.ReadAllTextAsync(Path.Combine(_root, Project, ScenarioStore.FileName(entry)), TestContext.Current.CancellationToken);
    }

    private HubLifetimeContext Lifetime(Hub hub)
    {
        return new HubLifetimeContext(_caller, Substitute.For<IServiceProvider>(), hub);
    }

    [Fact]
    public async Task OnConnectedAsync_InsideAnAct_NamesTheHubMethodAndNotesTheGroupItJoins()
    {
        var groups = new FakeGroups();
        var hub = Hub<ShopHub>(groups);

        using (_log.Begin(Project, "T"))
        {
            await _filter.OnConnectedAsync(Lifetime(hub), context => context.Hub.OnConnectedAsync());
        }

        Assert.Empty(_log.Drain());
        Assert.Equal(["add shoppers"], groups.Calls);
        var text = await ScenarioTextAsync($"hub {typeof(ShopHub).FullName}.OnConnectedAsync");
        Assert.Contains("IGroupManager.AddToGroupAsync", text, StringComparison.Ordinal);
        Assert.Single(Directory.GetFiles(Path.Combine(_root, Project)));
    }

    [Fact]
    public async Task OnDisconnectedAsync_InsideAnAct_NamesTheHubMethod()
    {
        var hub = Hub<ShopHub>(new FakeGroups());

        using (_log.Begin(Project, "T"))
        {
            await _filter.OnDisconnectedAsync(Lifetime(hub), null, (context, exception) => context.Hub.OnDisconnectedAsync(exception));
        }

        Assert.Empty(_log.Drain());
        Assert.Contains("OnDisconnectedAsync", Assert.Single(Directory.GetFiles(Path.Combine(_root, Project))), StringComparison.Ordinal);
    }

    [Fact]
    public async Task InvokeMethodAsync_InsideAnAct_NamesTheHubMethodThatTheClientCalled()
    {
        var groups = new FakeGroups();
        var hub = Hub<ShopHub>(groups);
        var method = typeof(ShopHub).GetMethod(nameof(ShopHub.Leave))!;
        var invocation = new HubInvocationContext(_caller, Substitute.For<IServiceProvider>(), hub, method, []);

        using (_log.Begin(Project, "T"))
        {
            await _filter.InvokeMethodAsync(invocation, async context =>
            {
                await ((ShopHub)context.Hub).Leave();
                return null;
            });
        }

        Assert.Empty(_log.Drain());
        Assert.Equal(["remove shoppers"], groups.Calls);
        Assert.Contains("IGroupManager.RemoveFromGroupAsync", await ScenarioTextAsync($"hub {typeof(ShopHub).FullName}.Leave"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task OnConnectedAsync_OutsideAnAct_PassesTheCallOnAndWritesNothing()
    {
        var groups = new FakeGroups();
        var hub = Hub<ShopHub>(groups);

        await _filter.OnConnectedAsync(Lifetime(hub), context => context.Hub.OnConnectedAsync());

        Assert.Equal(["add shoppers"], groups.Calls);
        Assert.Empty(_log.Drain());
        Assert.False(Directory.Exists(_root));
    }

    [Fact]
    public async Task OnConnectedAsync_OfAHubThatRefuses_TellsTheTestThatTheHubIsDoneAndLetsTheErrorThrough()
    {
        var hub = Hub<FailingHub>(new FakeGroups());

        await Assert.ThrowsAsync<HubException>(() => _filter.OnConnectedAsync(Lifetime(hub), context => context.Hub.OnConnectedAsync()));

        await _lifecycle.WaitConnectedAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task OnDisconnectedAsync_TellsTheTestThatTheHubIsDone()
    {
        var hub = Hub<ShopHub>(new FakeGroups());

        await _filter.OnDisconnectedAsync(Lifetime(hub), null, (context, exception) => context.Hub.OnDisconnectedAsync(exception));

        await _lifecycle.WaitDisconnectedAsync(TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData("/hubs/shop", true)]
    [InlineData("/hubs/shop/negotiate", false)]
    public void Carries_HubEndpoint_IsTheTransportOfTheHubUnlessItIsTheNegotiation(string pattern, bool transport)
    {
        var endpoint = new RouteEndpoint(
            _ => Task.CompletedTask, RoutePatternFactory.Parse(pattern), 0, new EndpointMetadataCollection(new HubMetadata(typeof(ShopHub))), "hub");

        Assert.Equal(transport, HubTransport.Carries(endpoint));
    }

    [Fact]
    public void Carries_EndpointOfNoHub_IsNoTransport()
    {
        var endpoint = new RouteEndpoint(_ => Task.CompletedTask, RoutePatternFactory.Parse("/v1/shops"), 0, EndpointMetadataCollection.Empty, "shops");

        Assert.False(HubTransport.Carries(endpoint));
    }
}
