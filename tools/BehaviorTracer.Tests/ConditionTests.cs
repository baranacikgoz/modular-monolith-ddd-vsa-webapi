using BehaviorTracer.Model;
using BehaviorTracer.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>What the tracer decides from the values a call site passes, and what it leaves open.</summary>
public class ConditionTests
{
    private const string Shared = """
        namespace Fixture
        {
            public enum Actor { Consumer, Operator }

            public static class OrderErrors
            {
                public static readonly Error Locked = new("locked");
            }
        }
        """;

    private static BehaviorCard Trace(string orderBody, string endpointCall, string members = "")
    {
        var source = $$"""
            {{Shared}}
            namespace Fixture
            {
                public sealed record Request(Actor By, string Note);

                public sealed class Order : Aggregate
                {
                    {{members}}
                    public Error? Cancel(Actor by, bool force = false)
                    {
                        {{orderBody}}
                    }

                    public Error? Apply(Request request)
                    {
                        if (request.By == Actor.Consumer)
                        {
                            return OrderErrors.Locked;
                        }

                        return null;
                    }
                }

                public static class Endpoint
                {
                    public static void Map(object app) => app.MapPost("/cancel", Handle);

                    private static void Handle(Order order, bool force) { {{endpointCall}} }
                }
            }
            """;
        return Fixture.CardOf(Fixture.Trace(source), "Endpoint.Handle");
    }

    [Theory]
    [InlineData("Actor.Consumer", true)]
    [InlineData("Actor.Operator", false)]
    public void Trace_EnumArgumentDecidesGuard_ListsOrSuppressesTheRefusal(string actor, bool listed)
    {
        var card = Trace(
            "if (by == Actor.Consumer) { return OrderErrors.Locked; } return null;",
            $"order.Cancel({actor});");

        Assert.Equal(Fixture.OneIf(listed, "Refuses OrderErrors.Locked"), Fixture.Lines(card));
        Assert.Equal(listed ? 0 : 1, card.Suppressed.Count);
    }

    [Fact]
    public void Trace_ClosedRefusal_NamesTheConditionThatClosedIt()
    {
        var card = Trace(
            "if (by == Actor.Consumer) { return OrderErrors.Locked; } return null;",
            "order.Cancel(Actor.Operator);");

        var closed = Assert.Single(card.Suppressed);
        Assert.Equal("OrderErrors.Locked", closed.Target);
        Assert.Equal("[by == Actor.Consumer] is false", closed.Because);
    }

    [Theory]
    [InlineData("Actor.Consumer", false)]
    [InlineData("Actor.Operator", true)]
    public void Trace_EarlyReturnOnDecidedCondition_ClosesTheCodeAfterIt(string actor, bool listed)
    {
        var card = Trace(
            "if (by == Actor.Consumer) { return null; } return OrderErrors.Locked;",
            $"order.Cancel({actor});");

        Assert.Equal(Fixture.OneIf(listed, "Refuses OrderErrors.Locked"), Fixture.Lines(card));
    }

    [Theory]
    [InlineData("Actor.Consumer", false)]
    [InlineData("Actor.Operator", true)]
    public void Trace_ElseBranchOfDecidedCondition_RunsOnlyWhenTheConditionIsFalse(string actor, bool listed)
    {
        var card = Trace(
            "if (by == Actor.Consumer) { return null; } else { return OrderErrors.Locked; }",
            $"order.Cancel({actor});");

        Assert.Equal(Fixture.OneIf(listed, "Refuses OrderErrors.Locked"), Fixture.Lines(card));
    }

    [Theory]
    [InlineData("Actor.Consumer", true)]
    [InlineData("Actor.Operator", false)]
    public void Trace_ConditionalExpression_TakesTheDecidedArm(string actor, bool listed)
    {
        var card = Trace(
            "return by == Actor.Consumer ? OrderErrors.Locked : null;",
            $"order.Cancel({actor});");

        Assert.Equal(Fixture.OneIf(listed, "Refuses OrderErrors.Locked"), Fixture.Lines(card));
    }

    [Fact]
    public void Trace_ConditionOnAnUnknownValue_KeepsTheEffectWithThatCondition()
    {
        var card = Trace(
            "if (force) { return OrderErrors.Locked; } return null;",
            "order.Cancel(Actor.Operator, force);");

        Assert.Equal(["Refuses OrderErrors.Locked when force"], Fixture.Lines(card));
    }

    [Fact]
    public void Trace_ElseOfAnUnknownCondition_IsKeptAsTheNegatedCondition()
    {
        var card = Trace(
            "if (force) { return null; } else { return OrderErrors.Locked; }",
            "order.Cancel(Actor.Operator, force);");

        Assert.Equal(["Refuses OrderErrors.Locked when !(force)"], Fixture.Lines(card));
    }

    [Fact]
    public void Trace_OrWithADecidedFalseOperand_ShowsOnlyTheOpenOperand()
    {
        var card = Trace(
            "if (by == Actor.Consumer || force) { return OrderErrors.Locked; } return null;",
            "order.Cancel(Actor.Operator, force);");

        Assert.Equal(["Refuses OrderErrors.Locked when force"], Fixture.Lines(card));
    }

    [Fact]
    public void Trace_AndWithADecidedFalseOperand_ClosesTheBranchWhateverTheOtherOperandIs()
    {
        var card = Trace(
            "if (force && by == Actor.Consumer) { return OrderErrors.Locked; } return null;",
            "order.Cancel(Actor.Operator, force);");

        Assert.Empty(Fixture.Lines(card));
    }

    [Theory]
    [InlineData("Actor.Consumer", true)]
    [InlineData("Actor.Operator", false)]
    public void Trace_MethodWhoseBodyIsOneSwitchExpression_IsEvaluatedWithTheCallersArguments(string actor, bool listed)
    {
        var card = Trace(
            "if (Label(by) == \"c\") { return OrderErrors.Locked; } return null;",
            $"order.Cancel({actor});",
            """private static string Label(Actor who) => who switch { Actor.Consumer => "c", Actor.Operator => "o" };""");

        Assert.Equal(Fixture.OneIf(listed, "Refuses OrderErrors.Locked"), Fixture.Lines(card));
    }

    [Fact]
    public void Trace_LocalAssignedOnceFromAnArgument_CarriesTheArgumentsValue()
    {
        var card = Trace(
            "var who = by; if (who == Actor.Consumer) { return OrderErrors.Locked; } return null;",
            "order.Cancel(Actor.Operator);");

        Assert.Empty(Fixture.Lines(card));
    }

    [Fact]
    public void Trace_LocalThatIsReassigned_IsUnknown()
    {
        var card = Trace(
            "var who = Actor.Operator; if (force) { who = Actor.Consumer; } if (who == Actor.Consumer) { return OrderErrors.Locked; } return null;",
            "order.Cancel(Actor.Operator, force);");

        Assert.Equal(["Refuses OrderErrors.Locked when who == Actor.Consumer"], Fixture.Lines(card));
    }

    [Theory]
    [InlineData("Actor.Consumer", true)]
    [InlineData("Actor.Operator", false)]
    public void Trace_ObjectBuiltAtTheCallSite_KnowsItsConstructorArguments(string actor, bool listed)
    {
        var card = Trace("return null;", $"order.Apply(new Request({actor}, \"note\"));");

        Assert.Equal(Fixture.OneIf(listed, "Refuses OrderErrors.Locked"), Fixture.Lines(card));
    }

    [Fact]
    public void Trace_CatchBlock_ShowsTheCatchAsAConditionItCannotDecide()
    {
        var card = Trace(
            "try { return null; } catch (InvalidOperationException) { return OrderErrors.Locked; }",
            "order.Cancel(Actor.Operator);");

        var effect = Assert.Single(card.Effects);
        Assert.Equal(["catch InvalidOperationException"], effect.When.Select(c => c.Text));
        Assert.All(effect.When, c => Assert.True(c.Note));
    }

    [Fact]
    public void Trace_ForEachBody_ShowsTheLoopAsAConditionItCannotDecide()
    {
        var card = Trace(
            "foreach (var item in new[] { 1, 2 }) { return OrderErrors.Locked; } return null;",
            "order.Cancel(Actor.Operator);");

        var effect = Assert.Single(card.Effects);
        Assert.Equal(["for each item in new[] { 1, 2 }"], effect.When.Select(c => c.Text));
    }
}
