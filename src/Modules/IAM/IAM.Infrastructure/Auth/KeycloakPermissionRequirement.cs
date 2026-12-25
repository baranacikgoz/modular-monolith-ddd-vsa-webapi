using Common.Application.Auth;
using Microsoft.AspNetCore.Authorization;

namespace IAM.Infrastructure.Auth;

internal sealed class KeycloakPermissionRequirement(AcceptedPermissions accepted) : IAuthorizationRequirement
{
    public AcceptedPermissions Accepted { get; } = accepted;
}
