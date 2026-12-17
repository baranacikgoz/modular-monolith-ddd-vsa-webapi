using ScenarioAudit.Entries;
using ScenarioAudit.Input;

namespace ScenarioAudit.Audits;

/// <summary>Everything the audits read.</summary>
internal sealed record AuditInput(
    IReadOnlyList<Card> Cards,
    IReadOnlyList<RecordFile> Records,
    TestCatalog Tests,
    IEnumerable<(string Verb, string Path)> ApiRoutes);

/// <summary>What the audits found and the counts that say how far the recording of the entry points is.</summary>
internal sealed record AuditResult(
    Findings Findings,
    IReadOnlyList<ModuleCount> Modules,
    IReadOnlyList<string> UnclaimedRoutes,
    IReadOnlyDictionary<string, int> NotAudited,
    int ScenarioCount);

internal static class AuditRun
{
    public static AuditResult Run(AuditInput input)
    {
        var scenarioRoutes = input.Records.Select(file => EntryNames.AsRoute(file.Entry)).OfType<(string Verb, string Path)>();
        var routes = new RoutePaths(input.ApiRoutes.Concat(scenarioRoutes));
        var set = EntryPoints.Of(input.Cards, routes);

        var observed = new Dictionary<string, Observed>(StringComparer.Ordinal);
        foreach (var file in input.Records.Where(file => file.Scenarios.Count > 0))
        {
            var key = EntryNames.Normalize(file.Entry);
            if (!observed.TryGetValue(key, out var entry))
            {
                entry = new Observed();
                observed[key] = entry;
            }

            foreach (var scenario in file.Scenarios)
            {
                entry.Add(scenario);
            }
        }

        var coverage = EntryPointAudit.Of(set.EntryPoints, observed, input.Records);
        var (unproven, gaps) = EffectAudit.Compare(set.EntryPoints, observed);

        // A route that no card names can be one the host maps without a handler of its own (the negotiation of a hub), a handler
        // class that no card names is gone.
        var gone = coverage.UnclaimedFiles
            .Where(file => EntryNames.AsRoute(file.Entry) is null)
            .Select(file => $"{file.Project}/{Path.GetFileName(file.Path)}: '{file.Entry}' is no entry point of the cards any more.");
        var findings = new Findings(
            set.Problems,
            [.. StaleScenarioAudit.Find(input.Records, input.Tests), .. gone],
            coverage.Unrecorded,
            unproven,
            gaps);

        var unclaimedRoutes = coverage.UnclaimedFiles
            .Where(file => EntryNames.AsRoute(file.Entry) is not null)
            .Select(file => file.Entry)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal);

        return new AuditResult(findings, coverage.Modules, [.. unclaimedRoutes], set.NotAudited, input.Records.Sum(file => file.Scenarios.Count));
    }
}
