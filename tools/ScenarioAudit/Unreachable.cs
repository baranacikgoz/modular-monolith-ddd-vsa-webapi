using System.Text.Json;
using ScenarioAudit.Audits;

namespace ScenarioAudit;

/// <summary>
///     Effects of a card that no request or delivery can bring about: a guard of the domain that an earlier check already
///     covers, or a refusal of a state the entry point cannot meet. The tracer walks every path of the code and cannot tell
///     these from real branches, so each is listed with the check that rules it out. A line holds only while a card lists the
///     effect and no scenario sees it: otherwise it fails the audit, so the list cannot outlive its reason unnoticed.
/// </summary>
internal sealed class Unreachable(IReadOnlyList<Unreachable.Listed> lines)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public int Count => lines.Sum(line => line.EntryPoints?.Length ?? 0);

    public static Unreachable Read(IReadOnlyList<string> paths) =>
        new([.. paths.SelectMany(path => Parse(File.ReadAllText(path), path))]);

    public static IReadOnlyList<Listed> Parse(string json, string path)
    {
        var entries = JsonSerializer.Deserialize<Entry[]>(json, JsonOptions)
                      ?? throw new InvalidOperationException($"{path} is empty.");
        return [.. entries.Select(e => new Listed(path, e.Kind, e.Target, e.Reason, e.EntryPoints))];
    }

    /// <summary>
    ///     The findings without the unproven effects that are listed. A line that is not an unproven effect, has no reason or
    ///     is listed twice is a problem.
    /// </summary>
    public Findings Apply(Findings findings)
    {
        var problems = findings.Problems.ToList();
        var listed = new HashSet<string>(StringComparer.Ordinal);
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line.Reason) || line.EntryPoints is not { Length: > 0 })
            {
                problems.Add($"{line.Path}: '{line.Kind} | {line.Target}' needs a reason and at least one entry point.");
                continue;
            }

            foreach (var id in line.EntryPoints)
            {
                var effect = $"{id} | {line.Kind} | {line.Target}";
                if (!listed.Add(effect))
                {
                    problems.Add($"{line.Path}: '{effect}' is listed twice.");
                }
                else if (!findings.UnprovenEffects.Contains(effect))
                {
                    problems.Add(
                        $"{line.Path}: '{effect}' is listed as unreachable but is no unproven effect: a scenario saw it, " +
                        "the card no longer lists it or the entry point has no scenario. Remove it from the list.");
                }
            }
        }

        var unproven = new SortedSet<string>(findings.UnprovenEffects.Where(e => !listed.Contains(e)), StringComparer.Ordinal);
        return findings with { Problems = problems, UnprovenEffects = unproven };
    }

    /// <summary>One line of a file, with the file it came from.</summary>
    internal sealed record Listed(string Path, string Kind, string Target, string? Reason, string[]? EntryPoints);

    private sealed record Entry(string Kind, string Target, string? Reason, string[]? EntryPoints);
}
