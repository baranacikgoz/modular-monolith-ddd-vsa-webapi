using System.Globalization;
using System.Net;
using System.Security.Claims;
using Common.Application.Auth;
using Common.Application.Options;
using Common.Domain.ResultMonad;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using IAM.Domain.Errors;
using IAM.Infrastructure.Auth.ApiKeys;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace IAM.Tests.ApiKeys;

public sealed class ApiKeyTokenExchangerTests : IDisposable
{
    private const string KeyId = "0123456789abcdef";
    private const string Secret = "abcdefghijklmnopqrstuvwxyz012345";
    private const string Key = $"ak_{KeyId}_{Secret}";
    private const string Address = "203.0.113.7";

    private readonly IKeycloakTokenClient _tokenClient = Substitute.For<IKeycloakTokenClient>();
    private readonly IKeycloakAdminClient _adminClient = Substitute.For<IKeycloakAdminClient>();
    private readonly ManualTimeProvider _time = new();
    private readonly ServiceProvider _services;
    private readonly ApiKeyTokenExchanger _exchanger;

    public ApiKeyTokenExchangerTests()
    {
        _services = new ServiceCollection().AddSingleton(_tokenClient).AddSingleton(_adminClient).BuildServiceProvider();
        _exchanger = new ApiKeyTokenExchanger(new ApiKeyTokenCache(), Options.Create(KeycloakSettings()), _time,
            NullLogger<ApiKeyTokenExchanger>.Instance);
    }

    [Theory]
    [InlineData("ak_x")]
    [InlineData("ak_0123456789abcdef_short")]
    [InlineData("ak_0123456789ABCDEF_abcdefghijklmnopqrstuvwxyz012345")]
    [InlineData("zz_0123456789abcdef_abcdefghijklmnopqrstuvwxyz012345")]
    public async Task ExchangeAsync_SomethingThatCannotBeAKey_IsRejectedWithoutAskingKeycloak(string key)
    {
        var result = await ExchangeAsync(key);

        Assert.Equal(ApiKeyExchangeStatus.Rejected, result.Status);
        Assert.Empty(_tokenClient.ReceivedCalls());
    }

    [Fact]
    public async Task ExchangeAsync_SameKey_ReusesTheTokenUntilTheCacheWindowEnds()
    {
        KeycloakIssues(Token());

        await ExchangeAsync(Key);
        await ExchangeAsync(Key);
        var reused = _tokenClient.ReceivedCalls().Count();
        _time.Advance(TimeSpan.FromSeconds(61));
        await ExchangeAsync(Key);

        Assert.Equal(1, reused);
        Assert.Equal(2, _tokenClient.ReceivedCalls().Count());
    }

    [Fact]
    public async Task ExchangeAsync_KnownIdWithAnotherSecret_IsNotServedFromTheCache()
    {
        KeycloakIssues(Token());
        await ExchangeAsync(Key);
        _tokenClient.ClientCredentialsAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Result<string>>(IdentityErrors.InvalidCredentials));

        var result = await ExchangeAsync($"ak_{KeyId}_zzzzzzzzzzzzzzzzzzzzzzzzzzzzzzzz");

        Assert.Equal(ApiKeyExchangeStatus.Rejected, result.Status);
        Assert.Null(result.AccessToken);
    }

    [Fact]
    public async Task ExchangeAsync_KeyPastItsExpiry_IsRejectedAlthoughKeycloakIssuesAToken()
    {
        KeycloakIssues(Token(expiresAt: _time.GetUtcNow().AddSeconds(-1)));

        var result = await ExchangeAsync(Key);

        Assert.Equal(ApiKeyExchangeStatus.Rejected, result.Status);
    }

    [Fact]
    public async Task ExchangeAsync_CachedToken_IsNotReusedPastTheKeysExpiry()
    {
        KeycloakIssues(Token(expiresAt: _time.GetUtcNow().AddSeconds(10)));
        var before = await ExchangeAsync(Key);

        _time.Advance(TimeSpan.FromSeconds(11));
        var after = await ExchangeAsync(Key);

        Assert.Equal(ApiKeyExchangeStatus.Exchanged, before.Status);
        Assert.Equal(ApiKeyExchangeStatus.Rejected, after.Status);
    }

    [Fact]
    public async Task ExchangeAsync_AfterTooManyRefusedKeys_AsksKeycloakNoMore()
    {
        await ExchangeAsync("ak_x");
        await ExchangeAsync("ak_y");

        var result = await ExchangeAsync(Key);

        Assert.Equal(ApiKeyExchangeStatus.Throttled, result.Status);
        Assert.Empty(_tokenClient.ReceivedCalls());
    }

    [Fact]
    public async Task ExchangeAsync_TooManyRefusedKeysFromOneAddress_LeaveAnotherAddressUnthrottled()
    {
        KeycloakIssues(Token());
        await ExchangeAsync("ak_x");
        await ExchangeAsync("ak_y");

        var sameAddress = await ExchangeAsync(Key);
        var otherAddress = await _exchanger.ExchangeAsync(Key, "198.51.100.4", _services, CancellationToken.None);

        Assert.Equal(ApiKeyExchangeStatus.Throttled, sameAddress.Status);
        Assert.Equal(ApiKeyExchangeStatus.Exchanged, otherAddress.Status);
    }

    [Fact]
    public async Task ExchangeAsync_KeycloakUnreachable_IsUnavailableNotRejected()
    {
        _tokenClient.ClientCredentialsAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Result<string>>(IdentityErrors.IdentityProviderUnavailable));

        var result = await ExchangeAsync(Key);

        Assert.Equal(ApiKeyExchangeStatus.Unavailable, result.Status);
    }

    [Theory]
    [MemberData(nameof(PipelineRejections.Names), MemberType = typeof(PipelineRejections))]
    public async Task ExchangeAsync_TheUserOfTheKeyCannotBeChecked_IsUnavailableNotRejected(string thrown)
    {
        KeycloakIssues(Token(actsFor: "0197a1b2-c3d4-7e5f-8a9b-0c1d2e3f4a5b"));
        _adminClient.GetUserAsync(default, default).ThrowsAsyncForAnyArgs(PipelineRejections.Named(thrown));

        var result = await ExchangeAsync(Key);

        Assert.Equal(ApiKeyExchangeStatus.Unavailable, result.Status);
    }

    [Fact]
    public async Task ExchangeAsync_KeycloakRefusesTheUserCheck_IsOurFaultAndNoOutage()
    {
        KeycloakIssues(Token(actsFor: "0197a1b2-c3d4-7e5f-8a9b-0c1d2e3f4a5b"));
        _adminClient.GetUserAsync(default, default).ThrowsAsyncForAnyArgs(Refusal());

        var result = await ExchangeAsync(Key);

        Assert.Equal(ApiKeyExchangeStatus.Faulted, result.Status);
    }

    [Fact]
    public async Task ExchangeAsync_KeycloakRefusesTheTokenRequestItself_IsOurFaultAndNoOutage()
    {
        _tokenClient.ClientCredentialsAsync(default!, default!, default).ThrowsAsyncForAnyArgs(Refusal());

        var result = await ExchangeAsync(Key);

        Assert.Equal(ApiKeyExchangeStatus.Faulted, result.Status);
    }

    [Theory]
    [InlineData("apikey-0123456789abcdef", "0123456789abcdef", "owner")]
    [InlineData("backend-api", null, null)]
    public void ActsForClaim_CountsOnlyOnAKeysOwnToken(string authorizedParty, string? keyId, string? actsFor)
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(JwtClaimNames.AuthorizedParty, authorizedParty),
            new Claim(JwtClaimNames.ApiKeyActsFor, "owner")
        ]));

        Assert.Equal(keyId, user.ApiKeyId());
        Assert.Equal(actsFor, user.ApiKeyActsFor());
    }

    public void Dispose()
    {
        _exchanger.Dispose();
        _services.Dispose();
    }

    private static HttpRequestException Refusal() => new("refused", inner: null, HttpStatusCode.Forbidden);

    private Task<ApiKeyExchange> ExchangeAsync(string key) =>
        _exchanger.ExchangeAsync(key, Address, _services, CancellationToken.None);

    private void KeycloakIssues(string token) =>
        _tokenClient.ClientCredentialsAsync($"apikey-{KeyId}", Secret, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<Result<string>>(token));

    private string Token(DateTimeOffset? expiresAt = null, string? actsFor = null)
    {
        var claims = new Dictionary<string, object>();
        if (expiresAt is { } expiry)
        {
            claims[JwtClaimNames.ApiKeyExpiresAt] = expiry.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        }

        if (actsFor is not null)
        {
            claims[JwtClaimNames.ApiKeyActsFor] = actsFor;
        }

        var now = _time.GetUtcNow().UtcDateTime;
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Claims = claims,
            IssuedAt = now,
            NotBefore = now,
            Expires = now.AddMinutes(5)
        });
    }

    private static KeycloakOptions KeycloakSettings() => new()
    {
        BaseUrl = "http://localhost:8080",
        Realm = "modular-monolith",
        ResourceClientId = "backend-api",
        ResourceClientSecret = "secret",
        TrustedLoginClientId = "backend-trusted-login",
        TrustedLoginClientSecret = "secret",
        RequireHttpsMetadata = false,
        DecisionCacheMaxDurationSeconds = 300,
        ServiceAccountTokenRefreshSkewSeconds = 30,
        AttemptTimeoutSeconds = 5,
        TotalRequestTimeoutSeconds = 15,
        UserLookupConcurrency = 8,
        UserDisplayCacheDurationSeconds = 300,
        UserDisplayCacheDistributedDurationSeconds = 86400,
        UserDisplayNegativeCacheDurationSeconds = 300,
        RoleGraphCacheSeconds = 60,
        ApiKeyPrefix = "ak",
        ApiKeyTokenCacheSeconds = 60,
        ApiKeyFailedAttemptsPerMinute = 2
    };

    private sealed class ManualTimeProvider : TimeProvider
    {
        private DateTimeOffset _now = new(2030, 1, 1, 0, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => _now;

        public void Advance(TimeSpan by) => _now += by;
    }
}
