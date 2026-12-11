using Common.Application.Auth;
using Common.Tests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Products.Tests.Endpoints.Products;

/// <summary>
///     The slice tests let every authenticated caller through every scope, so they cannot see which scope a route asks
///     for. A history names who changed what, so reading it is administration or ownership, never the catalog.
/// </summary>
[Collection("IntegrationTestCollection")]
public class ProductRouteScopesTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    public static TheoryData<string, string, string> Routes => new()
    {
        { "GET", "/{id}/audit-log", KeycloakScopes.Products.ViewAll },
        { "GET", "/my/{id}/audit-log", KeycloakScopes.Products.ViewOwn }
    };

    [Theory]
    [MemberData(nameof(Routes))]
    public void ProductRoute_RequiresItsScope(string method, string route, string scope)
    {
        var endpoints = Factory.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>();
        var pattern = $"/v{{version:apiVersion}}/products{route}";

        var endpoint = Assert.Single(endpoints, e =>
            e.RoutePattern.RawText?.TrimEnd('/') == pattern
            && e.Metadata.GetMetadata<IHttpMethodMetadata>()!.HttpMethods.Contains(method, StringComparer.Ordinal));

        var policies = endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(a => a.Policy).ToList();
        Assert.Contains(KeycloakPermission.FromScope(scope).PolicyName(), policies);
    }
}
