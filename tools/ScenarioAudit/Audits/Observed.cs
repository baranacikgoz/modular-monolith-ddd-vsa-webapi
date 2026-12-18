using System.Text.RegularExpressions;
using ScenarioAudit.Input;

namespace ScenarioAudit.Audits;

/// <summary>A row of a scenario, <c>Store Modified: Status=Active</c> read as entity, state and the names of the changed properties.</summary>
internal sealed partial record ObservedRow(string Text, string Entity, string State, IReadOnlyList<string> Properties)
{
    public static ObservedRow Parse(string text)
    {
        var match = RowText().Match(text);
        var properties = match.Groups[3].Success
            // A value inside a property (Profile.IsOpen=True) is a change of that property.
            ? match.Groups[3].Value.Split(", ", StringSplitOptions.RemoveEmptyEntries).Select(p => p.Split('=')[0].Split('.')[0]).ToList()
            : [];
        return new ObservedRow(text, match.Groups[1].Value, match.Groups[2].Value, properties);
    }

    [GeneratedRegex(@"^(\w+) (Added|Modified|Deleted)(?:: (.*))?$", RegexOptions.None, 1000)]
    private static partial Regex RowText();
}

/// <summary>Everything the scenarios of one entry point saw, over all test projects.</summary>
internal sealed class Observed
{
    public HashSet<string> Calls { get; } = new(StringComparer.Ordinal);

    public HashSet<string> IntegrationEvents { get; } = new(StringComparer.Ordinal);

    /// <summary>The type names of the domain events (a scenario writes <c>Aggregate:EventType</c>).</summary>
    public HashSet<string> DomainEvents { get; } = new(StringComparer.Ordinal);

    public HashSet<string> ErrorKeys { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, ObservedRow> Rows { get; } = new(StringComparer.Ordinal);

    public void Add(RecordedScenario scenario)
    {
        Calls.UnionWith(scenario.OutboundCalls);
        IntegrationEvents.UnionWith(scenario.IntegrationEvents);
        DomainEvents.UnionWith(scenario.DomainEvents.Select(e => e[(e.IndexOf(':', StringComparison.Ordinal) + 1)..]));
        if (scenario.ErrorKey is not null)
        {
            ErrorKeys.Add(scenario.ErrorKey);
        }

        ErrorKeys.UnionWith(scenario.Refusals ?? []);

        foreach (var row in scenario.Rows)
        {
            Rows.TryAdd(row, ObservedRow.Parse(row));
        }
    }
}
