using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Common.Application.Caching;
using Common.Tests;
using Common.Tests.Helpers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using IAM.Tests.Endpoints.Users;
using Xunit;
using ZiggyCreatures.Caching.Fusion;
using CreateByEmailRequest = IAM.Endpoints.Tokens.VersionNeutral.CreateByEmail.Request;
using CreateRequest = IAM.Endpoints.Tokens.VersionNeutral.Create.Request;
using SelfRegisterByEmailRequest = IAM.Endpoints.Users.VersionNeutral.SelfRegisterByEmail.Request;

namespace IAM.Tests;

/// <summary>Seed identities from keycloak/realm-modular-monolith.json.</summary>
internal static class SeedUsers
{
    public const string AdminPhone = "901111111111";
    public const string AdminEmail = "admin@modular-monolith.local";
    public const string AdminPassword = "SystemAdmin-Dev-Password-1";
    public const string StaffEmail = "staff@modular-monolith.local";
    public const string StaffPassword = "Staff-Dev-Password-1";
    public const string BasicPhone = "901111111112";
    public const string BasicPhone2 = "901111111113";
    public const string BasicFirstName = "John";
}

internal sealed record TokenPair(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt)
{
    public string SessionId => new JsonWebToken(AccessToken).GetClaim("sid").Value;
    public string Jti => new JsonWebToken(AccessToken).GetClaim("jti").Value;
    public string Subject => new JsonWebToken(AccessToken).Subject;
}

/// <summary>Login helpers shared by the IAM endpoint tests. Every call goes through the real API + real Keycloak.</summary>
internal static class IamTestClient
{
    public const string DefaultClientId = "mobile-app-1";

    /// <summary>The code the Notifications module generates outside production (OtpOptions.DummyCode).</summary>
    public const string DummyOtp = "123456";

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static string NewPhoneNumber()
    {
        return TestData.PhoneNumber();
    }

    /// <summary>Already normalized (lowercase), matching what the endpoints store and look up.</summary>
    public static string NewEmail()
    {
        return $"{TestIds.Token()}@modular-monolith.local";
    }

    /// <summary>Satisfies the realm password policy: length(12), notUsername, notEmail.</summary>
    public const string ValidPassword = "Register-Test-Password-1";

    /// <param name="factory">The host whose OTP store is seeded.</param>
    /// <param name="phoneNumber">The phone number or email address the code is stored under.</param>
    /// <param name="purpose">The purpose the code is verified under.</param>
    /// <param name="otp">The stored code.</param>
    /// <param name="failedAttempts">Wrong guesses the code has already taken: at 2 the next wrong one burns it.</param>
    public static async Task SeedOtpAsync(IntegrationTestFactory factory, string phoneNumber, string purpose,
        string otp = DummyOtp, int failedAttempts = 0)
    {
        using var scope = factory.Services.CreateScope();
        var cache = scope.ServiceProvider.GetRequiredService<IFusionCache>();
        await cache.SetAsync(
            CacheKeys.For.Otp(phoneNumber, purpose),
            new OtpCacheEntry(otp, failedAttempts, TestClock.HostNow(factory.Services).AddMinutes(5)),
            new FusionCacheEntryOptions { Duration = TimeSpan.FromMinutes(5) });
    }

    /// <summary>
    ///     Seed users are shared across test classes; session-count and revocation assertions need a user nobody else
    ///     touches. Registration signs the registering device in, so that session is revoked to start from zero.
    /// </summary>
    public static async Task<string> RegisterFreshUserAsync(IntegrationTestFactory factory)
    {
        var phone = NewPhoneNumber();
        using var response = await SelfRegisterTests.RegisterRawAsync(factory, phone);
        var tokens = await ReadTokensAsync(response);

        using var revoke = await Authorized(factory, tokens)
            .PostAsync(new Uri("/tokens/revoke", UriKind.Relative), content: null);
        Assert.Equal(System.Net.HttpStatusCode.NoContent, revoke.StatusCode);

        return phone;
    }

    public static async Task<HttpResponseMessage> LoginByPhoneRawAsync(IntegrationTestFactory factory,
        string phoneNumber, Guid? deviceId = null, string clientId = DefaultClientId, string? deviceName = null,
        string? pushToken = null, string otp = DummyOtp)
    {
        await SeedOtpAsync(factory, phoneNumber, "login");
        return await PostLoginAsync(factory, phoneNumber, deviceId, clientId, deviceName, pushToken, otp);
    }

    /// <summary>The login request alone, for a test that has arranged the stored code itself.</summary>
    public static async Task<HttpResponseMessage> PostLoginAsync(IntegrationTestFactory factory,
        string phoneNumber, Guid? deviceId = null, string clientId = DefaultClientId, string? deviceName = null,
        string? pushToken = null, string otp = DummyOtp)
    {
        var client = factory.CreateClient();
        return await client.PostAsJsonAsync(new Uri("/tokens", UriKind.Relative), new CreateRequest
        {
            PhoneNumber = phoneNumber,
            Otp = otp,
            DeviceId = deviceId ?? TestIds.Next(),
            ClientId = clientId,
            DeviceName = deviceName,
            PushToken = pushToken
        });
    }

    public static async Task<TokenPair> LoginByPhoneAsync(IntegrationTestFactory factory, string phoneNumber,
        Guid? deviceId = null, string clientId = DefaultClientId, string? deviceName = null)
    {
        using var response = await LoginByPhoneRawAsync(factory, phoneNumber, deviceId, clientId, deviceName);
        return await ReadTokensAsync(response);
    }

    /// <summary>
    ///     Seeds a verification token directly into the OTP store, the same shortcut <see cref="SeedOtpAsync" />
    ///     takes for phone OTPs: skips the real /otp/email + /otp/email/verify round trip since the token's
    ///     value is opaque and unconstrained, only its presence under the right purpose key matters.
    /// </summary>
    public static async Task<string> SeedEmailVerificationTokenAsync(IntegrationTestFactory factory, string email,
        string purpose = "email_verified_login", int failedAttempts = 0)
    {
        var token = TestIds.Token();
        using var scope = factory.Services.CreateScope();
        var cache = scope.ServiceProvider.GetRequiredService<IFusionCache>();
        await cache.SetAsync(
            CacheKeys.For.Otp(email, purpose),
            new OtpCacheEntry(token, failedAttempts, TestClock.HostNow(factory.Services).AddMinutes(30)),
            new FusionCacheEntryOptions { Duration = TimeSpan.FromMinutes(30) });
        return token;
    }

    public static async Task<HttpResponseMessage> LoginByEmailRawAsync(IntegrationTestFactory factory,
        string email, string password, Guid? deviceId = null, string clientId = "web-app-1",
        string? emailVerificationToken = null)
    {
        var token = emailVerificationToken ?? await SeedEmailVerificationTokenAsync(factory, email);
        var client = factory.CreateClient();
        return await client.PostAsJsonAsync(new Uri("/tokens/email", UriKind.Relative), new CreateByEmailRequest
        {
            Email = email,
            Password = password,
            EmailVerificationToken = token,
            DeviceId = deviceId ?? TestIds.Next(),
            ClientId = clientId
        });
    }

    /// <summary>
    ///     Only reachable when the host runs the Email identity scheme (see EmailSchemeWebAppFactory). Seeds a
    ///     register-purpose verification token unless one is supplied.
    /// </summary>
    public static async Task<HttpResponseMessage> RegisterByEmailRawAsync(IntegrationTestFactory factory, string email,
        string password = ValidPassword, string? emailVerificationToken = null, string firstName = "Ayşe",
        string lastName = "Yılmaz", string birthDate = "20-06-2001", string clientId = DefaultClientId,
        string captchaToken = "dummyToken", Guid? deviceId = null)
    {
        var token = emailVerificationToken
                    ?? await SeedEmailVerificationTokenAsync(factory, email, "email_verified_register");
        var client = factory.CreateClient();
        return await client.PostAsJsonAsync(new Uri("/users/register/self/email", UriKind.Relative), new SelfRegisterByEmailRequest
        {
            Email = email,
            Password = password,
            EmailVerificationToken = token,
            FirstName = firstName,
            LastName = lastName,
            BirthDate = birthDate,
            CaptchaToken = captchaToken,
            DeviceId = deviceId ?? TestIds.Next(),
            ClientId = clientId,
            DeviceName = "Test device"
        });
    }

    public static async Task<TokenPair> LoginByEmailAsync(IntegrationTestFactory factory, string email, string password)
    {
        using var response = await LoginByEmailRawAsync(factory, email, password);
        return await ReadTokensAsync(response);
    }

    public static async Task<TokenPair> ReadTokensAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, $"Status: {response.StatusCode}. Body: {body}");

        return JsonSerializer.Deserialize<TokenPair>(body, JsonOptions)
               ?? throw new InvalidOperationException($"Token response deserialized to null. Body: {body}");
    }

    /// <summary>The <c>errorKey</c> of a refused request.</summary>
    public static async Task<string?> ReadErrorKeyAsync(HttpResponseMessage response)
    {
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return body.RootElement.GetProperty("errorKey").GetString();
    }

    public static HttpClient Authorized(IntegrationTestFactory factory, TokenPair tokens)
    {
        return Authorized(factory, tokens.AccessToken);
    }

    public static HttpClient Authorized(IntegrationTestFactory factory, string accessToken)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client;
    }
}
