using BehaviorTracer.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>The recorder names a consumer by its class, so a consumer that inherits its handler method has a card of its own.</summary>
public class InheritedHandlerTests
{
    [Fact]
    public void Cards_OfConsumersThatShareTheHandlerMethodOfTheirBase_AreOnePerConsumerUnderItsOwnName()
    {
        var cards = Fixture.Trace("""
            namespace Fixture
            {
                public sealed record Created;

                public sealed record Cancelled;

                public abstract class NoticeHandlerBase<TEvent> : IntegrationEventHandlerBase<TEvent>
                {
                    protected override Task ProcessAsync(TEvent @event, CancellationToken cancellationToken) => Task.CompletedTask;
                }

                public sealed class CreatedHandler : NoticeHandlerBase<Created> { }

                public sealed class CancelledHandler : NoticeHandlerBase<Cancelled> { }

                public sealed class SecondCreatedHandler : NoticeHandlerBase<Created> { }
            }
            """);

        Assert.Equal(
            ["Fixture.CancelledHandler.ProcessAsync", "Fixture.CreatedHandler.ProcessAsync", "Fixture.SecondCreatedHandler.ProcessAsync"],
            cards.Select(card => card.Id).Order(StringComparer.Ordinal));
    }
}
