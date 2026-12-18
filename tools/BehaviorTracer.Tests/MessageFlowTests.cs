using BehaviorTracer.Model;
using BehaviorTracer.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>Entry points, and what a raised, published or requested message does in the handlers that receive it.</summary>
public class MessageFlowTests
{
    private const string Events = """
        namespace Fixture
        {
            public enum Actor { Consumer, Operator }

            public sealed record ItemCancelled(Actor By);

            public static class MessageErrors
            {
                public static readonly Error Unreachable = new("unreachable");
            }

            public sealed class ConsumerOnlyHandler : DomainEventHandlerBase<ItemCancelled>
            {
                public override Task HandleAsync(ItemCancelled @event, CancellationToken cancellationToken)
                {
                    if (@event.By != Actor.Consumer)
                    {
                        return Task.CompletedTask;
                    }

                    throw new InvalidOperationException(MessageErrors.Unreachable.Code);
                }
            }
        }
        """;

    [Theory]
    [InlineData("Actor.Operator", false)]
    [InlineData("Actor.Consumer", true)]
    public void Trace_RaisedEvent_WalksItsHandlerWithTheEventAsItIsBuiltHere(string actor, bool reaches)
    {
        var source = $$"""
            {{Events}}
            namespace Fixture
            {
                public sealed class Item : Aggregate
                {
                    public void Cancel(Actor by) => RaiseEvent(new ItemCancelled(by));
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/cancel", Handle);

                    private static void Handle(Item item) => item.Cancel({{actor}});
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");

        Assert.Equal("Raises ItemCancelled", Fixture.Describe(card.Effects[0]));
        Assert.Equal(reaches ? 1 : 0, card.Effects.Count(e => e.Via.Any(v => v.Contains("ConsumerOnlyHandler", StringComparison.Ordinal))));
    }

    private const string Changes = """
        namespace Fixture
        {
            public abstract record Changed;

            public sealed record Grew : Changed;

            public sealed record Shrank : Changed;

            public static class MessageErrors
            {
                public static readonly Error Unreachable = new("unreachable");
            }

            public sealed class GrewHandler : DomainEventHandlerBase<Grew>
            {
                public override Task HandleAsync(Grew @event, CancellationToken cancellationToken) =>
                    throw new InvalidOperationException(MessageErrors.Unreachable.Code);
            }

            public sealed class Item : Aggregate
            {
                public void Resize(int by)
                {
                    var @event = by > 0 ? new Grew() : (Changed)new Shrank();
                    RaiseEvent(@event);
                }

                public void CrossLimit(int quantity)
                {
                    var crossed = quantity < 5 ? new Grew() : null;
                    RaiseWhenNotNull(crossed);
                }

                private void RaiseWhenNotNull(Changed? @event)
                {
                    if (@event is not null)
                    {
                        RaiseEvent(@event);
                    }
                }
            }
        }
        """;

    private static BehaviorCard ChangeCard(string call)
    {
        var source = $$"""
            {{Changes}}
            namespace Fixture
            {
                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/change", Handle);

                    private static void Handle(Item item, int by) => item.{{call}};
                }
            }
            """;

        return Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");
    }

    [Fact]
    public void Trace_RaisedEventThatIsOneOfTwo_IsBothUnderTheConditionThatPicksIt()
    {
        var card = ChangeCard("Resize(by)");

        Assert.Equal(
            ["Raises Grew when by > 0", "Refuses MessageErrors.Unreachable when by > 0", "Raises Shrank when !(by > 0)"],
            Fixture.Lines(card));
    }

    [Fact]
    public void Trace_RaisedEventBehindAParameterOfABaseType_IsNamedByWhatTheCallerPasses()
    {
        var card = ChangeCard("CrossLimit(by)");

        Assert.Equal(
            ["Raises Grew when @event is not null", "Refuses MessageErrors.Unreachable when @event is not null"],
            Fixture.Lines(card));
    }

    [Fact]
    public void Find_HandlerOnAHandlerBase_IsAnEntryOfItsKindEvenWhenNothingCallsIt()
    {
        var (cards, found) = Fixture.Trace([("App", Events)]);

        var entry = Assert.Single(found.Entries);
        Assert.Equal(EntryKind.DomainEventHandler, entry.Kind);
        Assert.Equal("Fixture.ConsumerOnlyHandler.HandleAsync", entry.Id);
        Assert.Single(cards);
    }

    private const string RequestClientList = """
        { "effectPaths": [ { "type": "IInterModuleRequestClient", "kind": "requests", "methods": [ "SendAsync" ] } ] }
        """;

    private const string LookupEndpoint = """
        public static class Endpoint
        {
            public static void Map(object app) => app.MapGet("/lookup", Handle);

            private static Task<LookupResponse> Handle(IInterModuleRequestClient client, string key, CancellationToken ct) =>
                client.SendAsync<LookupRequest, LookupResponse>(new LookupRequest(key), ct);
        }
        """;

    [Fact]
    public void Trace_InterModuleRequest_WalksTheHandlerOfThatRequest()
    {
        var source = $$"""
            namespace Fixture
            {
                public sealed record LookupRequest(string Key) : IInterModuleRequest<LookupResponse>;

                public sealed record LookupResponse(string Value);

                public sealed record Looked;

                public sealed class Lookups : Aggregate
                {
                    public void Look() => RaiseEvent(new Looked());
                }

                public sealed class LookupHandler : InterModuleRequestHandler<LookupRequest, LookupResponse>
                {
                    public override Task<LookupResponse> HandleAsync(LookupRequest request, CancellationToken cancellationToken)
                    {
                        new Lookups().Look();
                        return Task.FromResult(new LookupResponse("v"));
                    }
                }

                {{LookupEndpoint}}
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source, RequestClientList), "Endpoint.Handle");

        Assert.Equal(["Requests LookupRequest", "Raises Looked"], Fixture.Lines(card));
        Assert.Contains("requests LookupRequest", card.Effects[1].Via, StringComparer.Ordinal);
    }

    private static string LookupWithRefusal(string response) => $$"""
        namespace Fixture
        {
            public sealed record LookupRequest(string Key) : IInterModuleRequest<LookupResponse>;

            {{response}}

            public static class LookupErrors
            {
                public static readonly Error Missing = new("missing");
            }

            public sealed class LookupHandler : InterModuleRequestHandler<LookupRequest, LookupResponse>
            {
                public override Task<LookupResponse> HandleAsync(LookupRequest request, CancellationToken cancellationToken)
                {
                    if (request.Key.Length == 0)
                    {
                        throw new InvalidOperationException(LookupErrors.Missing.Code);
                    }

                    return Task.FromResult(new LookupResponse("v"));
                }
            }

            {{LookupEndpoint}}
        }
        """;

    [Fact]
    public void Trace_RefusalInARequestHandlerWhoseResponseCannotCarryIt_IsTheHandlersOwnAndNotTheSenders()
    {
        var source = LookupWithRefusal("public sealed record LookupResponse(string Value);");

        var cards = Fixture.Trace(source, RequestClientList);

        Assert.Equal(["Requests LookupRequest"], Fixture.Lines(Fixture.CardOf(cards, "Endpoint.Handle")));
        Assert.Equal(
            ["Refuses LookupErrors.Missing when request.Key.Length == 0"],
            Fixture.Lines(Fixture.CardOf(cards, "LookupHandler.HandleAsync")));
    }

    [Fact]
    public void Trace_RefusalInARequestHandlerWhoseResponseCarriesAnError_ReachesTheSender()
    {
        var source = LookupWithRefusal("public sealed record LookupResponse(string Value, Error? Failure = null);");

        var card = Fixture.CardOf(Fixture.Trace(source, RequestClientList), "Endpoint.Handle");

        Assert.Equal(
            ["Requests LookupRequest", "Refuses LookupErrors.Missing when request.Key.Length == 0"],
            Fixture.Lines(card));
    }

    [Fact]
    public void Find_RouteMappedToALambda_IsReportedAsUnresolvedAndNotSkipped()
    {
        var source = """
            namespace Fixture
            {
                public static class Endpoint
                {
                    public static void Map(object app) => app.MapGet("/inline", () => "x");
                }
            }
            """;

        var (_, found) = Fixture.Trace([("App", source)]);

        var route = Assert.Single(found.UnresolvedRegistrations);
        Assert.Contains("GET /inline", route.Registration, StringComparison.Ordinal);
        Assert.Contains("lambda", route.Reason, StringComparison.Ordinal);
        Assert.DoesNotContain(found.Entries, e => e.Kind == EntryKind.Route);
    }

    [Fact]
    public void Find_RouteMappedToAnInterfaceMember_IsReportedAsUnresolvedBecauseItHasNoBody()
    {
        var source = """
            namespace Fixture
            {
                public interface IHandler
                {
                    void Handle(int id);
                }

                public static class Endpoint
                {
                    public static void Map(object app, IHandler handler) => app.MapPost("{id}/cancel", handler.Handle);
                }
            }
            """;

        var (_, found) = Fixture.Trace([("App", source)]);

        var route = Assert.Single(found.UnresolvedRegistrations);
        Assert.Contains("no body", route.Reason, StringComparison.Ordinal);
        Assert.DoesNotContain(found.Entries, e => e.Kind == EntryKind.Route);
    }

    [Fact]
    public void Find_RouteMappedToAMethodGroup_IsAnEntryWithItsVerbAndTemplate()
    {
        var source = """
            namespace Fixture
            {
                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("{id}/cancel", Handle);

                    private static void Handle(int id) { }
                }
            }
            """;

        var (_, found) = Fixture.Trace([("App", source)]);

        var entry = Assert.Single(found.Entries, e => e.Kind == EntryKind.Route);
        Assert.Equal(new RouteInfo("POST", "{id}/cancel"), entry.Route);
        Assert.Empty(found.UnresolvedRegistrations);
    }
}
