using System.Text.Json;

namespace ScenarioAudit.Input;

/// <summary>One committed scenario, as the recorder of the test projects writes it (<c>scenarios/{test project}/{entry point}.json</c>).</summary>
internal sealed record RecordedScenario(
    string Test,
    string? ErrorKey,
    IReadOnlyList<string> Rows,
    IReadOnlyList<string> DomainEvents,
    IReadOnlyList<string> IntegrationEvents,
    IReadOnlyList<string> OutboundCalls,
    IReadOnlyList<string>? Refusals = null);

/// <summary>
///     The committed file of one entry point. <see cref="Project" /> is the test project whose folder holds it,
///     <see cref="Handler" /> the method that answered a request (null for the other kinds of entry point).
/// </summary>
internal sealed record RecordFile(
    string Project, string Path, string Entry, IReadOnlyList<RecordedScenario> Scenarios, string? Handler = null);

internal static class RecordFiles
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    /// <summary>Every file under a project folder of <paramref name="root" />, or nothing where there is no such folder.</summary>
    public static IReadOnlyList<RecordFile> ReadAll(string root)
    {
        if (!Directory.Exists(root))
        {
            return [];
        }

        var files = new List<RecordFile>();
        foreach (var folder in Directory.EnumerateDirectories(root).Order(StringComparer.Ordinal))
        {
            foreach (var path in Directory.EnumerateFiles(folder, "*.json").Order(StringComparer.Ordinal))
            {
                files.Add(Parse(System.IO.Path.GetFileName(folder), path, File.ReadAllText(path)));
            }
        }

        return files;
    }

    public static RecordFile Parse(string project, string path, string json)
    {
        var file = JsonSerializer.Deserialize<Document>(json, JsonOptions)
                   ?? throw new InvalidOperationException($"{path} is empty.");
        return new RecordFile(project, path, file.Entry, file.Scenarios, file.Handler);
    }

    private sealed record Document(string Entry, IReadOnlyList<RecordedScenario> Scenarios, string? Handler = null);
}
