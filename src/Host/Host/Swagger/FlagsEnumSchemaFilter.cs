using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Host.Swagger;

// Marks the schema of a [Flags] enum with the names its members have, for FlagsEnumDocumentFilter. A schema filter sees
// the type but not where the type is used, and a [Flags] enum is used in two ways: as one combined value
// ("Sms, Push") and as a list of single names.
internal sealed class FlagsEnumSchemaFilter : ISchemaFilter
{
    internal const string MembersExtension = "x-flags-members";

    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        var type = Nullable.GetUnderlyingType(context.Type) ?? context.Type;

        if (schema is not OpenApiSchema concreteSchema
            || !type.IsEnum
            || !type.IsDefined(typeof(FlagsAttribute), inherit: false))
        {
            return;
        }

        var names = new JsonArray();
        foreach (var value in Enum.GetValues(type))
        {
            if (Convert.ToUInt64(value, CultureInfo.InvariantCulture) != 0)
            {
                names.Add(JsonValue.Create(value.ToString()));
            }
        }

        concreteSchema.Extensions ??= new Dictionary<string, IOpenApiExtension>();
        concreteSchema.Extensions[MembersExtension] = new JsonNodeExtension(names);
    }
}
