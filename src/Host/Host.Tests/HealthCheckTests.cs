using System.Net;
using System.Text.Json;
using Common.Tests;
using Testcontainers.RabbitMq;

namespace Host.Tests;

[Collection("Host")]
public class HealthCheckTests(HostTestFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    [InlineData("/health/startup")]
    [InlineData("/health/dependencies")]
    public async Task HealthCheck_Endpoint_ReturnsHealthy(string endpoint)
    {
        var response = await _client.GetAsync(new Uri(endpoint, UriKind.Relative));

        var content = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, $"{endpoint} returned {response.StatusCode}: {content}");

        using var doc = JsonDocument.Parse(content);
        var status = doc.RootElement.GetProperty("status").GetString();
        Assert.Equal("Healthy", status);
    }

    [Fact]
    public async Task HealthCheck_ReadyEndpoint_ReturnsPostgresqlEntry()
    {
        var response = await _client.GetAsync(new Uri("/health/ready", UriKind.Relative));

        var content = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK, $"/health/ready returned {response.StatusCode}: {content}");

        using var doc = JsonDocument.Parse(content);

        var entries = doc.RootElement.GetProperty("entries");
        Assert.True(entries.TryGetProperty("postgresql", out var pgEntry));
        Assert.Equal("Healthy", pgEntry.GetProperty("status").GetString());
    }

    // Keycloak is a dependency, not a readiness gate: a blip must not pull every instance out of rotation.
    [Fact]
    public async Task HealthCheck_Keycloak_OnDependenciesNotOnReady()
    {
        using var ready = JsonDocument.Parse(await _client.GetStringAsync(new Uri("/health/ready", UriKind.Relative)));
        using var dependencies = JsonDocument.Parse(await _client.GetStringAsync(new Uri("/health/dependencies", UriKind.Relative)));

        Assert.False(ready.RootElement.GetProperty("entries").TryGetProperty("keycloak", out _));
        Assert.True(dependencies.RootElement.GetProperty("entries").TryGetProperty("keycloak", out var keycloak));
        Assert.Equal("Healthy", keycloak.GetProperty("status").GetString());
    }

    [Fact]
    public async Task HealthCheck_Keycloak_IsNotProbedByAHostWithoutIam()
    {
        await using var withoutIam = new HostTestFactory().WithModules("Products");
        await withoutIam.InitializeAsync();
        using var client = withoutIam.CreateClient();

        using var dependencies = JsonDocument.Parse(await client.GetStringAsync(new Uri("/health/dependencies", UriKind.Relative)));

        Assert.False(dependencies.RootElement.GetProperty("entries").TryGetProperty("keycloak", out _));
    }

    [Fact]
    public async Task HealthCheck_ReadyEndpoint_IsUnhealthyWhileRedisIsDown()
    {
        await using var redis = new RedisContainerFixture();
        await redis.InitializeAsync();
        await using var onRedis = new HostTestFactory().WithModules("Products").WithSettings(redis.CachingConfiguration());
        await onRedis.InitializeAsync();
        using var client = onRedis.CreateClient();

        await redis.StopAsync();

        await AssertReadinessIsLostToAsync(client, "redis");
    }

    [Fact]
    public async Task HealthCheck_ReadyEndpoint_IsUnhealthyWhileRabbitMqIsDown()
    {
        await using var broker = new RabbitMqBuilder("rabbitmq:3.13-management-alpine").Build();
        await broker.StartAsync(TestContext.Current.CancellationToken);
        await using var onBroker = new HostTestFactory().WithModules("Products").WithBroker(broker);
        await onBroker.InitializeAsync();
        using var client = onBroker.CreateClient();

        await broker.StopAsync(TestContext.Current.CancellationToken);

        await AssertReadinessIsLostToAsync(client, "masstransit-bus");
    }

    /// <summary>The probe turns to 503 once the host has noticed that the server is gone, and names the check.</summary>
    private static async Task AssertReadinessIsLostToAsync(HttpClient client, string check)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        var ready = new Uri("/health/ready", UriKind.Relative);
        var response = await client.GetAsync(ready, timeout.Token);
        while (response.StatusCode == HttpStatusCode.OK)
        {
            response.Dispose();
            await Task.Delay(TimeSpan.FromMilliseconds(200), timeout.Token);
            response = await client.GetAsync(ready, timeout.Token);
        }

        using (response)
        {
            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
            using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token));
            var entry = body.RootElement.GetProperty("entries").GetProperty(check);
            Assert.Equal("Unhealthy", entry.GetProperty("status").GetString());
        }
    }
}
