using System.Net.Http.Headers;

namespace Host.Tests;

// Boots its own host, so it lives in the "Host" collection like DynamicModuleTests.
[Collection("Host")]
public class LogEnrichmentTests
{
    private const string CallersTraceId = "0af7651916cd43dd8448eb211c80319c";
    private const string CallersSpanId = "b7ad6b7169203331";

    [Fact]
    public async Task LogEntry_WrittenWhileASignedInUsersRequestRuns_CarriesTheUserAndTheRequestsTraceAndSpanIds()
    {
        var userId = Guid.NewGuid().ToString();
        await using var factory = await StartAsync();

        await ReadUnknownStoreAsync(factory, userId);

        var entry = Assert.Single(factory.Entries, e =>
            e.MessageTemplate.Text.StartsWith("Executing endpoint", StringComparison.Ordinal)
            && LogCapturingHostFactory.Property(e, "User") == userId);
        Assert.Equal(CallersTraceId, LogCapturingHostFactory.Property(entry, "TraceId"));
        var spanId = LogCapturingHostFactory.Property(entry, "SpanId");
        Assert.Matches("^[0-9a-f]{16}$", spanId);
        Assert.NotEqual(CallersSpanId, spanId);
    }

    [Fact(Skip = "BUG: the user is pushed by a middleware that runs inside the request log and the exception handler, "
                 + "so the request log entry and the entry of an unhandled exception are written without it.")]
    public async Task RequestLogEntry_OfASignedInUsersRequest_CarriesTheUser()
    {
        var userId = Guid.NewGuid().ToString();
        await using var factory = await StartAsync();

        await ReadUnknownStoreAsync(factory, userId);

        var completion = Assert.Single(factory.Entries, e =>
            LogCapturingHostFactory.Property(e, "RequestPath")?.StartsWith("/v1/stores/", StringComparison.Ordinal) == true
            && e.Properties.ContainsKey("StatusCode"));
        Assert.Equal(userId, LogCapturingHostFactory.Property(completion, "User"));
    }

    private static async Task<LogCapturingHostFactory> StartAsync()
    {
        var factory = new LogCapturingHostFactory();
        // A log entry that every request writes while its endpoint runs.
        factory.WithModules("Products").WithSettings(new Dictionary<string, string?>
        {
            ["ObservabilityOptions:MinimumLevelOverrides:Microsoft.AspNetCore.Routing.EndpointMiddleware"] = "Information"
        });
        await factory.InitializeAsync();
        return factory;
    }

    private static async Task ReadUnknownStoreAsync(LogCapturingHostFactory factory, string userId)
    {
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri($"/v1/stores/{Guid.NewGuid()}", UriKind.Relative));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "test");
        request.Headers.Add("X-Test-User-Id", userId);
        request.Headers.Add("traceparent", $"00-{CallersTraceId}-{CallersSpanId}-01");

        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);
    }
}
