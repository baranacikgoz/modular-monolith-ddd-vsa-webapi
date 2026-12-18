using ScenarioAudit.Audits;
using Xunit;
using static ScenarioAudit.Tests.Fixture;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace ScenarioAudit.Tests;

/// <summary>An effect that nothing can bring about is listed with its reason, and the list cannot outlive that reason.</summary>
public class UnreachableTests
{
    private const string Id = "Shop.Endpoints.Stores.v1.Approve.Endpoint.ApproveAsync";
    private const string Entry = "POST /v1/stores/{id}/approve";
    private const string Effect = $"{Id} | refuses | StoreErrors.Archived";

    private static Findings Audit(params Input.RecordedScenario[] scenarios) =>
        Run(
            [Route(Id, "POST", "{id}/approve", Fixture.Effect("refuses", "StoreErrors.Archived"))],
            [File("Shop.Tests", Entry, scenarios) with { Handler = Id }]).Findings;

    private static Findings Apply(Findings findings, string json) => new Unreachable(Unreachable.Parse(json, "list.json")).Apply(findings);

    private static string List(string reason, params string[] entryPoints) =>
        $$"""[{"kind":"refuses","target":"StoreErrors.Archived","reason":"{{reason}}","entryPoints":[{{string.Join(',', entryPoints.Select(e => $"\"{e}\""))}}]}]""";

    [Fact]
    public void ListedEffectThatNoScenarioSaw_IsNoUnprovenEffect()
    {
        var findings = Apply(Audit(Scenario("A.B")), List("A new store is never archived.", Id));

        Assert.Empty(findings.UnprovenEffects);
        Assert.Empty(findings.Problems);
    }

    [Fact]
    public void ListedEffectThatAScenarioSaw_IsAProblem()
    {
        var findings = Apply(Audit(Scenario("A.B", errorKey: "Archived")), List("A new store is never archived.", Id));

        Assert.Contains(Effect, Assert.Single(findings.Problems), StringComparison.Ordinal);
    }

    [Fact]
    public void ListedEffectThatNoCardLists_IsAProblem()
    {
        var findings = Apply(Audit(Scenario("A.B")), List("Gone with the code.", "Shop.Endpoints.Gone.HandleAsync"));

        Assert.Single(findings.Problems);
        Assert.Equal([Effect], findings.UnprovenEffects);
    }

    [Fact]
    public void LineWithoutAReason_IsAProblemAndHidesNothing()
    {
        var findings = Apply(Audit(Scenario("A.B")), List(" ", Id));

        Assert.Single(findings.Problems);
        Assert.Equal([Effect], findings.UnprovenEffects);
    }

    [Fact]
    public void EffectListedTwice_IsAProblem()
    {
        var findings = Apply(Audit(Scenario("A.B")), List("A new store is never archived.", Id, Id));

        Assert.Contains("twice", Assert.Single(findings.Problems), StringComparison.Ordinal);
    }
}
