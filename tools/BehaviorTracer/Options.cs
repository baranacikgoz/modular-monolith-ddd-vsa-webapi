namespace BehaviorTracer;

/// <summary>
///     <c>BehaviorTracer &lt;host.csproj&gt; [--effect-paths file]... [--non-effects file]... [--out file] [--entry text]</c>.
///     The template's effect path list and non-effects list are always read; each <c>--effect-paths</c> and
///     <c>--non-effects</c> adds the list of a product beside them.
/// </summary>
internal sealed record Options(
    string ProjectPath,
    IReadOnlyList<string> EffectPathFiles,
    IReadOnlyList<string> NonEffectFiles,
    string OutputFile,
    string? EntryFilter)
{
    public const string DefaultOutputFile = "artifacts/behavior/behavior-cards.json";

    public const string TemplateEffectPathFile = "effect-paths.json";

    public const string TemplateNonEffectFile = "non-effects.json";

    public const string Usage =
        "usage: BehaviorTracer <host.csproj> [--effect-paths <file>]... [--non-effects <file>]... [--out <file>] [--entry <text>]";

    public static Options? Parse(IReadOnlyList<string> args, string toolDirectory, out string? error)
    {
        string? project = null;
        string? entry = null;
        var output = DefaultOutputFile;
        var effectPaths = new List<string> { Path.Combine(toolDirectory, TemplateEffectPathFile) };
        var nonEffects = new List<string> { Path.Combine(toolDirectory, TemplateNonEffectFile) };

        var rest = new Queue<string>(args);
        while (rest.Count > 0)
        {
            var argument = rest.Dequeue();
            if (!argument.StartsWith("--", StringComparison.Ordinal))
            {
                project = argument;
                continue;
            }

            if (argument is not ("--effect-paths" or "--non-effects" or "--out" or "--entry"))
            {
                error = $"unknown option {argument}. {Usage}";
                return null;
            }

            if (!rest.TryDequeue(out var value))
            {
                error = $"{argument} needs a value. {Usage}";
                return null;
            }

            switch (argument)
            {
                case "--effect-paths":
                    effectPaths.Add(value);
                    break;
                case "--non-effects":
                    nonEffects.Add(value);
                    break;
                case "--out":
                    output = value;
                    break;
                default:
                    entry = value;
                    break;
            }
        }

        var missingEffectPaths = effectPaths.Find(file => !File.Exists(file));
        var missingNonEffects = nonEffects.Find(file => !File.Exists(file));
        if (project is null)
        {
            error = Usage;
            return null;
        }

        if (missingEffectPaths is not null)
        {
            error = $"the effect path list {missingEffectPaths} does not exist.";
            return null;
        }

        if (missingNonEffects is not null)
        {
            error = $"the non-effects list {missingNonEffects} does not exist.";
            return null;
        }

        error = null;
        return new Options(project, effectPaths, nonEffects, output, entry);
    }
}
