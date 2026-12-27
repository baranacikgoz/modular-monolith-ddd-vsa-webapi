namespace ReferenceGenerators.Authorization;

/// <summary>What the matrix document holds. Every list is sorted, so a run on the same code writes the same bytes.</summary>
internal sealed record AuthorizationMatrix(
    int Version,
    MatrixSources Sources,
    IReadOnlyList<RoleEntry> Roles,
    IReadOnlyList<ScopeEntry> Scopes,
    IReadOnlyList<RequirementEntry> Requirements,
    IReadOnlyList<RouteRef> AnonymousRoutes,
    IReadOnlyList<RouteRef> RoutesWithoutScope);

/// <param name="OpenApi">The API document the routes and their scopes are read from.</param>
/// <param name="Realm">The realm file the permissions and policies are read from.</param>
/// <param name="Client">The resource server of the realm that holds the permissions.</param>
internal sealed record MatrixSources(string OpenApi, string Realm, string Client);

/// <param name="Includes">The roles a holder of this one holds too, through composites, all the way down.</param>
internal sealed record RoleEntry(string Name, string? Description, IReadOnlyList<string> Includes);

/// <param name="DeclaredInRealm">False when a route asks for the scope and no resource of the realm declares it: nobody is let in.</param>
/// <param name="Routes">
///     The routes that ask for the scope, also when another one would do. Empty for a scope that is enforced outside the endpoints.
/// </param>
internal sealed record ScopeEntry(
    string Scope,
    string? Resource,
    bool DeclaredInRealm,
    IReadOnlyList<PermissionEntry> Permissions,
    HeldBy HeldBy,
    IReadOnlyList<ScopeRoute> Routes);

internal sealed record PermissionEntry(string Name, string DecisionStrategy, IReadOnlyList<string> Policies);

/// <param name="RealmRoles">Every realm role whose holder passes, a role that includes a named one counted.</param>
/// <param name="ApiKey">True when a key can be given the scope (a client role of the resource server stands for it).</param>
/// <param name="Clients">Machine clients named by a policy.</param>
internal sealed record HeldBy(IReadOnlyList<string> RealmRoles, bool ApiKey, IReadOnlyList<string> Clients);

/// <summary>Something routes ask beside a scope, a feature flag for instance, and the routes that are closed without it.</summary>
internal sealed record RequirementEntry(string Kind, string Value, IReadOnlyList<RouteRef> Routes);

internal sealed record RouteRef(string Method, string Path);

/// <param name="TogetherWith">
///     Left out when the scope opens the route on its own. Otherwise a caller needs every scope of one of these lists as well.
/// </param>
internal sealed record ScopeRoute(string Method, string Path, IReadOnlyList<IReadOnlyList<string>>? TogetherWith);
