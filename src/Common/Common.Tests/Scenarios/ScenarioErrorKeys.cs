using System.Collections.Concurrent;
using System.Reflection;
using System.Text.Json;
using Common.Domain.ResultMonad;

namespace Common.Tests.Scenarios;

/// <summary>
///     The error keys that a value written to the database holds. An error that production turns into data (why a job
///     failed, why a row of a file was rejected) never becomes a failed result, so what the act stored is where it shows.
///     A key is one that the loaded code declares: a static <see cref="Error" /> field, or a static property or method of
///     an error holder that makes one.
/// </summary>
internal static class ScenarioErrorKeys
{
    private const string HolderSuffix = "Errors";

    private static readonly ConcurrentDictionary<Assembly, HashSet<string>> _declared = new();

    /// <summary>
    ///     The keys in what the database gets for a member of this type: a text that is a key, or a JSON document that
    ///     holds keys. The name of an enum member is no error key, whatever it says.
    /// </summary>
    public static IEnumerable<string> In(Type? member, object? stored)
    {
        if (member is not null && (Nullable.GetUnderlyingType(member) ?? member).IsEnum)
        {
            return [];
        }

        IEnumerable<string> texts = stored switch
        {
            string text => TextsIn(text),
            IEnumerable<string> list => list,
            _ => []
        };

        return texts.Where(IsDeclared);
    }

    private static List<string> TextsIn(string text)
    {
        if (text is ['{' or '[', ..])
        {
            try
            {
                using var document = JsonDocument.Parse(text);
                var texts = new List<string>();
                Collect(document.RootElement, texts);
                return texts;
            }
            catch (JsonException)
            {
                // A text that only starts like a document is a text.
            }
        }

        return [text];
    }

    private static void Collect(JsonElement element, List<string> texts)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.String:
                texts.Add(element.GetString()!);
                break;
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    Collect(property.Value, texts);
                }

                break;
            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                {
                    Collect(item, texts);
                }

                break;
        }
    }

    private static bool IsDeclared(string key) =>
        AppDomain.CurrentDomain.GetAssemblies().Any(a => !a.IsDynamic && _declared.GetOrAdd(a, KeysOf).Contains(key));

    private static HashSet<string> KeysOf(Assembly assembly)
    {
        var domain = typeof(Error).Assembly;
        var keys = new HashSet<string>(StringComparer.Ordinal);
        if (assembly != domain && assembly.GetReferencedAssemblies().All(r => r.Name != domain.GetName().Name))
        {
            return keys;
        }

        const BindingFlags statics = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly;
        foreach (var type in assembly.GetTypes().Where(t => !t.ContainsGenericParameters))
        {
            keys.UnionWith(type.GetFields(statics)
                .Where(f => f.FieldType == typeof(Error))
                .Select(f => ((Error?)f.GetValue(null))?.Key)
                .OfType<string>());

            if (type == typeof(Error) || type.Name.EndsWith(HolderSuffix, StringComparison.Ordinal))
            {
                keys.UnionWith(type.GetMethods(statics)
                    .Where(m => m.ReturnType == typeof(Error) && !m.ContainsGenericParameters)
                    .Select(Made)
                    .OfType<string>());
            }
        }

        return keys;
    }

    // The key of a factory does not depend on its arguments. One that needs a real argument to answer declares none here.
    private static string? Made(MethodInfo factory)
    {
        var arguments = factory.GetParameters()
            .Select(p => p.ParameterType.IsValueType ? Activator.CreateInstance(p.ParameterType) : null)
            .ToArray();
        try
        {
            return ((Error?)factory.Invoke(null, arguments))?.Key;
        }
        catch (TargetInvocationException)
        {
            return null;
        }
    }
}
