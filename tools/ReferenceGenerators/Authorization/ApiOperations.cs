using System.Text.Json;

namespace ReferenceGenerators.Authorization;

/// <summary>One route of the API document and what it asks of the caller.</summary>
/// <param name="Anonymous">The document says <c>security: []</c>: the route lets everyone in.</param>
/// <param name="WaysIn">The scopes of each entry under <c>security</c>. A caller needs every scope of one of them.</param>
/// <param name="Requirements">What the route asks beside its scopes, under the extensions that start with <c>x-required-</c>.</param>
internal sealed record ApiOperation(
    string Method,
    string Path,
    bool Anonymous,
    IReadOnlyList<IReadOnlyList<string>> WaysIn,
    IReadOnlyList<RouteRequirement> Requirements)
{
    public RouteRef Route => new(Method, Path);

    /// <summary>Every scope the document names for the route.</summary>
    public IReadOnlyList<string> Scopes { get; } =
        WaysIn.SelectMany(way => way).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();

    /// <summary>The route as it stands under one of its scopes.</summary>
    public ScopeRoute Under(string scope)
    {
        var others = WaysIn
            .Where(way => way.Contains(scope, StringComparer.Ordinal))
            .Select(way => way.Where(other => other != scope).ToList())
            .ToList();

        return new ScopeRoute(Method, Path, others.Exists(way => way.Count == 0) ? null : others);
    }
}

/// <param name="Kind">The extension of the API document without its <c>x-required-</c>, such as <c>features</c>.</param>
internal sealed record RouteRequirement(string Kind, string Value);

/// <summary>
///     Reads the routes from the API document. The host writes the document from the metadata of every endpoint, the
///     scopes of <c>RequireAnyScope</c> included (<c>AuthorizationOperationFilter</c>), and a test holds the committed file equal
///     to a fresh one, so reading it sees every route the host maps without starting a host.
/// </summary>
internal static class ApiOperations
{
    private const string RequirementPrefix = "x-required-";

    private static readonly HashSet<string> _httpMethods = new(StringComparer.OrdinalIgnoreCase)
    {
        "get", "put", "post", "delete", "options", "head", "patch", "trace"
    };

    public static IReadOnlyList<ApiOperation> Read(string openApiFile)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(openApiFile));
        var operations = new List<ApiOperation>();

        foreach (var path in document.RootElement.GetProperty("paths").EnumerateObject())
        {
            foreach (var method in path.Value.EnumerateObject().Where(m => _httpMethods.Contains(m.Name)))
            {
                operations.Add(new ApiOperation(
                    method.Name.ToUpperInvariant(), path.Name, IsAnonymous(method.Value), WaysInto(method.Value), RequirementsOf(method.Value)));
            }
        }

        return operations
            .OrderBy(o => o.Path, StringComparer.Ordinal)
            .ThenBy(o => o.Method, StringComparer.Ordinal)
            .ToList();
    }

    private static bool IsAnonymous(JsonElement operation)
    {
        return operation.TryGetProperty("security", out var security)
               && security.ValueKind == JsonValueKind.Array
               && security.GetArrayLength() == 0;
    }

    private static List<RouteRequirement> RequirementsOf(JsonElement operation)
    {
        return operation.EnumerateObject()
            .Where(member => member.Name.StartsWith(RequirementPrefix, StringComparison.Ordinal))
            .SelectMany(member => member.Value.EnumerateArray()
                .Select(value => new RouteRequirement(member.Name[RequirementPrefix.Length..], value.GetString()!)))
            .ToList();
    }

    private static List<IReadOnlyList<string>> WaysInto(JsonElement operation)
    {
        if (!operation.TryGetProperty("security", out var security) || security.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return security.EnumerateArray()
            .Select(IReadOnlyList<string> (requirement) => requirement.EnumerateObject()
                .SelectMany(scheme => scheme.Value.EnumerateArray())
                .Select(scope => scope.GetString()!)
                .Order(StringComparer.Ordinal)
                .ToList())
            .ToList();
    }
}
