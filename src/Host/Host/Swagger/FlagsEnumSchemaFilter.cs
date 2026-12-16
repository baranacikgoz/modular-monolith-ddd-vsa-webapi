using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Host.Swagger;

// A [Flags] enum travels as comma separated names ("Sms, Push"), so a documented list of single names would
// reject a combined value. It is documented as a string that says which names it may hold.
internal sealed class FlagsEnumSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        var type = Nullable.GetUnderlyingType(context.Type) ?? context.Type;

        if (schema is not OpenApiSchema concreteSchema
            || !type.IsEnum
            || !type.IsDefined(typeof(FlagsAttribute), inherit: false))
        {
            return;
        }

        var names = Enum.GetValues(type).Cast<object>()
            .Where(value => Convert.ToUInt64(value, System.Globalization.CultureInfo.InvariantCulture) != 0)
            .Select(value => value.ToString())
            .ToList();

        concreteSchema.Enum?.Clear();
        concreteSchema.Type = JsonSchemaType.String;
        concreteSchema.Format = null;
        concreteSchema.Description =
            $"Comma separated names, any of: {string.Join(", ", names)}. For example \"{string.Join(", ", names.Take(2))}\".";
    }
}
