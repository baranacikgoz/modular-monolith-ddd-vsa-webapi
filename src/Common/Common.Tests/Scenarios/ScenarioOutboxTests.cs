using System.Text.Json;
using Common.Application.Auth;
using Common.Application.EventBus;
using Common.Infrastructure.EventBus;
using Common.IntegrationEvents;
using Common.Tests.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1515, CA1707 // Test types are public for serialization; underscores in test names

public sealed record FirstQueued : IntegrationEvent;

public sealed record SecondQueued : IntegrationEvent;

/// <summary>
///     The integration events of a record are the ones the act put into the outbox, through the save every module makes. What
///     another process queues meanwhile is that process's own, like the rows it writes.
/// </summary>
public sealed class ScenarioOutboxTests(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "scenario-outbox-" + Guid.NewGuid().ToString("N"), "scenarios");

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        var parent = Path.GetDirectoryName(_root)!;
        if (Directory.Exists(parent))
        {
            Directory.Delete(parent, recursive: true);
        }
    }

    [Fact]
    public async Task Queue_InsideAnAct_IsRecordedInTheOrderOfTheQueue()
    {
        var events = await EventsOfAsync((_, services) => QueueAsync(services, new FirstQueued(), new SecondQueued()));

        Assert.Equal([nameof(FirstQueued), nameof(SecondQueued)], events);
    }

    [Fact]
    public async Task Queue_AsideFromTheAct_IsNotRecorded()
    {
        var events = await EventsOfAsync(async (log, services) =>
        {
            await QueueAsync(services, new FirstQueued());
            using (log.Aside())
            {
                await QueueAsync(services, new SecondQueued());
            }
        });

        Assert.Equal([nameof(FirstQueued)], events);
    }

    [Fact]
    public async Task Queue_InATransactionThatIsRolledBack_IsNotRecorded()
    {
        var events = await EventsOfAsync(async (_, services) =>
        {
            await using var scope = services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<SaveProbeDbContext>();
            await using var transaction = await context.Database.BeginTransactionAsync();
            scope.ServiceProvider.GetRequiredService<IIntegrationEventOutbox>().Collect(new FirstQueued());
            await context.SaveChangesAsync();
            await transaction.RollbackAsync();
        });

        Assert.Empty(events);
    }

    private static async Task QueueAsync(IServiceProvider services, params IntegrationEvent[] events)
    {
        await using var scope = services.CreateAsyncScope();
        var outbox = scope.ServiceProvider.GetRequiredService<IIntegrationEventOutbox>();
        foreach (var @event in events)
        {
            outbox.Collect(@event);
        }

        await scope.ServiceProvider.GetRequiredService<SaveProbeDbContext>().SaveChangesAsync();
    }

    /// <summary>The integration events that the record of an act holds, the act being what <paramref name="act" /> does.</summary>
    private async Task<IReadOnlyList<string?>> EventsOfAsync(Func<ScenarioLog, IServiceProvider, Task> act)
    {
        var log = new ScenarioLog(new ScenarioStore(_root, update: true));
        await using var services = await ServicesAsync(new ScenarioDatabaseRecorder(log));

        using (log.Begin("Shop.Tests", "T"))
        using (log.EnterEntry("sweep Shop"))
        {
            await act(log, services);
        }

        Assert.Empty(log.Drain());
        using var file = JsonDocument.Parse(
            await File.ReadAllTextAsync(Path.Combine(_root, "Shop.Tests", ScenarioStore.FileName("sweep Shop"))));
        return
        [
            .. file.RootElement.GetProperty("scenarios")[0].GetProperty("integrationEvents").EnumerateArray().Select(e => e.GetString())
        ];
    }

    private async Task<ServiceProvider> ServicesAsync(ScenarioDatabaseRecorder recorder)
    {
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton(TimeProvider.System)
            .AddSingleton(Substitute.For<ICurrentUser>())
            .AddScoped<EventDispatcher>()
            .AddScoped<IntegrationEventOutbox>()
            .AddScoped<IIntegrationEventOutbox>(sp => sp.GetRequiredService<IntegrationEventOutbox>())
            .AddDbContext<SaveProbeDbContext>(o => o.UseNpgsql(Factory.ConnectionString).AddInterceptors(recorder.Interceptors))
            .BuildServiceProvider();

        await using var scope = services.CreateAsyncScope();
        await SaveProbeDbContext.EnsureTablesAsync(scope.ServiceProvider.GetRequiredService<SaveProbeDbContext>());
        return services;
    }
}
