using System.Text.RegularExpressions;

namespace ScenarioAudit.Entries;

/// <summary>How a scenario file names its entry point and how two spellings of one name are told to be the same.</summary>
internal static partial class EntryNames
{
    /// <summary>A route in a scenario file keeps the trailing slash of an empty template (<c>GET /v1/stores/</c>), the API document does not.</summary>
    public static string Normalize(string entry)
    {
        var route = RouteName().Match(entry);
        return route.Success ? $"{route.Groups[1].Value} {RoutePaths.Normalize(route.Groups[2].Value)}" : entry;
    }

    /// <summary>The verb and path of a request entry, null for the other kinds (<c>consume</c>, <c>handle</c>, <c>sweep</c>, <c>hub</c>).</summary>
    public static (string Verb, string Path)? AsRoute(string entry)
    {
        var route = RouteName().Match(entry);
        return route.Success ? (route.Groups[1].Value, route.Groups[2].Value) : null;
    }

    [GeneratedRegex("^([A-Z]+) (/.*)$", RegexOptions.None, 1000)]
    private static partial Regex RouteName();
}
