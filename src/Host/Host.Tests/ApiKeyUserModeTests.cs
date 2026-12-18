using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Common.Application.Auth;
using Common.Application.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Xunit;

namespace Host.Tests;

/// <summary>Real token validation and permission decisions: the default host replaces both with a test handler.</summary>
public sealed class ApiKeyHostTestFactory : HostTestFactory
{
    protected override bool UseTestAuthentication => false;
}

// A key that acts for a user is that user to every ownership query, while its permissions and its global rate limit
// bucket stay its own. In the "Host" collection: a host booting in parallel with the shared one corrupts global
// Serilog/OTel state.
[Collection("Host")]
public class ApiKeyUserModeTests(ApiKeyHostTestFactory factory) : IClassFixture<ApiKeyHostTestFactory>
{
    private const string Admin = "admin@modular-monolith.local";
    private const string AdminPassword = "SystemAdmin-Dev-Password-1";
    private const string Staff = "staff@modular-monolith.local";
    private const string StaffPassword = "Staff-Dev-Password-1";

    private static readonly Uri MyStore = new("/v1/stores/my", UriKind.Relative);
    private static readonly Uri EveryStore = new("/v1/stores/administration?pageNumber=1&pageSize=10", UriKind.Relative);

    [Fact]
    public async Task UserKey_ReadsWhatItsUserOwns_AndAPlatformKeyOwnsNothing()
    {
        var admin = ClientWith(factory, await TokenAsync(factory, Admin, AdminPassword));
        // Staff: the seeder already gives stores to the first basic users.
        var ownerId = new JsonWebToken(await TokenAsync(factory, Staff, StaffPassword)).Subject;
        using var created = await admin.PostAsJsonAsync(new Uri("/v1/stores", UriKind.Relative), new
        {
            ownerId, name = "Key Owner Store", description = "Store of the user a key acts for", address = "Antalya, Konyaalti"
        });
        Assert.True(created.IsSuccessStatusCode, await created.Content.ReadAsStringAsync());
        var userKey = await CreateKeyAsync(admin, KeycloakScopes.Stores.ViewOwn, ownerId);
        var platformKey = await CreateKeyAsync(admin, KeycloakScopes.Stores.ViewAll, actsForUserId: null);

        using var mine = await ClientWith(factory, userKey).GetAsync(MyStore);
        using var everyStore = await ClientWith(factory, userKey).GetAsync(EveryStore);
        using var platformMine = await ClientWith(factory, platformKey).GetAsync(MyStore);
        using var platformList = await ClientWith(factory, platformKey).GetAsync(EveryStore);

        Assert.Equal(HttpStatusCode.OK, mine.StatusCode);
        Assert.Contains("Key Owner Store", await mine.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Forbidden, everyStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, platformMine.StatusCode);
        Assert.Equal(HttpStatusCode.OK, platformList.StatusCode);
    }

    [Fact]
    public async Task GlobalLimiter_GivesAUserKeyItsOwnBucket()
    {
        await using var throttled = new ApiKeyHostTestFactory();
        throttled.WithModules("IAM").WithGlobalRateLimit(limit: 2, periodInMs: 60_000);
        await throttled.InitializeAsync();
        var owner = await TokenAsync(throttled, Staff, StaffPassword);
        var admin = ClientWith(throttled, await TokenAsync(throttled, Admin, AdminPassword));
        var key = ClientWith(throttled,
            await CreateKeyAsync(admin, KeycloakScopes.Stores.ViewOwn, new JsonWebToken(owner).Subject));
        var probe = new Uri("/health/live", UriKind.Relative);

        using var first = await key.GetAsync(probe);
        using var second = await key.GetAsync(probe);
        using var third = await key.GetAsync(probe);
        using var ownersOwn = await ClientWith(throttled, owner).GetAsync(probe);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ownersOwn.StatusCode);
    }

    [Fact]
    public async Task ModulesPerUserLimit_IsSharedByTheUserAndTheKeysThatActForThem()
    {
        await using var throttled = new ApiKeyHostTestFactory();
        // One store creation per user in the window.
        throttled.WithSettings(new Dictionary<string, string?>
        {
            ["CustomRateLimitingOptions:CreateStore:Limit"] = "1",
            ["CustomRateLimitingOptions:CreateStore:QueueLimit"] = "0"
        });
        await throttled.InitializeAsync();
        var owner = await TokenAsync(throttled, Staff, StaffPassword);
        var ownerId = new JsonWebToken(owner).Subject;
        var adminToken = await TokenAsync(throttled, Admin, AdminPassword);
        var admin = ClientWith(throttled, adminToken);
        var firstKey = await CreateKeyAsync(admin, KeycloakScopes.Stores.CreateOwn, ownerId);
        var secondKey = await CreateKeyAsync(admin, KeycloakScopes.Stores.CreateOwn, ownerId);
        var anotherUsersKey =
            await CreateKeyAsync(admin, KeycloakScopes.Stores.CreateOwn, new JsonWebToken(adminToken).Subject);
        var store = new { name = "Key Limit Store", description = "Store of a throttled user", address = "Antalya, Konyaalti" };

        using var byFirstKey = await ClientWith(throttled, firstKey).PostAsJsonAsync(MyStore, store);
        using var bySecondKey = await ClientWith(throttled, secondKey).PostAsJsonAsync(MyStore, store);
        using var byTheUser = await ClientWith(throttled, owner).PostAsJsonAsync(MyStore, store);
        using var byAnotherUsersKey = await ClientWith(throttled, anotherUsersKey).PostAsJsonAsync(MyStore, store);

        Assert.NotEqual(HttpStatusCode.TooManyRequests, byFirstKey.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, bySecondKey.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, byTheUser.StatusCode);
        Assert.NotEqual(HttpStatusCode.TooManyRequests, byAnotherUsersKey.StatusCode);
    }

    private static HttpClient ClientWith(HostTestFactory host, string bearer)
    {
        var client = host.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
        return client;
    }

    private static async Task<string> TokenAsync(ApiKeyHostTestFactory host, string username, string password)
    {
        var keycloak = host.Services.GetRequiredService<IOptions<KeycloakOptions>>().Value;
        using var http = new HttpClient();
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = keycloak.ResourceClientId,
            ["client_secret"] = keycloak.ResourceClientSecret,
            ["username"] = username,
            ["password"] = password
        });
        using var response = await http.PostAsync(new Uri($"{keycloak.Authority}/protocol/openid-connect/token"), form);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return body.RootElement.GetProperty("access_token").GetString()!;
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
