using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

internal enum CandidateKind
{
    GatewayLikeInterface,
    WayOutTypeUser,
    MakerOfMarkedObjects
}

/// <summary>
///     A type that may be a way out of the system. <paramref name="BehindAMark" /> is true when the type, or an interface or
///     base class it gets, is marked as one. <paramref name="Names" /> is the full name of the type and of the base classes
///     and interfaces it gets: the non-effects list speaks for the type when it names any of them.
///     <paramref name="Uses" /> says what a user of a way out type uses.
/// </summary>
internal sealed record OutboundCandidate(
    string Type,
    string Project,
    CandidateKind Kind,
    bool BehindAMark,
    IReadOnlyList<string> Names,
    string? Uses = null)
{
    public string Why => Kind switch
    {
        CandidateKind.GatewayLikeInterface => "an interface named like a gateway",
        CandidateKind.WayOutTypeUser => $"a class that uses {Uses}",
        _ => "a type with a method that builds an object of a marked interface"
    };
}

/// <summary>What the check saw: the candidates, and the packages whose types the code uses without listing them.</summary>
internal sealed record OutboundScan(IReadOnlyList<OutboundCandidate> Candidates, IReadOnlyDictionary<string, string> UnlistedPackages);

/// <summary>
///     Finds the types that look like a way out of the system, so a new one cannot be added without being marked or the
///     non-effects list saying why it is not one. Three signatures count: an interface named like a gateway
///     (<see cref="Conventions.GatewayInterfaceSuffixes" />); a class that holds, creates or calls a type that reaches
///     outside, which is a network type of the framework (<see cref="Conventions.NetworkTypes" />) or a type of a package
///     that says <c>LeavesSystem="true"</c>; and a type with a method that builds and returns an object of a marked
///     interface (a factory that makes the gateway at call time, so no registration names the object). A factory is covered
///     by marking it <c>[OutboundFactory]</c>.
///     <para>
///         A call on a marked type is no such use: the call itself is an effect. An extension method is how a package is
///         set up and not how a class holds a way out, so it does not count either; the object it is called on does.
///     </para>
/// </summary>
internal sealed class OutboundCandidates(OutboundMarks marks, PackageList packages, PackageOfAssembly packageOf)
{
    public OutboundScan Find(IEnumerable<ProjectCompilation> projects)
    {
        var found = new Dictionary<(string Type, CandidateKind Kind), OutboundCandidate>();
        var unlisted = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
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
                            Add(found, project.Name, type, CandidateKind.GatewayLikeInterface);
                            break;
                        case MethodDeclarationSyntax method when BuildsMarkedObject(method, model):
                            if (OwnerOf(method, model) is { } maker)
                            {
                                Add(found, project.Name, maker, CandidateKind.MakerOfMarkedObjects);
                            }

                            break;
                    }

                    foreach (var used in UsedBy(node, model))
                    {
                        if (OwnerOf(node, model) is not { } owner || owner.TypeKind == TypeKind.Interface)
                        {
                            continue;
                        }

                        if (packageOf(project.Compilation, used.ContainingAssembly) is { } package && !packages.Lists(package))
                        {
                            unlisted.TryAdd(package, $"{FullName(used)} in {FullName(owner)}");
                        }

                        if (WayOutUsedAs(project.Compilation, used) is { } what)
                        {
                            Add(found, project.Name, owner, CandidateKind.WayOutTypeUser, what);
                        }
                    }
                }
            }
        }

        return new OutboundScan([.. found.Values], unlisted);
    }

    /// <summary>
    ///     What stops the run: a candidate that is neither behind a mark nor in the non-effects list, an entry of that list
    ///     the check does not need, and a package that does not say whether it leaves the system.
    /// </summary>
    public IReadOnlyList<string> Problems(OutboundScan scan, NonEffectList nonEffects)
    {
        var problems = packages.Unclassified
            .Order(StringComparer.Ordinal)
            .Select(package => $"The package {package} does not say whether it leaves the system. Set LeavesSystem on its line of {PackageList.FileName}.")
            .ToList();

        problems.AddRange(scan.UnlistedPackages.Select(p =>
            $"The code uses {p.Value}, of the package {p.Key}, which {PackageList.FileName} does not list. List it there and set LeavesSystem."));

        var open = scan.Candidates.Where(c => !c.BehindAMark).ToList();
        foreach (var candidate in open
                     .Where(c => !c.Names.Any(nonEffects.Contains))
                     .DistinctBy(c => (c.Project, c.Names[0], c.Kind))
                     .OrderBy(c => c.Project, StringComparer.Ordinal)
                     .ThenBy(c => c.Type, StringComparer.Ordinal))
        {
            problems.Add(
                $"{candidate.Names[0]} ({candidate.Project}) is {candidate.Why} and is neither behind an interface marked [Outbound] nor in the non-effects list. "
                + "Mark the interface it is reached through, or add the type to the non-effects list with the reason it does not leave the system.");
        }

        var needed = open.SelectMany(c => c.Names).ToHashSet(StringComparer.Ordinal);
        var covered = scan.Candidates.Where(c => c.BehindAMark).SelectMany(c => c.Names).ToHashSet(StringComparer.Ordinal);
        foreach (var entry in nonEffects.Entries.Where(e => !needed.Contains(e.Type)).OrderBy(e => e.Type, StringComparer.Ordinal))
        {
            problems.Add(covered.Contains(entry.Type)
                ? $"The non-effects entry {entry.Type} is already behind a mark. Remove it from the non-effects list."
                : $"The non-effects entry {entry.Type} matches no interface named like a gateway, no user of a way out type and no type that builds a marked object. Remove it.");
        }

        return problems;
    }

    // The types a node holds (a field, a property, a constructor parameter), creates or calls, their type arguments included.
    private static IEnumerable<INamedTypeSymbol> UsedBy(SyntaxNode node, SemanticModel model)
    {
        ITypeSymbol? used = node switch
        {
            FieldDeclarationSyntax field => model.GetTypeInfo(field.Declaration.Type).Type,
            PropertyDeclarationSyntax property => model.GetTypeInfo(property.Type).Type,
            ParameterSyntax { Type: { } type, Parent.Parent: ConstructorDeclarationSyntax or TypeDeclarationSyntax } => model.GetTypeInfo(type).Type,
            BaseObjectCreationExpressionSyntax creation => model.GetTypeInfo(creation).Type,
            InvocationExpressionSyntax call when model.GetSymbolInfo(call).Symbol is IMethodSymbol { ReducedFrom: null } method => method.ContainingType,
            _ => null
        };

        return used is null ? [] : Parts(used);
    }

    private static IEnumerable<INamedTypeSymbol> Parts(ITypeSymbol type) =>
        type is INamedTypeSymbol named ? named.TypeArguments.SelectMany(Parts).Prepend(named) : [];

    // What the type is as a way out, null when it is none: an exception, an enum or an attribute carries nothing anywhere,
    // and a marked type shows its own calls.
    private string? WayOutUsedAs(Compilation compilation, INamedTypeSymbol type)
    {
        if (type.TypeKind == TypeKind.Enum || IsDerivedFrom(type, "Exception") || IsDerivedFrom(type, "Attribute") || marks.IsMarked(type))
        {
            return null;
        }

        var space = type.ContainingNamespace?.ToDisplayString();
        if (space is not null && Conventions.NetworkTypes.Contains($"{space}.{type.Name}"))
        {
            return $"{space}.{type.Name}";
        }

        return packageOf(compilation, type.ContainingAssembly) is { } package && packages.LeavesSystem(package)
            ? $"{type.Name} of the package {package}"
            : null;
    }

    private static bool IsDerivedFrom(INamedTypeSymbol type, string name)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.Name == name && current.ContainingNamespace?.ToDisplayString() == "System")
            {
                return true;
            }
        }

        return false;
    }

    private void Add(
        Dictionary<(string Type, CandidateKind Kind), OutboundCandidate> found,
        string project,
        INamedTypeSymbol type,
        CandidateKind kind,
        string? uses = null) =>
        found.TryAdd(
            (ProgramIndex.Key(type), kind),
            new OutboundCandidate(type.Name, project, kind, IsBehindAMark(type), NamesOf(type), uses));

    private static bool HasGatewayName(INamedTypeSymbol type) =>
        Conventions.GatewayInterfaceSuffixes.Any(suffix => type.Name.EndsWith(suffix, StringComparison.Ordinal));

    /// <summary>
    ///     A method that returns a marked object and creates one itself. A method that only passes on what a marked factory
    ///     built does not count: its object already has a stand-in around it.
    /// </summary>
    private bool BuildsMarkedObject(MethodDeclarationSyntax method, SemanticModel model) =>
        model.GetDeclaredSymbol(method) is IMethodSymbol symbol
        && IsMarkedObject(symbol.ReturnType)
        && method.DescendantNodes().OfType<BaseObjectCreationExpressionSyntax>().Any(creation =>
            model.GetTypeInfo(creation).Type is INamedTypeSymbol created && created.AllInterfaces.Any(marks.IsMarked));

    /// <summary>Whether the type is a marked interface, or wraps one as a type argument: a task of it, a result of it.</summary>
    private bool IsMarkedObject(ITypeSymbol type) =>
        type is INamedTypeSymbol named
        && ((named.TypeKind == TypeKind.Interface && marks.IsMarked(named)) || named.TypeArguments.Any(IsMarkedObject));

    private static INamedTypeSymbol? OwnerOf(SyntaxNode node, SemanticModel model) =>
        node.AncestorsAndSelf().OfType<TypeDeclarationSyntax>().FirstOrDefault() is { } declaration
            ? model.GetDeclaredSymbol(declaration) as INamedTypeSymbol
            : null;

    private bool IsBehindAMark(INamedTypeSymbol type) =>
        Lineage(type).Any(t => marks.IsMarked(t) || OutboundMarks.IsFactory(t));

    private static List<string> NamesOf(INamedTypeSymbol type) => Lineage(type).Select(FullName).ToList();

    private static IEnumerable<INamedTypeSymbol> Lineage(INamedTypeSymbol type)
    {
        for (var current = type; current is { SpecialType: not SpecialType.System_Object }; current = current.BaseType)
        {
            yield return current;
        }

        foreach (var contract in type.AllInterfaces)
        {
            yield return contract;
        }
    }

    // The namespace and the name, without type parameters.
    private static string FullName(INamedTypeSymbol type)
    {
        if (type.ContainingType is { } outer)
        {
            return $"{FullName(outer)}.{type.Name}";
        }

        return type.ContainingNamespace is { IsGlobalNamespace: false } space ? $"{space.ToDisplayString()}.{type.Name}" : type.Name;
    }
}
