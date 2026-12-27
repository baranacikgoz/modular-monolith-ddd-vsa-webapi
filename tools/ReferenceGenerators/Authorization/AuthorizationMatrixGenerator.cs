namespace ReferenceGenerators.Authorization;

/// <summary>
///     Who may call what. The routes and the scope each one asks come from the API document, the permission behind every
///     scope and the roles it lets in come from the realm file. The two meet on the scope name, so the template's scopes and
///     those of a product that forks it are both in the matrix whichever repository the tool runs in. What a route asks beside
///     a scope (<c>IRouteRequirement</c>) is listed too, in whatever kinds the API document names.
/// </summary>
internal sealed class AuthorizationMatrixGenerator(string openApiFile, string realmFile, string root) : IReferenceGenerator
{
    public string Name => "authorization-matrix";

    public GeneratedReference Generate()
    {
        var operations = ApiOperations.Read(openApiFile);
        var realm = RealmAuthorization.Read(realmFile);
        var evaluation = new PolicyEvaluation(realm);
        var problems = new List<string>();

        if (realm.DecisionStrategy != "AFFIRMATIVE")
        {
            problems.Add($"the resource server decides with {realm.DecisionStrategy}, the matrix reads the permissions of a scope as alternatives.");
        }

        var declared = realm.Resources
            .SelectMany(resource => resource.Scopes.Select(scope => (Scope: scope, Resource: resource.Name)))
            .GroupBy(pair => pair.Scope, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.First().Resource, StringComparer.Ordinal);
        var asked = operations.SelectMany(o => o.Scopes).ToHashSet(StringComparer.Ordinal);

        var scopes = declared.Keys.Concat(asked.Except(declared.Keys, StringComparer.Ordinal))
            .Order(StringComparer.Ordinal)
            .Select(scope => EntryOf(scope, declared.GetValueOrDefault(scope), realm, evaluation, operations))
            .ToList();

        problems.AddRange(evaluation.Problems.Distinct(StringComparer.Ordinal));

        var matrix = new AuthorizationMatrix(
            1,
            new MatrixSources(RelativeToRoot(openApiFile), RelativeToRoot(realmFile), RealmAuthorization.ResourceServerClientId),
            realm.Roles
                .Select(role => new RoleEntry(role.Name, role.Description, evaluation.Roles.Included(role.Name)))
                .OrderBy(role => role.Name, StringComparer.Ordinal)
                .ToList(),
            scopes,
            RequirementsOf(operations),
            operations.Where(o => o.Anonymous).Select(o => o.Route).ToList(),
            operations.Where(o => !o.Anonymous && o.Scopes.Count == 0).Select(o => o.Route).ToList());

        var withoutPermission = scopes.Count(s => s.DeclaredInRealm && s.Permissions.Count == 0);
        var undeclared = scopes.Count(s => !s.DeclaredInRealm);
        var summary =
            $"{scopes.Count} scopes ({withoutPermission} with no permission, {undeclared} asked by a route and not declared in the realm), {operations.Count} routes ({matrix.AnonymousRoutes.Count} anonymous, {matrix.RoutesWithoutScope.Count} signed-in only).";

        return new GeneratedReference(matrix, problems, summary);
    }

    private static List<RequirementEntry> RequirementsOf(IReadOnlyList<ApiOperation> operations)
    {
        return operations
            .SelectMany(operation => operation.Requirements.Select(requirement => (requirement, operation.Route)))
            .GroupBy(asked => asked.requirement, asked => asked.Route)
            .OrderBy(group => group.Key.Kind, StringComparer.Ordinal)
            .ThenBy(group => group.Key.Value, StringComparer.Ordinal)
            .Select(group => new RequirementEntry(group.Key.Kind, group.Key.Value, group.ToList()))
            .ToList();
    }

    private static ScopeEntry EntryOf(
        string scope,
        string? resource,
        RealmAuthorization realm,
        PolicyEvaluation evaluation,
        IReadOnlyList<ApiOperation> operations)
    {
        var permissions = realm.Policies
            .Where(policy => policy.Type == "scope" && policy.List("scopes").Contains(scope, StringComparer.Ordinal))
            .OrderBy(policy => policy.Name, StringComparer.Ordinal)
            .ToList();

        var heldBy = permissions
            .Select(permission => evaluation.Passing(permission.Name, permission.DecisionStrategy, permission.List("applyPolicies")))
            .Aggregate(Holders.Nobody, (all, next) => all.Or(next));

        return new ScopeEntry(
            scope,
            resource,
            resource is not null,
            permissions
                .Select(permission => new PermissionEntry(permission.Name, permission.DecisionStrategy, permission.List("applyPolicies")))
                .ToList(),
            new HeldBy(heldBy.RealmRoles.Order(StringComparer.Ordinal).ToList(), heldBy.ApiKey, heldBy.Clients.Order(StringComparer.Ordinal).ToList()),
            operations.Where(o => o.Scopes.Contains(scope, StringComparer.Ordinal)).Select(o => o.Under(scope)).ToList());
    }

    private string RelativeToRoot(string file) => Path.GetRelativePath(root, file).Replace('\\', '/');
}
