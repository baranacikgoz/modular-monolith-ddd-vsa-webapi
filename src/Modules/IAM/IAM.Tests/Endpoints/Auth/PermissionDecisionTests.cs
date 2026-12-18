using System.Globalization;
using System.Net;
using System.Security.Claims;
using System.Text.Json;
using Common.Application.Auth;
using Common.Application.Caching;
using Common.Application.Options;
using Common.Tests;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using IAM.Infrastructure.Auth;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;
using ZiggyCreatures.Caching.Fusion;

namespace IAM.Tests.Endpoints.Auth;

[Collection("IntegrationTestCollection")]
public class PermissionDecisionTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    // system-admin is a composite of staff only (no basic), so this only passes when the "-own" self-service
    // permissions apply "Any Authenticated User Policy" rather than "Basic Role Policy".
    [Theory]
    [InlineData(SeedUsers.AdminPhone)]
    [InlineData(SeedUsers.BasicPhone)]
    public async Task StoresCreateOwn_IsGrantedToEveryAuthenticatedRole(string phone)
    {
        var tokens = await IamTestClient.LoginByPhoneAsync(Factory, phone);
        var permissionClient = Scope.ServiceProvider.GetRequiredService<IKeycloakPermissionClient>();

        var granted = await permissionClient.DecideAsync(
            tokens.AccessToken,
            KeycloakPermission.FromScope(KeycloakScopes.Stores.CreateOwn).PolicyName(),
            CancellationToken.None);

        Assert.True(granted);
    }

    // Listing a store in any status (pending, suspended, closed) is administration; the public catalog scopes stay open to
    // every authenticated role.
    [Theory]
    [InlineData(SeedUsers.AdminPhone, true)]
    [InlineData(SeedUsers.BasicPhone, false)]
    public async Task StoresViewAll_IsGrantedToTheAdministratorOnly(string phone, bool expected)
    {
        var tokens = await IamTestClient.LoginByPhoneAsync(Factory, phone);
        var permissionClient = Scope.ServiceProvider.GetRequiredService<IKeycloakPermissionClient>();

        var granted = await permissionClient.DecideAsync(
            tokens.AccessToken,
            KeycloakPermission.FromScope(KeycloakScopes.Stores.ViewAll).PolicyName(),
            CancellationToken.None);

        Assert.Equal(expected, granted);
    }

    [Theory]
    [InlineData(3600, 60)]
    [InlineData(45, 45)]
    public async Task ReadCachedAsync_ADecision_IsCachedUnderTheTokenIdUntilTheTokenExpiresButNoLongerThanDecisionCacheMaxDurationSeconds(
        int tokenLifetimeSeconds, int cachedSeconds)
    {
        var cache = Substitute.For<IFusionCache>();
        var configured = Scope.ServiceProvider.GetRequiredService<IOptions<KeycloakOptions>>().Value;
        var capped = JsonSerializer.Deserialize<KeycloakOptions>(JsonSerializer.Serialize(configured))!;
        capped.DecisionCacheMaxDurationSeconds = 60;
        var reader = new GrantedPermissionReader(
            Substitute.For<IKeycloakPermissionClient>(), cache, Options.Create(capped), new TestClock());
        var expiresAt = TestClock.Start.AddSeconds(tokenLifetimeSeconds).ToUnixTimeSeconds();
        var token = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(JwtClaimNames.Jti, "token-1"),
            new Claim(JwtClaimNames.Expiration, expiresAt.ToString(CultureInfo.InvariantCulture))
        ]));

        await reader.ReadCachedAsync(token, "access-token", CancellationToken.None);

        var cached = Assert.Single(cache.ReceivedCalls()).GetArguments();
        Assert.Equal(CacheKeys.For.AuthorizationPermissions("token-1"), cached[0]);
        Assert.Equal(TimeSpan.FromSeconds(cachedSeconds), Assert.Single(cached.OfType<FusionCacheEntryOptions>()).Duration);
    }

    [Fact]
    public async Task ProtectedEndpoint_GrantedPermissionSetIsCachedPerToken()
    {
        var tokens = await IamTestClient.LoginByPhoneAsync(Factory, SeedUsers.BasicPhone);
        var cache = Scope.ServiceProvider.GetRequiredService<IFusionCache>();
        var key = CacheKeys.For.AuthorizationPermissions(tokens.Jti);

        Assert.False((await cache.TryGetAsync<string[]>(key)).HasValue);

        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.Authorized(Factory, tokens).GetAsync(new Uri("/users/me", UriKind.Relative));
        }
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var cached = await cache.TryGetAsync<string[]>(key);
        Assert.True(cached.HasValue);
        Assert.Contains(KeycloakPermission.FromScope(KeycloakScopes.Users.ViewOwn).PolicyName(), cached.Value);
    }

    [Fact]
    public async Task ProtectedEndpoint_DeniedPermissionIsAbsentFromTheCachedSet_NoSecondKeycloakCall()
    {
        var tokens = await IamTestClient.LoginByPhoneAsync(Factory, SeedUsers.BasicPhone);
        var cache = Scope.ServiceProvider.GetRequiredService<IFusionCache>();
        var key = CacheKeys.For.AuthorizationPermissions(tokens.Jti);

        HttpResponseMessage response;
        using (Act())
        {
            response = await IamTestClient.Authorized(Factory, tokens)
                .GetAsync(new Uri("/users/search?pageNumber=1&pageSize=10", UriKind.Relative));
        }
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        var cached = await cache.TryGetAsync<string[]>(key);
        Assert.True(cached.HasValue);
        Assert.DoesNotContain(KeycloakPermission.FromScope(KeycloakScopes.Users.Search).PolicyName(), cached.Value);
        // The same token keeps answering from the cached set: a granted scope still passes without a new fetch.
        using var granted = await IamTestClient.Authorized(Factory, tokens).GetAsync(new Uri("/users/me", UriKind.Relative));
        Assert.Equal(HttpStatusCode.OK, granted.StatusCode);
    }

    [Fact]
    public async Task RevokeSession_PurgesCachedDecisionAndDeniesTheStillValidToken()
    {
        var phone = await IamTestClient.RegisterFreshUserAsync(Factory);
        var victim = await IamTestClient.LoginByPhoneAsync(Factory, phone);
        var other = await IamTestClient.LoginByPhoneAsync(Factory, phone, clientId: "mobile-app-2");
        var cache = Scope.ServiceProvider.GetRequiredService<IFusionCache>();
        var key = CacheKeys.For.AuthorizationPermissions(victim.Jti);

        using var before = await IamTestClient.Authorized(Factory, victim).GetAsync(new Uri("/users/me", UriKind.Relative));
        Assert.Equal(HttpStatusCode.OK, before.StatusCode);
        Assert.True((await cache.TryGetAsync<string[]>(key)).HasValue);

        HttpResponseMessage revoke;
        using (Act())
        {
            revoke = await IamTestClient.Authorized(Factory, other)
                .DeleteAsync(new Uri($"/tokens/sessions/{victim.SessionId}", UriKind.Relative));
        }
        Assert.Equal(HttpStatusCode.NoContent, revoke.StatusCode);

        // The JWT is still signed and unexpired, so authentication passes; authorization must re-ask Keycloak.
        Assert.False((await cache.TryGetAsync<string[]>(key)).HasValue);
        using var after = await IamTestClient.Authorized(Factory, victim).GetAsync(new Uri("/users/me", UriKind.Relative));
        Assert.Equal(HttpStatusCode.Forbidden, after.StatusCode);
    }

    [Fact]
    public async Task RevokeAll_PurgesCachedDecisionsOfEverySession()
    {
        var phone = await IamTestClient.RegisterFreshUserAsync(Factory);
        var phoneLogin = await IamTestClient.LoginByPhoneAsync(Factory, phone);
        var tabletLogin = await IamTestClient.LoginByPhoneAsync(Factory, phone, clientId: "mobile-app-2");
        var cache = Scope.ServiceProvider.GetRequiredService<IFusionCache>();
        foreach (var login in new[] { phoneLogin, tabletLogin })
        {
            using var warm = await IamTestClient.Authorized(Factory, login).GetAsync(new Uri("/users/me", UriKind.Relative));
            Assert.Equal(HttpStatusCode.OK, warm.StatusCode);
        }

        HttpResponseMessage revokeAll;
        using (Act())
        {
            revokeAll = await IamTestClient.Authorized(Factory, tabletLogin)
                .PostAsync(new Uri("/tokens/sessions/revoke-all", UriKind.Relative), content: null);
        }
        Assert.Equal(HttpStatusCode.NoContent, revokeAll.StatusCode);

        foreach (var login in new[] { phoneLogin, tabletLogin })
        {
            Assert.False((await cache.TryGetAsync<string[]>(CacheKeys.For.AuthorizationPermissions(login.Jti))).HasValue);
            using var after = await IamTestClient.Authorized(Factory, login).GetAsync(new Uri("/users/me", UriKind.Relative));
            Assert.Equal(HttpStatusCode.Forbidden, after.StatusCode);
        }
    }
}
