using System.Text.Json;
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

        using (Act(factory))
        {
            ScenarioActs.Consumer(factory.Services, typeof(PublishingHandler));
            await using var scope = factory.Services.CreateAsyncScope();
            await scope.ServiceProvider.GetRequiredService<PublishingHandler>().Consume(Delivery(new PromotionRequested()));
        }

        Assert.Empty(log.Drain());
        var entry = EntryNames.Consume(typeof(PublishingHandler));
        using var record = JsonDocument.Parse(await File.ReadAllTextAsync(
            Path.Combine(factory.Records, "Common.Tests", ScenarioStore.FileName(entry)), TestContext.Current.CancellationToken));
        Assert.Equal(entry, record.RootElement.GetProperty("entry").GetString());
        var scenario = Assert.Single(record.RootElement.GetProperty("scenarios").EnumerateArray());
        Assert.Equal(
            [nameof(ContactResolved)],
            scenario.GetProperty("integrationEvents").EnumerateArray().Select(published => published.GetString()));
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

    /// <summary>Marks the call the test is about, as <c>BaseIntegrationTest.Act</c> does for a host the test builds itself.</summary>
    private static IDisposable Act(IntegrationTestFactory factory)
    {
        var test = TestContext.Current.Test?.TestDisplayName
                   ?? throw new InvalidOperationException("An act needs a running test.");
        return factory.Services.GetRequiredService<ScenarioLog>().Begin("Common.Tests", test);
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

    /// <summary>
    ///     A host whose recorder writes into a folder of its own, deleted with the host. The handler of this test is no entry
    ///     point of the cards, so its record is no committed scenario: the test reads it where it was written.
    /// </summary>
    private sealed class PublishingFactory : IntegrationTestFactory
    {
        public string Records { get; } = Path.Combine(Path.GetTempPath(), "scenario-publish-" + Guid.NewGuid().ToString("N"));

        protected override string[] GetActiveModules()
        {
            return ["Outbox"];
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.ConfigureTestServices(services =>
            {
                services.AddScoped<PublishingHandler>();
                services.AddSingleton(_ => new ScenarioLog(ConnectionString, new ScenarioStore(Records, update: true)));
            });
        }

        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();
            if (Directory.Exists(Records))
            {
                Directory.Delete(Records, recursive: true);
            }
        }
    }
}
