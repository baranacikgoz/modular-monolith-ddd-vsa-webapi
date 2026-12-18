using ScenarioAudit.Audits;
using ScenarioAudit.Input;

namespace ScenarioAudit.Tests;

/// <summary>Small cards, scenario files and test sources, so that every test states the data it is about.</summary>
internal static class Fixture
{
    public static CardEffect Effect(string kind, string target, params string[] via) => new(kind, target, via);

    public static Card Route(string id, string verb, string template, params CardEffect[] effects) =>
        new("route", id, new CardRoute(verb, template), effects);

    public static Card Handler(string kind, string id, params CardEffect[] effects) => new(kind, id, null, effects);

    public static RecordedScenario Scenario(
        string test,
        string? errorKey = null,
        string[]? rows = null,
        string[]? domainEvents = null,
        string[]? integrationEvents = null,
        string[]? outboundCalls = null) =>
        new(test, errorKey, rows ?? [], domainEvents ?? [], integrationEvents ?? [], outboundCalls ?? []);

    public static RecordFile File(string project, string entry, params RecordedScenario[] scenarios) =>
        new(project, $"scenarios/{project}/{entry.Replace(' ', '.').Replace('/', '.')}.json", entry, scenarios);

    public static TestCatalog Catalog(string project, params string[] sources)
    {
        var catalog = new TestCatalog();
        catalog.Add(project, sources);
        return catalog;
    }

    public static AuditResult Run(
        IReadOnlyList<Card> cards,
        IReadOnlyList<RecordFile> records,
        TestCatalog? tests = null,
        params (string Verb, string Path)[] apiRoutes) =>
        AuditRun.Run(new AuditInput(cards, records, tests ?? new TestCatalog(), apiRoutes));

    public static Findings Empty() => new([], [], new HashSet<string>(), new HashSet<string>(), new HashSet<string>());
}
