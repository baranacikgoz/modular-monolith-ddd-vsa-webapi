using Common.Infrastructure.Persistence;
using Common.Tests.OpenApi;
using Common.Tests.Scenarios;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Testcontainers.PostgreSql;
using Xunit;

namespace Common.Tests;

public class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:15-alpine")
        .WithDatabase("test_db")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    // One per booted host: a factory derived with WithWebHostBuilder boots its hosts through this one.
    private readonly List<IHostApplicationLifetime> _lifetimes = [];

    public string ConnectionString => _dbContainer.GetConnectionString();

    public virtual async ValueTask InitializeAsync()
    {
        await _dbContainer.StartAsync();
    }

    protected virtual string[] GetActiveModules()
    {
        return ["*"];
    }

    /// <summary>
    /// When true (default), every request authenticates via <see cref="TestAuthHandler"/> and every
    /// permission check auto-succeeds via <see cref="AllowAllAuthorizationHandler"/>, so tests can focus
    /// on business logic. Override to false to exercise the real auth pipeline (JwtBearer/ApiKey via
    /// MultiAuth forwarding, real permission checks) end to end, e.g. to prove a JwtBearerEvents hook
    /// actually rejects a request.
    /// </summary>
    protected virtual bool UseTestAuthentication => true;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var overrideModule = string.Join(",", GetActiveModules());
        builder.UseSetting("TestModuleOverride", overrideModule);

        // Transport is chosen at module-registration time, before ConfigureAppConfiguration's in-memory
        // overrides are merged, so it must travel via UseSetting (which IS visible at registration, like
        // TestModuleOverride). In-memory transport delivers inter-module request/response in-process so
        // tests need no RabbitMQ broker. Outbox.Tests overrides this back to RabbitMQ for its own broker.
        builder.UseSetting("MassTransitOptions:UseInMemoryTransport", "true");

        // No job server: its start-up jobs call dependencies that a test host does not have, and they would still be
        // running when the host stops. A test runs a job by calling it.
        builder.UseSetting("BackgroundJobsOptions:IsServer", "false");

        builder.ConfigureAppConfiguration((context, config) =>
        {
            var confDict = new Dictionary<string, string?>
            {
                { "ConnectionString", _dbContainer.GetConnectionString() },
                { "DatabaseOptions:ConnectionString", _dbContainer.GetConnectionString() },
                { "CustomRateLimitingOptions:Global:Limit", "5000" },
                { "CustomRateLimitingOptions:Global:PeriodInMs", "60000" },
                { "CustomRateLimitingOptions:Global:QueueLimit", "1000" },
                { "CustomRateLimitingOptions:CreateStore:Limit", "5000" },
                { "CustomRateLimitingOptions:CreateStore:PeriodInMs", "60000" },
                { "CustomRateLimitingOptions:CreateStore:QueueLimit", "1000" },
                { "CustomRateLimitingOptions:Sms:Limit", "5000" },
                { "CustomRateLimitingOptions:Sms:PeriodInMs", "60000" },
                { "CustomRateLimitingOptions:Sms:QueueLimit", "1000" },
                { "CustomRateLimitingOptions:TokenCreate:Limit", "5000" },
                { "CustomRateLimitingOptions:TokenCreate:PeriodInMs", "60000" },
                { "CustomRateLimitingOptions:TokenCreate:QueueLimit", "1000" },
                { "CustomRateLimitingOptions:CheckRegistration:Limit", "5000" },
                { "CustomRateLimitingOptions:CheckRegistration:PeriodInMs", "60000" },
                { "CustomRateLimitingOptions:CheckRegistration:QueueLimit", "1000" },
                { "CustomRateLimitingOptions:TokenRefresh:Limit", "5000" },
                { "CustomRateLimitingOptions:TokenRefresh:PeriodInMs", "60000" },
                { "CustomRateLimitingOptions:TokenRefresh:QueueLimit", "1000" },
                { "CustomRateLimitingOptions:Register:Limit", "5000" },
                { "CustomRateLimitingOptions:Register:PeriodInMs", "60000" },
                { "CustomRateLimitingOptions:Register:QueueLimit", "1000" },
                { "CustomRateLimitingOptions:WarehouseWebhook:Limit", "5000" },
                { "CustomRateLimitingOptions:WarehouseWebhook:PeriodInMs", "60000" },
                { "CustomRateLimitingOptions:WarehouseWebhook:QueueLimit", "1000" },
                { "CustomRateLimitingOptions:StoreApplication:Limit", "5000" },
                { "CustomRateLimitingOptions:StoreApplication:PeriodInMs", "60000" },
                { "CustomRateLimitingOptions:StoreApplication:QueueLimit", "1000" },
                { "AuditLogOptions:RetentionDays", "90" },
                { "CaptchaOptions:BaseUrl", "" },
                // Processor OFF for slice tests: the OutboxProcessor BackgroundService opens
                // "FOR UPDATE" transactions on OutboxMessages every poll. On CPU-starved CI runners
                // that transaction stays open long enough to block Respawn's between-test DELETE,
                // which then fails with "Npgsql ... Timeout during reading attempt". Slice tests only
                // assert the message was written (IsProcessed == false), so the processor must not run.
                // Read at runtime by OutboxProcessor via IOptions, so this in-memory value applies.
                // Outbox.Tests opts back in via its own OutboxTestWebAppFactory (IsProcessor = true).
                { "OutboxOptions:IsProcessor", "false" },
                { "OutboxOptions:PollIntervalMs", "500" },
                { "OutboxOptions:BatchSize", "50" },
                { "OutboxOptions:MaxRetryCount", "3" },
                { "RabbitMqOptions:Host", "localhost" },
                { "RabbitMqOptions:Username", "guest" },
                { "RabbitMqOptions:Password", "guest" }
            };
            config.AddInMemoryCollection(confDict);
        });

        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IAutoMigrateMarker>(new AutoMigrateMarker());

            // Every response is checked against openapi/openapi.json, see OpenApiConformanceLog.
            services.AddSingleton<OpenApiConformanceLog>();
            services.AddSingleton<IStartupFilter, OpenApiConformanceStartupFilter>();

            // What a marked act of a test did, see ScenarioLog.
            ScenarioRecording.Attach(services, ConnectionString);

            if (UseTestAuthentication)
            {
                services.AddAuthentication(TestAuthHandler.AuthenticationScheme)
                    .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.AuthenticationScheme,
                        options => { });

                services.Configure<AuthenticationOptions>(options =>
                {
                    options.DefaultAuthenticateScheme = TestAuthHandler.AuthenticationScheme;
                    options.DefaultChallengeScheme = TestAuthHandler.AuthenticationScheme;
                });

                services.AddAuthorizationBuilder()
                    .SetDefaultPolicy(new AuthorizationPolicyBuilder()
                        .AddAuthenticationSchemes(TestAuthHandler.AuthenticationScheme)
                        .RequireAuthenticatedUser()
                        .Build());

                services.AddSingleton<IAuthorizationHandler, AllowAllAuthorizationHandler>();

                // resource#scope policies are normally produced by the IAM module's Keycloak provider; slice
                // tests of other modules run without IAM (and without Keycloak), so resolve them here.
                services.AddSingleton<IAuthorizationPolicyProvider, TestPermissionPolicyProvider>();
            }
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        // Queued after the ConfigureWebHost of this factory and of every factory derived from it, so a registration a derived
        // factory replaces is the one that gets wrapped (what the scenario recorder notes of the calls that leave the system).
        builder.ConfigureServices(ScenarioRecording.WrapOutbound);

        var host = base.CreateHost(builder);
        _lifetimes.Add(host.Services.GetRequiredService<IHostApplicationLifetime>());
        return host;
    }

    // The host stops before the database goes away, so shutdown work (bus, jobs, outbox) never talks to a dead
    // Postgres. It is stopped through its lifetime, which leaves Program's RunAsync the only caller of StopAsync:
    // when the factory stops the host as well, two stops run at once (dotnet/aspnetcore#40271), and the one that
    // returns first disposes services the other one is still waiting for.
    public override async ValueTask DisposeAsync()
    {
        foreach (var lifetime in _lifetimes)
        {
            await StopAndWaitAsync(lifetime);
        }

        try
        {
            await base.DisposeAsync();
        }
        finally
        {
            await _dbContainer.DisposeAsync();
        }

        GC.SuppressFinalize(this);
    }

    private static async Task StopAndWaitAsync(IHostApplicationLifetime lifetime)
    {
        var stopped = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var registration = lifetime.ApplicationStopped.Register(() => stopped.TrySetResult());
        lifetime.StopApplication();
        await stopped.Task;
    }
}
