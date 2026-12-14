using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Common.Tests.Architecture;

/// <summary>The production C# sources of the solution, parsed once for the rules that are about source code.</summary>
internal static class SolutionSources
{
    /// <summary>Every file under <c>src</c> except build output, migrations and test projects, by repository path.</summary>
    public static IReadOnlyList<(string Name, SyntaxNode Root)> Production { get; } = Parse();

    /// <summary>Files that use one of the names as an identifier. Comments and strings do not count.</summary>
    public static List<string> FilesNaming(params string[] identifiers)
    {
        return Production
            .Where(file => file.Root.DescendantTokens().Any(token =>
                token.IsKind(SyntaxKind.IdentifierToken) && identifiers.Contains(token.ValueText, StringComparer.Ordinal)))
            .Select(file => file.Name)
            .Order(StringComparer.Ordinal)
            .ToList();
    }

    private static List<(string Name, SyntaxNode Root)> Parse()
    {
        var root = TestPaths.RepositoryRoot;
        var options = new CSharpParseOptions(LanguageVersion.Preview);

        return Directory
            .EnumerateFiles(Path.Combine(root, "src"), "*.cs", SearchOption.AllDirectories)
            .Select(path => (Name: Path.GetRelativePath(root, path).Replace(Path.DirectorySeparatorChar, '/'), Path: path))
            .Where(file => IsProduction(file.Name))
            .Select(file => (file.Name, CSharpSyntaxTree.ParseText(File.ReadAllText(file.Path), options).GetRoot()))
            .ToList();
    }

    private static bool IsProduction(string name)
    {
        return name.Split('/').All(part =>
            part is not ("obj" or "bin" or "Migrations") && !part.EndsWith(".Tests", StringComparison.Ordinal));
    }
}
