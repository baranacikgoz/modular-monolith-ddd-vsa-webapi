using BehaviorTracer.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>A virtual call is decided only when the class that runs it is certain. A base body never decides for an override.</summary>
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
}
