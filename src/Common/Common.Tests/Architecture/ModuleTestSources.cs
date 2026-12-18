using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Common.Tests.Architecture;

/// <summary>The C# sources of the test projects of the modules (<c>src/Modules/*/*.Tests</c>), parsed once.</summary>
internal static class ModuleTestSources
{
    public static IReadOnlyList<(string Name, SyntaxNode Root)> All { get; } = Parse();

    private static List<(string Name, SyntaxNode Root)> Parse()
    {
        var root = TestPaths.RepositoryRoot;
        var modules = Path.Combine(root, "src", "Modules");
        var options = new CSharpParseOptions(LanguageVersion.Preview);

        return Directory
            .EnumerateFiles(modules, "*.cs", SearchOption.AllDirectories)
            .Select(path => (Name: Path.GetRelativePath(root, path).Replace(Path.DirectorySeparatorChar, '/'), Path: path))
            .Where(file => IsModuleTest(Path.GetRelativePath(modules, file.Path).Replace(Path.DirectorySeparatorChar, '/')))
            .Order()
            .Select(file => (file.Name, CSharpSyntaxTree.ParseText(File.ReadAllText(file.Path), options).GetRoot()))
            .ToList();
    }

    /// <summary>A path below <c>src/Modules</c> that is in <c>{module}/{project}.Tests/</c> and is no build output.</summary>
    private static bool IsModuleTest(string path)
    {
        var parts = path.Split('/');
        return parts.Length > 2 && parts[1].EndsWith(".Tests", StringComparison.Ordinal)
                                && parts.All(part => part is not ("obj" or "bin"));
    }
}
