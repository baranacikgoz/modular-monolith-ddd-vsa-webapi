using Common.IntegrationEvents;
using Common.Tests.Scenarios;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using ZiggyCreatures.Caching.Fusion;

namespace Common.Tests.Helpers;

/// <summary>
///     Drives a consumer's <c>Consume</c> directly, one DI scope per delivery exactly as MassTransit does (the consumers
///     are registered by MassTransit's assembly scan), against the real schema of its module. The
///     <see cref="ConsumeContext{T}" /> substitute only carries the message and the token: the inbox row and the
///     transaction around the side effect are what is under test, not the transport.
/// </summary>
public static class ConsumerHarness
{
    public static async Task DeliverAsync<THandler, TEvent>(IServiceProvider root, TEvent @event)
        where THandler : class, IConsumer<TEvent>
        where TEvent : class
    {
        ScenarioActs.Consumer(root, typeof(THandler));
        await using var scope = root.CreateAsyncScope();
        await DeliverToAsync(scope.ServiceProvider.GetRequiredService<THandler>(), @event);
    }

    /// <summary>Delivers to a consumer the test built itself, for a test that swaps one of its dependencies.</summary>
    public static async Task DeliverToAsync<TEvent>(IConsumer<TEvent> handler, TEvent @event)
        where TEvent : class
    {
        ArgumentNullException.ThrowIfNull(handler);
        var context = Substitute.For<ConsumeContext<TEvent>>();
        context.Message.Returns(@event);
        context.CancellationToken.Returns(CancellationToken.None);
        await handler.Consume(context);
    }

    /// <summary>
    ///     Simulates the idempotency cache losing the key (Redis blip, other instance), so only the inbox and the
    ///     handler's own guards stand between a redelivery and a second side effect.
    /// </summary>
    public static Task ForgetAsync<THandler>(IServiceProvider root, IntegrationEvent @event)
    {
        ArgumentNullException.ThrowIfNull(@event);
        return root.GetRequiredService<IFusionCache>()
            .RemoveAsync($"processed_event:{typeof(THandler).Name}:{@event.Id}").AsTask();
    }
}
