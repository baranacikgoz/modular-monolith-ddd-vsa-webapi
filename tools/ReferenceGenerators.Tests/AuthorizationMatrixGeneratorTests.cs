using System.Text.Json;
using System.Text.Json.Nodes;
using ReferenceGenerators.Authorization;
using ReferenceGenerators.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace ReferenceGenerators.Tests;

/// <summary>
///     The matrix says who may call what: the scopes the routes ask come from the API document, the roles that pass come
///     from the policies of the realm file, and the two meet on the scope name.
/// </summary>
public sealed class AuthorizationMatrixGeneratorTests : IDisposable
{
    private readonly Workspace _workspace = new();

    public void Dispose() => _workspace.Dispose();

    private static JsonObject Role(string name, params string[] composites)
    {
        var role = new JsonObject { ["name"] = name, ["description"] = $"The {name} role." };
        if (composites.Length > 0)
        {
            role["composites"] = new JsonObject { ["realm"] = new JsonArray(composites.Select(c => (JsonNode)c).ToArray()) };
        }

        return role;
    }

    // Keycloak keeps the lists of a policy as JSON text inside JSON.
    private static JsonObject Policy(string type, string name, string decisionStrategy, params (string Key, object Value)[] config) => new()
    {
        ["name"] = name,
        ["type"] = type,
        ["logic"] = "POSITIVE",
        ["decisionStrategy"] = decisionStrategy,
        ["config"] = new JsonObject(config.Select(c => KeyValuePair.Create(c.Key, (JsonNode?)JsonSerializer.Serialize(c.Value))))
    };

    private static JsonObject Permission(string name, string scope, params string[] policies) =>
        Policy("scope", name, "AFFIRMATIVE", ("scopes", new[] { scope }), ("applyPolicies", policies));

    private static JsonObject RoleRule(string name, params string[] roles) =>
        Policy("role", name, "UNANIMOUS", ("roles", roles.Select(r => new { id = r, required = false }).ToArray()));

    private static JsonObject ClientRule(string name, params string[] clients) =>
        Policy("client", name, "UNANIMOUS", ("clients", clients));

    private static JsonObject Resource(string name, params string[] scopes) => new()
    {
        ["name"] = name,
        ["scopes"] = new JsonArray(scopes.Select(s => (JsonNode)new JsonObject { ["name"] = s }).ToArray())
    };

    private static string Realm(string decisionStrategy = "AFFIRMATIVE", params JsonObject[] extraPolicies)
    {
        var policies = new JsonArray(
            RoleRule("staff-rule", "staff"),
            RoleRule("admin-rule", "admin"),
            RoleRule("key-rule", "backend-api/orders:write"),
            Permission("read-orders", "orders:read", "staff-rule"),
            Permission("write-orders", "orders:write", "admin-rule", "key-rule"));
        foreach (var extra in extraPolicies)
        {
            policies.Add(extra);
        }

        return new JsonObject
        {
            ["roles"] = new JsonObject
            {
                ["realm"] = new JsonArray(Role("basic"), Role("staff", "basic"), Role("admin", "staff"))
            },
            ["clients"] = new JsonArray(new JsonObject
            {
                ["clientId"] = "backend-api",
                ["authorizationSettings"] = new JsonObject
                {
                    ["decisionStrategy"] = decisionStrategy,
                    ["resources"] = new JsonArray(Resource("orders", "orders:read", "orders:write", "orders:edit"), Resource("jobs", "jobs:manage")),
                    ["policies"] = policies
                }
            })
        }.ToJsonString();
    }

    private static string Api(params (string Path, string Method, string? Security)[] operations)
    {
        var paths = new JsonObject();
        foreach (var group in operations.GroupBy(o => o.Path))
        {
            var item = new JsonObject();
            foreach (var (_, method, security) in group)
            {
                var operation = new JsonObject();
                if (security is not null)
                {
                    operation["security"] = JsonNode.Parse(security);
                }

                item[method] = operation;
            }

            paths[group.Key] = item;
        }

        return new JsonObject { ["paths"] = paths }.ToJsonString();
    }

    private static string Scoped(string scope) => $$"""[{"oauth2":["{{scope}}"]}]""";

    private GeneratedReference Generate(string api, string realm)
    {
        var apiFile = _workspace.Write("openapi/openapi.json", api);
        var realmFile = _workspace.Write("keycloak/realm.json", realm);
        return new AuthorizationMatrixGenerator(apiFile, realmFile, _workspace.Root).Generate();
    }

    private static readonly string _defaultApi = Api(
        ("/orders", "get", Scoped("orders:read")),
        ("/orders", "post", Scoped("orders:write")),
        ("/health", "get", "[]"),
        ("/me", "get", null),
        ("/ghost", "get", Scoped("ghost:do")));

    private static AuthorizationMatrix Matrix(GeneratedReference result) => Assert.IsType<AuthorizationMatrix>(result.Document);

    private static ScopeEntry Scope(GeneratedReference result, string scope) => Assert.Single(Matrix(result).Scopes, s => s.Scope == scope);

    [Fact]
    public void ARoleThatIncludesTheNamedOne_PassesToo_ButARoleBelowItDoesNot()
    {
        var read = Scope(Generate(_defaultApi, Realm()), "orders:read");

        Assert.Equal(["admin", "staff"], read.HeldBy.RealmRoles);
    }

    [Fact]
    public void AScope_NamesTheRoutesThatAskForIt_AndTheResourceThatDeclaresIt()
    {
        var read = Scope(Generate(_defaultApi, Realm()), "orders:read");

        Assert.Equal("orders", read.Resource);
        Assert.True(read.DeclaredInRealm);
        Assert.Equal([new ScopeRoute("GET", "/orders", null)], read.Routes);
    }

    [Fact]
    public void ARouteThatAcceptsOneOfTwoScopes_StandsUnderBoth()
    {
        var api = Api(("/orders", "get", """[{"oauth2":["orders:read"]},{"oauth2":["orders:write"]}]"""));

        var result = Generate(api, Realm());

        Assert.Equal([new ScopeRoute("GET", "/orders", null)], Scope(result, "orders:read").Routes);
        Assert.Equal([new ScopeRoute("GET", "/orders", null)], Scope(result, "orders:write").Routes);
    }

    [Fact]
    public void ARouteThatNeedsTwoScopes_NamesTheOtherOneUnderEach()
    {
        var api = Api(("/orders", "put", """[{"oauth2":["orders:read","orders:write"]}]"""));

        var result = Generate(api, Realm());

        Assert.Equal([["orders:write"]], Assert.Single(Scope(result, "orders:read").Routes).TogetherWith);
        Assert.Equal([["orders:read"]], Assert.Single(Scope(result, "orders:write").Routes).TogetherWith);
    }

    [Fact]
    public void ARouteWithSeveralWaysIn_NamesUnderAScopeOnlyTheWaysThatHoldIt()
    {
        var api = Api(("/orders", "put", """[{"oauth2":["orders:read","orders:edit"]},{"oauth2":["orders:write","orders:edit"]},{"oauth2":["orders:write"]}]"""));

        var result = Generate(api, Realm());

        Assert.Equal([["orders:edit"]], Assert.Single(Scope(result, "orders:read").Routes).TogetherWith);
        Assert.Equal([["orders:read"], ["orders:write"]], Assert.Single(Scope(result, "orders:edit").Routes).TogetherWith);
        Assert.Null(Assert.Single(Scope(result, "orders:write").Routes).TogetherWith);
    }

    [Fact]
    public void AScope_NamesItsPermissionsAndTheirPolicies()
    {
        var write = Scope(Generate(_defaultApi, Realm()), "orders:write");

        var permission = Assert.Single(write.Permissions);
        Assert.Equal("write-orders", permission.Name);
        Assert.Equal(["admin-rule", "key-rule"], permission.Policies);
    }

    [Fact]
    public void ARolePolicyOnAClientRoleOfTheResourceServer_MeansAnApiKeyCanHoldTheScope()
    {
        var write = Scope(Generate(_defaultApi, Realm()), "orders:write");

        Assert.True(write.HeldBy.ApiKey);
        Assert.Equal(["admin"], write.HeldBy.RealmRoles);
        Assert.False(Scope(Generate(_defaultApi, Realm()), "orders:read").HeldBy.ApiKey);
    }

    [Fact]
    public void AClientPolicy_NamesTheMachineClientsItLetsIn()
    {
        var realm = Realm(
            "AFFIRMATIVE",
            ClientRule("worker-rule", "worker"),
            Permission("manage-jobs", "jobs:manage", "worker-rule"));

        var manage = Scope(Generate(_defaultApi, realm), "jobs:manage");

        Assert.Equal(["worker"], manage.HeldBy.Clients);
        Assert.Empty(manage.HeldBy.RealmRoles);
    }

    [Fact]
    public void AScopeEnforcedOutsideTheEndpoints_HasNoRoutes()
    {
        var realm = Realm("AFFIRMATIVE", RoleRule("admin-only", "admin"), Permission("manage-jobs", "jobs:manage", "admin-only"));

        var manage = Scope(Generate(_defaultApi, realm), "jobs:manage");

        Assert.Empty(manage.Routes);
        Assert.Equal(["admin"], manage.HeldBy.RealmRoles);
    }

    [Fact]
    public void AScopeWithNoPermission_LetsNobodyIn_AndIsCountedInTheSummary()
    {
        var result = Generate(_defaultApi, Realm());

        var edit = Scope(result, "orders:edit");
        Assert.Empty(edit.Permissions);
        Assert.Empty(edit.HeldBy.RealmRoles);
        Assert.Contains("2 with no permission", result.Summary, StringComparison.Ordinal);
    }

    [Fact]
    public void APermissionThatAppliesNoPolicy_LetsNobodyIn()
    {
        var realm = Realm("AFFIRMATIVE", Permission("edit-orders-by-nobody", "orders:edit"));

        var edit = Scope(Generate(_defaultApi, realm), "orders:edit");

        Assert.Equal("edit-orders-by-nobody", Assert.Single(edit.Permissions).Name);
        Assert.Empty(edit.HeldBy.RealmRoles);
        Assert.False(edit.HeldBy.ApiKey);
    }

    [Fact]
    public void AScopeARouteAsksForAndTheRealmDoesNotDeclare_IsFlagged()
    {
        var ghost = Scope(Generate(_defaultApi, Realm()), "ghost:do");

        Assert.False(ghost.DeclaredInRealm);
        Assert.Null(ghost.Resource);
        Assert.Equal([new ScopeRoute("GET", "/ghost", null)], ghost.Routes);
    }

    [Fact]
    public void ARouteWithEmptySecurity_IsAnonymous_AndOneWithNoSecurityAtAll_NeedsOnlyASignIn()
    {
        var matrix = Matrix(Generate(_defaultApi, Realm()));

        Assert.Equal([new RouteRef("GET", "/health")], matrix.AnonymousRoutes);
        Assert.Equal([new RouteRef("GET", "/me")], matrix.RoutesWithoutScope);
    }

    [Fact]
    public void WhatARouteAsksBesideAScope_IsListedWithEveryRouteThatAsksIt()
    {
        var api = JsonNode.Parse(_defaultApi)!;
        api["paths"]!["/orders"]!["post"]!["x-required-features"] = new JsonArray("Checkout", "Refunds");
        api["paths"]!["/me"]!["get"]!["x-required-features"] = new JsonArray("Checkout");

        var requirements = Matrix(Generate(api.ToJsonString(), Realm())).Requirements;

        Assert.Equal([("features", "Checkout"), ("features", "Refunds")], requirements.Select(r => (r.Kind, r.Value)));
        Assert.Equal([new RouteRef("GET", "/me"), new RouteRef("POST", "/orders")], requirements[0].Routes);
        Assert.Equal([new RouteRef("POST", "/orders")], requirements[1].Routes);
    }

    [Fact]
    public void TheRoles_ListWhatTheyIncludeAllTheWayDown()
    {
        var roles = Matrix(Generate(_defaultApi, Realm())).Roles;

        Assert.Equal(["admin", "basic", "staff"], roles.Select(r => r.Name));
        Assert.Equal(["basic", "staff"], roles.Single(r => r.Name == "admin").Includes);
        Assert.Empty(roles.Single(r => r.Name == "basic").Includes);
    }

    [Fact]
    public void APolicyOfATypeThatIsNotUnderstood_IsReported_AndLetsNobodyIn()
    {
        var realm = Realm(
            "AFFIRMATIVE",
            Policy("time", "office-hours", "UNANIMOUS"),
            Permission("manage-jobs", "jobs:manage", "office-hours"));

        var result = Generate(_defaultApi, realm);

        Assert.Contains("the policy type time is not understood", Assert.Single(result.Problems), StringComparison.Ordinal);
        Assert.Empty(Scope(result, "jobs:manage").HeldBy.RealmRoles);
    }

    [Fact]
    public void AResourceServerThatDecidesByUnanimity_IsReported_BecauseThePermissionsAreReadAsAlternatives()
    {
        var result = Generate(_defaultApi, Realm("UNANIMOUS"));

        Assert.Contains("UNANIMOUS", Assert.Single(result.Problems), StringComparison.Ordinal);
    }

    [Fact]
    public void ThePathsOfTheSources_AreRelativeToTheRoot()
    {
        var sources = Matrix(Generate(_defaultApi, Realm())).Sources;

        Assert.Equal("openapi/openapi.json", sources.OpenApi);
        Assert.Equal("keycloak/realm.json", sources.Realm);
        Assert.Equal("backend-api", sources.Client);
    }

    [Fact]
    public void TheSameFiles_GiveTheSameBytes()
    {
        var first = ReferenceJson.Write(Generate(_defaultApi, Realm()).Document);
        var second = ReferenceJson.Write(Generate(_defaultApi, Realm()).Document);

        Assert.Equal(first, second);
    }

    [Fact]
    public void AMissingRealmFile_IsAnError_NotAnEmptyMatrix()
    {
        var apiFile = _workspace.Write("openapi/openapi.json", _defaultApi);

        var generator = new AuthorizationMatrixGenerator(apiFile, _workspace.PathOf("keycloak/none.json"), _workspace.Root);

        Assert.ThrowsAny<IOException>(generator.Generate);
    }
}
