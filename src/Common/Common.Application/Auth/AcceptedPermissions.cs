using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Authorization;

namespace Common.Application.Auth;

/// <summary>
///     What a route asks of its caller: at least one of these permissions. Serialized as the ASP.NET Core policy name, the
///     names of the permissions with <see cref="Separator" /> between them, so a route that accepts a single permission has
///     the name of that permission as its policy.
/// </summary>
public sealed class AcceptedPermissions
{
    public const char Separator = '|';

    private AcceptedPermissions(IReadOnlyList<KeycloakPermission> anyOf)
    {
        AnyOf = anyOf;
    }

    /// <summary>Never empty. Holding one of them is enough.</summary>
    public IReadOnlyList<KeycloakPermission> AnyOf { get; }

    /// <summary>Builds what a route asks from <c>{resource}:{action}</c> scopes.</summary>
    public static AcceptedPermissions FromScopes(params IReadOnlyList<string> scopes)
    {
        if (scopes.Count == 0)
        {
            throw new ArgumentException("A route has to accept at least one scope.", nameof(scopes));
        }

        return new AcceptedPermissions(scopes.Select(KeycloakPermission.FromScope).ToList());
    }

    /// <summary>Everything the metadata of an endpoint asks. A caller has to meet each of them.</summary>
    public static IEnumerable<AcceptedPermissions> AskedBy(IEnumerable<object> endpointMetadata)
    {
        return endpointMetadata
            .OfType<IAuthorizeData>()
            .Select(data => TryParse(data.Policy, out var accepted) ? accepted : null)
            .OfType<AcceptedPermissions>();
    }

    public string PolicyName()
    {
        return string.Join(Separator, AnyOf.Select(permission => permission.PolicyName()));
    }

    public static bool TryParse(string? policyName, [NotNullWhen(true)] out AcceptedPermissions? accepted)
    {
        accepted = null;
        var permissions = new List<KeycloakPermission>();
        foreach (var name in (policyName ?? string.Empty).Split(Separator))
        {
            if (!KeycloakPermission.TryParse(name, out var permission))
            {
                return false;
            }

            permissions.Add(permission);
        }

        accepted = new AcceptedPermissions(permissions);
        return true;
    }
}
