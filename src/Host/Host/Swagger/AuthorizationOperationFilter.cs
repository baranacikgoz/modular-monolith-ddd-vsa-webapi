using Common.Application.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Host.Swagger;

// Writes what the endpoint's own metadata says about who may call it: no security for an anonymous endpoint,
// otherwise the bearer scheme with the Keycloak scopes the endpoint requires (RequireScope).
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

        var scopes = metadata.OfType<IAuthorizeData>()
            .Select(data => KeycloakPermission.TryParse(data.Policy, out var permission) ? permission.Scope : null)
            .OfType<string>()
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var scheme = new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, context.Document);
        operation.Security = [new OpenApiSecurityRequirement { [scheme] = scopes }];
    }
}
