using ReferenceGenerators.Authorization;
using ReferenceGenerators.Catalog;
using ReferenceGenerators.Glossary;
using ReferenceGenerators.Reflection;
using ReferenceGenerators.Settings;

namespace ReferenceGenerators;

/// <summary>
///     One run of the tool: reads the command line, composes the generators, writes one document per generator and says what
///     each found. The generators are composed here and nowhere else, so a new reference is a new class in this list.
/// </summary>
internal static class ReferenceRun
{
    public const int Succeeded = 0;
    public const int Failed = 1;
    public const int Misused = 2;

    public static async Task<int> ExecuteAsync(IReadOnlyList<string> args, string workingDirectory, TextWriter output, TextWriter error)
    {
        var options = Options.Parse(args, workingDirectory, out var usageError);
        if (options is null)
        {
            await error.WriteLineAsync(usageError);
            return Misused;
        }

        // The compiled host is loaded once, by the first generator that reads it.
        var host = new Lazy<HostModel>(() => HostModel.FromDirectory(
            options.HostBinDirectory ?? throw new InvalidOperationException("--host-bin, the output folder of the built host, is needed to read its assemblies.")));

        IReferenceGenerator[] generators =
        [
            new AuthorizationMatrixGenerator(options.OpenApiFile, options.RealmFile, options.Root),
            new SettingsReferenceGenerator(options.OptionsDirectory, options.ConfigurationsDirectory, options.Root),
            new BusinessGlossaryGenerator(host),
            new ModuleCatalogGenerator(host)
        ];

        var unknown = options.Only.Except(generators.Select(g => g.Name), StringComparer.Ordinal).ToList();
        if (unknown.Count > 0)
        {
            await error.WriteLineAsync($"unknown generator {string.Join(", ", unknown)}. Known: {string.Join(", ", generators.Select(g => g.Name))}.");
            return Misused;
        }

        Directory.CreateDirectory(options.OutputDirectory);
        var failed = false;
        foreach (var generator in generators.Where(g => options.Only.Count == 0 || options.Only.Contains(g.Name, StringComparer.Ordinal)))
        {
            GeneratedReference result;
            try
            {
                result = generator.Generate();
            }
            catch (Exception ex) when (ex is InvalidOperationException or DirectoryNotFoundException or FileNotFoundException)
            {
                await error.WriteLineAsync($"{generator.Name}: {ex.Message}");
                return Misused;
            }

            var file = Path.Combine(options.OutputDirectory, $"{generator.Name}.json");
            await File.WriteAllTextAsync(file, ReferenceJson.Write(result.Document));
            await output.WriteLineAsync($"{generator.Name}: {result.Summary} Written to {file}.");

            foreach (var problem in result.Problems)
            {
                await error.WriteLineAsync($"{generator.Name}: {problem}");
                failed = true;
            }
        }

        return failed ? Failed : Succeeded;
    }
}
