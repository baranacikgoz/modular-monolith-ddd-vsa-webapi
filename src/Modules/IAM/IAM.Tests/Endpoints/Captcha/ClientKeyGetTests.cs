using System.Text.Json;
using Common.Tests;
using Xunit;

namespace IAM.Tests.Endpoints.Captcha;

[Collection("IntegrationTestCollection")]
public class ClientKeyGetTests : BaseIntegrationTest
{
    public ClientKeyGetTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task GetClientKey_ReturnsOkAndKey()
    {
        // Arrange
        var client = Factory.CreateClient();

        // Act
        HttpResponseMessage response;
        using (Act())
        {
            response = await client.GetAsync(new Uri("/captcha/client-key", UriKind.Relative));
        }

        // Assert
        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync();
            Assert.Fail($"Status: {response.StatusCode}. Error: {err}");
        }

        response.EnsureSuccessStatusCode();

        var rawJson = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(rawJson);
        var root = doc.RootElement;

        Assert.True(root.TryGetProperty("clientKey", out var clientKey));
        Assert.False(string.IsNullOrWhiteSpace(clientKey.GetString()));
    }
}
