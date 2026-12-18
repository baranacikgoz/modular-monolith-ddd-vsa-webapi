using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ScenarioAudit.Input;

/// <summary>A test method of a test project and whether it marks an act (<c>Act()</c>), itself or through a helper of its class.</summary>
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
        if (!types.TryGetValue(className, out var type) || Declaring(types, type, t => t.Tests.Contains(method), []) is null)
        {
            return null;
        }

        return new TestMethod(method, MarksAct(types, type, type, method, []));
    }

    /// <summary>
    ///     Whether the method marks an act or calls a method of the class or of its base classes that does, however far down:
    ///     tests share their act in a helper, and the recorder records it there as well. <paramref name="self" /> is the class
    ///     of the test, where a call on the object is looked up, <paramref name="from" /> the class this call is looked up in,
    ///     which is a base class after <c>base.</c>.
    /// </summary>
    private static bool MarksAct(
        Dictionary<string, TypeEntry> types, TypeEntry self, TypeEntry from, string method, HashSet<(TypeEntry, string)> visited)
    {
        if (Declaring(types, from, t => t.Methods.ContainsKey(method), []) is not { } owner || !visited.Add((owner, method)))
        {
            return false;
        }

        var body = owner.Methods[method];
        return body.Acts
               || body.Calls.Any(call => MarksAct(types, self, self, call, visited))
               || body.BaseCalls.Any(call => BasesOf(types, owner).Any(parent => MarksAct(types, self, parent, call, visited)));
    }

    /// <summary>The class or the nearest of its base classes that <paramref name="declares" /> holds for.</summary>
    private static TypeEntry? Declaring(
        Dictionary<string, TypeEntry> types, TypeEntry type, Func<TypeEntry, bool> declares, HashSet<TypeEntry> visited)
    {
        if (!visited.Add(type))
        {
            return null;
        }

        return declares(type)
            ? type
            : BasesOf(types, type).Select(parent => Declaring(types, parent, declares, visited)).FirstOrDefault(found => found is not null);
    }

    private static IEnumerable<TypeEntry> BasesOf(Dictionary<string, TypeEntry> types, TypeEntry type) =>
        type.BaseNames.SelectMany(name => types.Where(t => SimpleName(t.Key) == name).Select(t => t.Value));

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

    /// <summary>What the methods of one name do, taken together: whether one of them marks an act and what they call.</summary>
    private sealed class MethodBody
    {
        public bool Acts { get; private set; }

        /// <summary>Names of the methods called on the object itself (<c>Name()</c>, <c>this.Name()</c>).</summary>
        public HashSet<string> Calls { get; } = new(StringComparer.Ordinal);

        /// <summary>Names of the methods called on the base class (<c>base.Name()</c>).</summary>
        public HashSet<string> BaseCalls { get; } = new(StringComparer.Ordinal);

        public void Add(MethodDeclarationSyntax method)
        {
            foreach (var call in method.DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                var (calls, name) = call.Expression switch
                {
                    SimpleNameSyntax simple => (Calls, simple.Identifier.Text),
                    MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax } member => (Calls, member.Name.Identifier.Text),
                    MemberAccessExpressionSyntax { Expression: BaseExpressionSyntax } member => (BaseCalls, member.Name.Identifier.Text),
                    _ => (Calls, null)
                };
                if (name == "Act")
                {
                    Acts = true;
                }
                else if (name is not null)
                {
                    calls.Add(name);
                }
            }
        }
    }

    private sealed class TypeEntry
    {
        public Dictionary<string, MethodBody> Methods { get; } = new(StringComparer.Ordinal);

        public HashSet<string> Tests { get; } = new(StringComparer.Ordinal);

        public HashSet<string> BaseNames { get; } = new(StringComparer.Ordinal);

        public void Add(ClassDeclarationSyntax declaration)
        {
            foreach (var baseType in declaration.BaseList?.Types ?? [])
            {
                BaseNames.Add(SimpleTypeName(baseType.Type.ToString()));
            }

            foreach (var method in declaration.Members.OfType<MethodDeclarationSyntax>())
            {
                var name = method.Identifier.Text;
                if (!Methods.TryGetValue(name, out var body))
                {
                    body = new MethodBody();
                    Methods[name] = body;
                }

                body.Add(method);
                if (IsTest(method))
                {
                    Tests.Add(name);
                }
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
