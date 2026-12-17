using ScenarioAudit.Audits;

namespace ScenarioAudit;

/// <summary>A gap that the baselines do not carry (new) and a baseline line whose gap is closed (closed).</summary>
internal sealed record SectionDifference(Section Section, IReadOnlyList<string> New, IReadOnlyList<string> Closed);

/// <summary>What fails the audit: a problem, a stale scenario, a gap that is new and a baseline line that is not needed any more.</summary>
internal static class Gate
{
    public static IReadOnlyList<SectionDifference> Differences(Findings findings, IReadOnlyList<Baseline> baselines)
    {
        var differences = new List<SectionDifference>();
        foreach (var section in Enum.GetValues<Section>())
        {
            var found = Baseline.Of(findings, section);
            var carried = baselines.SelectMany(baseline => baseline.Lines[section]).ToHashSet(StringComparer.Ordinal);
            differences.Add(new SectionDifference(
                section,
                [.. found.Where(line => !carried.Contains(line)).Order(StringComparer.Ordinal)],
                [.. carried.Where(line => !found.Contains(line)).Order(StringComparer.Ordinal)]));
        }

        return differences;
    }

    public static bool Fails(Findings findings, IReadOnlyList<SectionDifference> differences, bool shrinking) =>
        findings.Problems.Count > 0
        || findings.StaleScenarios.Count > 0
        || differences.Any(difference => difference.New.Count > 0 || (!shrinking && difference.Closed.Count > 0));
}
