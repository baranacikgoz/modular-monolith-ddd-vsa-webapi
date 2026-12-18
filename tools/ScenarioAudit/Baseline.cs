using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using ScenarioAudit.Audits;

namespace ScenarioAudit;

/// <summary>The three lists a baseline can carry.</summary>
internal enum Section
{
    UnrecordedEntryPoints,
    UnprovenEffects,
    TracerGaps
}

/// <summary>
///     The gaps that existed when an audit was introduced, carried so that the gate only fails on a new one. A baseline only
///     shrinks: a line whose gap is closed has to leave the file (<c>make scenario-audit shrink=1</c> does it), and a file
///     without a line is deleted. A gap that is not in a baseline fails, so a baseline never grows by itself.
/// </summary>
internal sealed class Baseline(string path, IReadOnlyDictionary<Section, SortedSet<string>> lines)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        NewLine = "\n",
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public string Path { get; } = path;

    public IReadOnlyDictionary<Section, SortedSet<string>> Lines { get; } = lines;

    public int Count => Lines.Values.Sum(section => section.Count);

    public static Baseline Read(string path)
    {
        var document = JsonSerializer.Deserialize<Document>(File.ReadAllText(path), JsonOptions)
                       ?? throw new InvalidOperationException($"{path} is empty.");
        return new Baseline(path, FromDocument(document));
    }

    public static Baseline Of(string path, Findings findings, IEnumerable<Baseline> others)
    {
        var lines = new Dictionary<Section, SortedSet<string>>();
        foreach (var section in Enum.GetValues<Section>())
        {
            var taken = others.SelectMany(other => other.Lines[section]).ToHashSet(StringComparer.Ordinal);
            lines[section] = new SortedSet<string>(Of(findings, section).Where(line => !taken.Contains(line)), StringComparer.Ordinal);
        }

        return new Baseline(path, lines);
    }

    public static IReadOnlySet<string> Of(Findings findings, Section section) => section switch
    {
        Section.UnrecordedEntryPoints => findings.UnrecordedEntryPoints,
        Section.UnprovenEffects => findings.UnprovenEffects,
        _ => findings.TracerGaps
    };

    /// <summary>The file without the lines that <paramref name="found" /> no longer has. A file that is left empty is deleted.</summary>
    public Baseline Shrunk(Findings found)
    {
        var kept = new Dictionary<Section, SortedSet<string>>();
        foreach (var section in Enum.GetValues<Section>())
        {
            kept[section] = new SortedSet<string>(Lines[section].Where(Of(found, section).Contains), StringComparer.Ordinal);
        }

        return new Baseline(Path, kept);
    }

    /// <summary>Writes the file, or deletes it where it holds nothing.</summary>
    public void Save()
    {
        if (Count == 0)
        {
            File.Delete(Path);
            return;
        }

        var document = new Document(
            [.. Lines[Section.UnrecordedEntryPoints]],
            [.. Lines[Section.UnprovenEffects]],
            [.. Lines[Section.TracerGaps]]);
        File.WriteAllText(Path, JsonSerializer.Serialize(document, JsonOptions) + "\n");
    }

    private static Dictionary<Section, SortedSet<string>> FromDocument(Document document) => new()
    {
        [Section.UnrecordedEntryPoints] = new SortedSet<string>(document.UnrecordedEntryPoints ?? [], StringComparer.Ordinal),
        [Section.UnprovenEffects] = new SortedSet<string>(document.UnprovenEffects ?? [], StringComparer.Ordinal),
        [Section.TracerGaps] = new SortedSet<string>(document.TracerGaps ?? [], StringComparer.Ordinal)
    };

    private sealed record Document(string[]? UnrecordedEntryPoints, string[]? UnprovenEffects, string[]? TracerGaps);
}
