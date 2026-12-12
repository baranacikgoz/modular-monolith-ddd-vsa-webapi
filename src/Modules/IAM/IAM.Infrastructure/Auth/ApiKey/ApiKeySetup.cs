using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace IAM.Infrastructure.Auth.ApiKey;

internal static class ApiKeySetup
{
    /// <summary>
    ///     Adds the ApiKey scheme beside JwtBearer. A request that carries <c>X-Api-Key</c> authenticates with the key,
    ///     every other request with its bearer token. The selector is the default scheme, so every
    ///     <c>RequireScope</c> policy resolves against it with no change to any endpoint.
    /// </summary>
    public static IServiceCollection AddApiKeyAuthentication(this IServiceCollection services)
    {
        services.AddSingleton<IAuthorizationHandler, ApiKeyPermissionAuthorizationHandler>();
        services.AddScoped<ApiKeyGrants>();

        services
            .AddAuthentication()
            .AddPolicyScheme(ApiKeyDefaults.SelectorScheme, displayName: null, options =>
                options.ForwardDefaultSelector = context =>
                    context.Request.Headers.ContainsKey(ApiKeyDefaults.HeaderName)
                        ? ApiKeyDefaults.Scheme
                        : JwtBearerDefaults.AuthenticationScheme)
            .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(ApiKeyDefaults.Scheme, null);

        // Post-configure, so this wins over the JwtBearer default that AddAuthInfrastructure registers first.
        services.PostConfigure<AuthenticationOptions>(options => options.DefaultScheme = ApiKeyDefaults.SelectorScheme);

        return services;
    }
}
