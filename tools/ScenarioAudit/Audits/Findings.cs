namespace ScenarioAudit.Audits;

/// <summary>
///     What the audits found. The three lists a baseline can carry are sets of lines, each line names what is missing:
///     the id of an entry point, <c>entry point | kind | target</c> for an effect.
/// </summary>
internal sealed record Findings(
    IReadOnlyList<string> Problems,
    IReadOnlyList<string> StaleScenarios,
    IReadOnlySet<string> UnrecordedEntryPoints,
    IReadOnlySet<string> UnprovenEffects,
    IReadOnlySet<string> TracerGaps);
