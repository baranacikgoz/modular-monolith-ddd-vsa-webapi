using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using BehaviorTracer.Model;

namespace BehaviorTracer;

/// <summary>The two renderings of the cards: the JSON document the references are built from, and the plain text a developer reads at the terminal.</summary>
internal static class CardWriter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public static string ToJson(BehaviorCardsDocument document) => JsonSerializer.Serialize(document, JsonOptions);

    public static string ToText(BehaviorCard card)
    {
        var text = new StringBuilder();
        text.Append(card.Route is { } route ? $"{route.Verb} {route.Template}  " : string.Empty)
            .Append(card.Schedule is { } schedule ? $"{schedule.JobId} cron {schedule.Cron}  " : string.Empty)
            .AppendLine(card.Id);
        foreach (var effect in card.Effects)
        {
            text.Append("  ").Append(effect.Kind).Append(' ').Append(effect.Target);
            if (effect.Value is not null)
            {
                text.Append(" = ").Append(effect.Value);
            }

            if (effect.When.Count > 0)
            {
                text.Append("  [when ").AppendJoin(" && ", effect.When.Select(Describe)).Append(']');
            }

            text.AppendLine().Append("      via ").AppendJoin(" > ", effect.Via).AppendLine();
        }

        foreach (var closed in card.Suppressed)
        {
            text.Append("  (closed) ").Append(closed.Kind).Append(' ').Append(closed.Target).Append(" in ").Append(closed.In)
                .Append(": ").AppendLine(closed.Because);
        }

        return text.ToString();
    }

    private static string Describe(Condition condition) => condition switch
    {
        { Note: true } => condition.Text,
        { Negated: true } => $"!({condition.Text})",
        _ => condition.Text
    };
}
