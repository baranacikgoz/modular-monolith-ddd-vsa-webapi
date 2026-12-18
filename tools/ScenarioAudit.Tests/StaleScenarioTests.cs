using ScenarioAudit.Audits;
using Xunit;
using static ScenarioAudit.Tests.Fixture;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace ScenarioAudit.Tests;

/// <summary>A committed scenario of a test that no longer exists, or no longer acts.</summary>
public class StaleScenarioTests
{
    private const string Source = """
        namespace Shop.Tests.Endpoints;

        public abstract class BaseTests
        {
            [Fact]
            public void Inherited_Works() { using (Act()) { } }

            protected void ActInTheBase() { using (Act()) { } }

            protected virtual void Retry() { using (Act()) { } }
        }

        public class ApproveTests : BaseTests
        {
            [Fact]
            public void Approve_PendingStore_Activates() { using (Act()) { } }

            [Theory]
            [InlineData(1)]
            public void Approve_Rows(int row) { using (Act()) { } }

            [Fact]
            public void Approve_NoLongerActs() { }

            [Fact]
            public Task Approve_ThroughAHelper() => ApproveInActAsync();

            [Fact]
            public void Approve_ThroughAHelperOfTheBase() { this.ActInTheBase(); }

            [Fact]
            public void Approve_ThroughAHelperThatDoesNotAct() { Arrange(1); }

            [Fact]
            public void Approve_ThroughAnOverrideThatCallsTheBase() { Retry(); }

            protected override void Retry() { base.Retry(); }

            private Task ApproveInActAsync() => SendAsync<int>();

            private async Task SendAsync<T>() { using (Act()) { } }

            private void Arrange(int depth) { if (depth > 0) { Arrange(depth - 1); } }

            public class Nested
            {
                [Fact]
                public void Deep_Works() { using (Act()) { } }
            }
        }
        """;

    private static IReadOnlyList<string> Stale(params ScenarioAudit.Input.RecordFile[] files) =>
        StaleScenarioAudit.Find(files, Catalog("Shop.Tests", Source));

    [Fact]
    public void Scenario_OfATestThatExistsAndActs_IsNotStale()
    {
        var stale = Stale(File("Shop.Tests", "POST /v1/stores", Scenario("Shop.Tests.Endpoints.ApproveTests.Approve_PendingStore_Activates")));

        Assert.Empty(stale);
    }

    [Fact]
    public void Scenario_OfADeletedOrRenamedTest_IsStale()
    {
        var stale = Stale(File("Shop.Tests", "POST /v1/stores", Scenario("Shop.Tests.Endpoints.ApproveTests.Approve_WasRenamed")));

        Assert.Single(stale);
        Assert.Contains("is no test of Shop.Tests", stale[0], StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Approve_ThroughAHelper")]
    [InlineData("Approve_ThroughAHelperOfTheBase")]
    [InlineData("Approve_ThroughAnOverrideThatCallsTheBase")]
    public void Scenario_OfATestWhoseActIsInAHelper_IsNotStale(string test)
    {
        var stale = Stale(File("Shop.Tests", "POST /v1/stores", Scenario($"Shop.Tests.Endpoints.ApproveTests.{test}")));

        Assert.Empty(stale);
    }

    [Fact]
    public void Scenario_OfATestWhoseHelpersDoNotAct_IsStale()
    {
        var stale = Stale(File("Shop.Tests", "POST /v1/stores", Scenario("Shop.Tests.Endpoints.ApproveTests.Approve_ThroughAHelperThatDoesNotAct")));

        Assert.Single(stale);
    }

    [Fact]
    public void Scenario_OfATestThatNoLongerMarksAnAct_IsStale()
    {
        var stale = Stale(File("Shop.Tests", "POST /v1/stores", Scenario("Shop.Tests.Endpoints.ApproveTests.Approve_NoLongerActs")));

        Assert.Single(stale);
        Assert.Contains("no longer marks an act", stale[0], StringComparison.Ordinal);
    }

    [Fact]
    public void Scenario_OfATheoryRow_IsFoundByTheNameOfTheMethod()
    {
        var stale = Stale(File("Shop.Tests", "POST /v1/stores", Scenario("Shop.Tests.Endpoints.ApproveTests.Approve_Rows(row: 1)")));

        Assert.Empty(stale);
    }

    [Fact]
    public void Scenario_OfATestOfABaseClass_IsFoundUnderTheDerivedClass()
    {
        var stale = Stale(File("Shop.Tests", "POST /v1/stores", Scenario("Shop.Tests.Endpoints.ApproveTests.Inherited_Works")));

        Assert.Empty(stale);
    }

    [Fact]
    public void Scenario_OfATestInANestedClass_IsFoundByTheNameTheRunnerWrites()
    {
        var stale = Stale(File("Shop.Tests", "POST /v1/stores", Scenario("Shop.Tests.Endpoints.ApproveTests+Nested.Deep_Works")));

        Assert.Empty(stale);
    }

    [Fact]
    public void Scenario_OfOneTestInTwoEntryPoints_IsNotStale()
    {
        const string name = "Shop.Tests.Endpoints.ApproveTests.Approve_PendingStore_Activates";

        var stale = Stale(File("Shop.Tests", "POST /v1/stores", Scenario(name)), File("Shop.Tests", "GET /v1/stores", Scenario(name)));

        Assert.Empty(stale);
    }

    [Fact]
    public void Scenario_InAFolderWithoutATestProject_IsStale()
    {
        var stale = Stale(File("Gone.Tests", "POST /v1/stores", Scenario("Gone.Tests.X.Y")));

        Assert.Single(stale);
        Assert.Contains("has no test project", stale[0], StringComparison.Ordinal);
    }
}
