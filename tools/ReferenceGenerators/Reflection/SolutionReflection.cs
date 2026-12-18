using System.Reflection;
using System.Runtime.Loader;

namespace ReferenceGenerators.Reflection;

/// <param name="Name">What <c>IModule.Name</c> says.</param>
/// <param name="Core">The module implements <c>ICoreModule</c>: it loads in every process.</param>
/// <param name="Assemblies">The assemblies named like the module: its name, or its name and a dot.</param>
internal sealed record ModuleInfo(string Name, int StartupPriority, bool Core, IReadOnlyList<string> Assemblies);

/// <summary>
///     The compiled host, read the way the host reads itself: every assembly of its output folder that is not the
///     framework's is loaded, the types are listed, and every type that implements <c>IModule</c> is created for its name. It
///     is loaded into a context of its own, resolved against the host's dependency file, so its packages never meet those of
///     this tool.
/// </summary>
internal sealed class SolutionReflection
{
    private static readonly string[] _frameworkPrefixes = ["System.", "Microsoft."];

    private SolutionReflection(
        IReadOnlyList<Assembly> assemblies,
        IReadOnlyList<Type> types,
        IReadOnlyList<ModuleInfo> modules,
        IReadOnlyList<string> problems)
    {
        Assemblies = assemblies;
        Types = types;
        Modules = modules;
        Problems = problems;
    }

    /// <summary>The assemblies of the solution: the shared kernel and every assembly that refers to it.</summary>
    public IReadOnlyList<Assembly> Assemblies { get; }

    /// <summary>Every type of those assemblies the runtime could load, nested types included.</summary>
    public IReadOnlyList<Type> Types { get; }

    public IReadOnlyList<ModuleInfo> Modules { get; }

    /// <summary>What could not be read: a reference to the host is incomplete when one of these is left.</summary>
    public IReadOnlyList<string> Problems { get; }

    public static SolutionReflection FromDirectory(string binDirectory)
    {
        if (!Directory.Exists(binDirectory))
        {
            throw new DirectoryNotFoundException($"the host's output folder {binDirectory} does not exist. Build the host first.");
        }

        var problems = new List<string>();
        var context = new HostLoadContext(binDirectory);

        var loaded = new List<Assembly>();
        foreach (var dll in Directory.EnumerateFiles(binDirectory, "*.dll").Order(StringComparer.Ordinal))
        {
            var name = Path.GetFileNameWithoutExtension(dll);
            if (_frameworkPrefixes.Any(prefix => name.StartsWith(prefix, StringComparison.Ordinal)))
            {
                continue;
            }

            try
            {
                loaded.Add(context.LoadFromAssemblyPath(dll));
            }
            catch (Exception ex) when (ex is BadImageFormatException or FileLoadException)
            {
                // A native library next to the managed ones is not an assembly of the solution.
            }
        }

        var assemblies = loaded.Where(IsSolutionAssembly).ToList();
        var types = assemblies.SelectMany(assembly => TypesOf(assembly, problems)).ToList();
        return new SolutionReflection(assemblies, types, ModulesOf(assemblies, types, problems), problems);
    }

    /// <summary>The module an assembly belongs to, by its name. Null for the shared kernel and for what no module claims.</summary>
    public string? ModuleOf(Assembly assembly)
    {
        var name = assembly.GetName().Name ?? string.Empty;
        return Modules
            .OrderByDescending(module => module.Name.Length)
            .FirstOrDefault(module => name == module.Name || name.StartsWith(module.Name + ".", StringComparison.Ordinal))?.Name;
    }

    public string? ModuleOf(Type type) => ModuleOf(type.Assembly);

    private static bool IsSolutionAssembly(Assembly assembly)
    {
        return (assembly.GetName().Name ?? string.Empty).StartsWith(PlatformTypes.SharedKernelPrefix, StringComparison.Ordinal)
               || assembly.GetReferencedAssemblies().Any(reference =>
                   (reference.Name ?? string.Empty).StartsWith(PlatformTypes.SharedKernelPrefix, StringComparison.Ordinal));
    }

    private static List<Type> TypesOf(Assembly assembly, List<string> problems)
    {
        try
        {
            return [.. assembly.GetTypes()];
        }
        catch (ReflectionTypeLoadException ex)
        {
            // Same tolerance as the host's own loader, but said out loud: a type that cannot be loaded is missing from the reference.
            problems.Add($"{assembly.GetName().Name}: {ex.Types.Count(t => t is null)} types could not be loaded ({ex.LoaderExceptions.FirstOrDefault()?.Message}).");
            return [.. ex.Types.OfType<Type>()];
        }
    }

    private static List<ModuleInfo> ModulesOf(IReadOnlyList<Assembly> assemblies, IReadOnlyList<Type> types, List<string> problems)
    {
        var modules = new List<ModuleInfo>();
        foreach (var type in types.Where(t => TypeFacts.IsConcreteClass(t) && TypeFacts.Implements(t, PlatformTypes.Module)))
        {
            try
            {
                var instance = Activator.CreateInstance(type)!;
                var name = (string)type.GetProperty("Name")!.GetValue(instance)!;
                var priority = (int)type.GetProperty("StartupPriority")!.GetValue(instance)!;
                var owned = assemblies
                    .Select(a => a.GetName().Name!)
                    .Where(a => a == name || a.StartsWith(name + ".", StringComparison.Ordinal))
                    .Order(StringComparer.Ordinal)
                    .ToList();
                modules.Add(new ModuleInfo(name, priority, TypeFacts.Implements(type, PlatformTypes.CoreModule), owned));
            }
            catch (Exception ex) when (ex is MissingMethodException or TargetInvocationException or NullReferenceException or InvalidCastException)
            {
                problems.Add($"{type.FullName}: the module could not be created to read its name ({ex.GetBaseException().Message}).");
            }
        }

        return modules.OrderBy(m => m.StartupPriority).ThenBy(m => m.Name, StringComparer.Ordinal).ToList();
    }

    /// <summary>Resolves an assembly against the host's dependency file first, then its own folder, and leaves the framework to the default context.</summary>
    private sealed class HostLoadContext : AssemblyLoadContext
    {
        private readonly string _binDirectory;
        private readonly AssemblyDependencyResolver? _resolver;

        public HostLoadContext(string binDirectory)
            : base("host", isCollectible: false)
        {
            _binDirectory = binDirectory;
            var host = Path.Combine(binDirectory, "Host.dll");
            _resolver = File.Exists(host) ? new AssemblyDependencyResolver(host) : null;
        }

        protected override Assembly? Load(AssemblyName assemblyName)
        {
            var path = _resolver?.ResolveAssemblyToPath(assemblyName);
            if (path is null && assemblyName.Name is not null)
            {
                var beside = Path.Combine(_binDirectory, assemblyName.Name + ".dll");
                path = File.Exists(beside) ? beside : null;
            }

            return path is null ? null : LoadFromAssemblyPath(path);
        }
    }
}
