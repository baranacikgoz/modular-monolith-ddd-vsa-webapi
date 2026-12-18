using ScenarioAudit.Entries;
using ScenarioAudit.Input;

namespace ScenarioAudit.Audits;

/// <summary>
///     Compares what an entry point can do (its card) with what its scenarios saw, in both directions.
///     <list type="bullet">
///         <item>
///             <description>
///                 An effect that a scenario saw and the card does not list: the tracer missed it, the tool is incomplete.
///                 These are the <c>tracer gaps</c>.
///             </description>
///         </item>
///         <item>
///             <description>
///                 An effect of the card that no scenario of the entry point saw: either a test is missing or the card is a
///                 false alarm. These are the <c>unproven effects</c>.
///             </description>
///         </item>
///     </list>
///     Only what a scenario records is compared: outbound calls, integration events, domain events, rows and the error key of a
///     refusal. A refusal of the pipeline (authentication, validation, binding) has no card, so the error key is only read
///     in the direction of the card. What an entry point causes behind a published message or a request to another module
///     belongs to the card of the handler of that message, so it is not asked of the scenarios of the sender. The refusal of
///     a request handler is asked of the sender all the same: it is the sender's answer.
/// </summary>
internal static class EffectAudit
{
    private const string UntypedDomainEvent = "DomainEvent";
    private const string AuditBase = "AuditableEntity.";

    public static (SortedSet<string> Unproven, SortedSet<string> TracerGaps) Compare(
        IReadOnlyList<EntryPoint> entryPoints,
        IReadOnlyDictionary<string, Observed> observedById)
    {
        var unproven = new SortedSet<string>(StringComparer.Ordinal);
        var gaps = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var entry in entryPoints)
        {
            if (!observedById.TryGetValue(entry.Id, out var observed))
            {
                continue;
            }

            gaps.UnionWith(Missed(entry, observed));
            unproven.UnionWith(Unproven(entry, observed));
        }

        return (unproven, gaps);
    }

    private static IEnumerable<string> Missed(EntryPoint entry, Observed observed)
    {
        var effects = entry.Card.Effects;
        bool Lists(string[] kinds, string target) => effects.Any(e => kinds.Contains(e.Kind) && e.Target == target);
        var written = WrittenProperties(effects);

        foreach (var call in observed.Calls.Where(call => !Lists(OutboundKinds, call)))
        {
            yield return Line(entry, "outboundCalls", call);
        }

        foreach (var published in observed.IntegrationEvents.Where(e => !Lists(PublishKinds, e)))
        {
            yield return Line(entry, "integrationEvents", published);
        }

        foreach (var raised in observed.DomainEvents.Where(e => !Lists(RaiseKinds, e) && !Lists(RaiseKinds, UntypedDomainEvent)))
        {
            yield return Line(entry, "domainEvents", raised);
        }

        foreach (var row in observed.Rows.Values.Where(row => !RowIsListed(effects, written, row)))
        {
            yield return Line(entry, "rows", row.Text);
        }
    }

    private static IEnumerable<string> Unproven(EntryPoint entry, Observed observed)
    {
        var rows = observed.Rows.Values.ToList();
        var seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (var effect in entry.Card.Effects.Where(e => !IsOfAnotherCard(e)))
        {
            var proven = effect.Kind switch
            {
                "calls" or "sends" or "stores" => observed.Calls.Contains(effect.Target),
                "publishes" => observed.IntegrationEvents.Contains(effect.Target),
                "raises" => effect.Target == UntypedDomainEvent || observed.DomainEvents.Contains(effect.Target),
                "refuses" => observed.ErrorKeys.Contains(effect.ErrorKey ?? MemberName(effect.Target)),
                "inserts" or "upserts" => rows.Exists(row => row.Entity == effect.Target),
                "deletes" => rows.Exists(row => row.Entity == effect.Target && row.State == "Deleted"),
                "writes" => effect.Target.StartsWith(AuditBase, StringComparison.Ordinal) || WriteIsSeen(rows, effect.Target),
                _ => true
            };

            if (!proven && seen.Add($"{effect.Kind}|{effect.Target}"))
            {
                yield return Line(entry, effect.Kind, effect.Target);
            }
        }
    }

    /// <summary>
    ///     Whether the effect belongs to the card of a message handler. A test host replaces the handler of another module,
    ///     so only the refusal such a handler answers with shows at the sender of the request.
    /// </summary>
    private static bool IsOfAnotherCard(CardEffect effect) =>
        effect.Via.Any(hop => hop.StartsWith("publishes ", StringComparison.Ordinal)
                              || (effect.Kind != "refuses" && hop.StartsWith("requests ", StringComparison.Ordinal)));

    private static readonly string[] OutboundKinds = ["calls", "sends", "stores"];
    private static readonly string[] PublishKinds = ["publishes"];
    private static readonly string[] RaiseKinds = ["raises"];

    private static string Line(EntryPoint entry, string kind, string target) => $"{entry.Id} | {kind} | {target}";

    /// <summary>
    ///     A refusal is written <c>StoreErrors.NotPendingApproval</c> or <c>IdentityErrors.X()</c>. Where the card could not
    ///     read its key, the key is taken to be the member name.
    /// </summary>
    private static string MemberName(string target)
    {
        var member = target[(target.LastIndexOf('.') + 1)..];
        return member.EndsWith("()", StringComparison.Ordinal) ? member[..^2] : member;
    }

    private static HashSet<string> WrittenProperties(IReadOnlyList<CardEffect> effects) =>
        [.. effects.Where(e => e.Kind == "writes").Select(e => e.Target[(e.Target.LastIndexOf('.') + 1)..])];

    /// <summary>Whether the card lists the change a scenario saw. A row of a new or changed entity has the names of its properties only when changed.</summary>
    private static bool RowIsListed(IReadOnlyList<CardEffect> effects, HashSet<string> writtenProperties, ObservedRow row)
    {
        if (effects.Any(e => e.Kind is "inserts" or "upserts" && e.Target == row.Entity))
        {
            return true;
        }

        return row.State switch
        {
            "Deleted" => effects.Any(e => e.Kind == "deletes" && e.Target == row.Entity),
            "Added" => effects.Any(e => e.Kind == "writes" && e.Target.StartsWith(row.Entity + ".", StringComparison.Ordinal)),
            _ => row.Properties.All(writtenProperties.Contains)
        };
    }

    /// <summary>A row of an added entity names no property that changed, so any row of the entity proves its writes. A changed row names them.</summary>
    private static bool WriteIsSeen(List<ObservedRow> rows, string target)
    {
        var split = target.LastIndexOf('.');
        var entity = target[..split];
        var property = target[(split + 1)..];
        return rows.Exists(row => row.State == "Added" && row.Entity == entity)
               || rows.Exists(row => row.State == "Modified" && row.Properties.Contains(property));
    }
}
