using Common.Application.EventBus;
using Common.Application.Options;
using Common.Application.Persistence.Inbox;
using Common.IntegrationEvents;
using MassTransit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;
using ZiggyCreatures.Caching.Fusion;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     An integration event handler of a module without a database publishes on the bus itself, because it has no outbox.
///     The template has no such module, so the handler here is one of the test's own, built the way those handlers are
///     (the stateless inbox, <c>IPublishEndpoint</c>).
/// </summary>
[Collection("IntegrationTestCollection")]
public sealed class ScenarioDirectPublishHostTests
{
    [Fact]
    public async Task Consume_OfAHandlerThatPublishesOnTheBusItself_WritesTheEventTypeAmongTheIntegrationEventsOfTheScenario()
    {
        await using var factory = new PublishingFactory();
        await factory.InitializeAsync();
        var log = factory.Services.GetRequiredService<ScenarioLog>();

        using (log.Begin("Common.Tests", TestContext.Current.Test!.TestDisplayName))
        {
            ScenarioActs.Consumer(factory.Services, typeof(PublishingHandler));
            await using var scope = factory.Services.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<PublishingHandler>().Consume(Delivery(new PromotionRequested()));
        }

        Assert.Empty(log.Drain());
        var entry = EntryNames.Consume(typeof(PublishingHandler));
        var committed = await File.ReadAllTextAsync(
            Path.Combine(TestPaths.RepositoryRoot, "scenarios", "Common.Tests", ScenarioStore.FileName(entry)),
            TestContext.Current.CancellationToken);
        Assert.Contains(nameof(ContactResolved), committed, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Publish_OutsideAnAct_IsPassedOnAndWritesNoScenario()
    {
        await using var factory = new PublishingFactory();
        await factory.InitializeAsync();
        var log = factory.Services.GetRequiredService<ScenarioLog>();

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<PublishingHandler>().Consume(Delivery(new PromotionRequested()));
        }

        Assert.Empty(log.Drain());
        Assert.Null(log.Current);
    }

    private static ConsumeContext<PromotionRequested> Delivery(PromotionRequested @event)
    {
        var context = Substitute.For<ConsumeContext<PromotionRequested>>();
        context.Message.Returns(@event);
        context.CancellationToken.Returns(CancellationToken.None);
        return context;
    }

    public sealed record PromotionRequested : IntegrationEvent;

    public sealed record ContactResolved : IntegrationEvent;

    internal sealed class PublishingHandler(
        IPublishEndpoint publishEndpoint,
        IFusionCache cache,
        IOptions<CachingOptions> cachingOptions,
        ILogger<PublishingHandler> logger)
        : IntegrationEventHandlerBase<PromotionRequested>(cache, cachingOptions, StatelessInboxStore.Instance, logger)
    {
        protected override Task ProcessAsync(PromotionRequested @event, CancellationToken cancellationToken)
        {
            return publishEndpoint.Publish(new ContactResolved(), cancellationToken);
        }
    }

    private sealed class PublishingFactory : IntegrationTestFactory
    {
        protected override string[] GetActiveModules()
        {
            return ["Outbox"];
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.ConfigureTestServices(services => services.AddScoped<PublishingHandler>());
        }
    }
}
