using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Common.Application.Auth;
using Common.Domain.StronglyTypedIds;
using Common.Tests;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using IAM.Tests.Keycloak;
using Xunit;

namespace IAM.Tests.Endpoints.ApiKeys;

[Collection("IntegrationTestCollection")]
public class ApiKeyTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly Uri ApiKeys = new("/v1/api-keys", UriKind.Relative);
    private static readonly Uri Search = new("/users/search?pageNumber=1&pageSize=10", UriKind.Relative);

    private sealed record Secret(string Id, string Key);

    private sealed record Listed(
        string Id, string Name, string Mode, Guid? ActsForUserId, List<string> Scopes, DateTimeOffset? ExpiresAt,
        DateTimeOffset? LastUsedAt, bool Revoked);

    private sealed record ListedPage(List<Listed> Data);

    private sealed record CatalogChoice(List<string> AnyOf);

    private sealed record CatalogEndpoint(string Method, string Route, List<CatalogChoice> AlsoNeeds);

    private sealed record CatalogScope(string Name, string Mode, string Description, List<CatalogEndpoint> Endpoints);

    [Fact]
    public async Task Create_ReturnsTheKeyOnce_AndNeitherListNorGetShowsIt()
    {
        var admin = await AdminClientAsync();

        Secret created;
        using (Act())
        {
            created = await CreateAsync(admin, [KeycloakScopes.Users.View]);
        }
        var list = await admin.GetStringAsync(new Uri("/v1/api-keys?pageNumber=1&pageSize=200", UriKind.Relative));
        var key = await admin.GetFromJsonAsync<Listed>(KeyUri(created.Id));

        var prefix = $"ak_{created.Id}_";
        Assert.StartsWith(prefix, created.Key, StringComparison.Ordinal);
        Assert.DoesNotContain(created.Key[prefix.Length..], list, StringComparison.Ordinal);
        Assert.Contains(created.Id, list, StringComparison.Ordinal);
        Assert.Equal("Platform", key!.Mode);
        Assert.Equal([KeycloakScopes.Users.View], key.Scopes);
        Assert.False(key.Revoked);
        Assert.Null(key.LastUsedAt);
    }

    [Fact]
    public async Task List_ShowsEveryKey_RevokedOnesIncluded()
    {
        var admin = await AdminClientAsync();
        var revoked = await CreateAsync(admin, [KeycloakScopes.Users.View]);
        var live = await CreateAsync(admin, [KeycloakScopes.Users.View]);
        using var revoke = await admin.DeleteAsync(KeyUri(revoked.Id));

        ListedPage? page;
        using (Act())
        {
            page = await admin.GetFromJsonAsync<ListedPage>(new Uri("/v1/api-keys?pageNumber=1&pageSize=200", UriKind.Relative));
        }

        Assert.False(page!.Data.Single(k => k.Id == live.Id).Revoked);
        Assert.True(page.Data.Single(k => k.Id == revoked.Id).Revoked);
    }

    [Fact]
    public async Task Key_PassesItsOwnScopes_AndNothingElse()
    {
        var admin = await AdminClientAsync();
        var adminId = (await IamTestClient.LoginByPhoneAsync(Factory, SeedUsers.AdminPhone)).Subject;
        var created = await CreateAsync(admin, [KeycloakScopes.Users.View]);
        var key = KeyClient(created.Key);

        HttpResponseMessage granted;
        using (Act())
        {
            granted = await key.GetAsync(new Uri($"/users/{adminId}", UriKind.Relative));
        }
        HttpResponseMessage otherScope;
        using (Act())
        {
            otherScope = await key.GetAsync(Search);
        }
        HttpResponseMessage ownSessions;
        using (Act())
        {
            ownSessions = await key.GetAsync(new Uri("/tokens/sessions", UriKind.Relative));
        }
        HttpResponseMessage keyList;
        using (Act())
        {
            keyList = await key.GetAsync(new Uri("/v1/api-keys?pageNumber=1&pageSize=10", UriKind.Relative));
        }
        HttpResponseMessage keyCreate;
        using (Act())
        {
            keyCreate = await key.PostAsJsonAsync(ApiKeys, new { name = "nested", scopes = new[] { KeycloakScopes.Users.View } });
        }
        var used = await admin.GetFromJsonAsync<Listed>(KeyUri(created.Id));

        Assert.Equal(HttpStatusCode.OK, granted.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, otherScope.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ownSessions.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, keyList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, keyCreate.StatusCode);
        Assert.NotNull(used!.LastUsedAt);
    }

    [Fact]
    public async Task Update_ChangesWhatTheKeyMayDoAtOnce()
    {
        var admin = await AdminClientAsync();
        var created = await CreateAsync(admin, [KeycloakScopes.Users.View]);
        var key = KeyClient(created.Key);
        var expiresAt = TestClock.HostNow(Factory.Services).AddDays(1);
        using var before = await key.GetAsync(Search);

        using var widen = await admin.PutAsJsonAsync(KeyUri(created.Id), new
        {
            name = "widened (tool)", scopes = new[] { KeycloakScopes.Users.View, KeycloakScopes.Users.Search }, expiresAt
        });
        using var widened = await key.GetAsync(Search);
        var withExpiry = await admin.GetFromJsonAsync<Listed>(KeyUri(created.Id));

        using var narrow = await admin.PutAsJsonAsync(KeyUri(created.Id), new
        {
            name = "narrowed", scopes = new[] { KeycloakScopes.Users.View }, expiresAt = (DateTimeOffset?)null
        });
        using var narrowed = await key.GetAsync(Search);
        var withoutExpiry = await admin.GetFromJsonAsync<Listed>(KeyUri(created.Id));

        Assert.Equal(HttpStatusCode.Forbidden, before.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, widen.StatusCode);
        Assert.Equal(HttpStatusCode.OK, widened.StatusCode);
        Assert.Equal("widened (tool)", withExpiry!.Name);
        Assert.Equal(expiresAt.ToUnixTimeSeconds(), withExpiry.ExpiresAt!.Value.ToUnixTimeSeconds());
        Assert.Equal(HttpStatusCode.NoContent, narrow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, narrowed.StatusCode);
        Assert.Equal([KeycloakScopes.Users.View], withoutExpiry!.Scopes);
        Assert.Null(withoutExpiry.ExpiresAt);
    }

    [Fact]
    public async Task Rotate_StopsTheOldKey_AndStartsTheNewOne()
    {
        var admin = await AdminClientAsync();
        var created = await CreateAsync(admin, [KeycloakScopes.Users.Search]);
        using var before = await KeyClient(created.Key).GetAsync(Search);

        HttpResponseMessage response;
        using (Act())
        {
            response = await admin.PostAsync(new Uri($"/v1/api-keys/{created.Id}/rotate", UriKind.Relative), content: null);
        }
        var rotated = await response.Content.ReadFromJsonAsync<Secret>();
        using var oldKey = await KeyClient(created.Key).GetAsync(Search);
        using var newKey = await KeyClient(rotated!.Key).GetAsync(Search);

        Assert.Equal(HttpStatusCode.OK, before.StatusCode);
        Assert.NotEqual(created.Key, rotated.Key);
        Assert.Equal(HttpStatusCode.Unauthorized, oldKey.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newKey.StatusCode);
    }

    [Fact]
    public async Task Revoke_StopsTheKeyAtOnce_KeepsItListed_AndRefusesChanges()
    {
        var admin = await AdminClientAsync();
        var created = await CreateAsync(admin, [KeycloakScopes.Users.Search]);
        var key = KeyClient(created.Key);
        using var before = await key.GetAsync(Search);

        HttpResponseMessage revoke;
        using (Act())
        {
            revoke = await admin.DeleteAsync(KeyUri(created.Id));
        }
        using var after = await key.GetAsync(Search);
        var listed = await admin.GetFromJsonAsync<Listed>(KeyUri(created.Id));
        HttpResponseMessage update;
        using (Act())
        {
            update = await admin.PutAsJsonAsync(KeyUri(created.Id),
                new { name = "again", scopes = new[] { KeycloakScopes.Users.Search } });
        }
        HttpResponseMessage rotate;
        using (Act())
        {
            rotate = await admin.PostAsync(new Uri($"/v1/api-keys/{created.Id}/rotate", UriKind.Relative), content: null);
        }
        using var repeated = await admin.DeleteAsync(KeyUri(created.Id));

        Assert.Equal(HttpStatusCode.OK, before.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, revoke.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, after.StatusCode);
        Assert.True(listed!.Revoked);
        Assert.Equal(HttpStatusCode.Conflict, update.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, rotate.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, repeated.StatusCode);
    }

    [Theory]
    [InlineData("ak_0000000000000000_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
    [InlineData("ak_not-a-key")]
    public async Task UnknownKey_Returns401(string unknown)
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await KeyClient(unknown).GetAsync(Search);
        }

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UserKey_IsRefusedOnceItsUserIsDisabled()
    {
        var admin = await AdminClientAsync();
        var phone = await IamTestClient.RegisterFreshUserAsync(Factory);
        var userId = (await IamTestClient.LoginByPhoneAsync(Factory, phone)).Subject;
        var usedBefore = await CreateAsync(admin, [KeycloakScopes.Stores.ViewOwn], userId);
        var usedAfter = await CreateAsync(admin, [KeycloakScopes.Stores.ViewOwn], userId);
        using var whileEnabled = await KeyClient(usedBefore.Key).GetAsync(Search);
        var listed = await admin.GetFromJsonAsync<Listed>(KeyUri(usedBefore.Id));

        using var realm = await KeycloakRealmAdmin.ConnectAsync("modular-monolith");
        await realm.SetEnabledAsync(new ApplicationUserId(Guid.Parse(userId)), enabled: false);
        HttpResponseMessage whileDisabled;
        using (Act())
        {
            whileDisabled = await KeyClient(usedAfter.Key).GetAsync(Search);
        }
        HttpResponseMessage another;
        using (Act())
        {
            another = await PostKeyAsync(admin, [KeycloakScopes.Stores.ViewOwn], userId);
        }

        // Authenticated but without the scope while the user is enabled, not authenticated at all afterwards.
        Assert.Equal(HttpStatusCode.Forbidden, whileEnabled.StatusCode);
        Assert.Equal("User", listed!.Mode);
        Assert.Equal(Guid.Parse(userId), listed.ActsForUserId);
        Assert.Equal(HttpStatusCode.Unauthorized, whileDisabled.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, another.StatusCode);
    }

    /// <summary>The key is good and the fault is ours, so the caller is not told to replace it.</summary>
    [Fact]
    public async Task UserKey_KeycloakRefusesTheCheckOfItsUser_Returns500AndNot401()
    {
        var key = await CreateUserKeyAsync();

        HttpResponseMessage response;
        using (SilentKeycloak.Refusing(Factory, nameof(IKeycloakAdminClient)))
        using (Act())
        {
            response = await KeyClient(key.Key).GetAsync(Search);
        }

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("InternalServerError", problem.GetProperty("errorKey").GetString());
        Assert.Contains(problem.GetProperty("traceId").GetString()!, problem.GetProperty("title").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task UserKey_KeycloakRefusesTheCheckOfItsUser_LeavesAnAnonymousEndpointOpen()
    {
        var key = await CreateUserKeyAsync();

        HttpResponseMessage response;
        using (SilentKeycloak.Refusing(Factory, nameof(IKeycloakAdminClient)))
        using (Act())
        {
            response = await KeyClient(key.Key).GetAsync(new Uri("/captcha/client-key", UriKind.Relative));
        }

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData(KeycloakScopes.Stores.ViewOwn, false)]
    [InlineData(KeycloakScopes.Users.View, true)]
    [InlineData(KeycloakScopes.Users.ViewOwn, true)]
    [InlineData(KeycloakScopes.ApiKeys.Manage, false)]
    [InlineData(KeycloakScopes.Hangfire.Manage, false)]
    [InlineData("nothing:at-all", false)]
    public async Task Create_WithAScopeTheModeMayNotHold_IsRefused(string scope, bool actsForUser)
    {
        var admin = await AdminClientAsync();
        var userId = actsForUser ? (await IamTestClient.LoginByPhoneAsync(Factory, SeedUsers.BasicPhone)).Subject : null;

        HttpResponseMessage response;
        using (Act())
        {
            response = await PostKeyAsync(admin, [scope], userId);
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_ForAUserWhoDoesNotExist_IsRefused()
    {
        var admin = await AdminClientAsync();

        HttpResponseMessage response;
        using (Act())
        {
            response = await PostKeyAsync(admin, [KeycloakScopes.Stores.ViewOwn], TestIds.Next().ToString());
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutNameScopesOrAFutureExpiry_IsRefused()
    {
        var admin = await AdminClientAsync();
        var scopes = new[] { KeycloakScopes.Users.View };

        using var noName = await admin.PostAsJsonAsync(ApiKeys, new { name = "", scopes });
        using var noScope = await admin.PostAsJsonAsync(ApiKeys, new { name = "k", scopes = Array.Empty<string>() });
        using var expired = await admin.PostAsJsonAsync(ApiKeys,
            new { name = "k", scopes, expiresAt = TestClock.HostNow(Factory.Services).AddMinutes(-1) });

        Assert.Equal(HttpStatusCode.BadRequest, noName.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, noScope.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, expired.StatusCode);
    }

    [Fact]
    public async Task ScopeCatalog_ListsTheGrantableScopesThatOpenAnEndpoint()
    {
        var admin = await AdminClientAsync();

        List<CatalogScope>? catalog;
        using (Act())
        {
            catalog = await admin.GetFromJsonAsync<List<CatalogScope>>(new Uri("/v1/api-keys/scopes", UriKind.Relative));
        }

        var view = Assert.Single(catalog!, s => s.Name == KeycloakScopes.Users.View);
        Assert.Equal("Platform", view.Mode);
        Assert.NotEmpty(view.Description);
        Assert.Contains(view.Endpoints, e => e is { Method: "GET", Route: "/users/{id}", AlsoNeeds: [] });
        // No Products module in this host, and nothing about a key or an own account is ever grantable.
        Assert.DoesNotContain(catalog!, s => s.Name.StartsWith("stores:", StringComparison.Ordinal));
        Assert.DoesNotContain(catalog!, s => s.Name.StartsWith("api-keys:", StringComparison.Ordinal));
        Assert.DoesNotContain(catalog!, s => s.Name == KeycloakScopes.Users.ViewOwn);
    }

    [Theory]
    [InlineData(RoutesThatAskTwice.NeedsTwoScopes, KeycloakScopes.Users.View, "users:search or products:view")]
    [InlineData(RoutesThatAskTwice.NeedsTwoScopes, KeycloakScopes.Users.Search, "users:view")]
    [InlineData(RoutesThatAskTwice.OneScopeMeetsBoth, KeycloakScopes.Users.View, "")]
    [InlineData(RoutesThatAskTwice.OneScopeMeetsBoth, KeycloakScopes.Users.Search, "users:view")]
    public async Task ScopeCatalog_EndpointThatAsksTwice_NamesUnderAScopeWhatElseItNeeds(string route, string scope, string alsoNeeds)
    {
        var admin = await AdminClientAsync();

        List<CatalogScope>? catalog;
        using (Act())
        {
            catalog = await admin.GetFromJsonAsync<List<CatalogScope>>(new Uri("/v1/api-keys/scopes", UriKind.Relative));
        }

        var endpoint = Assert.Single(Assert.Single(catalog!, s => s.Name == scope).Endpoints, e => e.Route == route);
        Assert.Equal(alsoNeeds, string.Join(" and ", endpoint.AlsoNeeds.Select(choice => string.Join(" or ", choice.AnyOf))));
    }

    [Fact]
    public async Task ScopeCatalog_EndpointThatNoKeyCanOpen_StandsUnderNoScope()
    {
        var admin = await AdminClientAsync();

        List<CatalogScope>? catalog;
        using (Act())
        {
            catalog = await admin.GetFromJsonAsync<List<CatalogScope>>(new Uri("/v1/api-keys/scopes", UriKind.Relative));
        }

        Assert.DoesNotContain(catalog!.SelectMany(s => s.Endpoints), e => e.Route == RoutesThatAskTwice.NoKeyOpensIt);
        // Only a user's key may hold this one, and the endpoint that asks for it needs a scope of the platform as well.
        Assert.DoesNotContain(catalog!, s => s.Name == KeycloakScopes.Products.ViewOwn);
    }

    [Fact]
    public async Task Administration_IsForSystemAdminsOnly()
    {
        var staff = await IamTestClient.LoginByEmailAsync(Factory, SeedUsers.StaffEmail, SeedUsers.StaffPassword);

        HttpResponseMessage response;
        using (Act())
        {
            response = await ClientWith(staff.AccessToken)
                .GetAsync(new Uri("/v1/api-keys?pageNumber=1&pageSize=10", UriKind.Relative));
        }

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_ExistingKey_DescribesItWithoutItsSecret()
    {
        var admin = await AdminClientAsync();
        var created = await CreateAsync(admin, [KeycloakScopes.Users.View]);

        HttpResponseMessage response;
        using (Act())
        {
            response = await admin.GetAsync(KeyUri(created.Id));
        }

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain(created.Key[$"ak_{created.Id}_".Length..], body, StringComparison.Ordinal);
        var key = await response.Content.ReadFromJsonAsync<Listed>();
        Assert.Equal(created.Id, key!.Id);
        Assert.Equal("test key", key.Name);
        Assert.Equal([KeycloakScopes.Users.View], key.Scopes);
    }

    [Fact]
    public async Task Get_UnknownKey_Returns404()
    {
        var admin = await AdminClientAsync();

        HttpResponseMessage response;
        using (Act())
        {
            response = await admin.GetAsync(KeyUri("0000000000000000"));
        }

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_WithAScopeTheModeMayNotHold_IsRefusedAndKeepsTheOldScopes()
    {
        var admin = await AdminClientAsync();
        var created = await CreateAsync(admin, [KeycloakScopes.Users.View]);

        HttpResponseMessage response;
        using (Act())
        {
            response = await admin.PutAsJsonAsync(KeyUri(created.Id),
                new { name = "widened", scopes = new[] { KeycloakScopes.ApiKeys.Manage } });
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("ApiKeyScopeNotGrantable", await IamTestClient.ReadErrorKeyAsync(response));
        var kept = await admin.GetFromJsonAsync<Listed>(KeyUri(created.Id));
        Assert.Equal("test key", kept!.Name);
        Assert.Equal([KeycloakScopes.Users.View], kept.Scopes);
    }

    private static Uri KeyUri(string id) => new($"/v1/api-keys/{id}", UriKind.Relative);

    private async Task<HttpClient> AdminClientAsync()
    {
        var tokens = await IamTestClient.LoginByPhoneAsync(Factory, SeedUsers.AdminPhone);
        return ClientWith(tokens.AccessToken);
    }

    private async Task<Secret> CreateUserKeyAsync()
    {
        var phone = await IamTestClient.RegisterFreshUserAsync(Factory);
        var userId = (await IamTestClient.LoginByPhoneAsync(Factory, phone)).Subject;
        return await CreateAsync(await AdminClientAsync(), [KeycloakScopes.Stores.ViewOwn], userId);
    }

    private HttpClient KeyClient(string key) => ClientWith(key);

    private HttpClient ClientWith(string bearer)
    {
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
        return client;
    }

    private static Task<HttpResponseMessage> PostKeyAsync(HttpClient admin, string[] scopes, string? actsForUserId) =>
        admin.PostAsJsonAsync(ApiKeys, new { name = "test key", scopes, actsForUserId });

    private static async Task<Secret> CreateAsync(HttpClient admin, string[] scopes, string? actsForUserId = null)
    {
        using var response = await PostKeyAsync(admin, scopes, actsForUserId);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<Secret>())!;
    }
}
