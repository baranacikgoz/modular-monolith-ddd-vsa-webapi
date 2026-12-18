using System.Globalization;
using Common.Tests;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Testcontainers.RabbitMq;

namespace Host.Tests;

public class HostTestFactory : IntegrationTestFactory
{
    private string[]? _moduleOverride;
    private RabbitMqContainer? _broker;
    private string? _keycloakBaseAddress;
    private (int Limit, int PeriodInMs)? _globalRateLimit;
    private (string RequestName, int Seconds)? _interModuleRequestTimeout;
    private readonly Dictionary<string, string?> _settings = [];

    public HostTestFactory WithModules(string modules)
    {
        _moduleOverride = modules.Split(',', StringSplitOptions.RemoveEmptyEntries);
        return this;
    }

    /// <summary>Puts one booted host on a real broker instead of the in-memory transport, so that two hosts can meet.</summary>
    public HostTestFactory WithBroker(RabbitMqContainer broker)
    {
        _broker = broker;
        return this;
    }

    /// <summary>Tightens the global fixed-window limiter for one booted host. AddRateLimiter's configure lambda
    /// runs when RateLimiterOptions is first resolved (runtime), so the values go through the in-memory
    /// collection, added after IntegrationTestFactory's own generous defaults so they win.</summary>
    public HostTestFactory WithGlobalRateLimit(int limit, int periodInMs)
    {
        _globalRateLimit = (limit, periodInMs);
        return this;
    }

    /// <summary>Sets InterModuleRequestOptions.Timeouts[requestName] for one booted host. The bus (and every
    /// InterModuleRequestHandlerDefinition) is configured when the host starts, reading runtime IOptions, so the
    /// in-memory collection reaches it.</summary>
    public HostTestFactory WithInterModuleRequestTimeout(string requestName, int seconds)
    {
        _interModuleRequestTimeout = (requestName, seconds);
        return this;
    }

    /// <summary>Configures one booted host. The values are visible while services are registered and win over the
    /// defaults of IntegrationTestFactory.</summary>
    public HostTestFactory WithSettings(IReadOnlyDictionary<string, string?> settings)
    {
        foreach (var (key, value) in settings)
        {
            _settings[key] = value;
        }

        return this;
    }

    protected override string[] GetActiveModules()
    {
        return _moduleOverride ?? ["*"];
    }

    public override async ValueTask InitializeAsync()
    {
        // The IAM module's readiness check needs a reachable realm; every host boot here may include IAM.
        var keycloak = await SharedKeycloak.GetAsync();
        _keycloakBaseAddress = keycloak.GetBaseAddress().TrimEnd('/');

        await base.InitializeAsync();
        await WaitUntilReadyAsync(TimeSpan.FromSeconds(60));
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        if (_broker is { } broker)
        {
            var credentials = new Uri(broker.GetConnectionString()).UserInfo.Split(':');
            builder.UseSetting("MassTransitOptions:UseInMemoryTransport", "false");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    { "RabbitMqOptions:Host", broker.Hostname },
                    { "RabbitMqOptions:Port", broker.GetMappedPublicPort(5672).ToString(CultureInfo.InvariantCulture) },
                    { "RabbitMqOptions:Username", credentials[0] },
                    { "RabbitMqOptions:Password", credentials[1] }
                }));
        }

        if (_globalRateLimit is { } rateLimit)
        {
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    { "CustomRateLimitingOptions:Global:Limit", rateLimit.Limit.ToString(CultureInfo.InvariantCulture) },
                    { "CustomRateLimitingOptions:Global:PeriodInMs", rateLimit.PeriodInMs.ToString(CultureInfo.InvariantCulture) },
                    { "CustomRateLimitingOptions:Global:QueueLimit", "0" }
                }));
        }

        if (_interModuleRequestTimeout is { } timeout)
        {
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    { $"InterModuleRequestOptions:Timeouts:{timeout.RequestName}", timeout.Seconds.ToString(CultureInfo.InvariantCulture) }
                }));
        }

        foreach (var (key, value) in _settings)
        {
            // What is read while services are registered sees only UseSetting.
            builder.UseSetting(key, value);
        }

        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(_settings));

        if (_keycloakBaseAddress is not null)
        {
            builder.UseSetting("KeycloakOptions:BaseUrl", _keycloakBaseAddress);
        }
    }

    private async Task WaitUntilReadyAsync(TimeSpan timeout)
    {
        var client = CreateClient();
        using var cts = new CancellationTokenSource(timeout);
        while (!cts.IsCancellationRequested)
        {
            try
            {
                var response = await client.GetAsync(new Uri("/health/ready", UriKind.Relative), cts.Token);
                if (response.IsSuccessStatusCode)
                {
                    return;
                }
            }
            catch (Exception ex) when (!cts.IsCancellationRequested)
            {
                _ = ex;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(500), cts.Token)
                .ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }
}
