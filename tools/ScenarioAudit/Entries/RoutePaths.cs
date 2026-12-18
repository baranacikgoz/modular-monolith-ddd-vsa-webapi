using System.Text.Json;
using System.Text.RegularExpressions;
using ScenarioAudit.Input;

namespace ScenarioAudit.Entries;

/// <summary>
///     What became of a route card: the path it is served at, or null. A card that is served at no known path has neither
///     a path nor a problem (an endpoint left out of the API document that no test has acted on yet), a card that fits
///     several paths is a problem.
/// </summary>
internal sealed record RouteResolution(string? Path, string? Problem);

/// <summary>
///     Names the path a route card is served at. The card carries only the template its handler is mapped with
///     (<c>{id}/approve</c>), the groups it sits in (<c>/v1/stores</c>) are known to the host alone. The full path is
///     found among the paths that are known to be served: the API document (<c>openapi/openapi.json</c>, which a test keeps
///     current) and the paths of the committed scenarios. A candidate is the template behind the version and a prefix
///     that the folders of the endpoint spell (<c>Stores</c> is <c>/stores</c>, <c>ApiKeys</c> is <c>/api-keys</c>). A card
///     that fits more than one path is reported, never guessed.
/// </summary>
internal sealed partial class RoutePaths(IEnumerable<(string Verb, string Path)> known)
{
    private const char Separator = '/';

    private readonly HashSet<(string Verb, string Path)> _known = [.. known.Select(route => (route.Verb.ToUpperInvariant(), Normalize(route.Path)))];

    public static string Normalize(string path) => path.Length > 1 ? path.TrimEnd(Separator) : path;

    /// <summary>The served paths of the API document.</summary>
    public static IEnumerable<(string Verb, string Path)> OfApiDocument(string file)
    {
        if (!File.Exists(file))
        {
            return [];
        }

        using var document = JsonDocument.Parse(File.ReadAllText(file));
        var routes = new List<(string, string)>();
        foreach (var path in document.RootElement.GetProperty("paths").EnumerateObject())
        {
            routes.AddRange(path.Value.EnumerateObject().Select(operation => (operation.Name, path.Name)));
        }

        return routes;
    }

    public RouteResolution Resolve(Card card)
    {
        if (card.Route is not { } route)
        {
            return new RouteResolution(null, $"{card.Id} is a route card without a route.");
        }

        var verb = route.Verb.ToUpperInvariant();
        var parts = card.Id.Split('.');
        var anchor = Array.FindIndex(parts, part => part is "Endpoints" or "Infrastructure");
        var tokens = parts.Skip(anchor + 1).Take(Math.Max(parts.Length - anchor - 3, 0))
            .Where(part => part != "VersionNeutral" && !VersionPart().IsMatch(part))
            .ToList();
        var version = parts.FirstOrDefault(part => VersionPart().IsMatch(part));
        var template = route.Template.Split(Separator, StringSplitOptions.RemoveEmptyEntries);

        var matches = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var module in new[] { null, Kebab(parts[0]) })
        {
            for (var depth = 1; depth <= tokens.Count; depth++)
            {
                var segments = new[] { version, module }
                    .Concat(tokens.Take(depth).Select(Kebab))
                    .Concat(template)
                    .Where(segment => segment is not null);
                var path = Separator + string.Join(Separator, segments);
                if (_known.Contains((verb, path)))
                {
                    matches.Add(path);
                }
            }
        }

        return matches.Count switch
        {
            1 => new RouteResolution(matches.Single(), null),
            0 => new RouteResolution(null, null),
            _ => new RouteResolution(null, $"{card.Id} ({verb} {route.Template}) could be served at {string.Join(" or ", matches)}.")
        };
    }

#pragma warning disable CA1308 // The segments of a path are lower case, there is no upper case form to normalize to.
    private static string Kebab(string word) => WordBreak().Replace(word, "-").ToLowerInvariant();
#pragma warning restore CA1308

    [GeneratedRegex("(?<!^)(?=[A-Z])", RegexOptions.None, 1000)]
    private static partial Regex WordBreak();

    [GeneratedRegex("^v[0-9]+$", RegexOptions.None, 1000)]
    private static partial Regex VersionPart();
}
