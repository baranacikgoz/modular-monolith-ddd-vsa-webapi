using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BehaviorTracer.Analysis;

/// <summary>Who deletes a dependent along with its principal.</summary>
internal enum Cascade
{
    None,

    /// <summary>The change tracker, when the code removes the principal.</summary>
    Tracker,

    /// <summary>The database too, whatever statement removes the principal.</summary>
    Database
}

/// <summary>A row that lives with a row of another type. <see cref="Cascade" /> says whether it is deleted with it.</summary>
internal sealed record Dependent(string Key, string Name, Cascade Cascade)
{
    public bool Cascades => Cascade != Cascade.None;
}

/// <summary>The member of an entity under which a value lives.</summary>
internal readonly record struct Holder(string Entity, string Member);

/// <summary>
///     What the object-relational mapper stores, read from the mapping in the code: the entities of the sets and the
///     configurations, the dependents a relationship gives a principal, and the values an entity owns or holds as a complex
///     property, which are part of its row. A relationship that the code leaves to a naming convention of the mapper is not
///     seen.
/// </summary>
internal sealed class PersistenceModel
{
    private readonly HashSet<string> _rows = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Dictionary<string, Dependent>> _dependents = new(StringComparer.Ordinal);
    // A value type, with every member that holds it: the type that declares the member and its name.
    private readonly Dictionary<string, HashSet<(string OwnerKey, Holder Holder)>> _values = new(StringComparer.Ordinal);

    /// <summary>The type that a member holds: the element of a collection, the value of a nullable, the type itself.</summary>
    public static ITypeSymbol Held(ITypeSymbol type)
    {
        if (type is IArrayTypeSymbol array)
        {
            return Held(array.ElementType);
        }

        if (type is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable)
        {
            return nullable.TypeArguments[0];
        }

        if (type.SpecialType == SpecialType.System_String || type is not INamedTypeSymbol named)
        {
            return type;
        }

        var enumerable = named.AllInterfaces.Prepend(named)
            .FirstOrDefault(i => i.OriginalDefinition.SpecialType == SpecialType.System_Collections_Generic_IEnumerable_T);
        return enumerable is null ? type : enumerable.TypeArguments[0];
    }

    public bool IsRow(ITypeSymbol? type) => SelfAndBases(type).Any(t => _rows.Contains(ProgramIndex.Key(t)));

    /// <summary>A value that an entity owns or holds as a complex property: it is stored as part of its owner.</summary>
    public bool IsValue(ITypeSymbol type) => SelfAndBases(type).Any(t => _values.ContainsKey(ProgramIndex.Key(t)));

    /// <summary>
    ///     The entity member a value of this type lives under, where the mapping leaves no choice. A value that another
    ///     value holds lives under the member of the entity that holds that one.
    /// </summary>
    public Holder? OnlyHolderOf(ITypeSymbol type)
    {
        var found = new HashSet<Holder>();
        CollectHolders(ProgramIndex.Key(type), found, new HashSet<string>(StringComparer.Ordinal));
        return found.Count == 1 ? found.First() : null;
    }

    private void CollectHolders(string valueKey, HashSet<Holder> found, HashSet<string> seen)
    {
        if (!seen.Add(valueKey))
        {
            return;
        }

        foreach (var (ownerKey, holder) in _values.GetValueOrDefault(valueKey) ?? [])
        {
            if (_values.ContainsKey(ownerKey))
            {
                CollectHolders(ownerKey, found, seen);
            }
            else
            {
                found.Add(holder);
            }
        }
    }

    /// <summary>The dependent that a member of <paramref name="principal" /> holding <paramref name="held" /> stands for, if it is one.</summary>
    public Dependent? DependentOf(ITypeSymbol principal, ITypeSymbol held)
    {
        var key = ProgramIndex.Key(held);
        foreach (var owner in SelfAndBases(principal))
        {
            if (_dependents.TryGetValue(ProgramIndex.Key(owner), out var dependents) && dependents.TryGetValue(key, out var dependent))
            {
                return dependent;
            }
        }

        return null;
    }

    /// <summary>The names of the rows that are deleted together with a row of this type, the dependents of its dependents included.</summary>
    public IReadOnlyList<string> DeletedWith(ITypeSymbol row) => Cascaded(SelfAndBases(row).Select(ProgramIndex.Key), d => d.Cascades);

    /// <summary>The same for a statement that goes past the change tracker: only what the database deletes by itself.</summary>
    public IReadOnlyList<string> DeletedByTheDatabaseWith(ITypeSymbol row) =>
        Cascaded(SelfAndBases(row).Select(ProgramIndex.Key), d => d.Cascade == Cascade.Database);

    private List<string> Cascaded(IEnumerable<string> rowKeys, Func<Dependent, bool> goesToo)
    {
        var open = new Queue<string>(rowKeys);
        var seen = new HashSet<string>(open, StringComparer.Ordinal);
        var names = new SortedSet<string>(StringComparer.Ordinal);
        while (open.TryDequeue(out var key))
        {
            foreach (var dependent in _dependents.GetValueOrDefault(key)?.Values.Where(goesToo) ?? [])
            {
                if (seen.Add(dependent.Key))
                {
                    names.Add(dependent.Name);
                    open.Enqueue(dependent.Key);
                }
            }
        }

        return [.. names];
    }

    public void Add(SyntaxNode node, SemanticModel model)
    {
        switch (node)
        {
            case PropertyDeclarationSyntax property
                when model.GetDeclaredSymbol(property)?.Type is INamedTypeSymbol { Name: Conventions.DbSetType, TypeArguments: [var entity] }:
                AddRow(entity);
                break;
            case ClassDeclarationSyntax when model.GetDeclaredSymbol(node) is INamedTypeSymbol type:
                foreach (var configuration in type.AllInterfaces.Where(i => i.Name == Conventions.EntityConfigurationInterface && IsOfTheMapper(i)))
                {
                    AddRow(configuration.TypeArguments[0]);
                }

                break;
            case InvocationExpressionSyntax call when MethodResolver.TargetOf(call, model) is { } method && IsOfTheMapper(method.ContainingType):
                AddMapping(call, method, model);
                break;
        }
    }

    // The builder is typed by what it configures (the last type argument), the call by what the navigation leads to.
    private void AddMapping(InvocationExpressionSyntax call, IMethodSymbol method, SemanticModel model)
    {
        if (method.Name == Conventions.EntityMethod && method.TypeArguments is [var entity])
        {
            AddRow(entity);
            return;
        }

        if (method.TypeArguments.Length == 0 || method.ContainingType.TypeArguments.Length == 0)
        {
            return;
        }

        var configured = method.ContainingType.TypeArguments[^1];
        var related = Held(method.TypeArguments[0]);
        var chain = Chain(call).ToList();
        bool Then(string name) => chain.Exists(c => Called(c) == name);

        switch (method.Name)
        {
            case Conventions.PropertyMethod when Then(Conventions.ConversionMethod):
                AddConvertedValue(configured, related, MemberName(call, model));
                break;
            case Conventions.OwnsOne or Conventions.OwnsMany or Conventions.ComplexProperty:
                AddValue(configured, related, MemberName(call, model));
                break;
            case Conventions.HasMany when Then(Conventions.WithOne):
                AddDependent(configured, related, CascadeOf(chain, model));
                break;
            case Conventions.HasOne when Then(Conventions.WithMany):
                AddDependent(related, configured, CascadeOf(chain, model));
                break;
            case Conventions.HasOne when Then(Conventions.WithOne) && ForeignKeyOwner(chain, model) is { } dependent:
                var principal = SymbolEqualityComparer.Default.Equals(dependent.OriginalDefinition, related.OriginalDefinition) ? configured : related;
                AddDependent(principal, dependent, CascadeOf(chain, model));
                break;
        }
    }

    private void AddValue(ITypeSymbol owner, ITypeSymbol value, string? member)
    {
        AddRow(owner);
        AddRow(value);
        var key = ProgramIndex.Key(value);
        if (!_values.TryGetValue(key, out var holders))
        {
            _values[key] = holders = [];
        }

        if (member is not null)
        {
            holders.Add((ProgramIndex.Key(owner), new Holder(owner.Name, member)));
        }
    }

    // A value the mapping converts into one column (json, for one) is part of the row of its entity, like an owned value:
    // a change of it is a change of the member that holds it. Only a concrete type of the application counts: a type of the
    // framework (the entry of a dictionary) or a base type (an event envelope) would make every object of it a stored value.
    private void AddConvertedValue(ITypeSymbol owner, ITypeSymbol value, string? member)
    {
        if (member is null
            || value.IsAbstract
            || value.TypeKind is not (TypeKind.Class or TypeKind.Struct)
            || !value.Locations.Any(location => location.IsInSource))
        {
            return;
        }

        AddRow(owner);
        var key = ProgramIndex.Key(value);
        if (!_values.TryGetValue(key, out var holders))
        {
            _values[key] = holders = [];
        }

        holders.Add((ProgramIndex.Key(owner), new Holder(owner.Name, member)));
    }

    // The member a mapping call names, by a lambda (x => x.Profile) or by its name.
    private static string? MemberName(InvocationExpressionSyntax call, SemanticModel model) =>
        call.ArgumentList.Arguments.FirstOrDefault()?.Expression switch
        {
            LambdaExpressionSyntax { ExpressionBody: MemberAccessExpressionSyntax access } => access.Name.Identifier.Text,
            { } argument => model.GetConstantValue(argument).Value as string,
            null => null
        };

    private void AddRow(ITypeSymbol type)
    {
        if (type.TypeKind != TypeKind.TypeParameter)
        {
            _rows.Add(ProgramIndex.Key(type));
        }
    }

    private void AddDependent(ITypeSymbol principal, ITypeSymbol dependent, Cascade cascade)
    {
        AddRow(principal);
        AddRow(dependent);
        var key = ProgramIndex.Key(principal);
        if (!_dependents.TryGetValue(key, out var dependents))
        {
            _dependents[key] = dependents = new Dictionary<string, Dependent>(StringComparer.Ordinal);
        }

        dependents[ProgramIndex.Key(dependent)] = new Dependent(ProgramIndex.Key(dependent), dependent.Name, cascade);
    }

    // The calls made on what a call returns: HasMany(..).WithOne(..).HasForeignKey(..).OnDelete(..).
    private static IEnumerable<InvocationExpressionSyntax> Chain(InvocationExpressionSyntax call)
    {
        for (var node = call; node.Parent is MemberAccessExpressionSyntax { Parent: InvocationExpressionSyntax next }; node = next)
        {
            yield return next;
        }
    }

    private static string? Called(InvocationExpressionSyntax call) =>
        call.Expression is MemberAccessExpressionSyntax access ? access.Name.Identifier.Text : null;

    private static ITypeSymbol? ForeignKeyOwner(List<InvocationExpressionSyntax> chain, SemanticModel model) =>
        chain.Where(c => Called(c) == Conventions.HasForeignKey)
            .Select(c => MethodResolver.TargetOf(c, model)?.TypeArguments.FirstOrDefault())
            .FirstOrDefault(t => t is not null);

    // What the mapper does when the code says nothing: a required relationship cascades, an optional one does not.
    private static Cascade CascadeOf(List<InvocationExpressionSyntax> chain, SemanticModel model)
    {
        var behavior = chain.Find(c => Called(c) == Conventions.OnDelete)?.ArgumentList.Arguments.FirstOrDefault()?.Expression;
        if (behavior is MemberAccessExpressionSyntax named)
        {
            return Named(named.Name.Identifier.Text);
        }

        var optional = chain.Exists(c => Called(c) == Conventions.IsRequired
                                         && c.ArgumentList.Arguments is [{ Expression: var argument }]
                                         && model.GetConstantValue(argument).Value is false);
        var key = chain.Find(c => Called(c) == Conventions.HasForeignKey)?.ArgumentList.Arguments.FirstOrDefault()?.Expression;
        return optional || (key is LambdaExpressionSyntax { ExpressionBody: { } body } && IsNullable(model.GetTypeInfo(body).Type))
            ? Cascade.None
            : Cascade.Database;
    }

    private static Cascade Named(string deleteBehavior)
    {
        if (deleteBehavior == Conventions.DatabaseCascade)
        {
            return Cascade.Database;
        }

        return Conventions.TrackerCascades.Contains(deleteBehavior) ? Cascade.Tracker : Cascade.None;
    }

    private static bool IsNullable(ITypeSymbol? type) =>
        type is { NullableAnnotation: NullableAnnotation.Annotated } or INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T };

    private static bool IsOfTheMapper(INamedTypeSymbol type) =>
        type.ContainingNamespace?.ToDisplayString().StartsWith(Conventions.MapperNamespace, StringComparison.Ordinal) == true;

    public static bool IsOrDerivesFrom(ITypeSymbol type, ITypeSymbol ancestor) =>
        SelfAndBases(type).Any(t => SymbolEqualityComparer.Default.Equals(t.OriginalDefinition, ancestor.OriginalDefinition));

    private static IEnumerable<ITypeSymbol> SelfAndBases(ITypeSymbol? type)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            yield return current;
        }
    }
}
