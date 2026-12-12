using System.Text.Json;
using Common.Application.Auth;
using Common.Tests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Host.Tests;

// The realm says which scopes an API key may hold: a client role of backend-api per scope, a role policy for that role
// and a permission applying it. A scope added without them is silently missing from the key screen.
[Collection("Host")]
public class ApiKeyScopeCoverageTests(HostTestFactory factory)
{
    // Deliberately not for keys: the account, session and device of a signed-in person, the Hangfire dashboard (a
    // browser page) and key administration itself.
    private static readonly HashSet<string> NotGrantable = new(StringComparer.Ordinal)
    {
        KeycloakScopes.Users.ViewOwn,
        KeycloakScopes.Sessions.ViewOwn,
        KeycloakScopes.Sessions.RevokeOwn,
        KeycloakScopes.Devices.UpdateOwn,
        KeycloakScopes.Hangfire.Manage,
        KeycloakScopes.ApiKeys.View,
        KeycloakScopes.ApiKeys.Manage
    };

    private static readonly string[] Modes = ["platform", "user"];

    [Fact]
    public void EveryEndpointScope_IsGrantableOrExplicitlyNot()
    {
        var required = factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .SelectMany(e => e.Metadata.GetOrderedMetadata<IAuthorizeData>())
            .Select(a => KeycloakPermission.TryParse(a.Policy, out var permission) ? permission.Scope : null)
            .OfType<string>()
            .ToHashSet(StringComparer.Ordinal);
        var grantable = LoadKeyRoles().Select(r => r.Name).ToHashSet(StringComparer.Ordinal);

        Assert.NotEmpty(required);
        Assert.Equal(
            required.Except(NotGrantable).Order(StringComparer.Ordinal),
            grantable.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void EveryKeyRole_HasAModeADescriptionAndOnlyItsOwnPermission()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(TestPaths.RealmFile));
        var policies = BackendApi(document).GetProperty("authorizationSettings").GetProperty("policies")
            .EnumerateArray()
            .ToDictionary(p => p.GetProperty("name").GetString()!, p => p.GetProperty("config"), StringComparer.Ordinal);
        var roles = LoadKeyRoles();

        Assert.NotEmpty(roles);
        Assert.All(roles, role =>
        {
            Assert.Contains(role.Mode, Modes);
            Assert.InRange(role.Description.Length, 1, 255);

            var granted = JsonSerializer.Deserialize<JsonElement>(policies[$"Api Key {role.Name} Policy"]
                .GetProperty("roles").GetString()!);
            Assert.Equal($"backend-api/{role.Name}", Assert.Single(granted.EnumerateArray()).GetProperty("id").GetString());

            var permission = policies[$"Api Key {role.Name} Permission"];
            Assert.Equal([role.Name], Strings(permission, "scopes"));
            Assert.Equal([KeycloakPermission.FromScope(role.Name).Resource], Strings(permission, "resources"));
            Assert.Equal([$"Api Key {role.Name} Policy"], Strings(permission, "applyPolicies"));
        });
    }

    private static string[] Strings(JsonElement config, string name) =>
        JsonSerializer.Deserialize<string[]>(config.GetProperty(name).GetString()!)!;

    private static JsonElement BackendApi(JsonDocument document) =>
        document.RootElement.GetProperty("clients").EnumerateArray()
            .Single(c => c.GetProperty("clientId").GetString() == "backend-api");

    private static List<KeyRole> LoadKeyRoles()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(TestPaths.RealmFile));
        return document.RootElement.GetProperty("roles").GetProperty("client").GetProperty("backend-api")
            .EnumerateArray()
            .Select(r => new KeyRole(
                r.GetProperty("name").GetString()!,
                r.GetProperty("description").GetString()!,
                r.GetProperty("attributes").GetProperty("apikey.mode")[0].GetString()!))
            .ToList();
    }

    private sealed record KeyRole(string Name, string Description, string Mode);
}
