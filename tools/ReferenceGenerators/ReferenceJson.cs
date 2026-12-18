using System.Text.Json;
using System.Text.Json.Serialization;

namespace ReferenceGenerators;

/// <summary>The one shape of every document: indented, camel case, a member with no value left out, enums as words.</summary>
internal static class ReferenceJson
{
    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public static string Write(object document) => JsonSerializer.Serialize(document, document.GetType(), _options);
}
