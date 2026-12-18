using ScenarioAudit.Entries;
using Xunit;
using static ScenarioAudit.Tests.Fixture;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace ScenarioAudit.Tests;

/// <summary>A route card has the template of its handler. The path it is served at is found among the paths that are known to be served.</summary>
public class RoutePathTests
{
    private static RouteResolution Resolve(string id, string verb, string template, params (string, string)[] known) =>
        new RoutePaths(known).Resolve(Route(id, verb, template));

    [Fact]
    public void Resolve_TemplateBehindTheVersionAndTheGroupOfItsFolder_IsTheServedPath()
    {
        var resolution = Resolve("Shop.Endpoints.Stores.v1.Approve.Endpoint.ApproveAsync", "POST", "{id}/approve", ("POST", "/v1/stores/{id}/approve"));

        Assert.Equal("/v1/stores/{id}/approve", resolution.Path);
    }

    [Fact]
    public void Resolve_FolderOfSeveralWords_IsSpelledWithDashes()
    {
        var resolution = Resolve("Shop.Endpoints.ApiKeys.v1.Create.Endpoint.CreateAsync", "POST", "", ("POST", "/v1/api-keys"));

        Assert.Equal("/v1/api-keys", resolution.Path);
    }

    [Fact]
    public void Resolve_FolderOfAVersionNeutralEndpoint_HasNoVersionSegment()
    {
        var resolution = Resolve("Shop.Endpoints.Tokens.VersionNeutral.Sessions.List.Endpoint.ListAsync", "GET", "", ("GET", "/tokens/sessions"));

        Assert.Equal("/tokens/sessions", resolution.Path);
    }

    [Fact]
    public void Resolve_ModuleThatMapsItsGroupUnderItsOwnName_IsFound()
    {
        var resolution = Resolve("Shop.Infrastructure.Devices.Update.Endpoint.Update", "PUT", "current/push-token", ("PUT", "/shop/devices/current/push-token"));

        Assert.Equal("/shop/devices/current/push-token", resolution.Path);
    }

    [Fact]
    public void Resolve_SameTemplateInAnotherGroup_IsNotTheOtherGroupsPath()
    {
        var resolution = Resolve(
            "Shop.Endpoints.Stores.v1.Get.Endpoint.GetAsync", "GET", "{id}", ("GET", "/v1/products/{id}"), ("GET", "/v1/stores/{id}"));

        Assert.Equal("/v1/stores/{id}", resolution.Path);
    }

    [Fact]
    public void Resolve_PathWithATrailingSlash_IsTheSamePathAsWithout()
    {
        var resolution = Resolve("Shop.Endpoints.Stores.v1.List.Endpoint.ListAsync", "GET", "", ("GET", "/v1/stores/"));

        Assert.Equal("/v1/stores", resolution.Path);
    }

    [Fact]
    public void Resolve_PathNobodyKnows_HasNoPathAndIsNoProblem()
    {
        var resolution = Resolve("Shop.Endpoints.Stores.v1.Hidden.Endpoint.HiddenAsync", "GET", "hidden", ("GET", "/v1/stores"));

        Assert.Null(resolution.Path);
        Assert.Null(resolution.Problem);
    }

    [Fact]
    public void Resolve_TwoPathsThatFitTheFolders_IsAProblemAndNotAGuess()
    {
        var resolution = Resolve(
            "Shop.Endpoints.Stores.My.v1.Get.Endpoint.GetAsync", "GET", "my", ("GET", "/v1/stores/my"), ("GET", "/v1/stores/my/my"));

        Assert.Null(resolution.Path);
        Assert.NotNull(resolution.Problem);
    }

    [Fact]
    public void OfApiDocument_FileThatDoesNotExist_KnowsNothing()
    {
        Assert.Empty(RoutePaths.OfApiDocument("does-not-exist.json"));
    }
}
