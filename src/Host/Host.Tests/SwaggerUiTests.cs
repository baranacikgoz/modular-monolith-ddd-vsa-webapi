using Asp.Versioning;
using Asp.Versioning.Builder;
using Common.Endpoints.Versioning;
using Host.Swagger;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Primitives;

namespace Host.Tests;

public class SwaggerUiTests
{
    // An endpoint list that was read before the pipeline is complete is built again for every module, which made up half of
    // the start of the host.
    [Fact]
    public async Task UseCustomSwagger_WhileThePipelineIsBuilt_ReadsNoEndpoint()
    {
        await using var app = Build();
        var endpoints = new CountingDataSource();
        ((IEndpointRouteBuilder)app).DataSources.Add(endpoints);

        app.UseCustomSwagger(app.Environment);

        Assert.Equal(0, endpoints.Reads);
    }

    [Fact]
    public async Task Page_OfTheRunningHost_NamesTheDocumentOfEveryVersion()
    {
        await using var app = Build();
        var versions = app.NewApiVersionSet().HasApiVersion(new ApiVersion(1)).HasApiVersion(new ApiVersion(2)).Build();
        app.MapGet("v{version:apiVersion}/things", () => Results.Ok()).WithApiVersionSet(versions).MapToApiVersion(1);
        app.MapGet("v{version:apiVersion}/others", () => Results.Ok()).WithApiVersionSet(versions).MapToApiVersion(2);
        app.UseCustomSwagger(app.Environment);
        await app.StartAsync(TestContext.Current.CancellationToken);

        var script = await app.GetTestClient()
            .GetStringAsync(new Uri("/swagger/index.js", UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Contains("/swagger/v1/swagger.json", script, StringComparison.Ordinal);
        Assert.Contains("/swagger/v2/swagger.json", script, StringComparison.Ordinal);
    }

    private static WebApplication Build()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = Environments.Development });
        builder.WebHost.UseTestServer();
        builder.Services.AddVersioning().AddCustomSwagger();
        return builder.Build();
    }

    private sealed class CountingDataSource : EndpointDataSource
    {
        public int Reads { get; private set; }

        public override IReadOnlyList<Endpoint> Endpoints
        {
            get
            {
                Reads++;
                return [];
            }
        }

        public override IChangeToken GetChangeToken()
        {
            return new CancellationChangeToken(CancellationToken.None);
        }
    }
}
