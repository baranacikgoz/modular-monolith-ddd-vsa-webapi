using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Host.Swagger;

// The error response puts the payload an error carries (a number, an object) under "detail", next to the text the
// framework writes there, so the member is no string. Left empty, the schema accepts any value.
internal sealed class ProblemDetailsSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type == typeof(ProblemDetails) && schema is OpenApiSchema { Properties: { } properties }
            && properties.ContainsKey("detail"))
        {
            properties["detail"] = new OpenApiSchema
            {
                Description = "The explanation of the error: a text, or the payload the error carries (any JSON value)."
            };
        }
    }
}
