using System.Security.Claims;
using Common.Application.Auth;
using Common.Tests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Xunit;

namespace IAM.Tests.Endpoints.Auth;

/// <summary>
///     What <c>RequireAnyScope</c> asks, decided against the real realm: the administrator holds the scope for every store
///     and not the one of a store owner, a basic user holds neither.
/// </summary>
[Collection("IntegrationTestCollection")]
public class AcceptedPermissionTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private const string Held = KeycloakScopes.Stores.ViewAll;
    private const string NotHeld = KeycloakScopes.WarehouseConnections.Connect;

    [Theory]
    [InlineData(Held, NotHeld)]
    [InlineData(NotHeld, Held)]
    public async Task ARouteThatAcceptsOneOfTwoScopes_LetsInACallerWhoHoldsEither(string first, string second)
    {
        var admin = await IamTestClient.LoginByPhoneAsync(Factory, SeedUsers.AdminPhone);

        Assert.True(await IsLetInAsync(admin, IdentityOf(admin), first, second));
        Assert.True(await IsLetInAsync(admin, WithoutACacheKey(admin), first, second));
    }

    [Fact]
    public async Task ARouteThatAcceptsOneOfTwoScopes_KeepsOutACallerWhoHoldsNeither()
    {
        var basic = await IamTestClient.LoginByPhoneAsync(Factory, SeedUsers.BasicPhone);

        Assert.False(await IsLetInAsync(basic, IdentityOf(basic), Held, NotHeld));
        Assert.False(await IsLetInAsync(basic, WithoutACacheKey(basic), Held, NotHeld));
    }

    [Fact]
    public async Task ARouteThatAcceptsOneScope_KeepsOutACallerWhoHoldsOnlyAnother()
    {
        var admin = await IamTestClient.LoginByPhoneAsync(Factory, SeedUsers.AdminPhone);

        Assert.False(await IsLetInAsync(admin, IdentityOf(admin), NotHeld));
    }

    private async Task<bool> IsLetInAsync(TokenPair tokens, ClaimsIdentity identity, params string[] scopes)
    {
        var context = new DefaultHttpContext { RequestServices = Scope.ServiceProvider, User = new ClaimsPrincipal(identity) };
        context.Request.Headers.Authorization = $"Bearer {tokens.AccessToken}";

        var decision = await Scope.ServiceProvider.GetRequiredService<IAuthorizationService>()
            .AuthorizeAsync(context.User, context, AcceptedPermissions.FromScopes(scopes).PolicyName());

        return decision.Succeeded;
    }

    private static ClaimsIdentity IdentityOf(TokenPair tokens) => new(new JsonWebToken(tokens.AccessToken).Claims, "Bearer");

    /// <summary>Its permissions cannot be kept, so Keycloak is asked about the scopes themselves.</summary>
    private static ClaimsIdentity WithoutACacheKey(TokenPair tokens) =>
        new(new JsonWebToken(tokens.AccessToken).Claims.Where(claim => claim.Type != JwtClaimNames.Jti), "Bearer");
}
