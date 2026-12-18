using ScenarioAudit.Entries;
using ScenarioAudit.Input;

namespace ScenarioAudit.Audits;

/// <summary>The entry points of one module and how many of them have a scenario file.</summary>
internal sealed record ModuleCount(string Module, int EntryPoints, int Recorded)
{
    public int Unrecorded => EntryPoints - Recorded;
}

internal sealed record EntryPointCoverage(
    IReadOnlySet<string> Unrecorded,
    IReadOnlyList<ModuleCount> Modules,
    IReadOnlyList<RecordFile> UnclaimedFiles);

/// <summary>
///     The entry points of the cards that no scenario file names. A file counts wherever it lies, because two test projects can
///     act on one entry point and each writes its own file for it.
/// </summary>
internal static class EntryPointAudit
{
    public static EntryPointCoverage Of(
        IReadOnlyList<EntryPoint> entryPoints,
        IReadOnlyDictionary<string, Observed> observedByEntry,
        IReadOnlyList<RecordFile> files)
    {
        bool IsRecorded(EntryPoint entry) => entry.Name is not null && observedByEntry.ContainsKey(EntryNames.Normalize(entry.Name));

        var modules = entryPoints
            .GroupBy(entry => entry.Module, StringComparer.Ordinal)
            .OrderBy(group => group.Key, StringComparer.Ordinal)
            .Select(group => new ModuleCount(group.Key, group.Count(), group.Count(IsRecorded)))
            .ToList();

        var claimed = entryPoints.Where(entry => entry.Name is not null)
            .Select(entry => EntryNames.Normalize(entry.Name!))
            .ToHashSet(StringComparer.Ordinal);

        return new EntryPointCoverage(
            entryPoints.Where(entry => !IsRecorded(entry)).Select(entry => entry.Id).ToHashSet(StringComparer.Ordinal),
            modules,
            [.. files.Where(file => !claimed.Contains(EntryNames.Normalize(file.Entry)))]);
    }
}
