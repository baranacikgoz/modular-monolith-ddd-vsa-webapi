using Asp.Versioning;
using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Domain.ResultMonad;
using IAM.Application.Keycloak;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;

namespace IAM.Endpoints.ApiKeys.v1.ListScopes;

internal static class Endpoint
{
    internal static void MapEndpoint(RouteGroupBuilder apiKeysApiGroup)
    {
        apiKeysApiGroup
            .MapGet("scopes", ListApiKeyScopesAsync)
            .WithDescription("List the scopes an API key may hold, with the endpoints each one opens.")
            .RequireScope(KeycloakScopes.ApiKeys.View)
            .Produces<List<Response>>()
            .TransformResultTo<List<Response>>();
    }

    private static async Task<Result<List<Response>>> ListApiKeyScopesAsync(
        IKeycloakApiKeyStore store,
        EndpointDataSource endpointDataSource,
        CancellationToken cancellationToken)
    {
        var endpoints = EndpointsByScope(endpointDataSource);
        var scopes = await store.ListScopesAsync(cancellationToken);

        // A scope no endpoint of this deployment asks for (its module is off) would grant nothing.
        return scopes
            .Where(scope => endpoints.Contains(scope.Name))
            .Select(scope => new Response
            {
                Name = scope.Name,
                Resource = KeycloakPermission.FromScope(scope.Name).Resource,
                Mode = scope.Mode,
                Description = scope.Description,
                Endpoints = endpoints[scope.Name]
                    .OrderBy(e => e.Route, StringComparer.Ordinal)
                    .ThenBy(e => e.Method, StringComparer.Ordinal)
                    .ToList()
            })
            .ToList();
    }

    private static ILookup<string, ScopeEndpoint> EndpointsByScope(EndpointDataSource endpointDataSource) =>
        endpointDataSource.Endpoints
            .OfType<RouteEndpoint>()
            .SelectMany(endpoint => endpoint.Metadata
                .GetOrderedMetadata<IAuthorizeData>()
                .Select(data => KeycloakPermission.TryParse(data.Policy, out var permission) ? permission.Scope : null)
                .OfType<string>()
                .SelectMany(scope => (endpoint.Metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? [])
                    .Select(method => (Scope: scope, Endpoint: new ScopeEndpoint
                    {
                        Method = method,
                        Route = RouteOf(endpoint),
                        Description = endpoint.Metadata.GetMetadata<IEndpointDescriptionMetadata>()?.Description
                    }))))
            .ToLookup(x => x.Scope, x => x.Endpoint, StringComparer.Ordinal);

    private static string RouteOf(RouteEndpoint endpoint)
    {
        var route = "/" + endpoint.RoutePattern.RawText?.TrimStart('/');
        var declared = endpoint.Metadata.GetMetadata<ApiVersionMetadata>()?.Map(ApiVersionMapping.Explicit)
            .DeclaredApiVersions;

        return declared is { Count: > 0 } && declared[0].MajorVersion is { } major
            ? route.Replace("{version:apiVersion}", major.ToString(System.Globalization.CultureInfo.InvariantCulture),
                StringComparison.Ordinal)
            : route;
    }
}
