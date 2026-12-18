using BehaviorTracer.Analysis;
using BehaviorTracer.Model;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace BehaviorTracer.Tests.Support;

/// <summary>
///     Compiles a small program in memory and traces it. Every test states the program it is about, so a mechanism of
///     the tracer is pinned by the few lines that need it, not by the template's own code.
/// </summary>
internal static class Fixture
{
    public const string NoEffectPaths = """{ "effectPaths": [] }""";

    /// <summary>The stand-ins for the template's platform types, in the names the tracer's conventions look for.</summary>
    private const string Prelude = """
        global using System;
        global using System.Collections.Generic;
        global using System.Threading;
        global using System.Threading.Tasks;
        global using Platform;

        namespace Platform
        {
            public sealed record Error(string Code);

            public abstract class DomainEventHandlerBase<TEvent>
            {
                public abstract Task HandleAsync(TEvent @event, CancellationToken cancellationToken);
            }

            public abstract class IntegrationEventHandlerBase<TEvent>
            {
                protected abstract Task ProcessAsync(TEvent @event, CancellationToken cancellationToken);
            }

            public abstract class InterModuleRequestHandler<TRequest, TResponse>
            {
                public abstract Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken);
            }

            public interface IInterModuleRequest<TResponse>
            {
            }

            public interface IInterModuleRequestClient
            {
                Task<TResponse> SendAsync<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken);
            }

            public interface IRecurringBackgroundJobs
            {
                void AddOrUpdate(string recurringJobId, System.Linq.Expressions.Expression<Func<Task>> methodCall, Func<string> cronExpression);

                void AddOrUpdate<T>(string recurringJobId, System.Linq.Expressions.Expression<Func<T, Task>> methodCall, Func<string> cronExpression);
            }

            public interface IRecurringJobManager
            {
            }

            public static class RecurringJobManagerExtensions
            {
                public static void AddOrUpdate<T>(this IRecurringJobManager manager, string recurringJobId, System.Linq.Expressions.Expression<Func<T, Task>> methodCall, Func<string> cronExpression)
                {
                }
            }

            public abstract class Aggregate
            {
                protected void RaiseEvent(object @event)
                {
                }
            }

            public static class Routes
            {
                public static object MapGet(this object builder, string pattern, Delegate handler) => builder;

                public static object MapPost(this object builder, string pattern, Delegate handler) => builder;
            }
        }
        """;

    private static readonly Lazy<IReadOnlyList<MetadataReference>> References = new(() =>
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator)
        .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
        .ToList());

    public static IReadOnlyList<BehaviorCard> Trace(string source, string effectPaths = NoEffectPaths) =>
        Trace([("App", source)], effectPaths).Cards;

    public static (IReadOnlyList<BehaviorCard> Cards, DiscoveredEntries Found) Trace(
        IReadOnlyList<(string Project, string Source)> projects,
        string effectPaths = NoEffectPaths)
    {
        var index = ProgramIndex.Build(Compilations(projects));
        var found = EntryDiscovery.Find(index);
        var tracer = new Tracer(index, EffectPathList.Parse(effectPaths));
        return (found.Entries.Select(tracer.Trace).ToList(), found);
    }

    /// <summary>The ways out of the system the program has, as the tool's check sees them. The stand-ins of the prelude are among them.</summary>
    public static IReadOnlyList<OutboundCandidate> Candidates(string source, string effectPaths = NoEffectPaths) =>
        Candidates([("App", source)], effectPaths);

    public static IReadOnlyList<OutboundCandidate> Candidates(IReadOnlyList<(string Project, string Source)> projects, string effectPaths = NoEffectPaths) =>
        OutboundCandidates.Find(Compilations(projects), EffectPathList.Parse(effectPaths));

    private static List<ProjectCompilation> Compilations(IReadOnlyList<(string Project, string Source)> projects)
    {
        var compilations = new List<ProjectCompilation>();
        var references = new List<MetadataReference>(References.Value);
        foreach (var (name, source) in projects)
        {
            var compilation = Compile(name, name == projects[0].Project ? Prelude + "\n" + source : source, references);
            compilations.Add(new ProjectCompilation(name, compilation));
            references.Add(compilation.ToMetadataReference());
        }

        return compilations;
    }

    public static BehaviorCard CardOf(IReadOnlyList<BehaviorCard> cards, string idEndsWith) =>
        cards.Single(c => c.Id.EndsWith(idEndsWith, StringComparison.Ordinal));

    /// <summary>The effects of a card as one line each: kind, target, written value and the conditions that remain open.</summary>
    public static IReadOnlyList<string> Lines(BehaviorCard card) => card.Effects.Select(Describe).ToList();

    public static IReadOnlyList<string> OneIf(bool condition, string line) => condition ? [line] : [];

    public static string Describe(Effect effect)
    {
        var line = $"{effect.Kind} {effect.Target}";
        if (effect.Value is not null)
        {
            line += $" = {effect.Value}";
        }

        return effect.When.Count == 0
            ? line
            : $"{line} when {string.Join(" && ", effect.When.Select(c => c.Negated ? $"!({c.Text})" : c.Text))}";
    }

    private static CSharpCompilation Compile(string name, string source, IReadOnlyList<MetadataReference> references)
    {
        var tree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Preview), path: $"/fixture/{name}/Program.cs");
        var compilation = CSharpCompilation.Create(
            name,
            [tree],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

        var errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToList();
        return errors.Count == 0
            ? compilation
            : throw new InvalidOperationException($"The fixture program does not compile:{Environment.NewLine}{string.Join(Environment.NewLine, errors)}");
    }
}
