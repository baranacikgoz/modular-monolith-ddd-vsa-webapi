using System.Net;
using Common.Tests.OpenApi;
using Microsoft.Extensions.DependencyInjection;

namespace Host.Tests;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>Pins that the response check of the integration tests reaches the operations of the API document.</summary>
[Collection("Host")]
public class OpenApiConformanceTests(HostTestFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    // The host of this test runs the real authentication, so a call without a token is answered with the 401 the
    // document describes for every operation. It reaches the check through the same route template as any answer.
    [Fact]
    public async Task Response_OfAnOperationTheDocumentDescribes_IsComparedWithTheDocument()
    {
        var log = factory.Services.GetRequiredService<OpenApiConformanceLog>();
        log.Drain();

        using var response = await _client.GetAsync(new Uri("/v1/api-keys/scopes", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("GET /v1/api-keys/scopes", log.CheckedOperations);
        Assert.Empty(log.Drain());
    }
}
