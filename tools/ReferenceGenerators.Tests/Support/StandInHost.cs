using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace ReferenceGenerators.Tests.Support;

/// <summary>
///     A host built for one test: a few small assemblies compiled into a folder, the way the host's output folder holds the
///     assemblies of its modules. The platform types the generators look for are stood in by one assembly, under their full
///     names, so a test states the program it is about and not the template's own code.
/// </summary>
internal sealed class StandInHost : IDisposable
{
    public const string PlatformAssembly = "Common.Platform";

    private const string Usings = """
        global using System;
        global using System.Collections.Generic;
        global using System.Threading;
        global using System.Threading.Tasks;

        """;

    private const string Platform = """
        namespace Common.Domain
        {
            [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
            public sealed class BusinessTermAttribute(string name) : Attribute
            {
                public string Name { get; } = name;
            }
        }

        namespace Common.Domain.Events
        {
            public abstract record DomainEvent;
        }

        namespace Common.Application.EventBus
        {
            public interface IEventHandler<TEvent>
            {
                Task HandleAsync(TEvent @event, CancellationToken cancellationToken);
            }
        }

        namespace Common.IntegrationEvents
        {
            public abstract record IntegrationEvent;

            public interface ICoalescableIntegrationEvent
            {
                string CoalesceKey { get; }
            }
        }

        namespace Common.InterModuleRequests.Contracts
        {
            public interface IInterModuleRequest<TResponse>
                where TResponse : class;

            public interface IInterModuleRequestHandler<TRequest, TResponse>
                where TRequest : IInterModuleRequest<TResponse>
                where TResponse : class
            {
                Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken);
            }
        }

        namespace MassTransit
        {
            public interface IConsumer<TMessage>
                where TMessage : class
            {
                Task Consume(TMessage message);
            }
        }

        namespace Common.Infrastructure.Modules
        {
            public interface IModule
            {
                string Name { get; }

                int StartupPriority { get; }
            }

            public interface ICoreModule : IModule;
        }

        namespace Common.Application.BackgroundJobs
        {
            public interface IRecurringBackgroundJobs
            {
                void AddOrUpdate<T>(string recurringJobId, System.Linq.Expressions.Expression<Func<T, Task>> methodCall, Func<string> cronExpression);
            }
        }
        """;

    private static readonly Lazy<IReadOnlyList<MetadataReference>> _framework = new(() =>
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator)
        .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
        .ToList());

    private StandInHost(string directory)
    {
        Directory = directory;
    }

    /// <summary>The folder the assemblies are in: what <c>--host-bin</c> names.</summary>
    public string Directory { get; }

    /// <summary>Compiles the assemblies in the order given: each one sees the platform and every assembly before it.</summary>
    public static StandInHost Compile(params (string Name, string Source)[] assemblies)
    {
        var directory = System.IO.Directory.CreateTempSubdirectory("stand-in-host-").FullName;
        var host = new StandInHost(directory);
        var references = new List<MetadataReference>(_framework.Value);

        foreach (var (name, source) in assemblies.Prepend((PlatformAssembly, Platform)))
        {
            var path = Path.Combine(directory, name + ".dll");
            var compilation = CSharpCompilation.Create(
                name,
                [CSharpSyntaxTree.ParseText(Usings + source, new CSharpParseOptions(LanguageVersion.Preview))],
                references,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Disable));

            var result = compilation.Emit(path);
            if (!result.Success)
            {
                host.Dispose();
                throw new InvalidOperationException(
                    $"{name} does not compile:\n" + string.Join("\n", result.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error)));
            }

            references.Add(MetadataReference.CreateFromFile(path));
        }

        return host;
    }

    public void Dispose()
    {
        try
        {
            System.IO.Directory.Delete(Directory, recursive: true);
        }
        catch (IOException)
        {
            // The loaded assemblies stay locked on some systems until the process ends: the folder is a temporary one.
        }
        catch (UnauthorizedAccessException)
        {
            // Same.
        }
    }
}
