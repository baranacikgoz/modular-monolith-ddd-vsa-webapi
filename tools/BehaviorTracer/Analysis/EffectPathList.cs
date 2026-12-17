using System.Text.Json;
using BehaviorTracer.Model;

namespace BehaviorTracer.Analysis;

/// <summary>What a listed call is, and whether the effect is named after the first type argument of the call (the table a helper writes) instead of the call itself.</summary>
internal sealed record EffectPath(EffectKind Kind, bool TargetFromTypeArgument);

/// <summary>
///     The one list of calls that leave the system or change another system: a message to a person, a stored object,
///     a call that changes an external service, a row a platform helper writes, a message put on the bus or sent to another
///     module. A call that is not on the list is walked as ordinary code and shows no effect of its own. A product adds the
///     interfaces of its own beside the template's.
///     <para>
///         A type of kind <c>creates</c> is a factory: it is no effect itself, but what its listed methods return is an
///         object of a listed interface that no registration names, and the scenario recorder puts its stand-in around it.
///     </para>
/// </summary>
internal sealed class EffectPathList
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private static readonly HashSet<EffectKind> AllowedKinds =
        [EffectKind.Sends, EffectKind.Stores, EffectKind.Calls, EffectKind.Upserts, EffectKind.Publishes, EffectKind.Requests];

    /// <summary>The kind of a list entry that marks a factory, which is not an effect of the card.</summary>
    private const string FactoryKind = "creates";

    private readonly Dictionary<(string Type, string Method), EffectPath> _paths = [];

    private readonly HashSet<string> _types = new(StringComparer.Ordinal);

    private readonly HashSet<string> _factories = new(StringComparer.Ordinal);

    public static EffectPathList Load(IEnumerable<string> files)
    {
        var list = new EffectPathList();
        foreach (var file in files)
        {
            list.Add(File.ReadAllText(file), file);
        }

        return list;
    }

    public static EffectPathList Parse(string json)
    {
        var list = new EffectPathList();
        list.Add(json, "the effect path list");
        return list;
    }

    public bool TryGet(string typeName, string method, out EffectPath path) => _paths.TryGetValue((typeName, method), out path!);

    /// <summary>Whether the list names the type, whichever of its calls it lists.</summary>
    public bool ListsType(string typeName) => _types.Contains(typeName);

    /// <summary>Whether the list marks the type as a factory of listed objects.</summary>
    public bool IsFactory(string typeName) => _factories.Contains(typeName);

    private void Add(string json, string source)
    {
        var document = JsonSerializer.Deserialize<EffectPathDocument>(json, JsonOptions)
                       ?? throw new InvalidDataException($"{source} is empty.");
        foreach (var item in document.EffectPaths)
        {
            if (string.Equals(item.Kind, FactoryKind, StringComparison.OrdinalIgnoreCase))
            {
                _types.Add(item.Type);
                _factories.Add(item.Type);
                continue;
            }

            if (!Enum.TryParse<EffectKind>(item.Kind, ignoreCase: true, out var kind) || !AllowedKinds.Contains(kind))
            {
                throw new InvalidDataException(
                    $"{source}: the kind '{item.Kind}' of {item.Type} is not one of sends, stores, calls, upserts, publishes, requests, creates.");
            }

            _types.Add(item.Type);
            foreach (var method in item.Methods)
            {
                Add(item.Type, method, new EffectPath(kind, item.TargetFromTypeArgument), source);
            }
        }
    }

    private void Add(string typeName, string method, EffectPath path, string source)
    {
        if (_paths.TryGetValue((typeName, method), out var existing) && existing != path)
        {
            throw new InvalidDataException($"{source}: {typeName}.{method} is listed twice with different meanings.");
        }

        _paths[(typeName, method)] = path;
    }

    private sealed record EffectPathDocument(List<EffectPathItem> EffectPaths);

    private sealed record EffectPathItem(string Type, string Kind, List<string> Methods, bool TargetFromTypeArgument);
}
