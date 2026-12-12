using System.Net;
using System.Net.Http.Json;
using Common.Application.Auth;
using Common.Tests;
using IAM.Application.Persistence;
using IAM.Domain.ApiKeys;
using IAM.Infrastructure.Auth.ApiKey;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace IAM.Tests.Endpoints.ApiKeys;

[Collection("IntegrationTestCollection")]
public class ApiKeyTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private const string KeyHeader = "X-Api-Key";

    private static readonly Uri ApiKeys = new("/v1/api-keys", UriKind.Relative);

    private sealed record CreatedKey(Guid Id, string Key);

    private sealed record ListedKey(
        Guid Id, string Name, string Hint, List<string> Scopes, DateTimeOffset? RevokedAt, string? CreatedByName);

    private sealed record Page(List<ListedKey> Data, int TotalCount);

    private sealed record Grantable(List<string> Scopes);

    [Fact]
    public async Task Create_ReturnsTheRawKeyOnce_AndListNeverShowsIt()
    {
        var admin = await AdminClientAsync();

        var created = await CreateKeyAsync(admin, KeycloakScopes.Users.View);
        var listBody = await admin.GetStringAsync(new Uri("/v1/api-keys?pageNumber=1&pageSize=10", UriKind.Relative));
        var page = await admin.GetFromJsonAsync<Page>(new Uri("/v1/api-keys?pageNumber=1&pageSize=10", UriKind.Relative));

        Assert.StartsWith("ak_", created.Key, StringComparison.Ordinal);
        Assert.DoesNotContain(created.Key, listBody, StringComparison.Ordinal);
        var listed = Assert.Single(page!.Data, k => k.Id == created.Id);
        Assert.StartsWith(listed.Hint, created.Key, StringComparison.Ordinal);
        Assert.Equal([KeycloakScopes.Users.View], listed.Scopes);
        Assert.False(string.IsNullOrWhiteSpace(listed.CreatedByName));
    }

    [Fact]
    public async Task Key_PassesItsOwnScope_AndNothingElse()
    {
        var admin = await AdminClientAsync();
        var created = await CreateKeyAsync(admin, KeycloakScopes.Users.View);
        var me = (await IamTestClient.LoginByPhoneAsync(Factory, SeedUsers.AdminPhone)).Subject;
        var client = KeyClient(created.Key);

        using var granted = await client.GetAsync(new Uri($"/users/{me}", UriKind.Relative));
        using var otherScope = await client.GetAsync(new Uri("/users/search?pageNumber=1&pageSize=10", UriKind.Relative));
        using var keyManagement = await client.GetAsync(new Uri("/v1/api-keys?pageNumber=1&pageSize=10", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, granted.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, otherScope.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, keyManagement.StatusCode);
    }

    [Fact]
    public async Task Key_IsDecidedAlone_WhenABearerTokenComesWithIt()
    {
        var admin = await AdminClientAsync();
        var created = await CreateKeyAsync(admin, KeycloakScopes.Users.View);
        // The administrator's own token would pass this route.
        admin.DefaultRequestHeaders.Add("X-Api-Key", created.Key);

        using var response = await admin.GetAsync(new Uri("/users/search?pageNumber=1&pageSize=10", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Revoke_StopsTheKeyAtOnce_AndRepeatingItChangesNothing()
    {
        var admin = await AdminClientAsync();
        var created = await CreateKeyAsync(admin, KeycloakScopes.Users.Search);
        var client = KeyClient(created.Key);
        var search = new Uri("/users/search?pageNumber=1&pageSize=10", UriKind.Relative);
        var revoke = new Uri($"/v1/api-keys/{created.Id}/revoke", UriKind.Relative);
        using var before = await client.GetAsync(search);

        using var first = await admin.PostAsync(revoke, content: null);
        using var after = await client.GetAsync(search);
        using var second = await admin.PostAsync(revoke, content: null);

        Assert.Equal(HttpStatusCode.OK, before.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, after.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, second.StatusCode);
    }

    [Fact]
    public async Task UnknownOrExpiredKey_Returns401()
    {
        var expired = ApiKeySecret.Generate();
        var db = Scope.ServiceProvider.GetRequiredService<IIamDbContext>();
        db.ApiKeys.Add(ApiKey.Create(
            "expired", expired.Hash, expired.Hint, [KeycloakScopes.Users.Search], DateTimeOffset.UtcNow.AddMinutes(-1)));
        await db.SaveChangesAsync();
        var search = new Uri("/users/search?pageNumber=1&pageSize=10", UriKind.Relative);

        using var expiredResponse = await KeyClient(expired.Value).GetAsync(search);
        using var unknownResponse = await KeyClient(ApiKeySecret.Generate().Value).GetAsync(search);
        using var malformedResponse = await KeyClient("not-a-key").GetAsync(search);

        Assert.Equal(HttpStatusCode.Unauthorized, expiredResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unknownResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, malformedResponse.StatusCode);
    }

    [Theory]
    // Held by the caller but not declared grantable.
    [InlineData(KeycloakScopes.Stores.ViewAll)]
    // Declared grantable but not held by the caller.
    [InlineData(IntegrationTestWebAppFactory.UnheldGrantableScope)]
    [InlineData(KeycloakScopes.ApiKeys.Create)]
    public async Task Create_WithAScopeThatCannotBeGranted_Returns403(string scope)
    {
        var admin = await AdminClientAsync();

        using var response = await admin.PostAsJsonAsync(ApiKeys, new { name = "refused", scopes = new[] { scope } });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GrantableScopes_AreTheDeclaredOnesTheCallerHolds()
    {
        var admin = await AdminClientAsync();

        var grantable = await admin.GetFromJsonAsync<Grantable>(new Uri("/v1/api-keys/grantable-scopes", UriKind.Relative));

        Assert.Equal([KeycloakScopes.Users.Search, KeycloakScopes.Users.View], grantable!.Scopes);
    }

    [Theory]
    [InlineData(KeycloakScopes.ApiKeys.Create)]
    [InlineData(KeycloakScopes.Stores.ViewOwn)]
    public void AddApiKeyGrantableScopes_RefusesScopesNoKeyMayHold(string scope)
    {
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddApiKeyGrantableScopes(scope));
    }

    private async Task<HttpClient> AdminClientAsync()
    {
        return IamTestClient.Authorized(Factory, await IamTestClient.LoginByPhoneAsync(Factory, SeedUsers.AdminPhone));
    }

    private HttpClient KeyClient(string key)
    {
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Add(KeyHeader, key);
        return client;
    }

    private static async Task<CreatedKey> CreateKeyAsync(HttpClient admin, params string[] scopes)
    {
        using var response = await admin.PostAsJsonAsync(ApiKeys, new { name = "test-agent", scopes });
        Assert.True(response.IsSuccessStatusCode,
            $"Status: {response.StatusCode}. Body: {await response.Content.ReadAsStringAsync()}");

        return (await response.Content.ReadFromJsonAsync<CreatedKey>())!;
    }
}
