using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Host.Swagger;

// A [Flags] enum travels as comma separated names ("Sms, Push"). A property of that type is documented as a string that
// says which names it may hold, because the list of single names the enum schema holds would reject a combined value.
// A list of such values (items) stays a list of single names. The enum schema is dropped when nothing refers to it any
// more. Only the properties of schemas are read: a query parameter of a [Flags] enum type keeps the enum schema.
internal sealed class FlagsEnumDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        if (swaggerDoc.Components?.Schemas is not { } schemas)
        {
            return;
        }

        var members = new Dictionary<string, List<string>>();
        foreach (var (id, schema) in schemas)
        {
            if (schema is OpenApiSchema { Extensions: { } extensions }
                && extensions.TryGetValue(FlagsEnumSchemaFilter.MembersExtension, out var marker)
                && marker is JsonNodeExtension { Node: JsonArray array })
            {
                members[id] = [.. array.Select(name => name!.GetValue<string>())];
            }
        }

        if (members.Count == 0)
        {
            return;
        }

        foreach (var schema in schemas.Values.OfType<OpenApiSchema>().Where(s => s.Properties is { Count: > 0 }))
        {
            foreach (var key in schema.Properties!.Keys.ToList())
            {
                if (CombinedValue(schema.Properties[key], members) is { } combined)
                {
                    schema.Properties[key] = combined;
                }
            }
        }

        using var buffer = new StringWriter(CultureInfo.InvariantCulture);
        swaggerDoc.SerializeAsV3(new OpenApiJsonWriter(buffer));
        var written = buffer.ToString();
        foreach (var id in members.Keys)
        {
            if (written.Contains($"\"#/components/schemas/{id}\"", StringComparison.Ordinal))
            {
                ((OpenApiSchema)schemas[id]).Extensions!.Remove(FlagsEnumSchemaFilter.MembersExtension);
            }
            else
            {
                schemas.Remove(id);
            }
        }
    }

    private static OpenApiSchema? CombinedValue(IOpenApiSchema property, Dictionary<string, List<string>> members)
    {
        return property switch
        {
            OpenApiSchemaReference reference when members.TryGetValue(reference.Reference.Id!, out var names)
                => Describe(names, JsonSchemaType.String),
            OpenApiSchema { Type: JsonSchemaType.Null, AllOf: [OpenApiSchemaReference reference] }
                when members.TryGetValue(reference.Reference.Id!, out var names)
                => Describe(names, JsonSchemaType.String | JsonSchemaType.Null),
            _ => null
        };
    }

    private static OpenApiSchema Describe(List<string> names, JsonSchemaType type)
    {
        return new OpenApiSchema
        {
            Type = type,
            Description = string.Create(CultureInfo.InvariantCulture,
                $"Comma separated names, any of: {string.Join(", ", names)}. For example \"{string.Join(", ", names.Take(2))}\".")
        };
    }
}
