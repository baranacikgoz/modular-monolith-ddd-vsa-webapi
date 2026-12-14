using System.Reflection;

namespace Common.Tests.Architecture;

/// <summary>
/// Discovers every module and shared-kernel assembly present in this test run's output
/// directory, so architecture tests scale to a new module automatically instead of hardcoding
/// module name lists. (<see cref="ModuleBoundaryTests"/> used to hardcode
/// <c>["IAM", "Products", "Notifications"]</c> and silently missed any new module.)
/// </summary>
internal static class SolutionAssemblies
{
    private static readonly string[] _excludedPrefixes =
    [
        "System.", "Microsoft.", "netstandard", "testhost", "xunit", "NetArchTest",
        "NSubstitute", "Bogus", "Castle.", "Newtonsoft", "Npgsql", "MassTransit",
        "Serilog", "OpenTelemetry", "FluentValidation", "Quartz", "Hangfire",
        "Respawn", "Testcontainers", "Docker", "Polly", "StackExchange", "Aigamo",
        "SonarAnalyzer", "coverlet", "DotNet", "Asp.Versioning", "Swashbuckle", "DnsClient",
    ];

    public static IReadOnlyList<Assembly> All { get; } = Discover();

    public static IReadOnlyList<Assembly> DomainAssemblies { get; } =
        All.Where(a => a.GetName().Name!.EndsWith(".Domain", StringComparison.Ordinal)).ToList();

    /// <summary>Every module of the solution, by its folder under <c>src/Modules</c>. The output directory also carries
    /// third-party assemblies, so its file names do not tell what a module is.</summary>
    public static IReadOnlyList<string> ModuleNames { get; } = Directory
        .GetDirectories(Path.Combine(TestPaths.RepositoryRoot, "src", "Modules"))
        .Select(directory => Path.GetFileName(directory))
        .OrderBy(m => m, StringComparer.Ordinal)
        .ToList();

    /// <summary>Every type an assembly can hand back, tolerating the partial failure a stale transitive dependency causes.</summary>
    public static IEnumerable<Type> LoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.Where(t => t is not null)!;
        }
    }

    private static List<Assembly> Discover()
    {
        var assemblies = new List<Assembly>();

        foreach (var dllPath in Directory.EnumerateFiles(AppContext.BaseDirectory, "*.dll"))
        {
            var name = Path.GetFileNameWithoutExtension(dllPath);

            if (_excludedPrefixes.Any(p => name.StartsWith(p, StringComparison.OrdinalIgnoreCase))
                || name.EndsWith(".Tests", StringComparison.Ordinal))
            {
                continue;
            }

            try
            {
                // Load by simple name (not by path): these assemblies are all part of this
                // test project's own dependency closure, so the default AssemblyLoadContext
                // resolves them from the same probing paths/deps.json Assembly.LoadFrom would
                // have read from disk directly.
                assemblies.Add(Assembly.Load(name));
            }
            catch (Exception ex) when (ex is BadImageFormatException or FileLoadException or FileNotFoundException)
            {
                // Native/mixed-mode dependency, or not actually part of this app's closure.
            }
        }

        return assemblies;
    }
}
