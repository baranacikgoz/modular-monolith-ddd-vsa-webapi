using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ScenarioAudit.Input;

/// <summary>A test method of a test project and whether its body marks an act (<c>Act()</c>).</summary>
internal sealed record TestMethod(string Name, bool MarksAct);

/// <summary>
///     The test methods of the test projects, read from their source files. A scenario names its test by display name
///     (<c>Namespace.Class.Method</c>, with the arguments of a theory row after the method), so a name is looked up in the
///     project whose folder holds the scenario, in the class itself and in the classes it derives from.
/// </summary>
internal sealed class TestCatalog
{
    private readonly Dictionary<string, Dictionary<string, TypeEntry>> _projects = new(StringComparer.Ordinal);

    /// <summary>Reads every test project (a folder with <c>{name}.csproj</c>) under <paramref name="root" />.</summary>
    public static TestCatalog Load(string root)
    {
        var catalog = new TestCatalog();
        if (!Directory.Exists(root))
        {
            return catalog;
        }

        foreach (var project in Directory.EnumerateFiles(root, "*.csproj", SearchOption.AllDirectories)
                     .Where(path => !IsBuildOutput(path))
                     .Order(StringComparer.Ordinal))
        {
            var folder = Path.GetDirectoryName(project)!;
            var sources = Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories)
                .Where(path => !IsBuildOutput(path))
                .Select(path => File.ReadAllText(path));
            catalog.Add(Path.GetFileNameWithoutExtension(project), sources);
        }

        return catalog;
    }

    public void Add(string project, IEnumerable<string> sources)
    {
        if (!_projects.TryGetValue(project, out var types))
        {
            types = new Dictionary<string, TypeEntry>(StringComparer.Ordinal);
            _projects[project] = types;
        }

        var options = new CSharpParseOptions(LanguageVersion.Preview);
        foreach (var source in sources)
        {
            var root = CSharpSyntaxTree.ParseText(source, options).GetRoot();
            foreach (var declaration in root.DescendantNodes().OfType<ClassDeclarationSyntax>())
            {
                var name = FullName(declaration);
                if (!types.TryGetValue(name, out var entry))
                {
                    entry = new TypeEntry();
                    types[name] = entry;
                }

                entry.Add(declaration);
            }
        }
    }

    public bool HasProject(string project) => _projects.ContainsKey(project);

    /// <summary>The test a scenario names, or null where the project has no such test method.</summary>
    public TestMethod? Find(string project, string displayName)
    {
        if (!_projects.TryGetValue(project, out var types))
        {
            return null;
        }

        var name = displayName;
        var arguments = name.IndexOf('(', StringComparison.Ordinal);
        if (arguments >= 0)
        {
            name = name[..arguments];
        }

        var split = name.LastIndexOf('.');
        if (split <= 0)
        {
            return null;
        }

        var className = name[..split].Replace('+', '.');
        var method = name[(split + 1)..];
        return types.TryGetValue(className, out var type) ? Search(types, type, method, []) : null;
    }

    private static TestMethod? Search(Dictionary<string, TypeEntry> types, TypeEntry type, string method, HashSet<TypeEntry> visited)
    {
        if (!visited.Add(type))
        {
            return null;
        }

        if (type.Methods.TryGetValue(method, out var found))
        {
            return found;
        }

        foreach (var baseName in type.BaseNames)
        {
            foreach (var candidate in types.Where(t => SimpleName(t.Key) == baseName).Select(t => t.Value))
            {
                if (Search(types, candidate, method, visited) is { } inherited)
                {
                    return inherited;
                }
            }
        }

        return null;
    }

    private static string SimpleName(string fullName) => fullName[(fullName.LastIndexOf('.') + 1)..];

    private static bool IsBuildOutput(string path) =>
        path.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar).Split(Path.DirectorySeparatorChar).Any(part => part is "obj" or "bin");

    /// <summary>Namespace and the classes around the declaration, joined by dots (a nested class is written as the runner writes it, with a dot).</summary>
    private static string FullName(ClassDeclarationSyntax declaration)
    {
        var parts = new Stack<string>();
        for (SyntaxNode? node = declaration; node is not null; node = node.Parent)
        {
            switch (node)
            {
                case ClassDeclarationSyntax type:
                    parts.Push(type.Identifier.Text);
                    break;
                case BaseNamespaceDeclarationSyntax space:
                    parts.Push(space.Name.ToString());
                    break;
                default:
                    break;
            }
        }

        return string.Join('.', parts);
    }

    private sealed class TypeEntry
    {
        public Dictionary<string, TestMethod> Methods { get; } = new(StringComparer.Ordinal);

        public HashSet<string> BaseNames { get; } = new(StringComparer.Ordinal);

        public void Add(ClassDeclarationSyntax declaration)
        {
            foreach (var baseType in declaration.BaseList?.Types ?? [])
            {
                BaseNames.Add(SimpleTypeName(baseType.Type.ToString()));
            }

            foreach (var method in declaration.Members.OfType<MethodDeclarationSyntax>().Where(IsTest))
            {
                var marksAct = method.DescendantNodes().OfType<InvocationExpressionSyntax>()
                    .Any(call => call.Expression is IdentifierNameSyntax { Identifier.Text: "Act" });
                Methods[method.Identifier.Text] = new TestMethod(method.Identifier.Text, marksAct);
            }
        }

        /// <summary>The name of a type without its namespace and its type arguments.</summary>
        private static string SimpleTypeName(string type)
        {
            var name = type[(type.LastIndexOf('.') + 1)..];
            var generic = name.IndexOf('<', StringComparison.Ordinal);
            return generic < 0 ? name : name[..generic];
        }

        private static bool IsTest(MethodDeclarationSyntax method) =>
            method.AttributeLists.SelectMany(list => list.Attributes).Any(attribute =>
            {
                var name = SimpleTypeName(attribute.Name.ToString());
                return name.EndsWith("Fact", StringComparison.Ordinal) || name.EndsWith("FactAttribute", StringComparison.Ordinal)
                    || name.EndsWith("Theory", StringComparison.Ordinal) || name.EndsWith("TheoryAttribute", StringComparison.Ordinal);
            });
    }
}
