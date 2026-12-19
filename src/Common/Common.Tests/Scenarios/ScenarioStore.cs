using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Common.Tests.Scenarios;

/// <summary>What one act did, as it is committed: the outcome and every change the entry point caused.</summary>
/// <param name="Test">Display name of the test. It states the condition of the scenario.</param>
/// <param name="Status">HTTP status of the request, null where the entry point is not a request.</param>
/// <param name="ErrorKey">The refusal key of a failed request.</param>
/// <param name="Rows">
///     Entity, state and the changed properties of every row the act wrote and the database kept, by a save or by a set-based
///     statement. A value the entity owns or holds as a complex property is a property of its row.
/// </param>
/// <param name="DomainEvents">Domain events raised, in the order they were raised.</param>
/// <param name="IntegrationEvents">
///     Integration events written to the outbox, then the ones the entry point put straight on the bus (a module without a
///     database has no outbox), the second part sorted.
/// </param>
/// <param name="OutboundCalls">
///     Calls that left the system through an interface marked <c>[Outbound]</c>, <c>Interface.Method</c> each, sorted, one
///     entry per call. Never their arguments: a phone number or a message text is personal data.
/// </param>
/// <param name="Requests">
///     Requests to other modules that the entry point sent through the request client, by request type, sorted. Null when it
///     sent none, so a record that never had the field stays as it was committed.
/// </param>
/// <param name="Refusals">
///     The keys of the failed results made on the way and of the errors the act stored as data, <paramref name="ErrorKey" />
///     left out, sorted. A consumer, a job or a handler refuses without answering with a key. Null when there is none.
/// </param>
internal sealed record ScenarioRecord(
    string Test,
    int? Status,
    string? ErrorKey,
    IReadOnlyList<string> Rows,
    IReadOnlyList<string> DomainEvents,
    IReadOnlyList<string> IntegrationEvents,
    IReadOnlyList<string> OutboundCalls,
    IReadOnlyList<string>? Requests = null,
    IReadOnlyList<string>? Refusals = null);

/// <summary>The committed file of one entry point.</summary>
/// <param name="Entry">Verb and path of a request, the kind and the type of the other entry points.</param>
/// <param name="Handler">The method that answers a request, as a behavior card names it, null for the other kinds.</param>
/// <param name="Scenarios">One per test that acts on the entry point, by the name of the test.</param>
internal sealed record ScenarioFile(string Entry, string? Handler, IReadOnlyList<ScenarioRecord> Scenarios);

/// <summary>
///     The committed scenarios, <c>scenarios/{test project}/{entry point}.json</c>, one file per entry point. It follows the
///     pattern of <c>openapi/openapi.json</c>: a run with <c>SCENARIOS_UPDATE=1</c> rewrites the scenarios of the tests it
///     ran, any other run compares each act with the committed one.
/// </summary>
internal sealed class ScenarioStore(string root, bool update)
{
    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        NewLine = "\n",
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private static readonly JsonSerializerOptions _compact = new(_options) { WriteIndented = false };

    private static readonly UTF8Encoding _utf8 = new(false);
    private static readonly Lock _gate = new();

    /// <summary>The store of the repository checkout, which rewrites when <c>SCENARIOS_UPDATE=1</c>.</summary>
    public static ScenarioStore Default { get; } = new(
        Path.Combine(TestPaths.RepositoryRoot, "scenarios"),
        Environment.GetEnvironmentVariable("SCENARIOS_UPDATE") == "1");

    /// <summary>
    ///     Writes the scenario in update mode, otherwise compares it with the committed one.
    /// </summary>
    /// <returns>What is wrong, or null.</returns>
    public string? Record(string project, string entry, ScenarioRecord record, string? handler = null)
    {
        var path = PathOf(project, entry);
        var relative = Path.GetRelativePath(Path.GetDirectoryName(root)!, path);

        lock (_gate)
        {
            var committed = Read(path);
            if (committed is not null && committed.Entry != entry)
            {
                return $"{relative} belongs to '{committed.Entry}', not to '{entry}': two entry points share a file name.";
            }

            if (update)
            {
                var scenarios = (committed?.Scenarios ?? [])
                    .Where(s => s.Test != record.Test)
                    .Append(record)
                    .OrderBy(s => s.Test, StringComparer.Ordinal)
                    .ToList();
                Write(path, new ScenarioFile(entry, handler, scenarios));
                return null;
            }

            var existing = committed?.Scenarios.FirstOrDefault(s => s.Test == record.Test);
            if (existing is null)
            {
                return $"{relative} has no scenario for '{record.Test}'. Run `make scenarios project={project}` and commit it.";
            }

            if (committed!.Handler != handler)
            {
                return $"{relative} names '{committed.Handler}' as the handler of '{entry}', the request was answered by '{handler}'. "
                       + $"Run `make scenarios project={project}` and read the diff.";
            }

            return Serialize(existing) == Serialize(record)
                ? null
                : $"{relative} differs for '{record.Test}'. Run `make scenarios project={project}` and read the diff.\n"
                  + $"   committed: {Serialize(existing, indented: false)}\n   actual:    {Serialize(record, indented: false)}";
        }
    }

    /// <summary>Name of the file of an entry point: its words joined by dots.</summary>
    public static string FileName(string entry)
    {
        var words = Regex.Matches(entry, "[A-Za-z0-9]+").Select(m => m.Value);
        return string.Join('.', words) + ".json";
    }

    private string PathOf(string project, string entry)
    {
        return Path.Combine(root, project, FileName(entry));
    }

    private static ScenarioFile? Read(string path)
    {
        return File.Exists(path)
            ? JsonSerializer.Deserialize<ScenarioFile>(File.ReadAllText(path, _utf8), _options)
            : null;
    }

    private static void Write(string path, ScenarioFile file)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(file, _options) + "\n", _utf8);
    }

    private static string Serialize(ScenarioRecord record, bool indented = true)
    {
        return JsonSerializer.Serialize(record, indented ? _options : _compact);
    }
}
