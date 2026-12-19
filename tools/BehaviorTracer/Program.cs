using System.Diagnostics;
using BehaviorTracer;
using BehaviorTracer.Analysis;
using BehaviorTracer.Model;

const int Failed = 1;
const int Misused = 2;

var options = Options.Parse(args, AppContext.BaseDirectory, out var usageError);
if (options is null)
{
    await Console.Error.WriteLineAsync(usageError);
    return Misused;
}

var clock = Stopwatch.StartNew();
var loaded = await WorkspaceLoader.LoadAsync(options.ProjectPath, CancellationToken.None);
var index = ProgramIndex.Build(loaded.Projects);
var found = EntryDiscovery.Find(index);
var marks = OutboundMarks.Read(loaded.Projects);
var nonEffects = NonEffectList.Load(options.NonEffectFiles);
var tracer = new Tracer(index, marks);

var cards = found.Entries
    .Where(e => options.EntryFilter is null || e.Id.Contains(options.EntryFilter, StringComparison.Ordinal))
    .OrderBy(e => e.Id, StringComparer.Ordinal)
    .Select(tracer.Trace)
    .ToList();

if (options.EntryFilter is not null)
{
    cards.ForEach(card => Console.Write(CardWriter.ToText(card)));
    return cards.Count == 0 ? Failed : 0;
}

var directory = Path.GetDirectoryName(Path.GetFullPath(options.OutputFile));
Directory.CreateDirectory(directory!);
await File.WriteAllTextAsync(options.OutputFile, CardWriter.ToJson(new BehaviorCardsDocument(1, cards, found.UnresolvedRegistrations)));

Console.WriteLine(
    $"{cards.Count} behavior cards ({cards.Count(c => c.Kind == EntryKind.Route)} routes, {cards.Count(c => c.Kind == EntryKind.ScheduledJob)} scheduled jobs) from {loaded.Projects.Count} projects in {clock.Elapsed.TotalSeconds:0.#} s, written to {options.OutputFile}.");

foreach (var failure in loaded.Failures)
{
    await Console.Error.WriteLineAsync($"workspace failure: {failure}");
}

foreach (var registration in found.UnresolvedRegistrations)
{
    await Console.Error.WriteLineAsync($"registration without a readable handler: {registration.Registration}: {registration.Reason}");
}

var check = new OutboundCandidates(marks, PackageList.Above(options.ProjectPath), NuGetFolder.PackageOf);
var outboundProblems = check.Problems(check.Find(loaded.Projects), nonEffects);
foreach (var problem in outboundProblems)
{
    await Console.Error.WriteLineAsync($"outbound check: {problem}");
}

return loaded.Failures.Count > 0 || found.UnresolvedRegistrations.Count > 0 || outboundProblems.Count > 0 ? Failed : 0;
