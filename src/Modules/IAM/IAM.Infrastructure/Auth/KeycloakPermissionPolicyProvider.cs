using System.Collections.Concurrent;
using Common.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace IAM.Infrastructure.Auth;

/// <summary>
///     Turns the policy name of <see cref="AcceptedPermissions" /> into a
///     <see cref="KeycloakPermissionRequirement" /> on the fly, so endpoints never register policies by hand.
///     Every other name, plus the default and fallback policies, is handled by ASP.NET Core's default provider,
///     which keeps <c>RequireAuthorization()</c> and test overrides working unchanged.
/// </summary>
internal sealed class KeycloakPermissionPolicyProvider(IOptions<AuthorizationOptions> options) : IAuthorizationPolicyProvider
{
    private readonly DefaultAuthorizationPolicyProvider _fallback = new(options);
    private readonly ConcurrentDictionary<string, AuthorizationPolicy> _policies = new(StringComparer.Ordinal);

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync()
    {
        return _fallback.GetDefaultPolicyAsync();
    }

    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync()
    {
        return _fallback.GetFallbackPolicyAsync();
    }

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (!AcceptedPermissions.TryParse(policyName, out var accepted))
        {
            return _fallback.GetPolicyAsync(policyName);
        }

        var policy = _policies.GetOrAdd(policyName, _ => new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .AddRequirements(new KeycloakPermissionRequirement(accepted))
            .Build());

        return Task.FromResult<AuthorizationPolicy?>(policy);
    }
}
