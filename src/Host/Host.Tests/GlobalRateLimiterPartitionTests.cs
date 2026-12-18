using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;

namespace Host.Tests;

// Boots its own host (tight global limit), so it lives in the "Host" collection like DynamicModuleTests:
// a second factory booting in parallel with the shared one corrupts global Serilog/OTel state.
[Collection("Host")]
public class GlobalRateLimiterPartitionTests
{
    [Fact]
    public async Task GlobalLimiter_PartitionsByAuthenticatedUser_NotBySharedIp()
    {
        await using var factory = new HostTestFactory().WithModules("IAM").WithGlobalRateLimit(limit: 2, periodInMs: 60_000);
        await factory.InitializeAsync();

        var userA = ClientFor(factory, Guid.NewGuid());
        var userB = ClientFor(factory, Guid.NewGuid());
        var probe = new Uri("/health/live", UriKind.Relative);

        // Both clients share the test server's single "IP": only a per-user partition keeps B unaffected by A.
        Assert.Equal(HttpStatusCode.OK, (await userA.GetAsync(probe)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await userA.GetAsync(probe)).StatusCode);
        using var rejected = await userA.GetAsync(probe);
        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);

        // Machine-readable wait for clients (a server-rendered frontend retries a GET after exactly this), not only
        // the localized ProblemDetails text. The in-process FixedWindowRateLimiter reports the remaining window.
        var retryAfter = rejected.Headers.RetryAfter?.Delta;
        Assert.NotNull(retryAfter);
        Assert.InRange(retryAfter.Value, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(60));

        Assert.Equal(HttpStatusCode.OK, (await userB.GetAsync(probe)).StatusCode);
    }

    [Fact]
    public async Task GlobalLimiter_CountsAnonymousRequestsPerIpAddress()
    {
        await using var factory = await StartAsync(limit: 2);

        Assert.Equal(StatusCodes.Status200OK, await AnonymousAsync(factory, "203.0.113.1", "/health/live"));
        Assert.Equal(StatusCodes.Status200OK, await AnonymousAsync(factory, "203.0.113.1", "/health/live"));
        Assert.Equal(StatusCodes.Status429TooManyRequests, await AnonymousAsync(factory, "203.0.113.1", "/health/live"));

        Assert.Equal(StatusCodes.Status200OK, await AnonymousAsync(factory, "203.0.113.2", "/health/live"));
    }

    [Fact]
    public async Task GlobalLimiter_NeverRefusesACallerThatRequestsOnlyExemptPaths()
    {
        await using var factory = await StartAsync(limit: 2);

        for (var i = 0; i < 4; i++)
        {
            Assert.NotEqual(StatusCodes.Status429TooManyRequests,
                await AnonymousAsync(factory, "203.0.113.1", "/hubs/anything"));
        }
    }

    [Fact(Skip = "BUG: RateLimitingMiddleware gives the exempt and the counted requests of a caller the same partition key, "
                 + "and a key keeps the limiter its first request built. A caller counted first is refused on exempt paths too.")]
    public async Task GlobalLimiter_CallerOverItsLimit_IsStillServedOnAnExemptPath()
    {
        await using var factory = await StartAsync(limit: 2);
        await AnonymousAsync(factory, "203.0.113.1", "/health/live");
        await AnonymousAsync(factory, "203.0.113.1", "/health/live");
        Assert.Equal(StatusCodes.Status429TooManyRequests, await AnonymousAsync(factory, "203.0.113.1", "/health/live"));

        Assert.NotEqual(StatusCodes.Status429TooManyRequests,
            await AnonymousAsync(factory, "203.0.113.1", "/hubs/anything"));
    }

    [Fact(Skip = "BUG: RateLimitingMiddleware gives the exempt and the counted requests of a caller the same partition key, "
                 + "and a key keeps the limiter its first request built. A caller exempt first is never limited again.")]
    public async Task GlobalLimiter_CallerThatRequestedAnExemptPathFirst_IsStillLimitedElsewhere()
    {
        await using var factory = await StartAsync(limit: 2);
        await AnonymousAsync(factory, "203.0.113.1", "/hubs/anything");

        Assert.Equal(StatusCodes.Status200OK, await AnonymousAsync(factory, "203.0.113.1", "/health/live"));
        Assert.Equal(StatusCodes.Status200OK, await AnonymousAsync(factory, "203.0.113.1", "/health/live"));
        Assert.Equal(StatusCodes.Status429TooManyRequests, await AnonymousAsync(factory, "203.0.113.1", "/health/live"));
    }

    [Fact]
    public async Task GlobalLimiter_CountsTheWarehouseWebhookPath()
    {
        await using var factory = await StartAsync(limit: 2);
        var webhook = $"/v1/stock-reservations/webhooks/warehouse/{Guid.NewGuid()}";

        Assert.NotEqual(StatusCodes.Status429TooManyRequests,
            await AnonymousAsync(factory, "203.0.113.1", webhook, HttpMethods.Post));
        Assert.NotEqual(StatusCodes.Status429TooManyRequests,
            await AnonymousAsync(factory, "203.0.113.1", webhook, HttpMethods.Post));
        Assert.Equal(StatusCodes.Status429TooManyRequests,
            await AnonymousAsync(factory, "203.0.113.1", webhook, HttpMethods.Post));
    }

    private static async Task<HostTestFactory> StartAsync(int limit)
    {
        var factory = new HostTestFactory().WithGlobalRateLimit(limit, periodInMs: 60_000);
        await factory.InitializeAsync();
        return factory;
    }

    // The test server gives a request no address of its own, so each one names the address it comes from.
    private static async Task<int> AnonymousAsync(HostTestFactory factory, string ipAddress, string path, string method = "GET")
    {
        var context = await factory.Server.SendAsync(http =>
        {
            http.Request.Method = method;
            http.Request.Path = path;
            http.Connection.RemoteIpAddress = IPAddress.Parse(ipAddress);
        });

        return context.Response.StatusCode;
    }

    private static HttpClient ClientFor(HostTestFactory factory, Guid userId)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "test");
        client.DefaultRequestHeaders.Add("X-Test-User-Id", userId.ToString());
        return client;
    }
}
