using BehaviorTracer.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>
///     A virtual call is decided only when the class that runs it is certain. A base body never decides for an override. When
///     the class is not certain, the card lists what each class the object can be would do.
/// </summary>
public class VirtualCallTests
{
    private static IReadOnlyList<string> Trace(string handlerSignature, string handlerCall)
    {
        var source = $$"""
            namespace Fixture
            {
                public static class SignalErrors
                {
                    public static readonly Error NobodyToTell = new("nobody");
                }

                public abstract class Notifier
                {
                    protected virtual string? Recipient() => null;

                    public Error? Notify()
                    {
                        if (Recipient() is null)
                        {
                            return SignalErrors.NobodyToTell;
                        }

                        return null;
                    }
                }

                public sealed class ConsumerNotifier : Notifier
                {
                    protected override string? Recipient() => "consumer";
                }

                public sealed class SilentNotifier : Notifier
                {
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/notify", Handle);

                    private static void Handle({{handlerSignature}}) { {{handlerCall}} }
                }
            }
            """;
        return Fixture.Lines(Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle"));
    }

    [Fact]
    public void Trace_SealedReceiverThatOverridesTheVirtualMember_UsesTheOverride()
    {
        Assert.Empty(Trace("ConsumerNotifier notifier", "notifier.Notify();"));
    }

    [Fact]
    public void Trace_SealedReceiverThatKeepsTheBaseMember_UsesTheBaseBody()
    {
        Assert.Equal(["Refuses SignalErrors.NobodyToTell"], Trace("SilentNotifier notifier", "notifier.Notify();"));
    }

    [Fact]
    public void Trace_PlatformBaseThatCallsBackIntoTheClass_ListsWhatTheOverridesDoAndNothingOfItsOwn()
    {
        const string platform = """
            namespace Common.Lib
            {
                public static class LibErrors
                {
                    public static readonly Error Own = new("own");
                }

                public abstract class Reconciliation
                {
                    protected Error? Run()
                    {
                        _ = LibErrors.Own;
                        return Page();
                    }

                    private Error? Page() => Apply();

                    protected abstract Error? Apply();
                }
            }
            """;
        const string app = """
            global using Platform;

            namespace Fixture
            {
                using Common.Lib;

                public static class JobErrors
                {
                    public static readonly Error Applied = new("applied");
                }

                public sealed class Job : Reconciliation
                {
                    public Error? Reconcile() => Run();

                    protected override Error? Apply() => JobErrors.Applied;
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/run", Handle);

                    private static Error? Handle(Job job) => job.Reconcile();
                }
            }
            """;

        var (cards, _) = Fixture.Trace([("Common.Lib", platform), ("App", app)]);

        Assert.Equal(["Refuses JobErrors.Applied"], Fixture.Lines(Fixture.CardOf(cards, "Endpoint.Handle")));
    }

    [Fact]
    public void Trace_ReceiverOfAnOpenBaseClass_LeavesTheVirtualCallUndecided()
    {
        Assert.Equal(
            ["Refuses SignalErrors.NobodyToTell when Recipient() is null"],
            Trace("Notifier notifier", "notifier.Notify();"));
    }

    // One type per answer, each carrying itself out. The caller holds the family and never the member of it.
    private static IReadOnlyList<string> TraceAnswer(string family, string call)
    {
        var source = $$"""
            namespace Fixture
            {
                public static class AnswerErrors
                {
                    public static readonly Error Late = new("late");
                    public static readonly Error Closed = new("closed");
                    public static readonly Error Unrelated = new("unrelated");
                }

                {{family}}

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/answer", Handle);

                    private static void Handle(Holder holder) { {{call}} }

                    private static void Run(System.Func<Error?> work) => work();
                }
            }
            """;
        return Fixture.Lines(Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle"));
    }

    private const string RecordsOfAnInterface = """
        public interface IAnswer { Error? CarryOut(); }
        public sealed record Late : IAnswer { public Error? CarryOut() => AnswerErrors.Late; }
        public sealed record Closed(int Days) : IAnswer { public Error? CarryOut() => AnswerErrors.Closed; }
        public sealed class Holder { public IAnswer Answer { get; init; } }
        """;

    private const string ClassesOfAnAbstractClass = """
        public abstract class Answer { public virtual Error? CarryOut() => AnswerErrors.Late; }
        public sealed class Late : Answer { }
        public abstract class Final : Answer { }
        public sealed class Closed : Final { public override Error? CarryOut() => AnswerErrors.Closed; }
        public abstract class Unrelated { public abstract Error? CarryOut(); }
        public sealed class Other : Unrelated { public override Error? CarryOut() => AnswerErrors.Unrelated; }
        public sealed class Holder { public Answer Answer { get; init; } public Final Final { get; init; } }
        """;

    [Theory]
    [InlineData(RecordsOfAnInterface, "holder.Answer.CarryOut();")]
    [InlineData(RecordsOfAnInterface, "Run(holder.Answer.CarryOut);")]
    [InlineData(ClassesOfAnAbstractClass, "holder.Answer.CarryOut();")]
    [InlineData(ClassesOfAnAbstractClass, "Run(holder.Answer.CarryOut);")]
    public void Trace_CallOnAFamilyOfTypes_ListsWhatEachOfThemDoes(string family, string call)
    {
        Assert.Equal(["Refuses AnswerErrors.Closed", "Refuses AnswerErrors.Late"], TraceAnswer(family, call).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Trace_CallOnANarrowerClass_ListsOnlyTheClassesBelowIt()
    {
        Assert.Equal(["Refuses AnswerErrors.Closed"], TraceAnswer(ClassesOfAnAbstractClass, "holder.Final.CarryOut();"));
    }

    [Fact]
    public void Trace_MemberTheFrameworkDeclaresFirst_IsNotFollowedIntoEveryClass()
    {
        const string family = """
            public abstract class Answer { }
            public sealed class Late : Answer { public override string ToString() { _ = AnswerErrors.Late; return ""; } }
            public sealed class Holder { public Answer Answer { get; init; } }
            """;

        Assert.Empty(TraceAnswer(family, "holder.Answer.ToString();"));
    }
}
