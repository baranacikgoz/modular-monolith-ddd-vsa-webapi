using Common.InterModuleRequests.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     The calls a harness makes through <see cref="ScenarioActs" /> for the entry points that no pipeline announces: the
///     call runs, and the entry point of the scenario is the one that was called.
/// </summary>
public sealed class ScenarioActsTests : IDisposable
{
    private const string Project = "Shop.Tests";

    private readonly string _root = Path.Combine(Path.GetTempPath(), "scenario-acts-" + Guid.NewGuid().ToString("N"), "scenarios");
    private readonly ScenarioLog _log;
    private readonly Calls _calls = new();
    private readonly ServiceProvider _services;

    public ScenarioActsTests()
    {
        _log = new ScenarioLog(connectionString: null, new ScenarioStore(_root, update: true));
        _services = Sample().AddSingleton(_log).BuildServiceProvider();
    }

    public void Dispose()
    {
        _services.Dispose();
        var parent = Path.GetDirectoryName(_root)!;
        if (Directory.Exists(parent))
        {
            Directory.Delete(parent, recursive: true);
        }
    }

    [Fact]
    public async Task RequestHandlerAsync_InsideAnAct_CallsTheHandlerAndNamesItAsTheEntryPoint()
    {
        SampleResponse response;
        using (_log.Begin(Project, "T"))
        {
            response = await ScenarioActs.RequestHandlerAsync<SampleHandler, SampleRequest, SampleResponse>(_services, new SampleRequest(1));
        }

        Assert.Equal(2, response.Value);
        Assert.Empty(_log.Drain());
        Assert.True(File.Exists(ScenarioFileOf($"handle {typeof(SampleHandler).FullName}")));
    }

    [Fact]
    public async Task SweepAsync_InsideAnAct_RunsTheMethodAndNamesTheServiceAndTheMethod()
    {
        using (_log.Begin(Project, "T"))
        {
            await ScenarioActs.SweepAsync<SampleSweep>(_services, s => s.SweepAsync());
        }

        Assert.Equal([nameof(SampleSweep.SweepAsync)], _calls.Names);
        Assert.Empty(_log.Drain());
        Assert.True(File.Exists(ScenarioFileOf($"sweep {typeof(SampleSweep).FullName}.{nameof(SampleSweep.SweepAsync)}")));
    }

    [Fact]
    public async Task SweepAsync_OfTwoMethodsOfOneService_MakesOneEntryPointOfEach()
    {
        using (_log.Begin(Project, "First"))
        {
            await ScenarioActs.SweepAsync<SampleSweep>(_services, s => s.SweepAsync());
        }

        using (_log.Begin(Project, "Second"))
        {
            await ScenarioActs.SweepAsync<SampleSweep>(_services, s => s.ReconcileAsync());
        }

        Assert.Empty(_log.Drain());
        Assert.Equal(2, Directory.GetFiles(Path.Combine(_root, Project)).Length);
    }

    [Fact]
    public async Task SweepAsync_ThatIsNotOneCallOfAMethodOfTheService_IsRefused()
    {
        using var act = _log.Begin(Project, "T");

        await Assert.ThrowsAsync<ArgumentException>(() =>
            ScenarioActs.SweepAsync<SampleSweep>(_services, _ => Task.Delay(0)));
    }

    [Fact]
    public async Task Act_WithASweepAndARequestHandler_IsReportedAsTwoEntryPoints()
    {
        using (_log.Begin(Project, "T"))
        {
            await ScenarioActs.RequestHandlerAsync<SampleHandler, SampleRequest, SampleResponse>(_services, new SampleRequest(1));
            await ScenarioActs.SweepAsync<SampleSweep>(_services, s => s.SweepAsync());
        }

        Assert.Contains("2 entry points", Assert.Single(_log.Drain()), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Calls_WhileNoActIsOpen_StillRunAndWriteNoScenario()
    {
        var response = await ScenarioActs.RequestHandlerAsync<SampleHandler, SampleRequest, SampleResponse>(_services, new SampleRequest(1));
        await ScenarioActs.SweepAsync<SampleSweep>(_services, s => s.SweepAsync());

        Assert.Equal(2, response.Value);
        Assert.Equal([nameof(SampleSweep.SweepAsync)], _calls.Names);
        Assert.Empty(_log.Drain());
        Assert.False(Directory.Exists(_root));
    }

    [Fact]
    public async Task Calls_InAHostWithoutTheRecorder_StillRun()
    {
        await using var bare = Sample().BuildServiceProvider();

        var response = await ScenarioActs.RequestHandlerAsync<SampleHandler, SampleRequest, SampleResponse>(bare, new SampleRequest(1));
        await ScenarioActs.SweepAsync<SampleSweep>(bare, s => s.SweepAsync());

        Assert.Equal(2, response.Value);
        Assert.Equal([nameof(SampleSweep.SweepAsync)], bare.GetRequiredService<Calls>().Names);
    }

    /// <summary>What the host of a test registers: the handler and the sweep as classes, as the container builds them.</summary>
    private ServiceCollection Sample()
    {
        var services = new ServiceCollection();
        services.AddSingleton(_calls);
        services.AddScoped<SampleHandler>();
        services.AddScoped<SampleSweep>();
        return services;
    }

    private string ScenarioFileOf(string entry) => Path.Combine(_root, Project, ScenarioStore.FileName(entry));

    internal sealed class Calls
    {
        public List<string> Names { get; } = [];
    }

    internal sealed record SampleRequest(int Value) : IInterModuleRequest<SampleResponse>;

    internal sealed record SampleResponse(int Value);

    internal sealed class SampleHandler : IInterModuleRequestHandler<SampleRequest, SampleResponse>
    {
        public Task<SampleResponse> HandleAsync(SampleRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new SampleResponse(request.Value + 1));
        }
    }

    internal sealed class SampleSweep(Calls calls)
    {
        public Task SweepAsync()
        {
            calls.Names.Add(nameof(SweepAsync));
            return Task.CompletedTask;
        }

        public Task ReconcileAsync()
        {
            calls.Names.Add(nameof(ReconcileAsync));
            return Task.CompletedTask;
        }
    }
}
