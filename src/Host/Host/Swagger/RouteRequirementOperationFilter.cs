using System.Text.Json.Nodes;
using Common.Application.Routing;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Host.Swagger;

// Writes what the endpoint asks beside its scopes: one extension of the operation for each kind of requirement, with every
// value asked, sorted.
internal sealed class RouteRequirementOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var kinds = context.ApiDescription.ActionDescriptor.EndpointMetadata
            .OfType<IRouteRequirement>()
            .GroupBy(requirement => requirement.Extension, StringComparer.Ordinal);

        foreach (var kind in kinds)
        {
            var values = kind
                .Select(requirement => requirement.Value)
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)
                .Select(value => (JsonNode?)JsonValue.Create(value));

            operation.AddExtension(kind.Key, new JsonNodeExtension(new JsonArray([.. values])));
        }
    }
}
