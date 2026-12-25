using Asp.Versioning;
using Common.Application.Auth;
using Common.Application.Extensions;
using Common.Domain.ResultMonad;
using IAM.Application.Keycloak;
using IAM.Domain.ApiKeys;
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
            .WithDescription("List the scopes an API key may hold, with the endpoints each one opens and what else an endpoint asks for.")
            .RequireScope(KeycloakScopes.ApiKeys.View)
            .TransformResultTo<List<Response>>();
    }

    private static async Task<Result<List<Response>>> ListApiKeyScopesAsync(
        IKeycloakApiKeyStore store,
        EndpointDataSource endpointDataSource,
        CancellationToken cancellationToken)
    {
        var routes = endpointDataSource.Endpoints
            .OfType<RouteEndpoint>()
            .Select(endpoint => new Route(endpoint, ScopesAskedBy(endpoint)))
            .ToList();
        var scopes = await store.ListScopesAsync(cancellationToken);
        var grantable = Enum.GetValues<ApiKeyMode>().ToDictionary(mode => mode, scopes.GrantableTo);

        return scopes
            .Select(scope => new Response
            {
                Name = scope.Name,
                Resource = KeycloakPermission.FromScope(scope.Name).Resource,
                Mode = scope.Mode,
                Description = scope.Description,
                Endpoints = routes
                    .SelectMany(route => OpenedWith(scope.Name, grantable[scope.Mode], route))
                    .OrderBy(e => e.Route, StringComparer.Ordinal)
                    .ThenBy(e => e.Method, StringComparer.Ordinal)
                    .ToList()
            })
            // A scope that opens no endpoint of this deployment (its module is off) would grant nothing.
            .Where(scope => scope.Endpoints.Count > 0)
            .ToList();
    }

    /// <param name="Asked">What the endpoint asks for: a caller needs one scope of each list.</param>
    private sealed record Route(RouteEndpoint Endpoint, IReadOnlyList<IReadOnlyList<string>> Asked);

    private static List<List<string>> ScopesAskedBy(RouteEndpoint endpoint) =>
        AcceptedPermissions.AskedBy(endpoint.Metadata)
            .Select(accepted => accepted.AnyOf.Select(permission => permission.Scope).ToList())
            .ToList();

    /// <summary>
    ///     The route for a key that holds the scope, once per HTTP method. Nothing when the route does not ask for the scope,
    ///     or asks as well for something that no key of the same mode can hold.
    /// </summary>
    private static IEnumerable<ScopeEndpoint> OpenedWith(string scope, HashSet<string> grantable, Route route)
    {
        var alsoNeeds = route.Asked
            .Where(anyOf => !anyOf.Contains(scope, StringComparer.Ordinal))
            .Select(anyOf => new ScopeChoice { AnyOf = anyOf.Where(grantable.Contains).ToList() })
            .ToList();

        if (alsoNeeds.Count == route.Asked.Count || alsoNeeds.Exists(choice => choice.AnyOf.Count == 0))
        {
            return [];
        }

        var metadata = route.Endpoint.Metadata;
        return (metadata.GetMetadata<IHttpMethodMetadata>()?.HttpMethods ?? []).Select(method => new ScopeEndpoint
        {
            Method = method,
            Route = AddressOf(route.Endpoint),
            Description = metadata.GetMetadata<IEndpointDescriptionMetadata>()?.Description,
            AlsoNeeds = alsoNeeds
        });
    }

    private static string AddressOf(RouteEndpoint endpoint)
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
