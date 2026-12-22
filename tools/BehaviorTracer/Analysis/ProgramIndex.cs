using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

internal sealed record ProjectCompilation(string Name, Compilation Compilation);

internal sealed record MethodBody(SyntaxNode Node, SemanticModel Model, string Project, IReadOnlyList<string> Parameters);

internal sealed record HandlerEntry(string MethodKey, string ConcreteType, EntryKind Kind);

/// <summary>The method that answers an interface member, and the class that implements the interface (the method can be inherited from a base class).</summary>
internal sealed record Implementation(string MethodKey, string ConcreteType);

/// <summary>
///     Every method body of the analyzed projects with the relations a walk needs: who handles which message, which
///     class implements which interface member, which class wraps another one of the same interface (a decorator),
///     which class declares which method, and what the persistence model stores.
/// </summary>
internal sealed class ProgramIndex
{
    private readonly Dictionary<string, MethodBody> _bodies = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<HandlerEntry>> _handlers = new(StringComparer.Ordinal);
    private readonly List<HandlerEntry> _hubMethods = [];
    private readonly Dictionary<string, List<Implementation>> _implementations = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Dictionary<string, string>> _typeMethods = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _baseOf = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<string>> _derivedFrom = new(StringComparer.Ordinal);
    private readonly HashSet<string> _concrete = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _methodType = new(StringComparer.Ordinal);
    private readonly HashSet<string> _decorators = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Dictionary<string, ITypeSymbol>> _typeArguments = new(StringComparer.Ordinal);

    private ProgramIndex()
    {
    }

    public IReadOnlyDictionary<string, MethodBody> Bodies => _bodies;

    public PersistenceModel Persistence { get; } = new();

    public ErrorKeys Errors { get; } = new();

    public IEnumerable<HandlerEntry> AllHandlers => _handlers.Values.SelectMany(list => list);

    /// <summary>The methods a client of a SignalR hub can reach: the hub's connect and disconnect and the public methods it declares.</summary>
    public IReadOnlyList<HandlerEntry> HubMethods => _hubMethods;

    public static string Key(ISymbol symbol) =>
        symbol.OriginalDefinition.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat);

    public static ProgramIndex Build(IEnumerable<ProjectCompilation> projects)
    {
        var index = new ProgramIndex();
        foreach (var project in projects)
        {
            foreach (var tree in project.Compilation.SyntaxTrees.Where(IsAnalyzed))
            {
                index.AddTree(project, tree);
            }
        }

        return index;
    }

    public bool TryGetBody(string methodKey, out MethodBody body) => _bodies.TryGetValue(methodKey, out body!);

    public string? DeclaringType(string methodKey) => _methodType.GetValueOrDefault(methodKey);

    public IReadOnlyList<Implementation> ImplementationsOf(string interfaceMemberKey) =>
        _implementations.TryGetValue(interfaceMemberKey, out var list) ? list : [];

    public IReadOnlyList<HandlerEntry> HandlersOf(string messageTypeKey) =>
        _handlers.TryGetValue(messageTypeKey, out var list) ? list : [];

    public bool IsDecorator(string typeKey) => _decorators.Contains(typeKey);

    /// <summary>What the type parameters of the generic base classes of a class stand for in it, by their names.</summary>
    public IReadOnlyDictionary<string, ITypeSymbol>? TypeArgumentsOf(string typeKey) => _typeArguments.GetValueOrDefault(typeKey);

    /// <summary>The method of that name and parameter count that a class gives, looking at its base classes in turn.</summary>
    public string? FindInHierarchy(string typeKey, string methodName, int arity)
    {
        for (var type = typeKey; type is not null; type = _baseOf.GetValueOrDefault(type))
        {
            if (_typeMethods.TryGetValue(type, out var methods) && methods.TryGetValue(MethodSlot(methodName, arity), out var found))
            {
                return found;
            }
        }

        return null;
    }

    /// <summary>Whether the class is declared in the analyzed code, not in the framework or a package.</summary>
    public bool Declares(string typeKey) => _baseOf.ContainsKey(typeKey);

    /// <summary>The classes an object of this declared class can be: the class itself and all below it, without the abstract ones.</summary>
    public IReadOnlyList<string> ConcreteClassesOf(string typeKey)
    {
        var found = new List<string>();
        var open = new Queue<string>([typeKey]);
        while (open.TryDequeue(out var type))
        {
            if (_concrete.Contains(type))
            {
                found.Add(type);
            }

            foreach (var derived in _derivedFrom.GetValueOrDefault(type, []))
            {
                open.Enqueue(derived);
            }
        }

        return found;
    }

    private static string MethodSlot(string name, int arity) => $"{name}/{arity}";

    public static bool IsAnalyzed(SyntaxTree tree) =>
        !tree.FilePath.Contains("/Migrations/", StringComparison.Ordinal) && !tree.FilePath.Contains("/obj/", StringComparison.Ordinal);

    private void AddTree(ProjectCompilation project, SyntaxTree tree)
    {
        var model = project.Compilation.GetSemanticModel(tree);
        foreach (var node in tree.GetRoot().DescendantNodes())
        {
            Persistence.Add(node, model);
            Errors.Add(node, model);
            switch (node)
            {
                case MethodDeclarationSyntax or AccessorDeclarationSyntax or ConstructorDeclarationSyntax
                    when model.GetDeclaredSymbol(node) is IMethodSymbol method:
                    AddBody(project.Name, node, model, method);
                    break;
                case ClassDeclarationSyntax or RecordDeclarationSyntax when model.GetDeclaredSymbol(node) is INamedTypeSymbol type:
                    AddType(type);
                    break;
            }
        }
    }

    // A declaration without a body (interface member, abstract method, auto-property accessor, partial declaration) is
    // not a body: indexing it would make a call look resolved to code that does nothing, and a partial declaration
    // could replace the body of its other half.
    private static bool HasBody(SyntaxNode node) => node switch
    {
        MethodDeclarationSyntax method => method.Body is not null || method.ExpressionBody is not null,
        AccessorDeclarationSyntax accessor => accessor.Body is not null || accessor.ExpressionBody is not null,
        ConstructorDeclarationSyntax constructor => constructor.Body is not null || constructor.ExpressionBody is not null,
        _ => false
    };

    private void AddBody(string project, SyntaxNode node, SemanticModel model, IMethodSymbol method)
    {
        if (!HasBody(node))
        {
            return;
        }

        var parameters = method.Parameters.Select(p => p.Name).ToList();
        if (method.MethodKind == MethodKind.PropertySet)
        {
            parameters.Add("value");
        }

        var key = Key(method);
        _bodies[key] = new MethodBody(node, model, project, parameters);
        _methodType[key] = Key(method.ContainingType);

        var declared = GetOrAdd(_typeMethods, Key(method.ContainingType));
        declared[MethodSlot(method.Name, method.Parameters.Length)] = key;
    }

    private void AddType(INamedTypeSymbol type)
    {
        // The parts of a partial class are met one by one and name the same base.
        if (type.BaseType is { } baseType && _baseOf.TryAdd(Key(type), Key(baseType)))
        {
            GetOrAdd(_derivedFrom, Key(baseType)).Add(Key(type));
        }

        if (type.IsAbstract)
        {
            return;
        }

        _concrete.Add(Key(type));
        AddTypeArguments(type);

        if (WrapsItsOwnInterface(type))
        {
            _decorators.Add(Key(type));
        }

        AddHandlers(type);
        AddHubMethods(type);
        AddImplementations(type);
    }

    private void AddTypeArguments(INamedTypeSymbol type)
    {
        for (var parent = type.BaseType; parent is not null; parent = parent.BaseType)
        {
            for (var i = 0; i < parent.TypeArguments.Length; i++)
            {
                if (!_typeArguments.TryGetValue(Key(type), out var arguments))
                {
                    _typeArguments[Key(type)] = arguments = new Dictionary<string, ITypeSymbol>(StringComparer.Ordinal);
                }

                arguments.TryAdd(parent.OriginalDefinition.TypeParameters[i].Name, parent.TypeArguments[i]);
            }
        }
    }

    // A client reaches every public method a hub declares, the ones of a base class of its own included, and the platform
    // calls OnConnectedAsync and OnDisconnectedAsync on it. The base class Hub declares none of them with a body the tracer reads.
    private void AddHubMethods(INamedTypeSymbol type)
    {
        if (!IsHub(type))
        {
            return;
        }

        for (var owner = type; owner is not null && !IsHubBase(owner); owner = owner.BaseType)
        {
            foreach (var method in owner.GetMembers().OfType<IMethodSymbol>())
            {
                if (method is { MethodKind: MethodKind.Ordinary, DeclaredAccessibility: Accessibility.Public, IsStatic: false, IsAbstract: false }
                    && method.DeclaringSyntaxReferences.Length > 0
                    && !_hubMethods.Exists(h => h.MethodKey == Key(method) && h.ConcreteType == Key(type)))
                {
                    _hubMethods.Add(new HandlerEntry(Key(method), Key(type), EntryKind.Hub));
                }
            }
        }
    }

    private static bool IsHub(INamedTypeSymbol type)
    {
        for (var parent = type.BaseType; parent is not null; parent = parent.BaseType)
        {
            if (IsHubBase(parent))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsHubBase(INamedTypeSymbol type) =>
        type.Name == Conventions.HubBase && type.ContainingNamespace?.ToDisplayString() == Conventions.HubNamespace;

    private static bool WrapsItsOwnInterface(INamedTypeSymbol type)
    {
        var injected = type.Constructors.SelectMany(c => c.Parameters).Select(p => p.Type.OriginalDefinition).ToList();
        return type.AllInterfaces.Any(i => injected.Any(t => SymbolEqualityComparer.Default.Equals(t, i.OriginalDefinition)));
    }

    private void AddHandlers(INamedTypeSymbol type)
    {
        for (var parent = type.BaseType; parent is not null; parent = parent.BaseType)
        {
            if (!Conventions.HandlerBases.TryGetValue(parent.Name, out var kind) || FindHandlerMethod(type) is not { } entry)
            {
                continue;
            }

            var list = GetOrAdd(_handlers, Key(parent.TypeArguments[0]));
            if (!list.Exists(h => h.MethodKey == Key(entry) && h.ConcreteType == Key(type)))
            {
                list.Add(new HandlerEntry(Key(entry), Key(type), kind));
            }
        }
    }

    private static IMethodSymbol? FindHandlerMethod(INamedTypeSymbol type)
    {
        for (var owner = type; owner is not null; owner = owner.BaseType)
        {
            var entry = owner.GetMembers().OfType<IMethodSymbol>().FirstOrDefault(m =>
                Conventions.HandlerMethods.Contains(m.Name) && !m.IsAbstract && m.DeclaringSyntaxReferences.Length > 0);
            if (entry is not null)
            {
                return entry;
            }
        }

        return null;
    }

    private void AddImplementations(INamedTypeSymbol type)
    {
        foreach (var member in type.AllInterfaces.SelectMany(i => i.GetMembers().OfType<IMethodSymbol>()))
        {
            if (type.FindImplementationForInterfaceMember(member) is IMethodSymbol implementation)
            {
                var list = GetOrAdd(_implementations, Key(member));
                var entry = new Implementation(Key(implementation), Key(type));
                if (!list.Contains(entry))
                {
                    list.Add(entry);
                }
            }
        }
    }

    private static List<T> GetOrAdd<T>(Dictionary<string, List<T>> map, string key)
    {
        if (!map.TryGetValue(key, out var list))
        {
            map[key] = list = [];
        }

        return list;
    }

    private static Dictionary<string, string> GetOrAdd(Dictionary<string, Dictionary<string, string>> map, string key)
    {
        if (!map.TryGetValue(key, out var inner))
        {
            map[key] = inner = new Dictionary<string, string>(StringComparer.Ordinal);
        }

        return inner;
    }
}
