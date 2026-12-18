using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Host.Tests;

[Collection("Host")]
public class LocalizationTests(HostTestFactory factory)
{
    [Theory]
    [InlineData(null)]
    [InlineData("de-DE")]
    public async Task Response_ToARequestThatAsksForNoSupportedLanguage_IsInTurkish(string? acceptLanguage)
    {
        var (language, title) = await ReadUnknownStoreAsync(acceptLanguage);

        Assert.Equal("tr", language);
        Assert.EndsWith("bulunamadı.", title, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("en", "en", "not found.")]
    [InlineData("en-US", "en", "not found.")]
    [InlineData("tr", "tr", "bulunamadı.")]
    public async Task Response_ToARequestWithASupportedAcceptLanguage_IsInThatLanguage(
        string acceptLanguage, string expectedLanguage, string expectedEnding)
    {
        var (language, title) = await ReadUnknownStoreAsync(acceptLanguage);

        Assert.Equal(expectedLanguage, language);
        Assert.EndsWith(expectedEnding, title, StringComparison.Ordinal);
    }

    private async Task<(string Language, string Title)> ReadUnknownStoreAsync(string? acceptLanguage)
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "test");
        client.DefaultRequestHeaders.Add("X-Test-User-Id", Guid.NewGuid().ToString());
        if (acceptLanguage is not null)
        {
            client.DefaultRequestHeaders.AcceptLanguage.ParseAdd(acceptLanguage);
        }

        using var response = await client.GetAsync(new Uri($"/v1/stores/{Guid.NewGuid()}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return (Assert.Single(response.Content.Headers.ContentLanguage), body.RootElement.GetProperty("title").GetString()!);
    }
}
