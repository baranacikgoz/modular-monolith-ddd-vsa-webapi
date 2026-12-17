using System.Text.Json.Serialization;

namespace BehaviorTracer.Model;

internal enum EntryKind
{
    Route,
    DomainEventHandler,
    IntegrationEventHandler,
    RequestHandler
}

internal enum EffectKind
{
    Refuses,
    Writes,
    Mutates,
    Raises,
    Publishes,
    Requests,
    Inserts,
    Upserts,
    Deletes,
    BulkSql,
    Sends,
    Stores,
    Calls
}

/// <summary>
///     One condition on the way to an effect. A <see cref="Note" /> is a position the tracer cannot decide (a loop, a
///     catch, a switch section) and is shown as it reads in the code.
/// </summary>
internal sealed record Condition(
    string Text,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool Negated,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool Note);

/// <summary>What can happen, and under which conditions, counted from the entry point down to the effect.</summary>
internal sealed record Effect(
    EffectKind Kind,
    string Target,
    string? Value,
    IReadOnlyList<Condition> When,
    IReadOnlyList<string> Via);

/// <summary>An effect that exists in the code but cannot happen for this entry point, with the decided condition that closes it.</summary>
internal sealed record SuppressedEffect(EffectKind Kind, string Target, string Because, string In);

internal sealed record RouteInfo(string Verb, string Template);

internal sealed record BehaviorCard(
    EntryKind Kind,
    string Id,
    RouteInfo? Route,
    IReadOnlyList<Effect> Effects,
    IReadOnlyList<SuppressedEffect> Suppressed);

internal sealed record UnresolvedRoute(string Registration, string Reason);

internal sealed record BehaviorCardsDocument(
    int Schema,
    IReadOnlyList<BehaviorCard> Entries,
    IReadOnlyList<UnresolvedRoute> UnresolvedRoutes);
