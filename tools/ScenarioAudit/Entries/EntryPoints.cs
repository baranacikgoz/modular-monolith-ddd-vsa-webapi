using System.Collections.ObjectModel;
using ScenarioAudit.Input;

namespace ScenarioAudit.Entries;

/// <summary>
///     An entry point that a test can act on. <see cref="Name" /> is how a scenario file names it (<c>entry</c>), null for a
///     route whose path could not be named. <see cref="Id" /> is the id of its card, which names it in a baseline.
/// </summary>
internal sealed record EntryPoint(string Id, string Module, string Kind, string? Name, Card Card);

/// <summary>The entry points of the cards, and the cards that are none.</summary>
internal sealed record EntryPointSet(
    IReadOnlyList<EntryPoint> EntryPoints,
    IReadOnlyDictionary<string, int> NotAudited,
    IReadOnlyList<string> Problems);

internal static class EntryPoints
{
    private const string Route = "route";
    private const string ScheduledJob = "scheduledJob";
    private const string IntegrationEventHandler = "integrationEventHandler";
    private const string RequestHandler = "requestHandler";
    private const string HubMethod = "hub";

    /// <summary>A handler that runs inside the save of the entry point that raised its event, so it is never an act of its own.</summary>
    private const string DomainEventHandler = "domainEventHandler";

    public static EntryPointSet Of(IReadOnlyList<Card> cards, RoutePaths routes)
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

            var name = card.Kind switch
            {
                Route => RouteName(card, routes, problems),
                ScheduledJob => $"sweep {Plain(card.Id)}",
                IntegrationEventHandler => $"consume {Owner(card.Id)}",
                RequestHandler => $"handle {Owner(card.Id)}",
                HubMethod => $"hub {Plain(card.Id)}",
                _ => null
            };

            if (name is null && card.Kind != Route)
            {
                notAudited[card.Kind] = notAudited.GetValueOrDefault(card.Kind) + 1;
                continue;
            }

            entries.Add(new EntryPoint(card.Id, card.Id.Split('.')[0], card.Kind, name, card));
        }

        problems.AddRange(entries.Where(e => e.Name is not null).GroupBy(e => e.Name!, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => $"{string.Join(" and ", group.Select(e => e.Id))} are served as the same entry point '{group.Key}'."));

        return new EntryPointSet(entries, new ReadOnlyDictionary<string, int>(notAudited), problems);
    }

    /// <summary>The same route can be mapped twice, a card of the second mapping has <c>#2</c> after its id.</summary>
    private static string Plain(string id) => id.Split('#')[0];

    /// <summary>The handler class: a card names the method of the class that runs.</summary>
    private static string Owner(string id) => Plain(id)[..Plain(id).LastIndexOf('.')];

    private static string? RouteName(Card card, RoutePaths routes, List<string> problems)
    {
        var resolution = routes.Resolve(card);
        if (resolution.Problem is not null)
        {
            problems.Add(resolution.Problem);
            return null;
        }

        return $"{card.Route!.Verb.ToUpperInvariant()} {resolution.Path}";
    }
}
