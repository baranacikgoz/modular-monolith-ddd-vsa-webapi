using System.Xml.Linq;
using Microsoft.CodeAnalysis;

namespace BehaviorTracer.Analysis;

/// <summary>
///     The packages of the repository and whether each can reach outside the system, as
///     <c>Directory.Packages.props</c> declares it on the line of the package:
///     <c>&lt;PackageVersion Include="..." Version="..." LeavesSystem="true" /&gt;</c>. A package the code uses but only
///     another package brings in says it on a <c>&lt;TransitivePackage&gt;</c> line, which NuGet does not read, so
///     classifying it pins no version.
/// </summary>
internal sealed class PackageList
{
    public const string FileName = "Directory.Packages.props";

    private static readonly string[] _items = ["PackageVersion", "TransitivePackage"];

    private const string Metadata = "LeavesSystem";

    private readonly Dictionary<string, bool> _leaves = new(StringComparer.OrdinalIgnoreCase);

    private readonly List<string> _unclassified = [];

    private PackageList()
    {
    }

    /// <summary>A list without a package, for a program that references none.</summary>
    public static PackageList Empty { get; } = new();

    /// <summary>The packages that do not say whether they leave the system.</summary>
    public IReadOnlyList<string> Unclassified => _unclassified;

    public bool Lists(string package) => _leaves.ContainsKey(package) || _unclassified.Contains(package, StringComparer.OrdinalIgnoreCase);

    public bool LeavesSystem(string package) => _leaves.GetValueOrDefault(package);

    /// <summary>The list of the nearest folder above the project that has one, as MSBuild finds it.</summary>
    public static PackageList Above(string projectFile)
    {
        for (var folder = Path.GetDirectoryName(Path.GetFullPath(projectFile)); folder is not null; folder = Path.GetDirectoryName(folder))
        {
            var file = Path.Combine(folder, FileName);
            if (File.Exists(file))
            {
                return Parse(File.ReadAllText(file), file);
            }
        }

        throw new FileNotFoundException($"No {FileName} is above {projectFile}.");
    }

    public static PackageList Parse(string xml, string source = FileName)
    {
        var list = new PackageList();
        foreach (var item in XDocument.Parse(xml).Descendants().Where(e => _items.Contains(e.Name.LocalName)))
        {
            var package = item.Attribute("Include")?.Value ?? throw new InvalidDataException($"{source}: a {item.Name.LocalName} has no Include.");
            switch (item.Attribute(Metadata)?.Value)
            {
                case "true":
                    list._leaves[package] = true;
                    break;
                case "false":
                    list._leaves[package] = false;
                    break;
                case null:
                    list._unclassified.Add(package);
                    break;
                default:
                    throw new InvalidDataException($"{source}: {Metadata} of {package} is neither true nor false.");
            }
        }

        return list;
    }
}

/// <summary>The package an assembly of a compilation comes from.</summary>
internal delegate string? PackageOfAssembly(Compilation compilation, IAssemblySymbol assembly);

internal static class NuGetFolder
{
    private static readonly char[] _separators = ['/', '\\'];

    /// <summary>
    ///     Read from where the reference lies, <c>&lt;package&gt;/&lt;version&gt;/lib|ref/...</c>. Null for a project of the
    ///     repository and for an assembly of the framework, which lies under <c>packs</c>.
    /// </summary>
    public static string? PackageOf(Compilation compilation, IAssemblySymbol assembly)
    {
        if (compilation.GetMetadataReference(assembly) is not PortableExecutableReference { FilePath: { } path })
        {
            return null;
        }

        var parts = path.Split(_separators);
        var folder = Array.FindLastIndex(parts, p => p is "lib" or "ref");
        return folder < 2 || parts.Contains("packs") ? null : parts[folder - 2];
    }
}
