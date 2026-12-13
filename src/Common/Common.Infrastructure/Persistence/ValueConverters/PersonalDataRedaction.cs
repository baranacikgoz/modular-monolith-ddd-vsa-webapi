using System.Globalization;
using System.Text.Json.Serialization.Metadata;
using Common.Domain.DataProtection;

namespace Common.Infrastructure.Persistence.ValueConverters;

/// <summary>
///     Masks <see cref="PiiDataAttribute" /> members and removes <see cref="SensitiveDataAttribute" /> ones while a
///     value is serialized. A redacted member keeps its type (text), so a stored row still reads back.
/// </summary>
internal static class PersonalDataRedaction
{
    internal const string Removed = "[REDACTED]";

    private const int KeptPhoneDigits = 4;
    private const int ShortestPhoneNumber = 7;
    private const int MaskedWords = 3;

    public static void Apply(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Kind != JsonTypeInfoKind.Object)
        {
            return;
        }

        foreach (var property in typeInfo.Properties)
        {
            if (property.Get is not { } get || property.AttributeProvider is not { } attributes)
            {
                continue;
            }

            if (attributes.IsDefined(typeof(SensitiveDataAttribute), inherit: true))
            {
                property.Get = instance => Redact(get(instance), _ => Removed);
            }
            else if (attributes.IsDefined(typeof(PiiDataAttribute), inherit: true))
            {
                property.Get = instance => Redact(get(instance), Mask);
            }
        }
    }

    internal static string Mask(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        // A phone number keeps its last digits, enough to tell two numbers apart.
        if (IsPhoneNumber(value))
        {
            return "***" + string.Concat(value.Where(char.IsAsciiDigit).TakeLast(KeptPhoneDigits));
        }

        // Anything else keeps the first letter of its first words.
        var words = value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', words.Take(MaskedWords).Select(w => StringInfo.GetNextTextElement(w) + "***"));
    }

    private static object? Redact(object? value, Func<string, string> redact)
    {
        return value switch
        {
            null => null,
            string text => redact(text),
            IEnumerable<string> texts => texts.Select(redact).ToArray(),
            _ => throw new InvalidOperationException(
                $"Only text members can be marked as personal or sensitive data, not {value.GetType()}.")
        };
    }

    private static bool IsPhoneNumber(string value)
    {
        return value.All(c => char.IsAsciiDigit(c) || c is '+' or ' ' or '-' or '(' or ')')
               && value.Count(char.IsAsciiDigit) >= ShortestPhoneNumber;
    }
}
