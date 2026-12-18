using System.Collections;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Common.Application.JsonConverters;

/// <summary>
///     Refuses a <c>null</c> inside a list whose declaration does not allow one, at every depth of what is read.
///     System.Text.Json checks what a property is, never what its list holds, so the element would reach a validator or a
///     handler that reads it.
/// </summary>
public static class NullListElementRefusal
{
    public static void Apply(JsonTypeInfo type)
    {
        ArgumentNullException.ThrowIfNull(type);

        if (type.Kind != JsonTypeInfoKind.Object)
        {
            return;
        }

        var nullability = new NullabilityInfoContext();
        var lists = type.Properties
            .Where(p => p.Get is not null && p.AttributeProvider is PropertyInfo property && RefusesNullElements(nullability.Create(property)))
            .Select(p => (p.Name, Read: p.Get!))
            .ToArray();
        if (lists.Length == 0)
        {
            return;
        }

        var earlier = type.OnDeserialized;
        type.OnDeserialized = read =>
        {
            earlier?.Invoke(read);

            foreach (var (name, elementsOf) in lists)
            {
                if (elementsOf(read) is IEnumerable elements && elements.Cast<object?>().Any(element => element is null))
                {
                    throw new JsonException($"'{name}' must not hold a null.");
                }
            }
        };
    }

    private static bool RefusesNullElements(NullabilityInfo property)
    {
        var element = property.Type switch
        {
            { IsArray: true } => property.ElementType,
            { IsGenericType: true } type when type != typeof(string) && typeof(IEnumerable).IsAssignableFrom(type)
                                                && property.GenericTypeArguments.Length == 1 => property.GenericTypeArguments[0],
            _ => null
        };

        return element is { ReadState: NullabilityState.NotNull, Type.IsValueType: false };
    }
}
