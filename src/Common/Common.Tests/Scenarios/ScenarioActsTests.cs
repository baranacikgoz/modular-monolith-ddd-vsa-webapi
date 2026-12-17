using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     The marks a test support class puts into an act for the entry points that no pipeline announces: the entry point
///     of the scenario is the one the mark names, and the scenario file belongs to it.
/// </summary>
public sealed class ScenarioActsTests : IDisposable
{
    private const string Project = "Shop.Tests";

    private readonly string _root = Path.Combine(Path.GetTempPath(), "scenario-acts-" + Guid.NewGuid().ToString("N"), "scenarios");
    private readonly ScenarioLog _log;
    private readonly ServiceProvider _services;

    public ScenarioActsTests()
    {
        _log = new ScenarioLog(connectionString: null, new ScenarioStore(_root, update: true));
        _services = new ServiceCollection().AddSingleton(_log).BuildServiceProvider();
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

    public static IEnumerable<object[]> Marks()
    {
        yield return [(Action<IServiceProvider>)(services => ScenarioActs.Consumer(services, typeof(SampleHandler)))];
        yield return [(Action<IServiceProvider>)(services => ScenarioActs.RequestHandler(services, typeof(SampleHandler)))];
        yield return [(Action<IServiceProvider>)(services => ScenarioActs.Sweep(services, typeof(SampleHandler), nameof(SampleHandler.RunAsync)))];
        yield return [(Action<IServiceProvider>)(services => ScenarioActs.Hub(services, typeof(SampleHandler), nameof(SampleHandler.RunAsync)))];
    }

    [Fact]
    public void RequestHandler_InsideAnAct_IsTheEntryPointOfTheScenario()
    {
        using (_log.Begin(Project, "T"))
        {
            ScenarioActs.RequestHandler(_services, typeof(SampleHandler));
        }

        Assert.Empty(_log.Drain());
        Assert.True(File.Exists(ScenarioFileOf($"handle {typeof(SampleHandler).FullName}")));
    }

    [Fact]
    public void Sweep_InsideAnAct_IsTheEntryPointOfTheScenarioAndNamesTheMethod()
    {
        using (_log.Begin(Project, "T"))
        {
            ScenarioActs.Sweep(_services, typeof(SampleHandler), nameof(SampleHandler.RunAsync));
        }

        Assert.Empty(_log.Drain());
        Assert.True(File.Exists(ScenarioFileOf($"sweep {typeof(SampleHandler).FullName}.{nameof(SampleHandler.RunAsync)}")));
    }

    [Fact]
    public void Hub_InsideAnAct_IsTheEntryPointOfTheScenarioAndNamesTheMethod()
    {
        using (_log.Begin(Project, "T"))
        {
            ScenarioActs.Hub(_services, typeof(SampleHandler), nameof(SampleHandler.RunAsync));
        }

        Assert.Empty(_log.Drain());
        Assert.True(File.Exists(ScenarioFileOf($"hub {typeof(SampleHandler).FullName}.{nameof(SampleHandler.RunAsync)}")));
    }

    [Fact]
    public void Sweep_NamingAMethodTheTypeDoesNotHave_IsRefusedAtOnce()
    {
        using var act = _log.Begin(Project, "T");

        var error = Assert.Throws<ArgumentException>(() =>
            ScenarioActs.Sweep(_services, typeof(SampleHandler), "SweepTypo"));

        Assert.Contains("SweepTypo", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Hub_NamingAMethodTheTypeDoesNotHave_IsRefusedAtOnce()
    {
        using var act = _log.Begin(Project, "T");

        var error = Assert.Throws<ArgumentException>(() =>
            ScenarioActs.Hub(_services, typeof(SampleHandler), "HubTypo"));

        Assert.Contains("HubTypo", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Act_WithASweepAndARequestHandler_IsReportedAsTwoEntryPoints()
    {
        using (_log.Begin(Project, "T"))
        {
            ScenarioActs.RequestHandler(_services, typeof(SampleHandler));
            ScenarioActs.Sweep(_services, typeof(SampleHandler), nameof(SampleHandler.RunAsync));
        }

        Assert.Contains("2 entry points", Assert.Single(_log.Drain()), StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(Marks))]
    public void Mark_WhileNoActIsOpen_IsIgnored(Action<IServiceProvider> mark)
    {
        mark(_services);

        Assert.Null(_log.Current);
        Assert.Empty(_log.Drain());
        Assert.False(Directory.Exists(_root));
    }

    [Theory]
    [MemberData(nameof(Marks))]
    public void Mark_InAHostWithoutTheRecorder_IsIgnored(Action<IServiceProvider> mark)
    {
        using var bare = new ServiceCollection().BuildServiceProvider();

        mark(bare);

        Assert.False(Directory.Exists(_root));
    }

    private string ScenarioFileOf(string entry) => Path.Combine(_root, Project, ScenarioStore.FileName(entry));

    /// <summary>A stand-in for a handler, a sweep or a hub: only its name and its method matter to a mark.</summary>
    internal sealed class SampleHandler
    {
        // An instance method on purpose: the marks look for the instance methods that a sweep and a hub have.
#pragma warning disable CA1822, S2325
        public Task RunAsync() => Task.CompletedTask;
#pragma warning restore CA1822, S2325
    }
}
