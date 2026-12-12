using Common.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Host.Tests;

[Collection("Host")]
public class ApiKeyScopeCoverageTests(HostTestFactory factory)
{
    [Fact]
    public void EveryGrantableScope_IsRequiredBySomeEndpoint()
    {
        var required = Endpoints()
            .SelectMany(Policies)
            .ToHashSet(StringComparer.Ordinal);

        var grantable = factory.Services.GetServices<ApiKeyGrantableScopes>().SelectMany(g => g.Scopes).ToList();

        Assert.NotEmpty(grantable);
        var unused = grantable
            .Where(scope => !required.Contains(KeycloakPermission.FromScope(scope).PolicyName()))
            .Order(StringComparer.Ordinal)
            .ToList();
        Assert.True(unused.Count == 0, $"Grantable scopes no endpoint requires: {string.Join(", ", unused)}.");
    }

    // An API key is an authenticated principal, so an endpoint that only asks for "some signed-in caller" would
    // let every key in whatever its scopes are. Hubs are the exception: a key joins only its own group there.
    [Fact]
    public void EveryAuthenticatedEndpoint_RequiresAScope()
    {
        var open = Endpoints()
            .Where(e => e.Metadata.GetMetadata<HubMetadata>() is null)
            .Where(e => e.Metadata.GetMetadata<IAllowAnonymous>() is null)
            .Where(e => e.Metadata.GetMetadata<IAuthorizeData>() is not null)
            .Where(e => !Policies(e).Any(policy => KeycloakPermission.TryParse(policy, out _)))
            .Select(e => e.DisplayName)
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.True(open.Count == 0, $"Endpoints any API key could call: {string.Join(", ", open)}.");
    }

    private IReadOnlyList<Endpoint> Endpoints()
    {
        return factory.Services.GetRequiredService<EndpointDataSource>().Endpoints;
    }

    private static IEnumerable<string> Policies(Endpoint endpoint)
    {
        return endpoint.Metadata.GetOrderedMetadata<IAuthorizeData>().Select(a => a.Policy).OfType<string>();
    }
}
