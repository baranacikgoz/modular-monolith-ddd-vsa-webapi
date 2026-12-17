using BehaviorTracer.Analysis;
using BehaviorTracer.Model;
using BehaviorTracer.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>Recurring jobs start where they are registered, and a registration the tracer cannot read is reported.</summary>
public class ScheduledJobTests
{
    private const string Job = """
        namespace Fixture
        {
            public sealed class SweepOptions
            {
                public string Cron { get; set; } = "";
            }

            public static class SweepErrors
            {
                public static readonly Error Stale = new("stale");
            }

            public sealed class SweepService
            {
                public Task SweepAsync(CancellationToken cancellationToken) => Task.CompletedTask;
            }
        }
        """;

    private static (IReadOnlyList<BehaviorCard> Cards, DiscoveredEntries Found) Trace(string registration, string extra = "")
    {
        var source = $$"""
            {{Job}}
            {{extra}}
            namespace Fixture
            {
                public sealed class Registrar(IRecurringBackgroundJobs jobs, IRecurringJobManager manager, SweepOptions options)
                {
                    private const string JobId = "sweep";

                    public void Start()
                    {
                        {{registration}}
                    }
                }
            }
            """;
        return Fixture.Trace([("App", source)]);
    }

    [Fact]
    public void Find_RecurringJobRegisteredOnTheJobsInterface_IsAScheduledEntryWithItsIdAndCronSource()
    {
        var (_, found) = Trace("var cron = options.Cron; jobs.AddOrUpdate<SweepService>(JobId, s => s.SweepAsync(CancellationToken.None), () => cron);");

        var entry = Assert.Single(found.Entries, e => e.Kind == EntryKind.ScheduledJob);
        Assert.Equal("Fixture.SweepService.SweepAsync", entry.Id);
        Assert.Equal(new ScheduleInfo("sweep", "options.Cron"), entry.Schedule);
        Assert.Empty(found.UnresolvedRegistrations);
    }

    [Fact]
    public void Find_RecurringJobRegisteredWithATypedLambdaParameterOnTheJobManager_IsAScheduledEntry()
    {
        var (_, found) = Trace("manager.AddOrUpdate(\"manager-sweep\", (SweepService job) => job.SweepAsync(CancellationToken.None), () => options.Cron);");

        var entry = Assert.Single(found.Entries, e => e.Kind == EntryKind.ScheduledJob);
        Assert.Equal("Fixture.SweepService.SweepAsync", entry.Id);
        Assert.Equal(new ScheduleInfo("manager-sweep", "options.Cron"), entry.Schedule);
    }

    [Fact]
    public void Find_JobMethodInheritedFromABaseClass_IsNamedAfterTheClassTheRegistrationNames()
    {
        const string extra = """
            namespace Fixture
            {
                public abstract class BaseJob
                {
                    public Task RunAsync(CancellationToken cancellationToken) => Task.CompletedTask;
                }

                public sealed class FirstJob : BaseJob
                {
                }

                public sealed class SecondJob : BaseJob
                {
                }
            }
            """;
        var (_, found) = Trace(
            "jobs.AddOrUpdate<FirstJob>(\"first\", j => j.RunAsync(CancellationToken.None), () => \"0 * * * *\"); jobs.AddOrUpdate<SecondJob>(\"second\", j => j.RunAsync(CancellationToken.None), () => \"0 1 * * *\");",
            extra);

        var ids = found.Entries.Where(e => e.Kind == EntryKind.ScheduledJob).Select(e => e.Id).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(["Fixture.FirstJob.RunAsync", "Fixture.SecondJob.RunAsync"], ids);
        Assert.Equal("0 * * * *", found.Entries.Single(e => e.Id == "Fixture.FirstJob.RunAsync").Schedule!.Cron);
    }

    [Fact]
    public void Trace_ScheduledJob_ListsWhatItQueuesAndWhatTheHandlerOfThatMessageDoes()
    {
        const string extra = """
            namespace Fixture
            {
                public sealed record DueEvent(int Id);

                public interface IOutbox
                {
                    void Collect(object message);
                }

                public sealed class QueueingService(IOutbox outbox)
                {
                    public Task SweepAsync(CancellationToken cancellationToken)
                    {
                        outbox.Collect(new DueEvent(1));
                        return Task.CompletedTask;
                    }
                }

                public sealed class DueHandler : IntegrationEventHandlerBase<DueEvent>
                {
                    protected override Task ProcessAsync(DueEvent @event, CancellationToken cancellationToken) =>
                        throw new InvalidOperationException(SweepErrors.Stale.Code);
                }
            }
            """;
        var (cards, _) = Trace("jobs.AddOrUpdate<QueueingService>(JobId, s => s.SweepAsync(CancellationToken.None), () => options.Cron);", extra);

        var card = Fixture.CardOf(cards, "QueueingService.SweepAsync");

        Assert.Equal(EntryKind.ScheduledJob, card.Kind);
        Assert.Equal(["Publishes DueEvent", "Refuses SweepErrors.Stale"], Fixture.Lines(card));
        Assert.Contains("publishes DueEvent", card.Effects[1].Via, StringComparer.Ordinal);
    }

    [Fact]
    public void Find_RegistrationThatOnlyPassesItsArgumentsOn_IsNeitherAnEntryNorUnresolved()
    {
        const string extra = """
            namespace Fixture
            {
                public sealed class JobsWrapper(IRecurringBackgroundJobs inner)
                {
                    public void AddOrUpdate(string id, System.Linq.Expressions.Expression<Func<Task>> call, Func<string> cron) =>
                        inner.AddOrUpdate(id, call, cron);
                }
            }
            """;
        var (_, found) = Trace(string.Empty, extra);

        Assert.DoesNotContain(found.Entries, e => e.Kind == EntryKind.ScheduledJob);
        Assert.Empty(found.UnresolvedRegistrations);
    }

    [Fact]
    public void Find_RegistrationOfALocalExpressionVariable_IsReportedUnresolved()
    {
        var (_, found) = Trace(
            "System.Linq.Expressions.Expression<Func<Task>> call = () => Task.CompletedTask; jobs.AddOrUpdate(JobId, call, () => options.Cron);");

        var registration = Assert.Single(found.UnresolvedRegistrations);
        Assert.Contains("recurring job sweep", registration.Registration, StringComparison.Ordinal);
        Assert.Contains("not a lambda", registration.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public void Find_RegistrationOfAMethodOnAnInterface_IsReportedUnresolvedBecauseItHasNoBody()
    {
        const string extra = """
            namespace Fixture
            {
                public interface IJob
                {
                    Task RunAsync(CancellationToken cancellationToken);
                }
            }
            """;
        var (_, found) = Trace("jobs.AddOrUpdate<IJob>(JobId, j => j.RunAsync(CancellationToken.None), () => options.Cron);", extra);

        var registration = Assert.Single(found.UnresolvedRegistrations);
        Assert.Contains("no body", registration.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public void Find_RegistrationOfALambdaThatIsNotASingleCall_IsReportedUnresolved()
    {
        var (_, found) = Trace("jobs.AddOrUpdate(JobId, () => options.Cron.Length > 0 ? Task.CompletedTask : Task.CompletedTask, () => options.Cron);");

        var registration = Assert.Single(found.UnresolvedRegistrations);
        Assert.Contains("not a single method call", registration.Reason, StringComparison.Ordinal);
    }
}
