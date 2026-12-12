using Common.Application.Auth;
using Common.Application.Options;
using Common.Endpoints.Versioning;
using Common.Infrastructure.Modules;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Products.Endpoints.Probe;
using Products.Endpoints.Products;
using Products.Endpoints.ProductTemplates;
using Products.Endpoints.Stores;
using Products.Infrastructure.Jobs;
using Products.Infrastructure.Persistence;
using Products.Infrastructure.RateLimiting;
using Products.Infrastructure.Telemetry;
using SharpGrip.FluentValidation.AutoValidation.Endpoints.Extensions;

namespace Products.Endpoints;

public sealed class ProductsModule : IModule
{
    public string Name => "Products";
    public int StartupPriority => 4;

    public IEnumerable<string> ActivitySourceNames => [ProductsTelemetry.ActivitySourceName];

    public IEnumerable<string> MeterNames => [ProductsTelemetry.MeterName];

    public void AddServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddPersistence();
        services.AddProductJobs();
        services.AddApiKeyGrantableScopes(
            KeycloakScopes.ProductTemplates.Create,
            KeycloakScopes.ProductTemplates.View,
            KeycloakScopes.Stores.ViewAll);
    }

    public void UseModule(IApplicationBuilder app)
    {
        app.UsePersistence();
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var apiVersionSet = endpoints.GetApiVersionSet();
        var versionedApiGroup = endpoints
            .MapGroup("/v{version:apiVersion}")
            .AddFluentValidationAutoValidation()
            .WithApiVersionSet(apiVersionSet)
            .RequireAuthorization();

        versionedApiGroup.MapStoresEndpoints();
        versionedApiGroup.MapProductsEndpoints();
        versionedApiGroup.MapProductTemplatesEndpoints();

        // Probe group: unauthenticated by design: it is a split-deployment PoC trigger, not a real feature.
        // Separate group so it does not inherit RequireAuthorization() from the group above.
        var probeGroup = endpoints
            .MapGroup("/v{version:apiVersion}")
            .WithApiVersionSet(apiVersionSet);
        probeGroup.MapProbeEndpoints();
    }

    public IEnumerable<Action<RateLimiterOptions, CustomRateLimitingOptions>>? RateLimitingPolicies => Policies.Get();
}
