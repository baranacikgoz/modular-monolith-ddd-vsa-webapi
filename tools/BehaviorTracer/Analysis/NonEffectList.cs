using System.Text.Json;

namespace BehaviorTracer.Analysis;

/// <summary>A type that looks like a way out of the system and is not one, with the reason a reader can check.</summary>
internal sealed record NonEffect(string Type, string Reason);

/// <summary>
///     The types the check for ways out of the system has been told to leave alone. An interface named like a gateway or
///     a class that holds an <c>HttpClient</c> is either on an effect path list or here. Every entry carries its reason, and
///     an entry the check no longer needs is an error, so the list says exactly what the code needs said.
/// </summary>
internal sealed class NonEffectList
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly Dictionary<string, NonEffect> _entries = new(StringComparer.Ordinal);

    public IReadOnlyCollection<NonEffect> Entries => _entries.Values;

    public static NonEffectList Load(IEnumerable<string> files)
    {
        var list = new NonEffectList();
        foreach (var file in files)
        {
            list.Add(File.ReadAllText(file), file);
        }

        return list;
    }

    public static NonEffectList Parse(string json)
    {
        var list = new NonEffectList();
        list.Add(json, "the non-effects list");
        return list;
    }

    public bool Contains(string typeName) => _entries.ContainsKey(typeName);

    private void Add(string json, string source)
    {
        var document = JsonSerializer.Deserialize<NonEffectDocument>(json, JsonOptions)
                       ?? throw new InvalidDataException($"{source} is empty.");
        var items = document.NonEffects ?? throw new InvalidDataException($"{source} has no \"nonEffects\" list.");

        foreach (var item in items)
        {
            if (string.IsNullOrWhiteSpace(item.Type))
            {
                throw new InvalidDataException($"{source}: an entry has no type.");
            }

            if (string.IsNullOrWhiteSpace(item.Reason))
            {
                throw new InvalidDataException($"{source}: the entry {item.Type} has no reason. Say why it is not a way out of the system.");
            }

            if (!_entries.TryAdd(item.Type, new NonEffect(item.Type, item.Reason)))
            {
                throw new InvalidDataException($"{source}: {item.Type} is listed twice.");
            }
        }
    }

    private sealed record NonEffectDocument(List<NonEffectItem>? NonEffects);

    private sealed record NonEffectItem(string? Type, string? Reason);
}
