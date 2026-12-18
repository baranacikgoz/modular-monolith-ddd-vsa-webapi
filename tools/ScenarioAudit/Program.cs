using ScenarioAudit;
using ScenarioAudit.Audits;
using ScenarioAudit.Entries;
using ScenarioAudit.Input;

const int Failed = 1;
const int Misused = 2;

var options = Options.Parse(args, out var usageError);
if (options is null)
{
    await Console.Error.WriteLineAsync(usageError);
    return Misused;
}

try
{
    var records = RecordFiles.ReadAll(options.Scenarios);
    var audited = AuditRun.Run(new AuditInput(
        CardsFile.Read(options.Cards),
        records,
        TestCatalog.Load(options.Sources)));
    var unreachable = Unreachable.Read(options.Unreachable);
    var result = audited with { Findings = unreachable.Apply(audited.Findings) };

    var baselines = options.Baselines.Select(Baseline.Read).ToList();

    if (options.Seed is not null)
    {
        var seeded = Baseline.Of(options.Seed, result.Findings, baselines);
        seeded.Save();
        Console.WriteLine($"{options.Seed}: {seeded.Count} gaps that no other baseline carries.");
        return 0;
    }

    if (options.Shrink)
    {
        var shrunk = baselines.Select(baseline => baseline.Shrunk(result.Findings)).ToList();
        shrunk.ForEach(baseline => baseline.Save());
        baselines = [.. shrunk.Where(baseline => baseline.Count > 0)];
    }

    var differences = Gate.Differences(result.Findings, baselines);
    var directory = Path.GetDirectoryName(Path.GetFullPath(options.Report));
    Directory.CreateDirectory(directory!);
    await File.WriteAllTextAsync(options.Report, Report.ToJson(result) + "\n");

    var failed = Gate.Fails(result.Findings, differences);
    Console.Write(Report.ToText(result, differences, baselines, unreachable));
    if (failed)
    {
        await Console.Error.WriteLineAsync("scenario audit failed.");
    }

    return failed ? Failed : 0;
}
catch (InvalidOperationException problem)
{
    await Console.Error.WriteLineAsync(problem.Message);
    return Misused;
}
