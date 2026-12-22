using System.Xml.Linq;
using Common.IntegrationEvents;
using NetArchTest.Rules;
using Xunit;

namespace Common.Tests.Architecture;

#pragma warning disable CA1515 // Consider making public types internal

/// <summary>
/// Architecture boundary tests that enforce module isolation rules.
/// </summary>
public sealed class ModuleBoundaryTests
{
    /// <summary>
    /// No Domain assembly may take a compile-time dependency on any other module's namespace.
    /// </summary>
    [Fact]
    public void ModuleDomain_MustNotDependOn_OtherModules()
    {
        foreach (var assembly in SolutionAssemblies.DomainAssemblies)
        {
            var module = assembly.GetName().Name!.Split('.')[0];

            // All other module root namespaces (both Domain-split and single-project modules).
            var forbidden = SolutionAssemblies.ModuleNames
                .Except([module])
                .Select(m => $"{m}.")
                .ToArray();

            var result = Types
                .InAssembly(assembly)
                .ShouldNot()
                .HaveDependencyOnAny(forbidden)
                .GetResult();

            Assert.True(
                result.IsSuccessful,
                $"{module}.Domain has forbidden cross-module dependencies: "
                + string.Join(", ", result.FailingTypes?.Select(t => t.FullName) ?? []));
        }
    }

    /// <summary>
    /// No project of a module, its tests included, may reference a project of another module.
    /// </summary>
    [Fact]
    public void ModuleProjects_MustNotReference_ProjectsOfOtherModules()
    {
        var modules = Path.Combine(TestPaths.RepositoryRoot, "src", "Modules");
        var projects = Directory.GetFiles(modules, "*.csproj", SearchOption.AllDirectories);

        var offenders =
            from project in projects
            from reference in XDocument.Load(project).Descendants().Where(e => e.Name.LocalName == "ProjectReference")
            let include = reference.Attribute("Include")!.Value.Replace('\\', '/')
            let target = Path.GetRelativePath(modules, Path.GetFullPath(include, Path.GetDirectoryName(project)!))
            let module = target.Split(Path.DirectorySeparatorChar)[0]
            where module != ".." && module != Path.GetRelativePath(modules, project).Split(Path.DirectorySeparatorChar)[0]
            select $"{Path.GetFileName(project)} -> {include}";

        Assert.NotEmpty(projects);
        Assert.Empty(offenders);
    }

    /// <summary>
    /// IntegrationEvent subclasses must live in Common.IntegrationEvents, never inside a module assembly.
    /// </summary>
    [Fact]
    public void IntegrationEvents_MustLiveIn_CommonIntegrationEvents()
    {
        // Every discovered assembly outside the shared kernel (Common.IntegrationEvents is the
        // one legitimate home for an IntegrationEvent, and it lives in the "Common" module).
        var moduleAssemblies = SolutionAssemblies.All
            .Where(a => a.GetName().Name!.Split('.')[0] != "Common")
            .ToList();

        var result = Types
            .InAssemblies(moduleAssemblies)
            .That()
            .AreClasses()
            .And()
            .Inherit(typeof(IntegrationEvent))
            .ShouldNot()
            .ResideInNamespaceMatching(".*")   // i.e. any namespace in these assemblies is wrong
            .GetResult();

        Assert.True(
            result.IsSuccessful,
            "IntegrationEvent subclasses found outside Common.IntegrationEvents: "
            + string.Join(", ", result.FailingTypes?.Select(t => t.FullName) ?? []));
    }
}

#pragma warning restore CA1515
