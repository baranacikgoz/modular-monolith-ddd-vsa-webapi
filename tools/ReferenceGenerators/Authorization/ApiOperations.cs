using System.Text.Json;

namespace ReferenceGenerators.Authorization;

/// <summary>One route of the API document and what it asks of the caller.</summary>
/// <param name="Scopes">Every scope the document names for it. One is enough where each stands in an entry of its own.</param>
/// <param name="Anonymous">The document says <c>security: []</c>: the route lets everyone in.</param>
internal sealed record ApiOperation(string Method, string Path, bool Anonymous, IReadOnlyList<string> Scopes)
{
    public RouteRef Route => new(Method, Path);
}

/// <summary>
///     Reads the routes from the API document. The host writes the document from the metadata of every endpoint, the
///     scopes of <c>RequireAnyScope</c> included (<c>AuthorizationOperationFilter</c>), and a test holds the committed file equal
///     to a fresh one, so reading it sees every route the host maps without starting a host.
/// </summary>
internal static class ApiOperations
{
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
                operations.Add(new ApiOperation(method.Name.ToUpperInvariant(), path.Name, IsAnonymous(method.Value), ScopesOf(method.Value)));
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

    private static List<string> ScopesOf(JsonElement operation)
    {
        if (!operation.TryGetProperty("security", out var security) || security.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        return security.EnumerateArray()
            .SelectMany(requirement => requirement.EnumerateObject())
            .SelectMany(scheme => scheme.Value.EnumerateArray())
            .Select(scope => scope.GetString()!)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();
    }
}
