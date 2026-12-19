using BehaviorTracer.Analysis;
using BehaviorTracer.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>
///     The check that every way out of the system is either behind a mark or said not to be one: an interface named like a
///     gateway, a class that uses a way out type and a type that builds marked objects.
/// </summary>
public class OutboundCandidateTests
{
    private const string Sender = """
        [Outbound(OutboundKind.Sends)]
        public interface ISender { Task SendAsync(); }
        """;

    private const string HttpClientFactory = """
        namespace System.Net.Http
        {
            public interface IHttpClientFactory
            {
                HttpClient CreateClient(string name);
            }
        }
        """;

    [Theory]
    [InlineData("Sender")]
    [InlineData("Gateway")]
    [InlineData("Client")]
    [InlineData("Store")]
    [InlineData("Dispatcher")]
    [InlineData("Publisher")]
    [InlineData("Notifier")]
    [InlineData("Uploader")]
    [InlineData("Mailer")]
    public void Find_InterfaceNamedLikeAGateway_IsACandidate(string suffix)
    {
        var candidates = Fixture.Candidates($"public interface IFoo{suffix} {{ Task RunAsync(); }}");

        var candidate = Assert.Single(candidates, c => c.Type == $"IFoo{suffix}");
        Assert.Equal(CandidateKind.GatewayLikeInterface, candidate.Kind);
        Assert.Equal("App", candidate.Project);
        Assert.False(candidate.BehindAMark);
    }

    [Theory]
    [InlineData("IPriceCalculator")]
    [InlineData("IClientOptions")]
    [InlineData("ISenderSettings")]
    public void Find_InterfaceWithAnOrdinaryName_IsNotACandidate(string name)
    {
        var candidates = Fixture.Candidates($"public interface {name} {{ Task RunAsync(); }}");

        Assert.DoesNotContain(candidates, c => c.Type == name);
    }

    [Fact]
    public void Find_InterfaceMarkedAsAWayOut_IsBehindAMark()
    {
        var candidates = Fixture.Candidates(Sender);

        Assert.True(Assert.Single(candidates, c => c.Type == "ISender").BehindAMark);
    }

    [Fact]
    public void Find_InterfaceThatExtendsAMarkedInterface_IsBehindAMark()
    {
        var source = """
            [Outbound(OutboundKind.Sends)]
            public interface ISender { Task SendAsync(); }
            public interface IBulkSender : ISender { }
            """;

        var candidates = Fixture.Candidates(source);

        Assert.True(Assert.Single(candidates, c => c.Type == "IBulkSender").BehindAMark);
    }

    [Theory]
    [InlineData("public sealed class Poster(System.Net.Http.HttpClient client) { }")]
    [InlineData("public sealed class Poster { public Poster(System.Net.Http.HttpClient client) { } }")]
    [InlineData("public sealed class Poster(System.Net.Http.IHttpClientFactory factory) { }")]
    [InlineData("public sealed class Poster { public System.Net.Http.HttpClient? Client; }")]
    [InlineData("public sealed class Poster { public System.Net.Http.HttpClient? Client { get; set; } }")]
    [InlineData("public sealed class Poster { private readonly System.Net.Http.HttpClient _client = new(); }")]
    [InlineData("public sealed class Poster { public System.Net.Http.HttpClient Client { get; } = new(); }")]
    [InlineData("public sealed class Poster { public void Post() { using var client = new System.Net.Http.HttpClient(); } }")]
    [InlineData("public sealed record Poster(System.Net.Http.HttpClient Client);")]
    public void Find_ClassThatHoldsAnHttpClient_IsACandidate(string declaration)
    {
        var candidates = Fixture.Candidates(declaration + "\n" + HttpClientFactory);

        var candidate = Assert.Single(candidates, c => c.Type == "Poster");
        Assert.Equal(CandidateKind.WayOutTypeUser, candidate.Kind);
        Assert.False(candidate.BehindAMark);
    }

    [Fact]
    public void Find_ClassThatExposesAnHttpClientThroughAComputedProperty_IsACandidate()
    {
        var source = """
            public static class Shared
            {
                public static readonly System.Net.Http.HttpClient Instance = new();
            }

            public sealed class Poster
            {
                public System.Net.Http.HttpClient Client => Shared.Instance;
            }
            """;

        var candidates = Fixture.Candidates(source);

        Assert.Equal(CandidateKind.WayOutTypeUser, Assert.Single(candidates, c => c.Type == "Poster").Kind);
    }

    [Fact]
    public void Find_ClassThatOnlyReceivesAnHttpClientInAMethod_IsNotACandidate()
    {
        var source = """
            public static class Helpers
            {
                public static void Describe(System.Net.Http.HttpClient client)
                {
                }
            }
            """;

        var candidates = Fixture.Candidates(source);

        Assert.DoesNotContain(candidates, c => c.Type == "Helpers");
    }

    [Fact]
    public void Find_ClassWithoutAnHttpClient_IsNotACandidate()
    {
        var candidates = Fixture.Candidates("public sealed class Plain(string name) { public string Name => name; }");

        Assert.DoesNotContain(candidates, c => c.Type == "Plain");
    }

    [Fact]
    public void Find_ClassDeclaredInSeveralParts_IsOneCandidate()
    {
        var source = """
            public sealed partial class Poster(System.Net.Http.HttpClient client) { }
            public sealed partial class Poster { }
            """;

        var candidates = Fixture.Candidates(source);

        Assert.Single(candidates, c => c.Type == "Poster");
    }

    [Fact]
    public void Find_ClassThatImplementsAMarkedInterface_IsBehindAMark()
    {
        var source = """
            [Outbound(OutboundKind.Sends)]
            public interface ISender { Task SendAsync(); }
            public sealed class Poster(System.Net.Http.HttpClient client) : ISender
            {
                public Task SendAsync() => Task.CompletedTask;
            }
            """;

        var candidates = Fixture.Candidates(source);

        Assert.True(Assert.Single(candidates, c => c.Type == "Poster").BehindAMark);
    }

    [Fact]
    public void Find_ClassThatGetsAMarkedInterfaceFromItsBaseClass_IsBehindAMark()
    {
        var source = """
            [Outbound(OutboundKind.Sends)]
            public interface ISender { Task SendAsync(); }
            public abstract class PosterBase(System.Net.Http.HttpClient client) : ISender
            {
                public Task SendAsync() => Task.CompletedTask;
            }
            public sealed class JsonPoster(System.Net.Http.HttpClient client) : PosterBase(client) { }
            """;

        var candidates = Fixture.Candidates(source);

        Assert.True(Assert.Single(candidates, c => c.Type == "PosterBase").BehindAMark);
        Assert.True(Assert.Single(candidates, c => c.Type == "JsonPoster").BehindAMark);
    }

    [Fact]
    public void Find_ClassThatImplementsOnlyAnUnmarkedInterface_IsNotBehindAMark()
    {
        var source = """
            public interface IReader { Task ReadAsync(); }
            public sealed class Poster(System.Net.Http.HttpClient client) : IReader
            {
                public Task ReadAsync() => Task.CompletedTask;
            }
            """;

        var candidates = Fixture.Candidates(source);

        Assert.False(Assert.Single(candidates, c => c.Type == "Poster").BehindAMark);
    }

    [Fact]
    public void Find_ClassThatIsItselfMarkedAsAWayOut_IsBehindAMark()
    {
        var candidates = Fixture.Candidates("[Outbound(OutboundKind.Calls)] public sealed class Poster(System.Net.Http.HttpClient client) { }");

        Assert.True(Assert.Single(candidates, c => c.Type == "Poster").BehindAMark);
    }

    [Fact]
    public void Find_ClassCandidate_KnowsTheInterfacesAndBaseClassesItGets()
    {
        var source = """
            public interface IReader { Task ReadAsync(); }
            public abstract class PosterBase { }
            public sealed class Poster(System.Net.Http.HttpClient client) : PosterBase, IReader
            {
                public Task ReadAsync() => Task.CompletedTask;
            }
            """;

        var candidate = Assert.Single(Fixture.Candidates(source), c => c.Type == "Poster");

        Assert.Contains("Poster", candidate.Names);
        Assert.Contains("PosterBase", candidate.Names);
        Assert.Contains("IReader", candidate.Names);
        Assert.DoesNotContain("Object", candidate.Names);
    }

    [Fact]
    public void Find_CandidateInAnotherProject_NamesThatProject()
    {
        var candidates = Fixture.Candidates([("App", "public sealed class Plain { }"), ("Lib", "public interface IFooMailer { }")]);

        Assert.Equal("Lib", Assert.Single(candidates, c => c.Type == "IFooMailer").Project);
    }

    [Fact]
    public void Problems_CandidateOnNeitherSide_NamesTheTypeTheProjectAndWhyItIsOne()
    {
        var problems = Problems(
            [Candidate("IFooSender"), Candidate("Poster", CandidateKind.WayOutTypeUser, project: "Lib")],
            NonEffectList.Parse(NoNonEffects));

        Assert.Equal(2, problems.Count);
        Assert.Contains(problems, p => p.Contains("IFooSender", StringComparison.Ordinal)
                                       && p.Contains("App", StringComparison.Ordinal)
                                       && p.Contains("an interface named like a gateway", StringComparison.Ordinal));
        Assert.Contains(problems, p => p.Contains("Poster", StringComparison.Ordinal)
                                       && p.Contains("Lib", StringComparison.Ordinal)
                                       && p.Contains("a class that uses a way out", StringComparison.Ordinal));
    }

    [Fact]
    public void Problems_CandidatesAreReportedInTheOrderOfProjectThenType()
    {
        var problems = Problems(
            [Candidate("IZSender", project: "A"), Candidate("IBSender", project: "B"), Candidate("IASender", project: "B")],
            NonEffectList.Parse(NoNonEffects));

        Assert.Contains("IZSender", problems[0], StringComparison.Ordinal);
        Assert.Contains("IASender", problems[1], StringComparison.Ordinal);
        Assert.Contains("IBSender", problems[2], StringComparison.Ordinal);
    }

    [Fact]
    public void Problems_TypesOfTheSameNameInOneProject_AreReportedOnce()
    {
        var problems = Problems([Candidate("IInboxStore"), Candidate("IInboxStore")], NonEffectList.Parse(NoNonEffects));

        Assert.Single(problems);
    }

    [Fact]
    public void Problems_ClassThatImplementsAnInterfaceOfTheNonEffectList_IsAcknowledged()
    {
        var poster = Candidate("Poster", CandidateKind.WayOutTypeUser, names: ["Poster", "IPermissionClient"]);

        var problems = Problems([Candidate("IPermissionClient"), poster], NonEffectList.Parse(NonEffectsOf("IPermissionClient")));

        Assert.Empty(problems);
    }

    [Fact]
    public void Problems_NonEffectEntryThatOnlyAnImplementationNeeds_IsNeeded()
    {
        var poster = Candidate("Poster", CandidateKind.WayOutTypeUser, names: ["Poster", "IPoster"]);

        var problems = Problems([poster], NonEffectList.Parse(NonEffectsOf("IPoster")));

        Assert.Empty(problems);
    }

    [Fact]
    public void Problems_CandidateBehindAMark_NeedsNothing()
    {
        var problems = Problems([Candidate("ISender", behindAMark: true)], NonEffectList.Parse(NoNonEffects));

        Assert.Empty(problems);
    }

    [Fact]
    public void Problems_CandidateInTheNonEffectList_IsAcknowledged()
    {
        var problems = Problems([Candidate("IInboxStore")], NonEffectList.Parse(NonEffectsOf("IInboxStore")));

        Assert.Empty(problems);
    }

    [Fact]
    public void Problems_NonEffectEntryThatMatchesNoCandidate_IsReported()
    {
        var problems = Problems([], NonEffectList.Parse(NonEffectsOf("IGoneStore")));

        var problem = Assert.Single(problems);
        Assert.Contains("IGoneStore", problem, StringComparison.Ordinal);
        Assert.Contains("matches no", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void Problems_NonEffectEntryForATypeThatIsBehindAMark_IsReported()
    {
        var problems = Problems([Candidate("ISender", behindAMark: true)], NonEffectList.Parse(NonEffectsOf("ISender")));

        var problem = Assert.Single(problems);
        Assert.Contains("ISender", problem, StringComparison.Ordinal);
        Assert.Contains("behind a mark", problem, StringComparison.Ordinal);
    }

    private const string Bus = """
        namespace Bus
        {
            public interface IBusClient { Task SendAsync(); }
            public sealed class BusClient : IBusClient { public Task SendAsync() => Task.CompletedTask; public static BusClient Create() => new(); }
            public sealed class BusFailure : System.Exception { }
            public static class BusSetup { public static void AddBus(this object services) { } }
        }
        """;

    private const string BusPackage = """<Project><ItemGroup><PackageVersion Include="Some.Bus" LeavesSystem="true" /></ItemGroup></Project>""";

    private static readonly Dictionary<string, string> BusLibrary = new() { ["Lib"] = "Some.Bus" };

    private static OutboundScan ScanWithBus(string source, string packages = BusPackage) =>
        Fixture.Scan([("Lib", Bus), ("App", source)], packages, BusLibrary).Scan;

    [Theory]
    [InlineData("public sealed class Poster(Bus.IBusClient bus) { }")]
    [InlineData("public sealed class Poster { private readonly Bus.BusClient? _bus; }")]
    [InlineData("public sealed class Poster { public void Post() { var bus = new Bus.BusClient(); } }")]
    [InlineData("public sealed class Poster { public void Post() { Bus.BusClient.Create(); } }")]
    [InlineData("public sealed class Poster { public System.Threading.Tasks.Task Post(object o) => ((Bus.IBusClient)o).SendAsync(); }")]
    public void Find_ClassThatUsesATypeOfAPackageThatLeavesTheSystem_IsACandidate(string declaration)
    {
        var candidate = Assert.Single(ScanWithBus(declaration).Candidates, c => c.Type == "Poster" && c.Kind == CandidateKind.WayOutTypeUser);

        Assert.Contains("Some.Bus", candidate.Why, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("public sealed class Poster { public void Set(object services) => Bus.BusSetup.AddBus(null!); }")]
    [InlineData("public sealed class Poster { public void Set(object services) { Bus.BusSetup.AddBus(services); } }")]
    public void Find_StaticCallOfAPackageWrittenInFull_IsAUse(string declaration)
    {
        Assert.Contains(ScanWithBus(declaration).Candidates, c => c.Type == "Poster");
    }

    [Theory]
    [InlineData("using Bus; public sealed class Poster { public void Set(object services) => services.AddBus(); }")]
    [InlineData("public sealed class Poster { public void Post() { try { } catch (Bus.BusFailure) { throw new Bus.BusFailure(); } } }")]
    public void Find_ExtensionCallOrExceptionOfAPackage_IsNoUse(string declaration)
    {
        Assert.DoesNotContain(ScanWithBus(declaration).Candidates, c => c.Type == "Poster");
    }

    [Fact]
    public void Find_PackageThatStaysInTheSystem_MakesNoCandidate()
    {
        var scan = ScanWithBus(
            "public sealed class Poster(Bus.IBusClient bus) { }",
            """<Project><ItemGroup><PackageVersion Include="Some.Bus" LeavesSystem="false" /></ItemGroup></Project>""");

        Assert.DoesNotContain(scan.Candidates, c => c.Type == "Poster");
        Assert.Empty(scan.UnlistedPackages);
    }

    [Fact]
    public void Find_UseOfAPackageTheListDoesNotHave_IsReportedWithTheUser()
    {
        var scan = ScanWithBus("public sealed class Poster(Bus.IBusClient bus) { }", Fixture.NoPackages);

        var unlisted = Assert.Single(scan.UnlistedPackages);
        Assert.Equal("Some.Bus", unlisted.Key);
        Assert.Contains("Poster", unlisted.Value, StringComparison.Ordinal);
    }

    [Fact]
    public void Problems_PackageThatDoesNotSayWhetherItLeaves_IsReportedByName()
    {
        var (check, scan) = Fixture.Scan(
            [("App", "")], """<Project><ItemGroup><PackageVersion Include="Some.Newcomer" Version="1" /></ItemGroup></Project>""");

        var problems = check.Problems(scan, NonEffectList.Parse(NoNonEffects));

        Assert.Contains(problems, p => p.Contains("Some.Newcomer", StringComparison.Ordinal) && p.Contains("LeavesSystem", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("public sealed class Poster(System.Net.Sockets.Socket socket) { }")]
    [InlineData("public sealed class Poster { public void Post() { System.Net.Dns.GetHostName(); } }")]
    public void Find_ClassThatUsesANetworkTypeOfTheFramework_IsACandidate(string declaration)
    {
        Assert.Contains(Fixture.Candidates(declaration), c => c.Type == "Poster" && c.Kind == CandidateKind.WayOutTypeUser);
    }

    [Fact]
    public void Find_Candidate_IsNamedByItsFullName()
    {
        var candidates = Fixture.Candidates("namespace Shop.Posting { public sealed class Poster(System.Net.Http.HttpClient client) { } }");

        Assert.Equal("Shop.Posting.Poster", Assert.Single(candidates, c => c.Type == "Poster").Names[0]);
    }

    private const string NoNonEffects = """{ "nonEffects": [] }""";

    private static string NonEffectsOf(string type) =>
        $$"""{ "nonEffects": [ { "type": "{{type}}", "reason": "Not a way out of the system." } ] }""";

    private static OutboundCandidate Candidate(
        string type,
        CandidateKind kind = CandidateKind.GatewayLikeInterface,
        bool behindAMark = false,
        string project = "App",
        string[]? names = null) =>
        new(type, project, kind, behindAMark, names ?? [type], kind == CandidateKind.WayOutTypeUser ? "a way out" : null);

    private static IReadOnlyList<string> Problems(IReadOnlyList<OutboundCandidate> candidates, NonEffectList nonEffects) =>
        Check.Problems(new OutboundScan(candidates, new Dictionary<string, string>()), nonEffects);

    private static OutboundCandidates Check => Fixture.Scan([("App", "")]).Check;

    private const string GatewaySource = """
        [Outbound(OutboundKind.Calls)]
        public interface IGateway { Task SendAsync(); }

        public sealed class Gateway : IGateway
        {
            public Task SendAsync() => Task.CompletedTask;
        }
        """;

    [Fact]
    public void Find_TypeWhoseMethodBuildsAListedObject_IsACandidateUntilItIsMarkedAsAFactory()
    {
        var source = GatewaySource + """

            public sealed class GatewayMaker
            {
                public IGateway Make() => new Gateway();
            }
            """;

        var candidate = Assert.Single(Fixture.Candidates(source), c => c.Type == "GatewayMaker");

        Assert.Equal(CandidateKind.MakerOfMarkedObjects, candidate.Kind);
        Assert.False(candidate.BehindAMark);
    }

    [Fact]
    public void Find_TypeWhoseAsyncMethodBuildsAListedObjectInAResult_IsACandidate()
    {
        var source = GatewaySource + """

            public sealed class GatewayMaker
            {
                public Task<IGateway> MakeAsync() => Task.FromResult<IGateway>(new Gateway());
            }
            """;

        var candidate = Assert.Single(Fixture.Candidates(source), c => c.Type == "GatewayMaker");

        Assert.Equal(CandidateKind.MakerOfMarkedObjects, candidate.Kind);
    }

    [Fact]
    public void Find_MakerMarkedAsAFactory_IsBehindAMark()
    {
        var source = GatewaySource + """

            [OutboundFactory]
            public interface IGatewayMaker { IGateway Make(); }

            public sealed class GatewayMaker : IGatewayMaker
            {
                public IGateway Make() => new Gateway();
            }
            """;

        var candidate = Assert.Single(Fixture.Candidates(source), c => c.Type == "GatewayMaker");

        Assert.True(candidate.BehindAMark);
    }

    [Fact]
    public void Find_MethodThatOnlyPassesOnAnObjectAMarkedFactoryBuilt_IsNotACandidate()
    {
        var source = GatewaySource + """

            [OutboundFactory]
            public interface IGatewayMaker { IGateway Make(); }

            public sealed class GatewayMaker : IGatewayMaker
            {
                public IGateway Make() => new Gateway();
            }

            public sealed class Caller(IGatewayMaker maker)
            {
                public IGateway Resolve() => maker.Make();
            }
            """;

        Assert.DoesNotContain(Fixture.Candidates(source), c => c.Type == "Caller");
    }

    [Fact]
    public void Find_MethodThatBuildsAnObjectNoMarkedInterfaceCovers_IsNotACandidate()
    {
        var source = GatewaySource + """

            public interface IPlain { }

            public sealed class Plain : IPlain { }

            public sealed class PlainMaker
            {
                public IPlain Make() => new Plain();
            }
            """;

        Assert.DoesNotContain(Fixture.Candidates(source), c => c.Type == "PlainMaker");
    }

    [Fact]
    public void Problems_MakerNothingCovers_NamesWhatItBuilds()
    {
        var source = GatewaySource + """

            public sealed class GatewayMaker
            {
                public IGateway Make() => new Gateway();
            }
            """;

        var problems = Problems(Fixture.Candidates(source), NonEffectList.Parse(NoNonEffects));

        Assert.Contains(problems, p => p.StartsWith("GatewayMaker", StringComparison.Ordinal)
                                       && p.Contains("builds an object of a marked interface", StringComparison.Ordinal));
    }
}
