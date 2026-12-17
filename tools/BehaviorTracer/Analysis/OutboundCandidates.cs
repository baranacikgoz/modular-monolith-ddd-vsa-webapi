using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

internal enum CandidateKind
{
    GatewayLikeInterface,
    HttpClientUser,
    MakerOfListedObjects
}

/// <summary>
///     A type that may be a way out of the system. <paramref name="OnAnEffectPath" /> is true when an effect path list
///     already names it, or names an interface or base class it gets. <paramref name="Names" /> is the name of the type and
///     the names of the base classes and interfaces it gets: a list that names any of them speaks for the type.
/// </summary>
internal sealed record OutboundCandidate(string Type, string Project, CandidateKind Kind, bool OnAnEffectPath, IReadOnlyList<string> Names)
{
    public string Why => Kind switch
    {
        CandidateKind.GatewayLikeInterface => "an interface named like a gateway",
        CandidateKind.HttpClientUser => "a class that uses HttpClient",
        _ => "a type with a method that builds an object of a listed interface"
    };
}

/// <summary>
///     Finds the types that look like a way out of the system, so a new one cannot be added without an effect path list
///     naming it or the non-effects list saying why it is not one. Three signatures count: an interface named like a gateway
///     (<see cref="Conventions.GatewayInterfaceSuffixes" />), a class that holds an <c>HttpClient</c> or an
///     <c>IHttpClientFactory</c> as a constructor parameter, a field or a property, or that creates an <c>HttpClient</c>,
///     and a type with a method that builds and returns an object of an interface an effect path list names (a factory that
///     makes the gateway at call time, so no registration names the object). A method that only receives an <c>HttpClient</c>
///     does not count: the class that owns it does. A factory is covered by listing it with the kind <c>creates</c>.
/// </summary>
internal static class OutboundCandidates
{
    public static IReadOnlyList<OutboundCandidate> Find(IEnumerable<ProjectCompilation> projects, EffectPathList effectPaths)
    {
        var found = new Dictionary<string, OutboundCandidate>(StringComparer.Ordinal);
        foreach (var project in projects)
        {
            foreach (var tree in project.Compilation.SyntaxTrees.Where(ProgramIndex.IsAnalyzed))
            {
                var model = project.Compilation.GetSemanticModel(tree);
                foreach (var node in tree.GetRoot().DescendantNodes())
                {
                    switch (node)
                    {
                        case InterfaceDeclarationSyntax when model.GetDeclaredSymbol(node) is INamedTypeSymbol type && HasGatewayName(type):
                            Add(found, project.Name, type, CandidateKind.GatewayLikeInterface, effectPaths);
                            break;
                        case TypeDeclarationSyntax and not InterfaceDeclarationSyntax when model.GetDeclaredSymbol(node) is INamedTypeSymbol type && HoldsHttpClient(type):
                            Add(found, project.Name, type, CandidateKind.HttpClientUser, effectPaths);
                            break;
                        case MethodDeclarationSyntax method when BuildsListedObject(method, model, effectPaths):
                            if (OwnerOf(method, model) is { } maker)
                            {
                                Add(found, project.Name, maker, CandidateKind.MakerOfListedObjects, effectPaths);
                            }

                            break;
                        case BaseObjectCreationExpressionSyntax creation when IsHttpType(model.GetTypeInfo(creation).Type):
                            if (OwnerOf(creation, model) is { } owner)
                            {
                                Add(found, project.Name, owner, CandidateKind.HttpClientUser, effectPaths);
                            }

                            break;
                    }
                }
            }
        }

        return [.. found.Values];
    }

    /// <summary>
    ///     What stops the run: a candidate that no list covers, and an entry of the non-effects list the check does not need
    ///     (it names nothing that looks like a way out, or a type an effect path list already covers). A type of the same
    ///     name in the same project is reported once, whatever its type arguments.
    /// </summary>
    public static IReadOnlyList<string> Problems(IReadOnlyList<OutboundCandidate> candidates, NonEffectList nonEffects)
    {
        var problems = new List<string>();
        var open = candidates.Where(c => !c.OnAnEffectPath).ToList();

        foreach (var candidate in open
                     .Where(c => !c.Names.Any(nonEffects.Contains))
                     .DistinctBy(c => (c.Project, c.Type, c.Kind))
                     .OrderBy(c => c.Project, StringComparer.Ordinal)
                     .ThenBy(c => c.Type, StringComparer.Ordinal))
        {
            problems.Add(
                $"{candidate.Type} ({candidate.Project}) is {candidate.Why} and is neither on an effect path list nor in the non-effects list. "
                + "List the calls that leave the system in an effect path list, or add the type to the non-effects list with the reason it does not.");
        }

        var needed = open.SelectMany(c => c.Names).ToHashSet(StringComparer.Ordinal);
        var covered = candidates.Where(c => c.OnAnEffectPath).SelectMany(c => c.Names).ToHashSet(StringComparer.Ordinal);
        foreach (var entry in nonEffects.Entries.Where(e => !needed.Contains(e.Type)).OrderBy(e => e.Type, StringComparer.Ordinal))
        {
            problems.Add(covered.Contains(entry.Type)
                ? $"The non-effects entry {entry.Type} is already covered by an effect path list. Remove it from the non-effects list."
                : $"The non-effects entry {entry.Type} matches no interface named like a gateway, no class that uses HttpClient and no type that builds a listed object. Remove it.");
        }

        return problems;
    }

    private static void Add(
        Dictionary<string, OutboundCandidate> found,
        string project,
        INamedTypeSymbol type,
        CandidateKind kind,
        EffectPathList effectPaths) =>
        found.TryAdd(ProgramIndex.Key(type), new OutboundCandidate(type.Name, project, kind, IsOnAnEffectPath(type, effectPaths), NamesOf(type)));

    private static bool HasGatewayName(INamedTypeSymbol type) =>
        Conventions.GatewayInterfaceSuffixes.Any(suffix => type.Name.EndsWith(suffix, StringComparison.Ordinal));

    private static bool HoldsHttpClient(INamedTypeSymbol type) =>
        type.Constructors.Any(constructor => constructor.Parameters.Any(parameter => IsHttpType(parameter.Type)))
        || type.GetMembers().Any(member => member switch
        {
            IFieldSymbol field => IsHttpType(field.Type),
            IPropertySymbol property => IsHttpType(property.Type),
            _ => false
        });

    /// <summary>
    ///     A method that returns a listed object and creates one itself. A method that only passes on what a marked factory
    ///     built does not count: its object already has a stand-in around it.
    /// </summary>
    private static bool BuildsListedObject(MethodDeclarationSyntax method, SemanticModel model, EffectPathList effectPaths) =>
        model.GetDeclaredSymbol(method) is IMethodSymbol symbol
        && IsListedObject(symbol.ReturnType, effectPaths)
        && method.DescendantNodes().OfType<BaseObjectCreationExpressionSyntax>().Any(creation =>
            model.GetTypeInfo(creation).Type is INamedTypeSymbol created
            && created.AllInterfaces.Any(type => effectPaths.ListsType(type.Name) && !effectPaths.IsFactory(type.Name)));

    /// <summary>Whether the type is a listed interface (not a factory), or wraps one as a type argument: a task of it, a result of it.</summary>
    private static bool IsListedObject(ITypeSymbol type, EffectPathList effectPaths) =>
        type is INamedTypeSymbol named
        && ((named.TypeKind == TypeKind.Interface && effectPaths.ListsType(named.Name) && !effectPaths.IsFactory(named.Name))
            || named.TypeArguments.Any(argument => IsListedObject(argument, effectPaths)));

    private static bool IsHttpType(ITypeSymbol? type) =>
        type is { ContainingNamespace: { } ns }
        && Conventions.HttpClientTypes.Contains(type.Name)
        && ns.ToDisplayString() == Conventions.HttpNamespace;

    private static INamedTypeSymbol? OwnerOf(SyntaxNode creation, SemanticModel model) =>
        creation.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault() is { } declaration
            ? model.GetDeclaredSymbol(declaration) as INamedTypeSymbol
            : null;

    private static bool IsOnAnEffectPath(INamedTypeSymbol type, EffectPathList effectPaths) => NamesOf(type).Any(effectPaths.ListsType);

    private static List<string> NamesOf(INamedTypeSymbol type)
    {
        var names = new List<string>();
        for (var current = type; current is { SpecialType: not SpecialType.System_Object }; current = current.BaseType)
        {
            names.Add(current.Name);
        }

        names.AddRange(type.AllInterfaces.Select(i => i.Name));
        return names;
    }
}
