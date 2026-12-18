using Common.InterModuleRequests.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     The request client under the recorder: a request that code sends inside an entry point is one of its effects, and a
///     request that the test sends as its act makes the handler that answers it the entry point.
/// </summary>
public sealed class ScenarioRequestTests : IDisposable
{
    private const string Project = "Shop.Tests";
    private const string Entry = "POST /v1/bookings/{bookingItemId}/cancel";

    private const string List = """
        { "effectPaths": [ { "type": "IInterModuleRequestClient", "kind": "requests", "methods": [ "SendAsync" ] } ] }
        """;

    private readonly string _root = Path.Combine(Path.GetTempPath(), "scenario-requests-" + Guid.NewGuid().ToString("N"), "scenarios");

    public void Dispose()
    {
        var parent = Path.GetDirectoryName(_root)!;
        if (Directory.Exists(parent))
        {
            Directory.Delete(parent, recursive: true);
        }
    }

    internal sealed record LookupRequest(int Key) : IInterModuleRequest<LookupResponse>;

    internal sealed class LookupResponse;

    internal sealed record NoticeRequest(int Key) : IInterModuleRequest<NoticeResponse>;

    internal sealed class NoticeResponse;

    internal sealed record StrayRequest(int Key) : IInterModuleRequest<StrayResponse>;

    internal sealed class StrayResponse;

    internal sealed class LookupHandler : InterModuleRequestHandler<LookupRequest, LookupResponse>
    {
        public override Task<LookupResponse> HandleAsync(LookupRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new LookupResponse());
        }
    }

    internal sealed class NoticeHandler : InterModuleRequestHandler<NoticeRequest, NoticeResponse>
    {
        public override Task<NoticeResponse> HandleAsync(NoticeRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new NoticeResponse());
        }
    }

    /// <summary>The bus: answers every request, and lets the handler of one request send another while it runs.</summary>
    internal sealed class Bus<TRequest, TResponse>(IServiceProvider provider) : IInterModuleRequestClient<TRequest, TResponse>
        where TRequest : class, IInterModuleRequest<TResponse>
        where TResponse : class, new()
    {
        public async Task<TResponse> SendAsync(TRequest request, CancellationToken cancellationToken)
        {
            if (request is LookupRequest { Key: > 0 } lookup)
            {
                await provider.GetRequiredService<IInterModuleRequestClient<NoticeRequest, NoticeResponse>>()
                    .SendAsync(new NoticeRequest(lookup.Key), cancellationToken);
            }

            return new TResponse();
        }
    }

    private (ScenarioLog Log, ServiceProvider Provider) Host(Action<IServiceCollection>? register = null)
    {
        var log = new ScenarioLog(connectionString: null, new ScenarioStore(_root, update: true));
        var services = new ServiceCollection();
        services.AddSingleton(log);
        services.AddScoped<LookupHandler>();
        services.AddScoped<NoticeHandler>();
        services.AddTransient(typeof(IInterModuleRequestClient<,>), typeof(Bus<,>));
        register?.Invoke(services);
        OutboundRecording.Wrap(services, OutboundCallList.Parse(List));
        return (log, services.BuildServiceProvider());
    }

    private static IInterModuleRequestClient<LookupRequest, LookupResponse> LookupClient(IServiceProvider provider)
    {
        return provider.GetRequiredService<IInterModuleRequestClient<LookupRequest, LookupResponse>>();
    }

    private Task<string> ScenarioTextAsync(string entry)
    {
        return File.ReadAllTextAsync(Path.Combine(_root, Project, ScenarioStore.FileName(entry)), TestContext.Current.CancellationToken);
    }

    private static string HandleEntry<THandler>()
    {
        return $"handle {typeof(THandler).FullName}";
    }

    [Fact]
    public async Task Send_InsideAnEntryPointThatTheHarnessNamed_IsAnEffectOfThatEntryPoint()
    {
        var (log, provider) = Host();

        using (log.Begin(Project, "T"))
        {
            log.NoteEntry("consume Shop.Handler");
            await LookupClient(provider).SendAsync(new LookupRequest(0), CancellationToken.None);
        }

        Assert.Empty(log.Drain());
        Assert.Contains("\"requests\"", await ScenarioTextAsync("consume Shop.Handler"), StringComparison.Ordinal);
        Assert.Contains("LookupRequest", await ScenarioTextAsync("consume Shop.Handler"), StringComparison.Ordinal);
        Assert.Single(Directory.GetFiles(Path.Combine(_root, Project)));
    }

    [Fact]
    public async Task Send_WhileAnEndpointIsUnderWay_IsAnEffectOfTheEndpointAndNeverASecondEntryPoint()
    {
        var (log, provider) = Host();

        using (log.Begin(Project, "T"))
        {
            using (log.EnterRequest())
            {
                await LookupClient(provider).SendAsync(new LookupRequest(0), CancellationToken.None);
            }

            log.NoteRequest(Entry, 204, null);
        }

        Assert.Empty(log.Drain());
        Assert.Contains("LookupRequest", await ScenarioTextAsync(Entry), StringComparison.Ordinal);
        Assert.Single(Directory.GetFiles(Path.Combine(_root, Project)));
    }

    [Fact]
    public async Task Send_InsideAnEntryPointThatTheRecorderRuns_IsAnEffectOfThatEntryPoint()
    {
        var (log, provider) = Host();

        using (log.Begin(Project, "T"))
        using (log.EnterEntry("handle Shop.Handler"))
        {
            await LookupClient(provider).SendAsync(new LookupRequest(0), CancellationToken.None);
        }

        Assert.Empty(log.Drain());
        Assert.Contains("LookupRequest", await ScenarioTextAsync("handle Shop.Handler"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Send_AsTheActItself_MakesTheHandlerThatAnswersItTheEntryPoint()
    {
        var (log, provider) = Host();

        using (log.Begin(Project, "T"))
        {
            await LookupClient(provider).SendAsync(new LookupRequest(0), CancellationToken.None);
        }

        Assert.Empty(log.Drain());
        var text = await ScenarioTextAsync(HandleEntry<LookupHandler>());
        Assert.DoesNotContain("\"requests\"", text, StringComparison.Ordinal);
        Assert.Single(Directory.GetFiles(Path.Combine(_root, Project)));
    }

    [Fact]
    public async Task Send_ByTheAnswerOfTheActsOwnRequest_IsAnEffectAndNotASecondEntryPoint()
    {
        var (log, provider) = Host();

        using (log.Begin(Project, "T"))
        {
            // The bus of this host has the handler of a lookup send a notice while it answers.
            await LookupClient(provider).SendAsync(new LookupRequest(1), CancellationToken.None);
        }

        Assert.Empty(log.Drain());
        var text = await ScenarioTextAsync(HandleEntry<LookupHandler>());
        Assert.Contains("NoticeRequest", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Send_TwiceAsTheAct_IsTwoEntryPoints()
    {
        var (log, provider) = Host();

        using (log.Begin(Project, "T"))
        {
            await LookupClient(provider).SendAsync(new LookupRequest(0), CancellationToken.None);
            await provider.GetRequiredService<IInterModuleRequestClient<NoticeRequest, NoticeResponse>>()
                .SendAsync(new NoticeRequest(0), CancellationToken.None);
        }

        Assert.Contains("2 entry points", Assert.Single(log.Drain()), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Send_ToARequestNoHandlerAnswers_LeavesTheActWithoutAnEntryPoint()
    {
        var (log, provider) = Host();

        using (log.Begin(Project, "T"))
        {
            await provider.GetRequiredService<IInterModuleRequestClient<StrayRequest, StrayResponse>>()
                .SendAsync(new StrayRequest(0), CancellationToken.None);
        }

        Assert.Contains("reached no entry point", Assert.Single(log.Drain()), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Send_WhileNoActIsOpen_IsPassedOnAndWritesNothing()
    {
        var (log, provider) = Host();

        var response = await LookupClient(provider).SendAsync(new LookupRequest(1), CancellationToken.None);

        Assert.NotNull(response);
        Assert.Empty(log.Drain());
        Assert.False(Directory.Exists(_root));
    }

    [Fact]
    public async Task Send_ThroughAClosedRegistrationOfAStandIn_IsRecordedLikeAnyOther()
    {
        var (log, provider) = Host(s => s.AddSingleton<IInterModuleRequestClient<StrayRequest, StrayResponse>>(new Answering<StrayRequest, StrayResponse>(new StrayResponse())));

        using (log.Begin(Project, "T"))
        {
            log.NoteEntry("consume Shop.Handler");
            await provider.GetRequiredService<IInterModuleRequestClient<StrayRequest, StrayResponse>>()
                .SendAsync(new StrayRequest(0), CancellationToken.None);
        }

        Assert.Empty(log.Drain());
        Assert.Contains("StrayRequest", await ScenarioTextAsync("consume Shop.Handler"), StringComparison.Ordinal);
    }

    [Fact]
    public void Unwrap_OfTheClient_ReturnsTheClientBehindIt()
    {
        var fake = new Answering<StrayRequest, StrayResponse>(new StrayResponse());
        var (_, provider) = Host(s => s.AddSingleton<IInterModuleRequestClient<StrayRequest, StrayResponse>>(fake));

        var client = provider.GetRequiredService<IInterModuleRequestClient<StrayRequest, StrayResponse>>();

        Assert.NotSame(fake, client);
        Assert.Same(fake, ScenarioActs.Unwrap(client));
    }

    [Fact]
    public void Wrap_OfAHostWithoutTheClient_AddsNothing()
    {
        var services = new ServiceCollection();

        OutboundRecording.Wrap(services, OutboundCallList.Parse(List));

        Assert.Empty(services);
    }

    [Fact]
    public void Wrap_WhenTheListsDoNotNameTheClient_LeavesTheHostAsItIs()
    {
        var services = new ServiceCollection();
        services.AddTransient(typeof(IInterModuleRequestClient<,>), typeof(Bus<,>));

        OutboundRecording.Wrap(services, OutboundCallList.Parse("""{ "effectPaths": [] }"""));

        Assert.Single(services);
    }

    private sealed class Answering<TRequest, TResponse>(TResponse response) : IInterModuleRequestClient<TRequest, TResponse>
        where TRequest : class, IInterModuleRequest<TResponse>
        where TResponse : class
    {
        public Task<TResponse> SendAsync(TRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(response);
        }
    }
}
