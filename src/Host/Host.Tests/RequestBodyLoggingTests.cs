using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace Host.Tests;

// Guards the riskiest behavior of the body-logging refactor: RequestResponseBodyLoggingMiddleware
// swaps Response.Body for a BoundedCaptureStream tee. The tee must pass every byte through to
// the real response while copying only the first N into a bounded log buffer. If the tee ever
// truncated the live stream, clients would receive corrupted/short responses.
//
// Own factory + "Host" collection (not ICollectionFixture): same pattern as DynamicModuleTests:
// each test boots an isolated host with body logging forced on, and the collection serializes
// boots so parallel factory startup can't corrupt global Serilog/OTel state.
[Collection("Host")]
public class RequestBodyLoggingTests
{
    private const int CaptureLimitBytes = 8;
    private const string CaptureLimitBytesText = "8";

    private sealed class RecordingDiagnosticContext : IDiagnosticContext
    {
        public ConcurrentDictionary<string, object?> Props { get; } = new(StringComparer.Ordinal);

        public void Set(string propertyName, object? value, bool destructureObjects = false)
        {
            Props[propertyName] = value;
        }

        public void SetException(Exception exception)
        {
        }
    }

    private sealed class BodyLoggingHostFactory : HostTestFactory
    {
        // What the body logging middleware attaches to the request log event.
        public RecordingDiagnosticContext Recorded { get; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["RequestLoggingOptions:LogRequestBody"] = "true",
                    ["RequestLoggingOptions:LogResponseBody"] = "true",
                    ["RequestLoggingOptions:RequestBodyLogLimitBytes"] = CaptureLimitBytesText,
                    ["RequestLoggingOptions:ResponseBodyLogLimitBytes"] = CaptureLimitBytesText,
                }));
            builder.ConfigureTestServices(services => services.AddSingleton<IDiagnosticContext>(Recorded));
        }
    }

    [Fact]
    public async Task ResponseCapture_WithBodyLargerThanLogLimit_StreamsFullResponseToClient()
    {
        await using var factory = new BodyLoggingHostFactory();
        await factory.InitializeAsync();
        var client = factory.CreateClient();

        var response = await client.GetAsync(new Uri("/health/ready", UriKind.Relative));

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();

        // The health JSON is far larger than the 8-byte capture limit. If the tee truncated the
        // live stream we'd get a short, unparseable body. Full valid JSON proves pass-through.
        Assert.True(content.Length > CaptureLimitBytes);
        using var doc = JsonDocument.Parse(content);
        Assert.Equal("Healthy", doc.RootElement.GetProperty("status").GetString());
    }

    // Proves routing runs before the middleware: an unmatched request would keep its response body.
    [Fact]
    public async Task RedactingEndpoint_WithholdsBothBodies()
    {
        await using var factory = new BodyLoggingHostFactory();
        await factory.InitializeAsync();
        var client = factory.CreateClient();

        // Refused by validation (400), which still writes a JSON body.
        var response = await client.PostAsJsonAsync(
            new Uri("/tokens", UriKind.Relative),
            new { phoneNumber = "", otp = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("[REDACTED]", factory.Recorded.Props["RequestBody"]);
        Assert.Equal("[REDACTED]", factory.Recorded.Props["ResponseBody"]);
    }
}
