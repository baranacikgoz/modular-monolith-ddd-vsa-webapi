using Common.Application.Auth;
using Host.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using Xunit;

#pragma warning disable CA1707 // Remove the underscores from member name

namespace Host.Tests;

public class AuthorizationOperationFilterTests
{
    private const string ViewAll = KeycloakScopes.Stores.ViewAll;
    private const string CreateOwn = KeycloakScopes.Stores.CreateOwn;
    private const string ViewKeys = KeycloakScopes.ApiKeys.View;

    [Fact]
    public void Apply_EndpointThatAcceptsOneOfTwoScopes_GivesEachItsOwnEntry()
    {
        Assert.Equal([[ViewAll], [CreateOwn]], EntriesOf(Asks(ViewAll, CreateOwn)));
    }

    [Fact]
    public void Apply_EndpointThatAsksTwice_NamesEveryWayToMeetBoth()
    {
        Assert.Equal([[ViewKeys, ViewAll], [ViewKeys, CreateOwn]], EntriesOf(Asks(ViewKeys), Asks(ViewAll, CreateOwn)));
    }

    [Fact]
    public void Apply_EndpointThatAsksTheSameScopeTwice_NamesItOnce()
    {
        Assert.Equal([[ViewAll]], EntriesOf(Asks(ViewAll), Asks(ViewAll)));
    }

    [Fact]
    public void Apply_EndpointForAnyoneSignedIn_HasAnEntryWithoutAScope()
    {
        Assert.Equal([[]], EntriesOf(new AuthorizeAttribute()));
    }

    [Fact]
    public void Apply_AnonymousEndpoint_HasNoEntry()
    {
        Assert.Empty(EntriesOf(Asks(ViewAll), new AllowAnonymousAttribute()));
    }

    private static AuthorizeAttribute Asks(params string[] scopes) => new(AcceptedPermissions.FromScopes(scopes).PolicyName());

    /// <summary>The scopes of each entry under <c>security</c>.</summary>
    private static IEnumerable<IEnumerable<string>> EntriesOf(params object[] metadata)
    {
        var operation = new OpenApiOperation();
        var description = new ApiDescription { ActionDescriptor = new ActionDescriptor { EndpointMetadata = [.. metadata] } };
        var method = typeof(AuthorizationOperationFilterTests).GetMethod(nameof(Apply_AnonymousEndpoint_HasNoEntry))!;

        new AuthorizationOperationFilter().Apply(
            operation, new OperationFilterContext(description, null!, new SchemaRepository(), new OpenApiDocument(), method));

        return operation.Security!.Select(entry => Assert.Single(entry).Value);
    }
}
