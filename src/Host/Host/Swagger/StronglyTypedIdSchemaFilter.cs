using Common.Domain.StronglyTypedIds;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Host.Swagger;

// A strongly typed id is a uuid string on the wire. Whatever the generator inferred from its single property
// (object keywords, required names) is dropped, because generators refuse a string schema that carries them.
internal sealed class StronglyTypedIdSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema is not OpenApiSchema concreteSchema)
        {
            return;
        }

        if (typeof(IStronglyTypedId).IsAssignableFrom(context.Type))
        {
            concreteSchema.Type = JsonSchemaType.String;
            concreteSchema.Format = "uuid";
            concreteSchema.Properties?.Clear();
            concreteSchema.Required?.Clear();
            concreteSchema.AdditionalPropertiesAllowed = true;
        }
    }
}
