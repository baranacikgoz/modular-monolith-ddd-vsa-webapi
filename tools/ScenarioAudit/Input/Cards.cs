using System.Text.Json;

namespace ScenarioAudit.Input;

/// <summary>
///     What the audit reads of an entry in the behavior cards of the tracer (<c>make behavior-cards</c>). The kind stays text,
///     so a kind of entry point that the tracer learns later is read as it is and reported, not rejected.
/// </summary>
internal sealed record Card(string Kind, string Id, CardRoute? Route, IReadOnlyList<CardEffect> Effects);

internal sealed record CardRoute(string Verb, string Template);

/// <summary>
///     One effect of a card. <see cref="Via" /> is the chain of calls and hops between the entry point and the effect,
///     <see cref="ErrorKey" /> the key a refusal answers with.
/// </summary>
internal sealed record CardEffect(string Kind, string Target, IReadOnlyList<string> Via, string? ErrorKey = null);

internal static class CardsFile
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static IReadOnlyList<Card> Read(string path)
    {
        if (!File.Exists(path))
        {
            throw new InvalidOperationException($"{path} does not exist. Run `make behavior-cards` first.");
        }

        return Parse(File.ReadAllText(path));
    }

    public static IReadOnlyList<Card> Parse(string json)
    {
        var document = JsonSerializer.Deserialize<Document>(json, JsonOptions)
                       ?? throw new InvalidOperationException("The behavior cards file is empty.");
        return document.Entries;
    }

    private sealed record Document(IReadOnlyList<Card> Entries);
}
