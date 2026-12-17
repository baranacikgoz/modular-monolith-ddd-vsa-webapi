using BehaviorTracer.Analysis;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;

namespace BehaviorTracer;

internal sealed record LoadedProgram(IReadOnlyList<ProjectCompilation> Projects, IReadOnlyList<string> Failures);

internal static class WorkspaceLoader
{
    /// <summary>Opens the host project with every project it references. The host has to be built first: generated code lives in its <c>obj</c> folder.</summary>
    public static async Task<LoadedProgram> LoadAsync(string hostProject, CancellationToken cancellationToken)
    {
        using var workspace = MSBuildWorkspace.Create();
        await workspace.OpenProjectAsync(hostProject, cancellationToken: cancellationToken);

        var projects = new List<ProjectCompilation>();
        foreach (var project in workspace.CurrentSolution.Projects)
        {
            if (await project.GetCompilationAsync(cancellationToken) is { } compilation)
            {
                projects.Add(new ProjectCompilation(project.Name, compilation));
            }
        }

        var failures = workspace.Diagnostics
            .Where(d => d.Kind == WorkspaceDiagnosticKind.Failure)
            .Select(d => d.Message)
            .ToList();
        return new LoadedProgram(projects, failures);
    }
}
