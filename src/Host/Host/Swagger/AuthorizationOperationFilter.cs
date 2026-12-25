using Common.Application.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Host.Swagger;

// Writes what the endpoint's own metadata says about who may call it: no security for an anonymous endpoint,
// otherwise the bearer scheme with the Keycloak scopes the endpoint requires. In OpenAPI a caller needs every scope of one
// entry, and one entry is enough, so each scope of RequireAnyScope gets an entry of its own.
internal sealed class AuthorizationOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;

        if (metadata.OfType<IAllowAnonymous>().Any())
        {
            operation.Security = [];
            return;
        }

        var scheme = new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, context.Document);
        operation.Security = WaysIn(AcceptedPermissions.AskedBy(metadata))
            .Select(scopes => new OpenApiSecurityRequirement { [scheme] = scopes })
            .ToList();
    }

    // Every choice of one scope from each thing the endpoint asks.
    private static IEnumerable<List<string>> WaysIn(IEnumerable<AcceptedPermissions> asked)
    {
        return asked.Aggregate(
            (IEnumerable<List<string>>)[[]],
            (ways, accepted) => ways.SelectMany(way => accepted.AnyOf
                .Select(permission => way.Append(permission.Scope).Distinct(StringComparer.Ordinal).ToList())));
    }
}
