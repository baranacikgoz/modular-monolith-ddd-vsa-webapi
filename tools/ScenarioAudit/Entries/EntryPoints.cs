using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using ScenarioAudit.Input;

namespace ScenarioAudit.Entries;

/// <summary>An entry point that a test can act on. <see cref="Id" /> is the id of its card, which names it in a baseline.</summary>
internal abstract record EntryPoint(string Id, string Module, Card Card)
{
    /// <summary>Whether a scenario file holds what tests saw of this entry point.</summary>
    public abstract bool Claims(RecordFile file);
}

/// <summary>
///     A request. Its card carries only the template its handler is mapped with, the groups it sits in are known to the host
///     alone, so a scenario file is its record when the host answered with its handler at a path that ends in the template.
///     A handler that is mapped with one template in two groups has two cards, and a scenario of either mapping counts for
///     both: they run the same code.
/// </summary>
internal sealed record RouteEntryPoint(string Id, string Module, Card Card, string Handler, string Verb, string Template)
    : EntryPoint(Id, Module, Card)
{
    public override bool Claims(RecordFile file) =>
        file.Handler == Handler
        && EntryNames.AsRoute(file.Entry) is { } route
        && route.Verb == Verb
        && route.Path.TrimEnd('/').EndsWith(Template.Trim('/'), StringComparison.Ordinal);
}

/// <summary>Every other kind: the recorder names it after its type, <see cref="Name" /> is that name.</summary>
internal sealed record NamedEntryPoint(string Id, string Module, Card Card, string Name) : EntryPoint(Id, Module, Card)
{
    public override bool Claims(RecordFile file) => file.Entry == Name;
}

/// <summary>The entry points of the cards, and the cards that are none.</summary>
internal sealed record EntryPointSet(
    IReadOnlyList<EntryPoint> EntryPoints,
    IReadOnlyDictionary<string, int> NotAudited,
    IReadOnlyList<string> Problems);

internal static partial class EntryPoints
{
    private const string Route = "route";
    private const string ScheduledJob = "scheduledJob";
    private const string IntegrationEventHandler = "integrationEventHandler";
    private const string RequestHandler = "requestHandler";
    private const string HubMethod = "hub";

    /// <summary>A handler that runs inside the save of the entry point that raised its event, so it is never an act of its own.</summary>
    private const string DomainEventHandler = "domainEventHandler";

    public static EntryPointSet Of(IReadOnlyList<Card> cards)
    {
        var entries = new List<EntryPoint>();
        var notAudited = new SortedDictionary<string, int>(StringComparer.Ordinal);
        var problems = new List<string>();

        foreach (var card in cards)
        {
            if (card.Kind == DomainEventHandler)
            {
                continue;
            }

            var module = card.Id.Split('.')[0];
            if (card.Kind == Route)
            {
                if (card.Route is { } route)
                {
                    var handler = TypeParameters().Replace(Plain(card.Id), string.Empty);
                    entries.Add(new RouteEntryPoint(card.Id, module, card, handler, route.Verb.ToUpperInvariant(), route.Template));
                }
                else
                {
                    problems.Add($"{card.Id} is a route card without a route.");
                }

                continue;
            }

            var name = card.Kind switch
            {
                ScheduledJob => $"sweep {Plain(card.Id)}",
                IntegrationEventHandler => $"consume {Owner(card.Id)}",
                RequestHandler => $"handle {Owner(card.Id)}",
                HubMethod => $"hub {Plain(card.Id)}",
                _ => null
            };

            if (name is null)
            {
                notAudited[card.Kind] = notAudited.GetValueOrDefault(card.Kind) + 1;
                continue;
            }

            entries.Add(new NamedEntryPoint(card.Id, module, card, name));
        }

        problems.AddRange(entries.OfType<NamedEntryPoint>().GroupBy(e => e.Name, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => $"{string.Join(" and ", group.Select(e => e.Id))} are served as the same entry point '{group.Key}'."));

        return new EntryPointSet(entries, new ReadOnlyDictionary<string, int>(notAudited), problems);
    }

    /// <summary>The same route can be mapped twice, a card of the second mapping has <c>#2</c> after its id.</summary>
    private static string Plain(string id) => id.Split('#')[0];

    /// <summary>The handler class: a card names the method of the class that runs.</summary>
    private static string Owner(string id) => Plain(id)[..Plain(id).LastIndexOf('.')];

    [GeneratedRegex("<[^<>]*>", RegexOptions.None, 1000)]
    private static partial Regex TypeParameters();
}
