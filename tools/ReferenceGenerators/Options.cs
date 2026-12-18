namespace ReferenceGenerators;

/// <summary>
///     <c>ReferenceGenerators [--root dir] [--host-bin dir] [--out dir] [--only name]...</c>. Every path of the repository
///     is read from <c>--root</c> (the working directory when it is left out), the compiled host from <c>--host-bin</c>.
/// </summary>
internal sealed record Options(string Root, string? HostBinDirectory, string OutputDirectory, IReadOnlyList<string> Only)
{
    public const string DefaultOutputDirectory = "build/knowledge";

    public const string Usage = "usage: ReferenceGenerators [--root <dir>] [--host-bin <dir>] [--out <dir>] [--only <generator>]...";

    public string OpenApiFile => Path.Combine(Root, "openapi", "openapi.json");

    public string RealmFile => Path.Combine(Root, "keycloak", "realm-modular-monolith.json");

    public string OptionsDirectory => Path.Combine(Root, "src", "Common", "Common.Application", "Options");

    public string ConfigurationsDirectory => Path.Combine(Root, "src", "Host", "Host", "Configurations");

    public static Options? Parse(IReadOnlyList<string> args, string workingDirectory, out string? error)
    {
        var root = workingDirectory;
        string? hostBin = null;
        string? output = null;
        var only = new List<string>();

        var rest = new Queue<string>(args);
        while (rest.Count > 0)
        {
            var argument = rest.Dequeue();
            if (argument is not ("--root" or "--host-bin" or "--out" or "--only"))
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
                case "--root":
                    root = Path.GetFullPath(value, workingDirectory);
                    break;
                case "--host-bin":
                    hostBin = Path.GetFullPath(value, workingDirectory);
                    break;
                case "--out":
                    output = value;
                    break;
                default:
                    only.Add(value);
                    break;
            }
        }

        error = null;
        return new Options(root, hostBin, Path.GetFullPath(output ?? DefaultOutputDirectory, output is null ? root : workingDirectory), only);
    }
}
