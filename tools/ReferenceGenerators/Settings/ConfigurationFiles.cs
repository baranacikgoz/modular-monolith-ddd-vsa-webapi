using System.Text.Json;

namespace ReferenceGenerators.Settings;

/// <summary>
///     The files of the configurations folder, read for their keys only. A value is never taken out of a file: the key
///     tree is all that is kept, because the shape is what the reference states and what a deployed environment holds is
///     not in the repository.
/// </summary>
internal sealed class ConfigurationFiles
{
    private readonly Dictionary<string, (string File, KeyNode Node)> _bySection = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<(string File, IReadOnlyList<string> Keys)> _files = [];

    private ConfigurationFiles()
    {
    }

    public static ConfigurationFiles Read(string directory, string root)
    {
        var files = new ConfigurationFiles();
        if (!Directory.Exists(directory))
        {
            return files;
        }

        foreach (var path in Directory.EnumerateFiles(directory, "*.json").Order(StringComparer.Ordinal))
        {
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            var relative = System.IO.Path.GetRelativePath(root, path).Replace('\\', '/');
            var tree = KeyNode.Of(document.RootElement);
            files._files.Add((relative, [.. tree.Children.Keys]));

            foreach (var (key, node) in tree.Children)
            {
                files._bySection.TryAdd(key, (relative, node));
            }
        }

        return files;
    }

    public string? FileOf(string section) => _bySection.TryGetValue(section, out var found) ? found.File : null;

    /// <summary>Files none of whose top-level keys is one of <paramref name="sections" />.</summary>
    public IReadOnlyList<UnboundFile> Unbound(IReadOnlySet<string> sections)
    {
        return _files
            .Where(file => !file.Keys.Any(sections.Contains))
            .Select(file => new UnboundFile(file.File, file.Keys))
            .ToList();
    }

    /// <summary>
    ///     True when the file carries the key at <paramref name="path" /> (names matched without regard to case, the way the
    ///     configuration binder matches them). Null when the path goes through a list or a dictionary, whose content the
    ///     class does not name.
    /// </summary>
    public bool? Carries(string section, IReadOnlyList<string> path)
    {
        if (!_bySection.TryGetValue(section, out var found))
        {
            return false;
        }

        var current = found.Node;
        foreach (var segment in path)
        {
            if (segment is "[]" or "*")
            {
                return null;
            }

            if (!current.Children.TryGetValue(segment, out var next))
            {
                return false;
            }

            current = next;
        }

        return true;
    }

    /// <summary>The keys of a JSON object, nested. A value that is not an object is a leaf: what it holds is dropped here.</summary>
    private sealed class KeyNode
    {
        public Dictionary<string, KeyNode> Children { get; } = new(StringComparer.OrdinalIgnoreCase);

        public static KeyNode Of(JsonElement element)
        {
            var node = new KeyNode();
            if (element.ValueKind == JsonValueKind.Object)
            {
                foreach (var property in element.EnumerateObject())
                {
                    node.Children[property.Name] = Of(property.Value);
                }
            }

            return node;
        }
    }
}
