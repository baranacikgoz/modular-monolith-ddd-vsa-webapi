using System.Reflection;

namespace ReferenceGenerators.Reflection;

/// <summary>What a type stands for in the platform's vocabulary. A type that is none of these has no business term to give.</summary>
internal enum SymbolKind
{
    DomainEvent,
    IntegrationEvent,
    InterModuleRequest
}

/// <summary>A method of the host and what its body does.</summary>
internal sealed record ScannedMethod(Type Owner, MethodBase Method, IlFacts Facts);

/// <summary>
///     The host seen as the generators need it: its types sorted into the platform's kinds, and what every method does. The
///     method bodies are read once, on the first question that needs them.
/// </summary>
internal sealed class HostModel
{
    private readonly Lazy<IReadOnlyList<ScannedMethod>> _methods;

    private HostModel(SolutionReflection solution)
    {
        Solution = solution;
        var concrete = solution.Types.Where(TypeFacts.IsConcreteClass).ToList();
        DomainEvents = concrete.Where(t => TypeFacts.Inherits(t, PlatformTypes.DomainEvent)).OrderBy(TypeFacts.DisplayName, StringComparer.Ordinal).ToList();
        IntegrationEvents = concrete.Where(t => TypeFacts.Inherits(t, PlatformTypes.IntegrationEvent)).OrderBy(TypeFacts.DisplayName, StringComparer.Ordinal).ToList();
        Requests = concrete.Where(t => TypeFacts.Implements(t, PlatformTypes.InterModuleRequest)).OrderBy(TypeFacts.DisplayName, StringComparer.Ordinal).ToList();
        _methods = new Lazy<IReadOnlyList<ScannedMethod>>(() => ScanAll(solution));
    }

    public SolutionReflection Solution { get; }

    public IReadOnlyList<Type> DomainEvents { get; }

    public IReadOnlyList<Type> IntegrationEvents { get; }

    public IReadOnlyList<Type> Requests { get; }

    public IReadOnlyList<ScannedMethod> Methods => _methods.Value;

    public static HostModel FromDirectory(string binDirectory) => new(SolutionReflection.FromDirectory(binDirectory));

    /// <summary>Wraps what is already loaded, for the tests that build their own host.</summary>
    public static HostModel Of(SolutionReflection solution) => new(solution);

    public IEnumerable<(Type Type, SymbolKind Kind)> Symbols()
    {
        return DomainEvents.Select(t => (t, SymbolKind.DomainEvent))
            .Concat(IntegrationEvents.Select(t => (t, SymbolKind.IntegrationEvent)))
            .Concat(Requests.Select(t => (t, SymbolKind.InterModuleRequest)));
    }

    /// <summary>
    ///     The types that create an object of <paramref name="target" />, by the outermost type they are written in. The type
    ///     itself is left out: a record copies itself when a <c>with</c> expression changes it.
    /// </summary>
    public IReadOnlyList<Type> CreatedBy(Type target)
    {
        return Methods
            .Where(method => method.Facts.Constructed.Any(constructor => constructor.DeclaringType == target))
            .Select(method => TypeFacts.Root(method.Owner))
            .Where(owner => owner != TypeFacts.Root(target))
            .Distinct()
            .OrderBy(TypeFacts.DisplayName, StringComparer.Ordinal)
            .ToList();
    }

    private static List<ScannedMethod> ScanAll(SolutionReflection solution)
    {
        return solution.Types
            .SelectMany(type => IlScanner.MethodsOf(type).Select(method => new ScannedMethod(type, method, IlScanner.Scan(method))))
            .ToList();
    }
}
