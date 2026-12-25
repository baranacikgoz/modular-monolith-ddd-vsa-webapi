using System.Collections.Concurrent;
using Common.Domain.ResultMonad;
using Common.Domain.StronglyTypedIds;
using Common.Infrastructure.Resiliency;
using Common.Tests;
using IAM.Application.Captcha.Services;
using IAM.Application.Keycloak;
using IAM.Domain.Errors;
using IAM.Infrastructure.Captcha.Services;
using IAM.Tests.Endpoints.ApiKeys;
using IAM.Tests.Keycloak;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application.Email;
using Notifications.Application.Sms;
using Polly.Timeout;

namespace IAM.Tests;

/// <summary>
///     Runs against a real Keycloak (realm imported from <c>keycloak/realm-modular-monolith.json</c>, one container
///     per test process, see <see cref="SharedKeycloak" />) next to Postgres.
///     Every IAM test goes through the real JwtBearer pipeline and real permission decisions; only captcha and the
///     SMS and email gateways are stand-ins.
/// </summary>
public class IntegrationTestWebAppFactory : IntegrationTestFactory
{
    private string? _keycloakBaseAddress;

    public string KeycloakBaseAddress => _keycloakBaseAddress
        ?? throw new InvalidOperationException("Keycloak is not started: initialize the factory first.");

    protected override string[] GetActiveModules()
    {
        // Notifications owns the device registry every login binds to; Outbox backs its DbContext.
        return ["IAM", "Notifications", "Outbox"];
    }

    protected override bool UseTestAuthentication => false;

    public override async ValueTask InitializeAsync()
    {
        var keycloak = await SharedKeycloak.GetAsync();
        _keycloakBaseAddress = keycloak.GetBaseAddress().TrimEnd('/');
        await base.InitializeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.UseSetting("KeycloakOptions:BaseUrl", KeycloakBaseAddress);

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "FeatureManagement:IAM.Captcha", "true" },
                // Every test client shares one address: the tests that send refused keys must not throttle the others.
                { "KeycloakOptions:ApiKeyFailedAttemptsPerMinute", "1000" },
                // This collection covers the PhoneNumber scheme (phone-OTP routes plus the scheme-independent
                // email-OTP routes), independent of which scheme a given fork actually deploys. The Email
                // scheme's exclusive routes are covered by EmailSchemeWebAppFactory, which boots serially.
                { "IdentitySchemeOptions:Scheme", "PhoneNumber" },
                { "RegistrationOptions:MinimumAgeYears", "18" },
                // Production values (1/15s, 5/60s) are far too tight for a test class hitting the same
                // in-process, per-IP bucket several times back to back; every test client shares one IP
                // here, unlike real traffic. Relaxed to the same headroom the other dedicated-policy
                // *RateLimitingPolicyTests classes construct by hand for the same reason.
                { "CustomRateLimitingOptions:Email:Limit", "1000" },
                { "CustomRateLimitingOptions:Email:PeriodInMs", "1000" },
                { "CustomRateLimitingOptions:OtpVerify:Limit", "1000" },
                { "CustomRateLimitingOptions:OtpVerify:PeriodInMs", "1000" }
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<ICaptchaService, DummyCaptchaService>();

            // The Notifications handlers answer the OTP requests, over its own store and its dummy gateways. A test
            // makes one of the services behind them refuse through the decorator that stands in front of it.
            services.Decorate<ICaptchaService, FaultInjectingCaptchaService>();
            services.Decorate<ISmsGateway, FaultInjectingSmsGateway>();
            services.Decorate<IEmailGateway, FaultInjectingEmailGateway>();
            services.Decorate<IKeycloakTokenClient, FaultInjectingKeycloakTokenClient>();
            services.Decorate<IKeycloakAdminClient, FaultInjectingKeycloakAdminClient>();
            SilentKeycloak.AddTo(services);
            services.AddSingleton<IStartupFilter, RoutesThatAskTwice>();
        });
    }
}

/// <summary>
///     Test-only seam for the refusals real Keycloak cannot be asked for: a test marks a user (by id, or by the
///     not-yet-created username, the phone number or email the scheme provisions) and the next call for it is
///     refused once, without touching real Keycloak.
/// </summary>
internal sealed class FaultInjectingKeycloakAdminClient(IKeycloakAdminClient inner) : IKeycloakAdminClient
{
    private static readonly ConcurrentDictionary<string, byte> PhonesToFailRoleAssignmentFor = new();
    private static readonly ConcurrentDictionary<ApplicationUserId, byte> UserIdsPendingRoleAssignmentFailure = new();
    private static readonly ConcurrentDictionary<string, Error> UsernamesToRefuseCreationFor = new();
    private static readonly ConcurrentDictionary<string, Exception> SessionsToFailRevocationOf = new();

    public static void FailNextRoleAssignmentFor(string username)
    {
        PhonesToFailRoleAssignmentFor[username] = 0;
    }

    public static void FailNextRoleAssignmentFor(ApplicationUserId userId)
    {
        UserIdsPendingRoleAssignmentFailure[userId] = 0;
    }

    public static void RefuseNextCreationOf(string username, Error error)
    {
        UsernamesToRefuseCreationFor[username] = error;
    }

    public static void FailNextRevocationOf(string sessionId, Exception failure)
    {
        SessionsToFailRevocationOf[sessionId] = failure;
    }

    public async Task<Result<ApplicationUserId>> CreateUserAsync(CreateKeycloakUser user, CancellationToken cancellationToken)
    {
        if (UsernamesToRefuseCreationFor.TryRemove(user.Username, out var refusal))
        {
            return refusal;
        }

        var result = await inner.CreateUserAsync(user, cancellationToken);
        if (result.Value is { } createdUserId && PhonesToFailRoleAssignmentFor.TryRemove(user.Username, out _))
        {
            UserIdsPendingRoleAssignmentFailure[createdUserId] = 0;
        }

        return result;
    }

    public Task<Result> AssignRealmRoleAsync(ApplicationUserId userId, string roleName, CancellationToken cancellationToken)
    {
        return UserIdsPendingRoleAssignmentFailure.TryRemove(userId, out _)
            ? Task.FromException<Result>(new DependencyOutageException(
                IdentityErrors.IdentityProviderUnavailable, new TimeoutRejectedException("no answer in time")))
            : inner.AssignRealmRoleAsync(userId, roleName, cancellationToken);
    }

    public Task<Result> RemoveRealmRoleAsync(ApplicationUserId userId, string roleName, CancellationToken cancellationToken)
    {
        return inner.RemoveRealmRoleAsync(userId, roleName, cancellationToken);
    }

    public Task<Result> UpdateUserAsync(ApplicationUserId userId, UpdateKeycloakUser update, CancellationToken cancellationToken)
    {
        return inner.UpdateUserAsync(userId, update, cancellationToken);
    }

    public Task DeleteUserAsync(ApplicationUserId userId, CancellationToken cancellationToken)
    {
        return inner.DeleteUserAsync(userId, cancellationToken);
    }

    public Task<Result<KeycloakUser>> GetUserAsync(ApplicationUserId userId, CancellationToken cancellationToken)
    {
        return inner.GetUserAsync(userId, cancellationToken);
    }

    public Task<KeycloakUser?> FindUserByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        return inner.FindUserByUsernameAsync(username, cancellationToken);
    }

    public Task<KeycloakUser?> FindUserByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return inner.FindUserByEmailAsync(email, cancellationToken);
    }

    public Task<KeycloakUserPage> SearchUsersAsync(string? searchTerm, int skip, int take, CancellationToken cancellationToken)
    {
        return inner.SearchUsersAsync(searchTerm, skip, take, cancellationToken);
    }

    public Task<IReadOnlyList<ApplicationUserId>> GetUserIdsInRoleAsync(string roleName, int max, CancellationToken cancellationToken)
    {
        return inner.GetUserIdsInRoleAsync(roleName, max, cancellationToken);
    }

    public Task<IReadOnlyList<KeycloakUser>> GetUsersInRoleAsync(string roleName, int skip, int take, CancellationToken cancellationToken)
    {
        return inner.GetUsersInRoleAsync(roleName, skip, take, cancellationToken);
    }

    public Task<IReadOnlyList<string>> GetRolesContainingAsync(string roleName, CancellationToken cancellationToken)
    {
        return inner.GetRolesContainingAsync(roleName, cancellationToken);
    }

    public Task<IReadOnlyList<KeycloakUser>> GetUsersInGroupsHoldingRolesAsync(IReadOnlyCollection<string> roleNames, int pageSize, CancellationToken cancellationToken)
    {
        return inner.GetUsersInGroupsHoldingRolesAsync(roleNames, pageSize, cancellationToken);
    }

    public Task<IReadOnlyList<KeycloakUserSession>> GetUserSessionsAsync(ApplicationUserId userId, CancellationToken cancellationToken)
    {
        return inner.GetUserSessionsAsync(userId, cancellationToken);
    }

    public Task DeleteSessionAsync(string sessionId, CancellationToken cancellationToken)
    {
        return SessionsToFailRevocationOf.TryRemove(sessionId, out var failure)
            ? Task.FromException(failure)
            : inner.DeleteSessionAsync(sessionId, cancellationToken);
    }

    public Task LogoutUserAsync(ApplicationUserId userId, CancellationToken cancellationToken)
    {
        return inner.LogoutUserAsync(userId, cancellationToken);
    }
}
