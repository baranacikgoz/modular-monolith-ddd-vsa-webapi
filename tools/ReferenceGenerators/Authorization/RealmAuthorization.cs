using System.Text.Json;

namespace ReferenceGenerators.Authorization;

/// <summary>A realm role, with the roles it includes straight away.</summary>
internal sealed record RealmRole(string Name, string? Description, IReadOnlyList<string> Composites);

/// <summary>A resource of the resource server and the scopes declared on it.</summary>
internal sealed record RealmResource(string Name, IReadOnlyList<string> Scopes);

/// <summary>
///     A policy of the resource server as the realm file writes it. <see cref="Config" /> holds the values the file keeps
///     as JSON text inside JSON (a list of scopes, of roles, of policies).
/// </summary>
internal sealed record RealmPolicy(
    string Name,
    string Type,
    string Logic,
    string DecisionStrategy,
    IReadOnlyDictionary<string, string> Config)
{
    public IReadOnlyList<string> List(string key)
    {
        return Config.TryGetValue(key, out var json) ? JsonSerializer.Deserialize<string[]>(json) ?? [] : [];
    }
}

/// <summary>The authorization settings of one resource server in the realm file, and the realm roles beside them.</summary>
internal sealed class RealmAuthorization
{
    public const string ResourceServerClientId = "backend-api";

    private RealmAuthorization(
        IReadOnlyList<RealmRole> roles,
        IReadOnlyList<RealmResource> resources,
        IReadOnlyList<RealmPolicy> policies,
        string decisionStrategy)
    {
        Roles = roles;
        Resources = resources;
        Policies = policies;
        DecisionStrategy = decisionStrategy;
    }

    public IReadOnlyList<RealmRole> Roles { get; }

    public IReadOnlyList<RealmResource> Resources { get; }

    public IReadOnlyList<RealmPolicy> Policies { get; }

    /// <summary>How the permissions of one scope combine: the realm file's resource server setting.</summary>
    public string DecisionStrategy { get; }

    public static RealmAuthorization Read(string realmFile)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(realmFile));
        var root = document.RootElement;

        var roles = root.GetProperty("roles").GetProperty("realm").EnumerateArray()
            .Select(role => new RealmRole(
                role.GetProperty("name").GetString()!,
                role.TryGetProperty("description", out var description) ? description.GetString() : null,
                CompositesOf(role)))
            .ToList();

        var client = root.GetProperty("clients").EnumerateArray()
            .Single(c => c.GetProperty("clientId").GetString() == ResourceServerClientId);
        var settings = client.GetProperty("authorizationSettings");

        var resources = settings.GetProperty("resources").EnumerateArray()
            .Select(resource => new RealmResource(
                resource.GetProperty("name").GetString()!,
                resource.GetProperty("scopes").EnumerateArray().Select(s => s.GetProperty("name").GetString()!).ToList()))
            .ToList();

        var policies = settings.GetProperty("policies").EnumerateArray()
            .Select(policy => new RealmPolicy(
                policy.GetProperty("name").GetString()!,
                policy.GetProperty("type").GetString()!,
                StringOf(policy, "logic", "POSITIVE"),
                StringOf(policy, "decisionStrategy", "UNANIMOUS"),
                policy.TryGetProperty("config", out var config)
                    ? config.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.GetString() ?? string.Empty, StringComparer.Ordinal)
                    : []))
            .ToList();

        return new RealmAuthorization(roles, resources, policies, StringOf(settings, "decisionStrategy", "UNANIMOUS"));
    }

    private static List<string> CompositesOf(JsonElement role)
    {
        return role.TryGetProperty("composites", out var composites) && composites.TryGetProperty("realm", out var realm)
            ? realm.EnumerateArray().Select(r => r.GetString()!).ToList()
            : [];
    }

    private static string StringOf(JsonElement element, string name, string fallback)
    {
        return element.TryGetProperty(name, out var value) ? value.GetString() ?? fallback : fallback;
    }
}
