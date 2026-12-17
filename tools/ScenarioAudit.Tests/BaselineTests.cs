using ScenarioAudit.Audits;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace ScenarioAudit.Tests;

/// <summary>A baseline carries the gaps of the day an audit began and only shrinks.</summary>
public sealed class BaselineTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "scenario-audit-" + Guid.NewGuid().ToString("N"));

    public BaselineTests()
    {
        Directory.CreateDirectory(_folder);
    }

    public void Dispose()
    {
        Directory.Delete(_folder, recursive: true);
    }

    private static Findings Found(string[]? unrecorded = null, string[]? unproven = null, string[]? gaps = null) =>
        new([], [], new HashSet<string>(unrecorded ?? []), new HashSet<string>(unproven ?? []), new HashSet<string>(gaps ?? []));

    private Baseline Carrying(string name, string[]? unrecorded = null, string[]? unproven = null)
    {
        var path = Path.Combine(_folder, name);
        return Baseline.Of(path, Found(unrecorded, unproven), []);
    }

    [Fact]
    public void Gate_GapThatNoBaselineCarries_Fails()
    {
        var findings = Found(unrecorded: ["A.B"]);

        var differences = Gate.Differences(findings, []);

        Assert.True(Gate.Fails(findings, differences));
        Assert.Equal(["A.B"], differences.Single(d => d.Section == Section.UnrecordedEntryPoints).New);
    }

    [Fact]
    public void Gate_GapThatABaselineCarries_Passes()
    {
        var findings = Found(unrecorded: ["A.B"]);

        var differences = Gate.Differences(findings, [Carrying("one.json", unrecorded: ["A.B"])]);

        Assert.False(Gate.Fails(findings, differences));
    }

    [Fact]
    public void Gate_BaselineLineWhoseGapIsClosed_FailsUntilItIsRemoved()
    {
        var findings = Found();
        var baseline = Carrying("one.json", unrecorded: ["A.B"]);
        var differences = Gate.Differences(findings, [baseline]);

        Assert.True(Gate.Fails(findings, differences));

        var shrunk = baseline.Shrunk(findings);
        Assert.False(Gate.Fails(findings, Gate.Differences(findings, [shrunk])));
    }

    [Fact]
    public void Gate_StaleScenarioOrProblem_FailsWhateverTheBaselineCarries()
    {
        var stale = Found() with { StaleScenarios = ["x"] };
        var problem = Found() with { Problems = ["y"] };

        Assert.True(Gate.Fails(stale, Gate.Differences(stale, [])));
        Assert.True(Gate.Fails(problem, Gate.Differences(problem, [])));
    }

    [Fact]
    public void Shrunk_DropsTheClosedLinesAndNeverAddsANewOne()
    {
        var baseline = Carrying("one.json", unrecorded: ["A.B", "C.D"]);

        var shrunk = baseline.Shrunk(Found(unrecorded: ["C.D", "E.F"]));

        Assert.Equal(["C.D"], shrunk.Lines[Section.UnrecordedEntryPoints]);
    }

    [Fact]
    public void Save_BaselineWithoutLines_DeletesTheFile()
    {
        var baseline = Carrying("one.json", unrecorded: ["A.B"]);
        baseline.Save();
        Assert.True(File.Exists(baseline.Path));

        baseline.Shrunk(Found()).Save();

        Assert.False(File.Exists(baseline.Path));
    }

    [Fact]
    public void Read_WhatWasSaved_IsTheSameBaseline()
    {
        var baseline = Carrying("one.json", unrecorded: ["A.B"], unproven: ["A.B | refuses | X.Y"]);
        baseline.Save();

        var read = Baseline.Read(baseline.Path);

        Assert.Equal(baseline.Lines[Section.UnrecordedEntryPoints], read.Lines[Section.UnrecordedEntryPoints]);
        Assert.Equal(baseline.Lines[Section.UnprovenEffects], read.Lines[Section.UnprovenEffects]);
        Assert.Empty(read.Lines[Section.TracerGaps]);
    }

    [Fact]
    public void Of_SeedOfAProduct_LeavesOutWhatTheTemplatesBaselineCarries()
    {
        var template = Carrying("template.json", unrecorded: ["Template.A"]);

        var seeded = Baseline.Of(Path.Combine(_folder, "product.json"), Found(unrecorded: ["Template.A", "Product.B"]), [template]);

        Assert.Equal(["Product.B"], seeded.Lines[Section.UnrecordedEntryPoints]);
    }

    [Fact]
    public void Options_SeedOfAFileThatExists_IsRefusedBecauseABaselineIsSeededOnce()
    {
        var path = Path.Combine(_folder, "one.json");
        File.WriteAllText(path, "{}");

        var options = Options.Parse(["--seed", path], out var error);

        Assert.Null(options);
        Assert.Contains("seeded once", error, StringComparison.Ordinal);
    }

    [Fact]
    public void Options_BaselineThatDoesNotExist_IsRefused()
    {
        var options = Options.Parse(["--baseline", Path.Combine(_folder, "none.json")], out var error);

        Assert.Null(options);
        Assert.Contains("does not exist", error, StringComparison.Ordinal);
    }
}
