using System.Net;
using System.Security.Claims;
using Common.Application.Auth;
using Common.Tests;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Xunit;

#pragma warning disable CA1707 // Remove the underscores from member name

namespace BackgroundJobs.Tests;

/// <summary>
///     The dashboard as the module mounts it. The application stands in for authentication: a request names its scope in a
///     header, and the policy of a permission is met by the scope of the same name.
/// </summary>
[Collection(BackgroundJobsModuleCollection.Name)]
public sealed class HangfireAuthorizationFilterTests : IAsyncLifetime
{
    private const string ScopeHeader = "X-Scope";

    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder(TestImages.Postgres).Build();

    public async ValueTask InitializeAsync()
    {
        await _postgres.StartAsync(TestContext.Current.CancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        BackgroundJobsModuleApp.ForgetTheApplication();
        await _postgres.DisposeAsync();
    }

    [Theory]
    [InlineData(KeycloakScopes.Hangfire.Manage, HttpStatusCode.OK)]
    [InlineData(KeycloakScopes.Users.ViewOwn, HttpStatusCode.Forbidden)]
    [InlineData(null, HttpStatusCode.Unauthorized)]
    public async Task Dashboard_IsServedOnlyToACallerWithTheHangfireManageScope(string? scope, HttpStatusCode expected)
    {
        await using var app = await StartAsync();
        using var client = app.GetTestClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri("/hangfire", UriKind.Relative));
        if (scope is not null)
        {
            request.Headers.Add(ScopeHeader, scope);
        }

        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(expected, response.StatusCode);
    }

    private async Task<WebApplication> StartAsync()
    {
        var builder = BackgroundJobsModuleApp.CreateBuilder(_postgres.GetConnectionString());
        builder.WebHost.UseTestServer();
        var policy = KeycloakPermission.FromScope(KeycloakScopes.Hangfire.Manage).PolicyName();
        builder.Services.AddAuthorizationBuilder()
            .AddPolicy(policy, p => p.RequireClaim("scope", KeycloakScopes.Hangfire.Manage));

        var app = builder.Build();
        app.Use((context, next) =>
        {
            if (context.Request.Headers.TryGetValue(ScopeHeader, out var scope))
            {
                context.User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("scope", scope.ToString())], "header"));
            }

            return next(context);
        });
        new BackgroundJobsModule().UseModule(app);
        await app.StartAsync(TestContext.Current.CancellationToken);

        return app;
    }
}
