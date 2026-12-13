using System.Collections;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Host.Tests;

// Recognizes a member that holds a credential or personal data by its name, and finds such members in a type. Read by
// the tests that keep them out of the request log and the audit log.
internal static partial class PersonalDataMembers
{
    private static readonly HashSet<string> Words = new(StringComparer.OrdinalIgnoreCase)
    {
        "Password", "Secret", "Otp", "Token", "Credential", "Credentials", "Iban", "Phone", "Email", "Note", "Notes"
    };

    private static readonly HashSet<string> WordPairs = new(StringComparer.OrdinalIgnoreCase)
    {
        "FirstName", "LastName", "FullName", "BirthDate", "HolderName", "ClientName", "ConsumerName", "ContactName",
        "OwnerName", "ApiKey", "CardKey", "UserKey"
    };

    public static bool Matches(string name)
    {
        var words = Word().Matches(name).Select(m => m.Value).ToList();

        return words.Exists(Words.Contains)
               || words.Zip(words.Skip(1), string.Concat).Any(WordPairs.Contains);
    }

    /// <summary>The <c>Type.Member</c> names of the text members in <paramref name="type" /> and everything it holds.</summary>
    public static IEnumerable<PropertyInfo> In(Type type)
    {
        return In(type, []);
    }

    public static Type ElementType(Type type)
    {
        var underlying = Nullable.GetUnderlyingType(type) ?? type;
        if (underlying == typeof(string))
        {
            return underlying;
        }

        var enumerable = underlying.GetInterfaces().Append(underlying)
            .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEnumerable<>));

        return enumerable is null ? underlying : ElementType(enumerable.GetGenericArguments()[0]);
    }

    // A string, a list of strings, or a value object wrapping one string in its Value member. A record with one member
    // of another name (a request holding only a code) is not such a wrapper: its member is looked at by its own name.
    public static bool IsText(Type type)
    {
        var element = ElementType(type);

        return element == typeof(string)
               || (IsOwn(element)
                   && element.GetProperties(BindingFlags.Public | BindingFlags.Instance) is [{ Name: "Value" } single]
                   && single.PropertyType == typeof(string));
    }

    public static bool IsOwn(Type type)
    {
        var assembly = type.Assembly.GetName().Name ?? string.Empty;

        return !type.IsInterface
               && !typeof(Delegate).IsAssignableFrom(type)
               && !assembly.StartsWith("System", StringComparison.Ordinal)
               && !assembly.StartsWith("Microsoft", StringComparison.Ordinal);
    }

    private static IEnumerable<PropertyInfo> In(Type type, HashSet<Type> seen)
    {
        var element = ElementType(type);
        if (typeof(IDictionary).IsAssignableFrom(element) || !IsOwn(element) || !seen.Add(element))
        {
            yield break;
        }

        foreach (var property in element.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                     .Where(p => p.GetIndexParameters().Length == 0))
        {
            if (Matches(property.Name) && IsText(property.PropertyType))
            {
                yield return property;
                continue;
            }

            foreach (var nested in In(property.PropertyType, seen))
            {
                yield return nested;
            }
        }
    }

    [GeneratedRegex("[A-Z]+(?![a-z])|[A-Z]?[a-z]+|[0-9]+")]
    private static partial Regex Word();
}
