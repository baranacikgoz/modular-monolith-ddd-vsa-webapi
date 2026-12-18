using System.Globalization;
using System.Text;
using System.Text.Json;
using ScenarioAudit.Audits;

namespace ScenarioAudit;

/// <summary>The plain text a developer reads at the terminal and the JSON document that is kept under <c>build/knowledge</c>.</summary>
internal static class Report
{
    private const int ListLimit = 40;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        NewLine = "\n",
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static string ToText(
        AuditResult result,
        IReadOnlyList<SectionDifference> differences,
        IReadOnlyList<Baseline> baselines,
        Unreachable unreachable)
    {
        var text = new StringBuilder();
        var entryPoints = result.Modules.Sum(m => m.EntryPoints);
        var recorded = result.Modules.Sum(m => m.Recorded);

        text.AppendLine(CultureInfo.InvariantCulture, $"Entry points with a scenario file: {recorded} of {entryPoints}, {result.ScenarioCount} scenarios.");
        text.AppendLine(CultureInfo.InvariantCulture, $"  {"module",-16}{"entry points",14}{"recorded",10}{"without",9}");
        foreach (var module in result.Modules)
        {
            text.AppendLine(CultureInfo.InvariantCulture, $"  {module.Module,-16}{module.EntryPoints,14}{module.Recorded,10}{module.Unrecorded,9}");
        }

        text.AppendLine(CultureInfo.InvariantCulture, $"  {"all",-16}{entryPoints,14}{recorded,10}{entryPoints - recorded,9}");
        foreach (var kind in result.NotAudited)
        {
            text.AppendLine(CultureInfo.InvariantCulture, $"  not audited, no scenario naming known for the kind '{kind.Key}': {kind.Value} cards");
        }

        var findings = result.Findings;
        text.AppendLine(CultureInfo.InvariantCulture, $"Effects a card lists and no scenario saw (unproven): {findings.UnprovenEffects.Count}.");
        text.AppendLine(CultureInfo.InvariantCulture, $"Effects a scenario saw and no card lists (tracer gaps): {findings.TracerGaps.Count}.");
        text.AppendLine(CultureInfo.InvariantCulture, $"Effects listed as unreachable: {unreachable.Count}.");
        text.AppendLine(CultureInfo.InvariantCulture, $"Baselines: {baselines.Sum(b => b.Count)} lines in {baselines.Count} files.");

        Section("Problems", findings.Problems, text);
        Section("Stale scenarios (the test is gone or no longer acts)", findings.StaleScenarios, text);
        Section("Routes of scenario files that no card names (a route the host maps without a handler, or a renamed one), not a failure", result.UnclaimedRoutes, text);
        foreach (var difference in differences)
        {
            Section($"New, not in a baseline: {Describe(difference.Section)}", difference.New, text);
            Section($"In a baseline and no longer a gap, remove from the baseline (make scenario-audit shrink=1): {Describe(difference.Section)}", difference.Closed, text);
        }

        return text.ToString();
    }

    public static string ToJson(AuditResult result) => JsonSerializer.Serialize(
        new
        {
            modules = result.Modules.Select(m => new { m.Module, m.EntryPoints, m.Recorded, m.Unrecorded }),
            notAudited = result.NotAudited,
            unrecordedEntryPoints = result.Findings.UnrecordedEntryPoints.Order(StringComparer.Ordinal),
            unprovenEffects = result.Findings.UnprovenEffects,
            tracerGaps = result.Findings.TracerGaps,
            staleScenarios = result.Findings.StaleScenarios,
            unclaimedRoutes = result.UnclaimedRoutes,
            problems = result.Findings.Problems
        },
        JsonOptions);

    private static string Describe(Section section) => section switch
    {
        ScenarioAudit.Section.UnrecordedEntryPoints => "entry points without a scenario file",
        ScenarioAudit.Section.UnprovenEffects => "effects of a card that no scenario saw",
        _ => "effects of a scenario that no card lists"
    };

    private static void Section(string title, IReadOnlyList<string> lines, StringBuilder text)
    {
        if (lines.Count == 0)
        {
            return;
        }

        text.AppendLine().AppendLine(CultureInfo.InvariantCulture, $"{title}: {lines.Count}");
        foreach (var line in lines.Take(ListLimit))
        {
            text.AppendLine(CultureInfo.InvariantCulture, $"  {line}");
        }

        if (lines.Count > ListLimit)
        {
            text.AppendLine(CultureInfo.InvariantCulture, $"  and {lines.Count - ListLimit} more (the whole list is in the report file)");
        }
    }
}
