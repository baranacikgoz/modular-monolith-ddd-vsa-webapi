using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Host.Swagger;

// OpenAPI 3.0 reads nothing but "$ref" in a schema that is a reference, so a nullable property that points to another
// schema (a strongly typed id, an enum, a nested object) would be documented as if null were never sent. Those
// properties are wrapped in allOf, which can carry `nullable`. Properties whose schema is written inline already
// carry it, and a property that is not nullable in C# stays a plain reference.
internal sealed class NullableReferenceSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema is not OpenApiSchema { Properties: { Count: > 0 } properties })
        {
            return;
        }

        var nullability = new NullabilityInfoContext();

        foreach (var property in context.Type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var name = property.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? property.Name;
            var key = properties.Keys.FirstOrDefault(candidate => string.Equals(candidate, name, StringComparison.OrdinalIgnoreCase));

            if (key is null
                || properties[key] is not OpenApiSchemaReference reference
                || nullability.Create(property).ReadState != NullabilityState.Nullable)
            {
                continue;
            }

            properties[key] = new OpenApiSchema { Type = JsonSchemaType.Null, AllOf = [reference] };
        }
    }
}
