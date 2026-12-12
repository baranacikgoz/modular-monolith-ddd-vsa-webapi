using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Common.Application.Auth;
using Common.Application.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace Host.Tests;

/// <summary>Real token validation and permission decisions: the default host replaces both with a test handler.</summary>
public sealed class ApiKeyHostTestFactory : HostTestFactory
{
    protected override bool UseTestAuthentication => false;
}

// A key that acts for a user is that user to every ownership query, while its permissions stay its own.
public class ApiKeyUserModeTests(ApiKeyHostTestFactory factory) : IClassFixture<ApiKeyHostTestFactory>
{
    private static readonly Uri MyStore = new("/v1/stores/my", UriKind.Relative);
    private static readonly Uri EveryStore = new("/v1/stores/administration?pageNumber=1&pageSize=10", UriKind.Relative);

    [Fact]
    public async Task UserKey_ReadsWhatItsUserOwns_AndAPlatformKeyOwnsNothing()
    {
        var admin = ClientWith(await AdminTokenAsync());
        // Staff: the seeder already gives stores to the first basic users.
        var ownerId = await UserIdAsync(admin, "staff@modular-monolith.local");
        using var created = await admin.PostAsJsonAsync(new Uri("/v1/stores", UriKind.Relative), new
        {
            ownerId, name = "Key Owner Store", description = "Store of the user a key acts for", address = "Antalya, Konyaalti"
        });
        Assert.True(created.IsSuccessStatusCode, await created.Content.ReadAsStringAsync());
        var userKey = await CreateKeyAsync(admin, KeycloakScopes.Stores.ViewOwn, ownerId);
        var platformKey = await CreateKeyAsync(admin, KeycloakScopes.Stores.ViewAll, actsForUserId: null);

        using var mine = await ClientWith(userKey).GetAsync(MyStore);
        using var everyStore = await ClientWith(userKey).GetAsync(EveryStore);
        using var platformMine = await ClientWith(platformKey).GetAsync(MyStore);
        using var platformList = await ClientWith(platformKey).GetAsync(EveryStore);

        Assert.Equal(HttpStatusCode.OK, mine.StatusCode);
        Assert.Contains("Key Owner Store", await mine.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, everyStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, platformMine.StatusCode);
        Assert.Equal(HttpStatusCode.OK, platformList.StatusCode);
    }

    private HttpClient ClientWith(string bearer)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
        return client;
    }

    private async Task<string> AdminTokenAsync()
    {
        var keycloak = factory.Services.GetRequiredService<IOptions<KeycloakOptions>>().Value;
        using var http = new HttpClient();
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = keycloak.ResourceClientId,
            ["client_secret"] = keycloak.ResourceClientSecret,
            ["username"] = "admin@modular-monolith.local",
            ["password"] = "SystemAdmin-Dev-Password-1"
        });
        using var response = await http.PostAsync(new Uri($"{keycloak.Authority}/protocol/openid-connect/token"), form);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return body.RootElement.GetProperty("access_token").GetString()!;
    }

    private static async Task<string> UserIdAsync(HttpClient admin, string username)
    {
        var body = await admin.GetStringAsync(
            new Uri($"/users/search?pageNumber=1&pageSize=10&searchTerm={username}", UriKind.Relative));
        using var page = JsonDocument.Parse(body);
        return page.RootElement.GetProperty("data")[0].GetProperty("id").GetString()!;
    }

    private static async Task<string> CreateKeyAsync(HttpClient admin, string scope, string? actsForUserId)
    {
        using var response = await admin.PostAsJsonAsync(new Uri("/v1/api-keys", UriKind.Relative),
            new { name = "host test key", scopes = new[] { scope }, actsForUserId });
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return body.RootElement.GetProperty("key").GetString()!;
    }
}
