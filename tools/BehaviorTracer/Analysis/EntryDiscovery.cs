using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

/// <summary>Where a behavior starts: a route that the host maps, a recurring job, a handler of a message, or a method of a SignalR hub.</summary>
internal sealed record EntryPoint(EntryKind Kind, string Id, string MethodKey, string? ConcreteType, RouteInfo? Route, ScheduleInfo? Schedule);

internal sealed record DiscoveredEntries(IReadOnlyList<EntryPoint> Entries, IReadOnlyList<UnresolvedRegistration> UnresolvedRegistrations);

/// <summary>
///     Entry points come from the registrations themselves, never from a naming habit of the endpoint files: a route
///     is every <c>MapGet</c>, <c>MapPost</c>, <c>MapPut</c>, <c>MapPatch</c> and <c>MapDelete</c> call, a handler is
///     every class on a handler base, a recurring job is every <c>AddOrUpdate</c> registration (see
///     <see cref="ScheduledJobDiscovery" />), and a hub method is every public method a SignalR hub declares, its connect
///     and disconnect included. A registration whose handler is not a method with a body the tracer can
///     read is reported, not skipped, so a card cannot be missing without anyone knowing.
/// </summary>
internal static class EntryDiscovery
{
    public static DiscoveredEntries Find(ProgramIndex index)
    {
        var entries = new List<EntryPoint>();
        var unresolved = new List<UnresolvedRegistration>();
        var ids = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var body in index.Bodies.Values)
        {
            foreach (var registration in body.Node.DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                AddRoute(index, body, registration, ids, entries, unresolved);
                ScheduledJobDiscovery.Add(index, body, registration, ids, entries, unresolved);
            }
        }

        foreach (var handler in index.AllHandlers.DistinctBy(h => (h.MethodKey, h.ConcreteType)))
        {
            // A consumer is named by its class, also where it inherits the method: the recorder names it that way.
            var method = MethodName(handler.MethodKey);
            var id = $"{handler.ConcreteType}{method[method.LastIndexOf('.')..]}";
            entries.Add(new EntryPoint(handler.Kind, UniqueId(id, ids), handler.MethodKey, handler.ConcreteType, null, null));
        }

        foreach (var method in index.HubMethods.DistinctBy(h => (h.MethodKey, h.ConcreteType)))
        {
            entries.Add(new EntryPoint(EntryKind.Hub, UniqueId(MethodName(method.MethodKey), ids), method.MethodKey, method.ConcreteType, null, null));
        }

        return new DiscoveredEntries(entries, unresolved);
    }

    public static string MethodName(string methodKey) => methodKey.Split('(')[0];

    private static void AddRoute(
        ProgramIndex index,
        MethodBody owner,
        InvocationExpressionSyntax registration,
        Dictionary<string, int> ids,
        List<EntryPoint> entries,
        List<UnresolvedRegistration> unresolved)
    {
        if (registration.Expression is not MemberAccessExpressionSyntax access
            || !Conventions.RouteMethods.TryGetValue(access.Name.Identifier.Text, out var verb)
            || registration.ArgumentList.Arguments.Count < 2)
        {
            return;
        }

        var arguments = registration.ArgumentList.Arguments;
        var template = owner.Model.GetConstantValue(arguments[0].Expression).Value as string ?? string.Empty;
        var where = $"{verb} {template} in {MethodName(Describe(owner, registration))}";

        var info = owner.Model.GetSymbolInfo(arguments[1].Expression);
        var handler = (info.Symbol ?? info.CandidateSymbols.FirstOrDefault()) as IMethodSymbol;
        if (handler is null)
        {
            unresolved.Add(new UnresolvedRegistration(where, "the handler is not a method group"));
            return;
        }

        if (handler.MethodKind == MethodKind.AnonymousFunction)
        {
            unresolved.Add(new UnresolvedRegistration(where, "the handler is a lambda; map a named method so its behavior can be read"));
            return;
        }

        var key = ProgramIndex.Key(handler);
        if (!index.TryGetBody(key, out _))
        {
            unresolved.Add(new UnresolvedRegistration(where, "the handler has no body in the analyzed projects"));
            return;
        }

        entries.Add(new EntryPoint(EntryKind.Route, UniqueId(MethodName(key), ids), key, index.DeclaringType(key), new RouteInfo(verb, template), null));
    }

    public static string Describe(MethodBody owner, SyntaxNode node) =>
        owner.Model.GetEnclosingSymbol(node.SpanStart) is { } symbol ? ProgramIndex.Key(symbol) : "(unknown)";

    // The same handler can be mapped twice; each registration is a card of its own and ids stay unique.
    public static string UniqueId(string id, Dictionary<string, int> ids)
    {
        ids.TryGetValue(id, out var seen);
        ids[id] = seen + 1;
        return seen == 0 ? id : $"{id}#{seen + 1}";
    }
}
