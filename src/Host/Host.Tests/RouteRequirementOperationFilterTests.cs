using System.Text.Json.Nodes;
using Common.Application.FeatureManagement;
using Common.Application.Routing;
using Host.Swagger;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using Xunit;

#pragma warning disable CA1707 // Remove the underscores from member name

namespace Host.Tests;

public class RouteRequirementOperationFilterTests
{
    [Fact]
    public void Apply_EndpointBehindAFeature_NamesTheFeature()
    {
        Assert.Equal(
            """{"x-required-features":["Checkout"]}""",
            ExtensionsOf(new RequiredFeature("Checkout")));
    }

    [Fact]
    public void Apply_EndpointThatAsksSeveralKinds_ListsEachKindOnItsOwnWithoutRepeats()
    {
        Assert.Equal(
            """{"x-required-features":["Checkout","Refunds"],"x-required-plans":["Gold"]}""",
            ExtensionsOf(
                new RequiredFeature("Refunds"), new RequiredFeature("Checkout"), new RequiredPlan("Gold"),
                new RequiredFeature("Refunds")));
    }

    [Fact]
    public void Apply_EndpointThatAsksNothingElse_HasNoExtension()
    {
        Assert.Equal("{}", ExtensionsOf());
    }

    private static string ExtensionsOf(params object[] metadata)
    {
        var operation = new OpenApiOperation();
        var description = new ApiDescription { ActionDescriptor = new ActionDescriptor { EndpointMetadata = [.. metadata] } };
        var method = typeof(RouteRequirementOperationFilterTests)
            .GetMethod(nameof(Apply_EndpointThatAsksNothingElse_HasNoExtension))!;

        new RouteRequirementOperationFilter().Apply(
            operation, new OperationFilterContext(description, null!, new SchemaRepository(), new OpenApiDocument(), method));

        var written = (operation.Extensions ?? new Dictionary<string, IOpenApiExtension>())
            .OrderBy(extension => extension.Key, StringComparer.Ordinal)
            .Select(extension => KeyValuePair.Create<string, JsonNode?>(
                extension.Key, Assert.IsType<JsonNodeExtension>(extension.Value).Node.DeepClone()));

        return new JsonObject(written).ToJsonString();
    }

    private sealed record RequiredPlan(string Value) : IRouteRequirement
    {
        public string Extension => "x-required-plans";
    }
}
