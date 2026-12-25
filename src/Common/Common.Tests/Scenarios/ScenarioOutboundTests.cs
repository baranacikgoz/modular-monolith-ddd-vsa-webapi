using System.Text.Json;
using Common.Application.Storage;
using Common.Domain.Outbound;
using Common.Domain.ResultMonad;
using Common.Infrastructure.Resiliency;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using Xunit;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>The stand-in the scenario recorder puts in front of the marked interfaces.</summary>
public sealed class ScenarioOutboundTests : IDisposable
{
    private const string Entry = "POST /v1/bookings/{bookingItemId}/cancel";

    private readonly string _root = Path.Combine(Path.GetTempPath(), "scenario-outbound-" + Guid.NewGuid().ToString("N"), "scenarios");

    public void Dispose()
    {
        var parent = Path.GetDirectoryName(_root)!;
        if (Directory.Exists(parent))
        {
            Directory.Delete(parent, recursive: true);
        }
    }

    [Outbound(OutboundKind.Sends)]
    public interface IShopSender
    {
        Task SendAsync(string to);
        [StaysInProcess("Answers from what the fake holds.")]
        Task<int> CountAsync();
        void Fail();
    }

    /// <summary>A gateway that answers what the caller hands it, as a test's fake answers what the test arranged.</summary>
    [Outbound(OutboundKind.Calls)]
    public interface IShopGateway
    {
        Result Judge(Result answer);
        Task<Result> AskAsync(Result answer);
        ValueTask<Result<int>> AskCountAsync(Result<int> answer);
        Task OpenAsync(Exception failure);
        ValueTask CloseAsync(Exception failure);
        Task<int> CountAsync(Exception failure);
    }

    private sealed class ShopGateway : IShopGateway
    {
        public Result Judge(Result answer) => answer;

        public Task<Result> AskAsync(Result answer) => Task.FromResult(answer);

        public ValueTask<Result<int>> AskCountAsync(Result<int> answer) => ValueTask.FromResult(answer);

        public Task OpenAsync(Exception failure) => Task.FromException(failure);

        public ValueTask CloseAsync(Exception failure) => ValueTask.FromException(failure);

        public Task<int> CountAsync(Exception failure) => Task.FromException<int>(failure);
    }

    private sealed class ShopSender : IShopSender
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

        public void Fail()
        {
            throw new InvalidOperationException("the provider is down");
        }
    }

    private Task<string> ScenarioTextAsync()
    {
        return File.ReadAllTextAsync(
            Path.Combine(_root, "Shop.Tests", ScenarioStore.FileName(Entry)), TestContext.Current.CancellationToken);
    }

    private (ScenarioLog Log, ServiceProvider Provider) Host(Action<IServiceCollection> register)
    {
        var log = new ScenarioLog(new ScenarioStore(_root, update: true));
        var services = new ServiceCollection();
        services.AddSingleton(log);
        register(services);
        OutboundRecording.Wrap(services, OutboundTypes.Read());
        return (log, services.BuildServiceProvider());
    }

    [Fact]
    public async Task Call_OfAMethodThatLeavesInsideAnAct_IsNotedAndPassedOn()
    {
        var sender = new ShopSender();
        var (log, provider) = Host(s => s.AddSingleton<IShopSender>(sender));

        using (log.Begin("Shop.Tests", "T"))
        {
            await provider.GetRequiredService<IShopSender>().SendAsync("a");
            log.NoteRequest(Entry, 204, null);
        }

        Assert.Equal(["a"], sender.Sent);
        Assert.Contains("IShopSender.SendAsync", await ScenarioTextAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Call_OfAMethodThatStaysInTheProcess_IsPassedOnAndNotNoted()
    {
        var sender = new ShopSender();
        var (log, provider) = Host(s => s.AddSingleton<IShopSender>(sender));

        using (log.Begin("Shop.Tests", "T"))
        {
            await provider.GetRequiredService<IShopSender>().CountAsync();
            log.NoteRequest(Entry, 204, null);
        }

        Assert.DoesNotContain("IShopSender", await ScenarioTextAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Call_WhileNoActIsOpen_IsPassedOnAndNotNoted()
    {
        var sender = new ShopSender();
        var (log, provider) = Host(s => s.AddSingleton<IShopSender>(sender));

        await provider.GetRequiredService<IShopSender>().SendAsync("a");

        Assert.Equal(["a"], sender.Sent);
        Assert.Null(log.Current);
    }

    [Theory]
    [InlineData("result")]
    [InlineData("task")]
    [InlineData("value task")]
    public async Task Call_AnsweredWithAFailedResultMadeBeforeTheAct_IsARefusalOfTheAct(string shape)
    {
        var (log, provider) = Host(s => s.AddSingleton<IShopGateway, ShopGateway>());
        var failed = Result.Failure(new Error { Key = "ShopClosed" });
        var failedCount = Result<int>.Failure(new Error { Key = "ShopClosed" });

        using (log.Begin("Shop.Tests", "T"))
        {
            var gateway = provider.GetRequiredService<IShopGateway>();
            var answer = shape switch
            {
                "result" => (IResult)gateway.Judge(failed),
                "task" => await gateway.AskAsync(failed),
                _ => await gateway.AskCountAsync(failedCount)
            };
            Assert.Equal("ShopClosed", answer.Error!.Key);
            log.NoteRequest(Entry, 204, null);
        }

        using var file = JsonDocument.Parse(await ScenarioTextAsync());
        Assert.Equal(
            ["ShopClosed"],
            file.RootElement.GetProperty("scenarios")[0].GetProperty("refusals").EnumerateArray().Select(key => key.GetString()));
    }

    [Theory]
    [InlineData("task")]
    [InlineData("value task")]
    [InlineData("task with an answer")]
    public async Task Call_ThatEndsInAnOutage_IsARefusalOfTheAct(string shape)
    {
        var (log, provider) = Host(s => s.AddSingleton<IShopGateway, ShopGateway>());
        var outage = new DependencyOutageException(new Error { Key = "ShopUnavailable" }, new TimeoutException("no answer in time"));

        using (log.Begin("Shop.Tests", "T"))
        {
            var gateway = provider.GetRequiredService<IShopGateway>();
            var thrown = await Assert.ThrowsAsync<DependencyOutageException>(() => shape switch
            {
                "task" => gateway.OpenAsync(outage),
                "value task" => gateway.CloseAsync(outage).AsTask(),
                _ => gateway.CountAsync(outage)
            });
            Assert.Same(outage, thrown);
            log.NoteRequest(Entry, 204, null);
        }

        using var file = JsonDocument.Parse(await ScenarioTextAsync());
        Assert.Equal(
            ["ShopUnavailable"],
            file.RootElement.GetProperty("scenarios")[0].GetProperty("refusals").EnumerateArray().Select(key => key.GetString()));
    }

    [Fact]
    public void Call_ThatThrows_ThrowsTheSameException()
    {
        var (_, provider) = Host(s => s.AddSingleton<IShopSender, ShopSender>());

        var exception = Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<IShopSender>().Fail());

        Assert.Equal("the provider is down", exception.Message);
    }

    [Fact]
    public void Registration_ByType_KeepsItsLifetime()
    {
        var (_, provider) = Host(s => s.AddScoped<IShopSender, ShopSender>());

        using var first = provider.CreateScope();
        using var second = provider.CreateScope();

        Assert.Same(first.ServiceProvider.GetRequiredService<IShopSender>(), first.ServiceProvider.GetRequiredService<IShopSender>());
        Assert.NotSame(first.ServiceProvider.GetRequiredService<IShopSender>(), second.ServiceProvider.GetRequiredService<IShopSender>());
    }

    [Fact]
    public void Registration_ByFactory_BuildsTheServiceOncePerLifetime()
    {
        var built = 0;
        var (_, provider) = Host(s => s.AddSingleton<IShopSender>(_ =>
        {
            built++;
            return new ShopSender();
        }));

        provider.GetRequiredService<IShopSender>();
        provider.GetRequiredService<IShopSender>();

        Assert.Equal(1, built);
    }

    [Fact]
    public void Registration_OfAnUnmarkedInterface_IsLeftAsItIs()
    {
        var (_, provider) = Host(s => s.AddSingleton<IDisposable, Unlisted2>());

        Assert.IsType<Unlisted2>(provider.GetRequiredService<IDisposable>());
    }

    [Fact]
    public void Registration_WithAKey_IsLeftAsItIs()
    {
        var (_, provider) = Host(s => s.AddKeyedSingleton<IShopSender, ShopSender>("warehouse"));

        Assert.IsType<ShopSender>(provider.GetRequiredKeyedService<IShopSender>("warehouse"));
    }

    [Fact]
    public async Task Call_ThroughADecoratorOverAKeyedService_IsNotedOnce()
    {
        // The shape a decorator library registers: the decorated service under a key, the decorator unkeyed in front of it.
        var (log, provider) = Host(s =>
        {
            s.AddKeyedSingleton<IShopSender, ShopSender>("decorated");
            s.AddSingleton<IShopSender>(p => new CountingShopSender(p.GetRequiredKeyedService<IShopSender>("decorated")));
        });

        using (log.Begin("Shop.Tests", "T"))
        {
            await provider.GetRequiredService<IShopSender>().SendAsync("a");
            log.NoteRequest(Entry, 204, null);
        }

        var text = await ScenarioTextAsync();
        var first = text.IndexOf("IShopSender.SendAsync", StringComparison.Ordinal);
        Assert.True(first >= 0, text);
        Assert.Equal(-1, text.IndexOf("IShopSender.SendAsync", first + 1, StringComparison.Ordinal));
    }

    private sealed class CountingShopSender(IShopSender inner) : IShopSender
    {
        public Task SendAsync(string to)
        {
            return inner.SendAsync(to);
        }

        public Task<int> CountAsync()
        {
            return inner.CountAsync();
        }

        public void Fail()
        {
            inner.Fail();
        }
    }

    [Fact]
    public void Unwrap_OfTheStandIn_ReturnsTheServiceBehindIt()
    {
        var sender = new ShopSender();
        var (_, provider) = Host(s => s.AddSingleton<IShopSender>(sender));

        var standIn = provider.GetRequiredService<IShopSender>();

        Assert.NotSame(sender, standIn);
        Assert.Same(sender, ScenarioActs.Unwrap(standIn));
    }

    [Fact]
    public void Unwrap_OfAServiceThatIsNoStandIn_ReturnsItAsItIs()
    {
        var sender = new ShopSender();

        Assert.Same(sender, ScenarioActs.Unwrap<IShopSender>(sender));
    }

    [Fact]
    public void Leaves_MethodOfAMarkedInterface_IsTrueUnlessItSaysItStays()
    {
        var types = OutboundTypes.Read();

        Assert.True(types.Leaves(typeof(IPublicObjectStore).GetMethod(nameof(IPublicObjectStore.UploadAsync))!));
        Assert.False(types.Leaves(typeof(IPublicObjectStore).GetMethod(nameof(IPublicObjectStore.GetPublicUrl))!));
    }

    private sealed class Unlisted2 : IDisposable
    {
        public void Dispose()
        {
            // Nothing to release: the class only stands for a registration that carries no mark.
        }
    }
}

/// <summary>
///     The stand-in must also reach a registration that a derived factory replaces, which is the way every module's test
///     factory swaps a real store or gateway for a fake.
/// </summary>
[Collection("IntegrationTestCollection")]
public sealed class ScenarioOutboundHostTests
{
    [Fact]
    public async Task Host_WhoseFactoryReplacesAListedService_HandsOutTheStandInOfTheReplacement()
    {
        var fake = Substitute.For<IPrivateObjectStore>();

        await using var factory = new ReplacingFactory(fake);
        await factory.InitializeAsync();

        var resolved = factory.Services.GetRequiredService<IPrivateObjectStore>();

        Assert.IsAssignableFrom<IPrivateObjectStore>(resolved);
        Assert.NotSame(fake, resolved);
        Assert.Same(fake, ScenarioActs.Unwrap(resolved));
    }

    private sealed class ReplacingFactory(IPrivateObjectStore fake) : IntegrationTestFactory
    {
        protected override string[] GetActiveModules()
        {
            return ["Outbox"];
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IPrivateObjectStore>();
                services.AddSingleton<IPrivateObjectStore>(fake);
            });
        }
    }
}
