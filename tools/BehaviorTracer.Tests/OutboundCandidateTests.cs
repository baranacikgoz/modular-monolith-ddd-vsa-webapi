using BehaviorTracer.Analysis;
using BehaviorTracer.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>
///     The check that every way out of the system is either on an effect path list or said not to be one: an interface
///     named like a gateway, and a class that holds an <c>HttpClient</c>.
/// </summary>
public class OutboundCandidateTests
{
    private const string SenderList = """
        { "effectPaths": [ { "type": "ISender", "kind": "sends", "methods": [ "SendAsync" ] } ] }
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
        Assert.False(candidate.OnAnEffectPath);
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
    public void Find_InterfaceOnAnEffectPathList_IsOnAnEffectPath()
    {
        var candidates = Fixture.Candidates("public interface ISender { Task SendAsync(); }", SenderList);

        Assert.True(Assert.Single(candidates, c => c.Type == "ISender").OnAnEffectPath);
    }

    [Fact]
    public void Find_InterfaceThatExtendsAListedInterface_IsOnAnEffectPath()
    {
        var source = """
            public interface ISender { Task SendAsync(); }
            public interface IBulkSender : ISender { }
            """;

        var candidates = Fixture.Candidates(source, SenderList);

        Assert.True(Assert.Single(candidates, c => c.Type == "IBulkSender").OnAnEffectPath);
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
        Assert.Equal(CandidateKind.HttpClientUser, candidate.Kind);
        Assert.False(candidate.OnAnEffectPath);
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

        Assert.Equal(CandidateKind.HttpClientUser, Assert.Single(candidates, c => c.Type == "Poster").Kind);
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
    public void Find_ClassThatImplementsAListedInterface_IsOnAnEffectPath()
    {
        var source = """
            public interface ISender { Task SendAsync(); }
            public sealed class Poster(System.Net.Http.HttpClient client) : ISender
            {
                public Task SendAsync() => Task.CompletedTask;
            }
            """;

        var candidates = Fixture.Candidates(source, SenderList);

        Assert.True(Assert.Single(candidates, c => c.Type == "Poster").OnAnEffectPath);
    }

    [Fact]
    public void Find_ClassThatGetsAListedInterfaceFromItsBaseClass_IsOnAnEffectPath()
    {
        var source = """
            public interface ISender { Task SendAsync(); }
            public abstract class PosterBase(System.Net.Http.HttpClient client) : ISender
            {
                public Task SendAsync() => Task.CompletedTask;
            }
            public sealed class JsonPoster(System.Net.Http.HttpClient client) : PosterBase(client) { }
            """;

        var candidates = Fixture.Candidates(source, SenderList);

        Assert.True(Assert.Single(candidates, c => c.Type == "PosterBase").OnAnEffectPath);
        Assert.True(Assert.Single(candidates, c => c.Type == "JsonPoster").OnAnEffectPath);
    }

    [Fact]
    public void Find_ClassThatImplementsOnlyAnUnlistedInterface_IsNotOnAnEffectPath()
    {
        var source = """
            public interface IReader { Task ReadAsync(); }
            public sealed class Poster(System.Net.Http.HttpClient client) : IReader
            {
                public Task ReadAsync() => Task.CompletedTask;
            }
            """;

        var candidates = Fixture.Candidates(source, SenderList);

        Assert.False(Assert.Single(candidates, c => c.Type == "Poster").OnAnEffectPath);
    }

    [Fact]
    public void Find_ClassThatIsItselfOnAnEffectPathList_IsOnAnEffectPath()
    {
        const string list = """
            { "effectPaths": [ { "type": "Poster", "kind": "calls", "methods": [ "PostAsync" ] } ] }
            """;

        var candidates = Fixture.Candidates("public sealed class Poster(System.Net.Http.HttpClient client) { }", list);

        Assert.True(Assert.Single(candidates, c => c.Type == "Poster").OnAnEffectPath);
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
    public void Problems_CandidateOnNoList_NamesTheTypeTheProjectAndWhyItIsOne()
    {
        var problems = OutboundCandidates.Problems(
            [Candidate("IFooSender"), Candidate("Poster", CandidateKind.HttpClientUser, project: "Lib")],
            NonEffectList.Parse(NoNonEffects));

        Assert.Equal(2, problems.Count);
        Assert.Contains(problems, p => p.Contains("IFooSender", StringComparison.Ordinal)
                                       && p.Contains("App", StringComparison.Ordinal)
                                       && p.Contains("an interface named like a gateway", StringComparison.Ordinal));
        Assert.Contains(problems, p => p.Contains("Poster", StringComparison.Ordinal)
                                       && p.Contains("Lib", StringComparison.Ordinal)
                                       && p.Contains("a class that uses HttpClient", StringComparison.Ordinal));
    }

    [Fact]
    public void Problems_CandidatesAreReportedInTheOrderOfProjectThenType()
    {
        var problems = OutboundCandidates.Problems(
            [Candidate("IZSender", project: "A"), Candidate("IBSender", project: "B"), Candidate("IASender", project: "B")],
            NonEffectList.Parse(NoNonEffects));

        Assert.Contains("IZSender", problems[0], StringComparison.Ordinal);
        Assert.Contains("IASender", problems[1], StringComparison.Ordinal);
        Assert.Contains("IBSender", problems[2], StringComparison.Ordinal);
    }

    [Fact]
    public void Problems_TypesOfTheSameNameInOneProject_AreReportedOnce()
    {
        var problems = OutboundCandidates.Problems([Candidate("IInboxStore"), Candidate("IInboxStore")], NonEffectList.Parse(NoNonEffects));

        Assert.Single(problems);
    }

    [Fact]
    public void Problems_ClassThatImplementsAnInterfaceOfTheNonEffectList_IsAcknowledged()
    {
        var poster = Candidate("Poster", CandidateKind.HttpClientUser, names: ["Poster", "IPermissionClient"]);

        var problems = OutboundCandidates.Problems([Candidate("IPermissionClient"), poster], NonEffectList.Parse(NonEffectsOf("IPermissionClient")));

        Assert.Empty(problems);
    }

    [Fact]
    public void Problems_NonEffectEntryThatOnlyAnImplementationNeeds_IsNeeded()
    {
        var poster = Candidate("Poster", CandidateKind.HttpClientUser, names: ["Poster", "IPoster"]);

        var problems = OutboundCandidates.Problems([poster], NonEffectList.Parse(NonEffectsOf("IPoster")));

        Assert.Empty(problems);
    }

    [Fact]
    public void Problems_CandidateOnAnEffectPath_NeedsNothing()
    {
        var problems = OutboundCandidates.Problems([Candidate("ISender", onAnEffectPath: true)], NonEffectList.Parse(NoNonEffects));

        Assert.Empty(problems);
    }

    [Fact]
    public void Problems_CandidateInTheNonEffectList_IsAcknowledged()
    {
        var problems = OutboundCandidates.Problems([Candidate("IInboxStore")], NonEffectList.Parse(NonEffectsOf("IInboxStore")));

        Assert.Empty(problems);
    }

    [Fact]
    public void Problems_NonEffectEntryThatMatchesNoCandidate_IsReported()
    {
        var problems = OutboundCandidates.Problems([], NonEffectList.Parse(NonEffectsOf("IGoneStore")));

        var problem = Assert.Single(problems);
        Assert.Contains("IGoneStore", problem, StringComparison.Ordinal);
        Assert.Contains("matches no", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void Problems_NonEffectEntryForATypeThatIsOnAnEffectPath_IsReported()
    {
        var problems = OutboundCandidates.Problems([Candidate("ISender", onAnEffectPath: true)], NonEffectList.Parse(NonEffectsOf("ISender")));

        var problem = Assert.Single(problems);
        Assert.Contains("ISender", problem, StringComparison.Ordinal);
        Assert.Contains("effect path list", problem, StringComparison.Ordinal);
    }

    private const string NoNonEffects = """{ "nonEffects": [] }""";

    private static string NonEffectsOf(string type) =>
        $$"""{ "nonEffects": [ { "type": "{{type}}", "reason": "Not a way out of the system." } ] }""";

    private static OutboundCandidate Candidate(
        string type,
        CandidateKind kind = CandidateKind.GatewayLikeInterface,
        bool onAnEffectPath = false,
        string project = "App",
        string[]? names = null) =>
        new(type, project, kind, onAnEffectPath, names ?? [type]);

    private const string GatewayList = """
        { "effectPaths": [ { "type": "IGateway", "kind": "calls", "methods": [ "SendAsync" ] } ] }
        """;

    private const string GatewaySource = """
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

        var candidate = Assert.Single(Fixture.Candidates(source, GatewayList), c => c.Type == "GatewayMaker");

        Assert.Equal(CandidateKind.MakerOfListedObjects, candidate.Kind);
        Assert.False(candidate.OnAnEffectPath);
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

        var candidate = Assert.Single(Fixture.Candidates(source, GatewayList), c => c.Type == "GatewayMaker");

        Assert.Equal(CandidateKind.MakerOfListedObjects, candidate.Kind);
    }

    [Fact]
    public void Find_MakerMarkedAsAFactory_IsOnAnEffectPath()
    {
        var source = GatewaySource + """

            public interface IGatewayMaker { IGateway Make(); }

            public sealed class GatewayMaker : IGatewayMaker
            {
                public IGateway Make() => new Gateway();
            }
            """;
        var list = """
            { "effectPaths": [
              { "type": "IGateway", "kind": "calls", "methods": [ "SendAsync" ] },
              { "type": "IGatewayMaker", "kind": "creates", "methods": [ "Make" ] } ] }
            """;

        var candidate = Assert.Single(Fixture.Candidates(source, list), c => c.Type == "GatewayMaker");

        Assert.True(candidate.OnAnEffectPath);
    }

    [Fact]
    public void Find_MethodThatOnlyPassesOnAnObjectAMarkedFactoryBuilt_IsNotACandidate()
    {
        var source = GatewaySource + """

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
        var list = """
            { "effectPaths": [
              { "type": "IGateway", "kind": "calls", "methods": [ "SendAsync" ] },
              { "type": "IGatewayMaker", "kind": "creates", "methods": [ "Make" ] } ] }
            """;

        Assert.DoesNotContain(Fixture.Candidates(source, list), c => c.Type == "Caller");
    }

    [Fact]
    public void Find_MethodThatBuildsAnObjectNoListedInterfaceCovers_IsNotACandidate()
    {
        var source = GatewaySource + """

            public interface IPlain { }

            public sealed class Plain : IPlain { }

            public sealed class PlainMaker
            {
                public IPlain Make() => new Plain();
            }
            """;

        Assert.DoesNotContain(Fixture.Candidates(source, GatewayList), c => c.Type == "PlainMaker");
    }

    [Fact]
    public void Problems_MakerNoListCovers_NamesWhatItBuilds()
    {
        var source = GatewaySource + """

            public sealed class GatewayMaker
            {
                public IGateway Make() => new Gateway();
            }
            """;

        var problems = OutboundCandidates.Problems(Fixture.Candidates(source, GatewayList), NonEffectList.Parse(NoNonEffects));

        Assert.Contains(problems, p => p.StartsWith("GatewayMaker", StringComparison.Ordinal)
                                       && p.Contains("builds an object of a listed interface", StringComparison.Ordinal));
    }
}
