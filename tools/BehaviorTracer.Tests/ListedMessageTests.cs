using BehaviorTracer.Analysis;
using BehaviorTracer.Model;
using BehaviorTracer.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>A message put on the bus without the outbox, and the kinds of an effect path list entry that carry a message or build objects.</summary>
public class ListedMessageTests
{
    private const string BusList = """
        { "effectPaths": [ { "type": "IPublishEndpoint", "kind": "publishes", "methods": [ "Publish" ] } ] }
        """;

    private const string Bus = """
        namespace Fixture
        {
            public interface IPublishEndpoint
            {
                Task Publish<T>(T message, CancellationToken cancellationToken = default) where T : class;

                Task Publish<T>(object values, CancellationToken cancellationToken = default) where T : class;
            }

            public sealed record ContactResolved(string Phone);

            public static class ContactErrors
            {
                public static readonly Error Unreachable = new("unreachable");
            }

            public sealed class ContactHandler : IntegrationEventHandlerBase<ContactResolved>
            {
                protected override Task ProcessAsync(ContactResolved @event, CancellationToken cancellationToken)
                {
                    if (@event.Phone.Length == 0)
                    {
                        throw new InvalidOperationException(ContactErrors.Unreachable.Code);
                    }

                    return Task.CompletedTask;
                }
            }
        }
        """;

    [Fact]
    public void Trace_PublishStraightOnTheBus_IsAPublishedEventAndItsHandlerIsWalkedWithTheMessageAsItIsBuilt()
    {
        var source = $$"""
            {{Bus}}
            namespace Fixture
            {
                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/promote", Handle);

                    private static Task Handle(IPublishEndpoint bus, CancellationToken ct) =>
                        bus.Publish(new ContactResolved(""), ct);
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source, BusList), "Endpoint.Handle");

        var lines = Fixture.Lines(card);
        Assert.Equal(2, lines.Count);
        Assert.Equal("Publishes ContactResolved", lines[0]);
        Assert.StartsWith("Refuses ContactErrors.Unreachable", lines[1], StringComparison.Ordinal);
        Assert.Contains("publishes ContactResolved", card.Effects[1].Via, StringComparer.Ordinal);
    }

    [Fact]
    public void Trace_PublishByValues_IsNamedByItsTypeArgument()
    {
        var source = $$"""
            {{Bus}}
            namespace Fixture
            {
                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/promote", Handle);

                    private static Task Handle(IPublishEndpoint bus, CancellationToken ct) =>
                        bus.Publish<ContactResolved>(new { Phone = "1" }, ct);
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source, BusList), "Endpoint.Handle");

        Assert.Equal("Publishes ContactResolved", Fixture.Lines(card)[0]);
    }

    [Fact]
    public void Trace_PublishWhenTheEndpointIsNotOnTheList_IsNotAnEffect()
    {
        var source = $$"""
            {{Bus}}
            namespace Fixture
            {
                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/promote", Handle);

                    private static Task Handle(IPublishEndpoint bus, CancellationToken ct) =>
                        bus.Publish(new ContactResolved("1"), ct);
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Empty(card.Effects);
    }

    [Fact]
    public void List_EntryOfKindCreates_MarksAFactoryAndIsNoEffect()
    {
        var list = EffectPathList.Parse("""
            { "effectPaths": [ { "type": "IGatewayFactory", "kind": "creates", "methods": [ "Create" ] } ] }
            """);

        Assert.True(list.IsFactory("IGatewayFactory"));
        Assert.True(list.ListsType("IGatewayFactory"));
        Assert.False(list.TryGet("IGatewayFactory", "Create", out _));
        Assert.False(list.IsFactory("IOther"));
    }

    [Fact]
    public void List_FactoryOnTheList_CoversAClassThatImplementsItWithoutANonEffectsEntry()
    {
        var source = """
            public interface IGateway { Task SendAsync(); }

            public interface IGatewayFactory { IGateway Create(); }

            public sealed class GatewayFactory(System.Net.Http.HttpClient client) : IGatewayFactory
            {
                public IGateway Create() => throw new NotImplementedException();
            }
            """;
        var list = """
            { "effectPaths": [
              { "type": "IGateway", "kind": "calls", "methods": [ "SendAsync" ] },
              { "type": "IGatewayFactory", "kind": "creates", "methods": [ "Create" ] } ] }
            """;

        var candidates = Fixture.Candidates(source, list);

        Assert.True(Assert.Single(candidates, c => c.Type == "GatewayFactory").OnAnEffectPath);
    }

    [Fact]
    public void List_OfKindNobodyKnows_IsRefused()
    {
        var exception = Assert.Throws<InvalidDataException>(() => EffectPathList.Parse("""
            { "effectPaths": [ { "type": "IFoo", "kind": "teleports", "methods": [ "Go" ] } ] }
            """));

        Assert.Contains("creates", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void List_OfTheTemplate_NamesTheBusTheRequestClientTheWarehouseFactoryAndTheGroupsOfAHub()
    {
        var list = EffectPathList.Load([Path.Combine(AppContext.BaseDirectory, Options.TemplateEffectPathFile)]);

        Assert.True(list.TryGet("IPublishEndpoint", "Publish", out var publish));
        Assert.Equal(EffectKind.Publishes, publish.Kind);
        Assert.True(list.TryGet("IInterModuleRequestClient", "SendAsync", out var request));
        Assert.Equal(EffectKind.Requests, request.Kind);
        Assert.True(list.IsFactory("IWarehouseGatewayFactory"));
        Assert.True(list.TryGet("IGroupManager", "AddToGroupAsync", out var group));
        Assert.Equal(EffectKind.Stores, group.Kind);
    }
}
