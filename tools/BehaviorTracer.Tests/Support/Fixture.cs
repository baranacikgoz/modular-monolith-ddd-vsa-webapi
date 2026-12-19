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
    public const string NoPackages = "<Project />";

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

            public enum OutboundKind { Sends, Stores, Calls, Upserts, Publishes, Requests }

            [AttributeUsage(AttributeTargets.Interface | AttributeTargets.Class)]
            public sealed class OutboundAttribute(OutboundKind kind) : Attribute
            {
                public OutboundKind Kind { get; } = kind;
            }

            public sealed class OutboundFactoryAttribute : Attribute;

            public sealed class StaysInProcessAttribute(string reason) : Attribute
            {
                public string Reason { get; } = reason;
            }

            [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
            public sealed class OutboundLibraryTypeAttribute(Type type, OutboundKind kind) : Attribute
            {
                public Type Type { get; } = type;

                public OutboundKind Kind { get; } = kind;
            }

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

            [Outbound(OutboundKind.Requests)]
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

    /// <summary><paramref name="libraryMarks" /> holds the assembly attributes that mark types the program did not write.</summary>
    public static IReadOnlyList<BehaviorCard> Trace(string source, string libraryMarks = "") =>
        Trace([("App", source)], libraryMarks).Cards;

    public static (IReadOnlyList<BehaviorCard> Cards, DiscoveredEntries Found) Trace(
        IReadOnlyList<(string Project, string Source)> projects,
        string libraryMarks = "")
    {
        var compilations = Compilations(projects, libraryMarks);
        var index = ProgramIndex.Build(compilations);
        var found = EntryDiscovery.Find(index);
        var tracer = new Tracer(index, OutboundMarks.Read(compilations));
        return (found.Entries.Select(tracer.Trace).ToList(), found);
    }

    /// <summary>The ways out of the system the program has, as the tool's check sees them. The stand-ins of the prelude are among them.</summary>
    public static IReadOnlyList<OutboundCandidate> Candidates(string source) => Candidates([("App", source)]);

    public static IReadOnlyList<OutboundCandidate> Candidates(IReadOnlyList<(string Project, string Source)> projects) =>
        Scan(projects).Scan.Candidates;

    /// <summary>
    ///     The check over the programs. A library of a test is a project of its own, and <paramref name="libraries" /> says
    ///     which of them a package brings in.
    /// </summary>
    public static (OutboundCandidates Check, OutboundScan Scan) Scan(
        IReadOnlyList<(string Project, string Source)> projects,
        string packages = NoPackages,
        IReadOnlyDictionary<string, string>? libraries = null)
    {
        var compilations = Compilations(projects, "");
        var check = new OutboundCandidates(
            OutboundMarks.Read(compilations),
            PackageList.Parse(packages),
            (_, assembly) => libraries?.GetValueOrDefault(assembly.Name));
        var analyzed = compilations.Where(c => libraries?.ContainsKey(c.Name) != true);
        return (check, check.Find(analyzed));
    }

    // The programs compile one after another, each against the ones before it. The first one carries the prelude.
    private static List<ProjectCompilation> Compilations(IReadOnlyList<(string Project, string Source)> projects, string libraryMarks)
    {
        var compilations = new List<ProjectCompilation>();
        var references = new List<MetadataReference>(References.Value);
        foreach (var (name, source) in projects)
        {
            var first = name == projects[0].Project;
            var compilation = Compile(name, first ? Prelude + "\n" + source : source, first ? libraryMarks : "", references);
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

    private static CSharpCompilation Compile(string name, string source, string libraryMarks, IReadOnlyList<MetadataReference> references)
    {
        var options = new CSharpParseOptions(LanguageVersion.Preview);
        var tree = CSharpSyntaxTree.ParseText(source, options, path: $"/fixture/{name}/Program.cs");
        var marks = CSharpSyntaxTree.ParseText(libraryMarks, options, path: $"/fixture/{name}/Marks.cs");
        var compilation = CSharpCompilation.Create(
            name,
            [tree, marks],
            references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

        var errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToList();
        return errors.Count == 0
            ? compilation
            : throw new InvalidOperationException($"The fixture program does not compile:{Environment.NewLine}{string.Join(Environment.NewLine, errors)}");
    }
}
