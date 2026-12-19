using BehaviorTracer.Analysis;
using BehaviorTracer.Model;
using BehaviorTracer.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>A message put on the bus without the outbox, and the marks of a factory that builds ways out.</summary>
public class ListedMessageTests
{
    private const string BusMark =
        "[assembly: Platform.OutboundLibraryType(typeof(Fixture.IPublishEndpoint), Platform.OutboundKind.Publishes)]";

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

        var card = Fixture.CardOf(Fixture.Trace(source, BusMark), "Endpoint.Handle");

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

        var card = Fixture.CardOf(Fixture.Trace(source, BusMark), "Endpoint.Handle");

        Assert.Equal("Publishes ContactResolved", Fixture.Lines(card)[0]);
    }

    [Fact]
    public void Trace_PublishWhenTheEndpointIsNotMarked_IsNotAnEffect()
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
    public void Candidates_MarkedFactory_CoversAClassThatImplementsItWithoutANonEffectsEntry()
    {
        var source = """
            [Outbound(OutboundKind.Calls)]
            public interface IGateway { Task SendAsync(); }

            [OutboundFactory]
            public interface IGatewayFactory { IGateway Create(); }

            public sealed class GatewayFactory(System.Net.Http.HttpClient client) : IGatewayFactory
            {
                public IGateway Create() => throw new NotImplementedException();
            }
            """;

        var candidates = Fixture.Candidates(source);

        Assert.True(Assert.Single(candidates, c => c.Type == "GatewayFactory").BehindAMark);
    }

}
