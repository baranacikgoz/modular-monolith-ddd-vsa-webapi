namespace ScenarioAudit;

/// <summary>
///     <c>ScenarioAudit [--cards file] [--scenarios folder] [--sources folder] [--openapi file] [--out file]
///     [--baseline file]... [--shrink] [--seed file]</c>. A baseline file that does not exist is an error, the make target names
///     only the files that exist. <c>--shrink</c> rewrites the baselines without the gaps that are closed, <c>--seed</c> writes a
///     new baseline of the gaps that are not in the others and refuses to overwrite a file.
/// </summary>
internal sealed record Options(
    string Cards,
    string Scenarios,
    string Sources,
    string OpenApi,
    string Report,
    IReadOnlyList<string> Baselines,
    bool Shrink,
    string? Seed)
{
    public const string Usage =
        "usage: ScenarioAudit [--cards <file>] [--scenarios <folder>] [--sources <folder>] [--openapi <file>] [--out <file>] [--baseline <file>]... [--shrink] [--seed <file>]";

    private static readonly string[] ValueOptions = ["--cards", "--scenarios", "--sources", "--openapi", "--out", "--baseline", "--seed"];

    public static Options? Parse(IReadOnlyList<string> args, out string? error)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["--cards"] = "artifacts/behavior/behavior-cards.json",
            ["--scenarios"] = "scenarios",
            ["--sources"] = "src",
            ["--openapi"] = "openapi/openapi.json",
            ["--out"] = "build/knowledge/scenario-audit.json"
        };
        var baselines = new List<string>();
        var shrink = false;
        string? seed = null;

        var rest = new Queue<string>(args);
        while (rest.Count > 0)
        {
            var argument = rest.Dequeue();
            if (argument == "--shrink")
            {
                shrink = true;
                continue;
            }

            if (!ValueOptions.Contains(argument))
            {
                error = $"unknown argument {argument}. {Usage}";
                return null;
            }

            if (!rest.TryDequeue(out var value))
            {
                error = $"{argument} needs a value. {Usage}";
                return null;
            }

            switch (argument)
            {
                case "--baseline":
                    baselines.Add(value);
                    break;
                case "--seed":
                    seed = value;
                    break;
                default:
                    values[argument] = value;
                    break;
            }
        }

        var missing = baselines.Find(file => !File.Exists(file));
        if (missing is not null)
        {
            error = $"the baseline {missing} does not exist.";
            return null;
        }

        if (seed is not null && File.Exists(seed))
        {
            error = $"{seed} exists. A baseline is seeded once and only shrinks after that.";
            return null;
        }

        if (seed is not null && shrink)
        {
            error = "--seed and --shrink are two different runs.";
            return null;
        }

        error = null;
        return new Options(values["--cards"], values["--scenarios"], values["--sources"], values["--openapi"], values["--out"], baselines, shrink, seed);
    }
}
