using System.Reflection;

namespace ReferenceGenerators.Reflection;

/// <summary>Questions about a type of the host's assemblies, asked by full name.</summary>
internal static class TypeFacts
{
    public static bool IsConcreteClass(Type type) => type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false };

    /// <summary>True when the type, or one of its base types, is the named class.</summary>
    public static bool Inherits(Type type, string baseFullName)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (FullNameOf(current) == baseFullName)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>True when the type, or one of its base types, implements the named interface.</summary>
    public static bool Implements(Type type, string interfaceFullName)
    {
        return type.GetInterfaces().Any(i => FullNameOf(i) == interfaceFullName);
    }

    /// <summary>The type arguments of every construction of the named open generic interface the type implements.</summary>
    public static IEnumerable<Type[]> ImplementedArguments(Type type, string openInterfaceFullName)
    {
        return type.GetInterfaces()
            .Where(i => i.IsGenericType && FullNameOf(i) == openInterfaceFullName)
            .Select(i => i.GetGenericArguments());
    }

    /// <summary>The outermost type a nested type is declared in. A lambda and an async method live in a nested type the compiler writes.</summary>
    public static Type Root(Type type)
    {
        var current = type;
        while (current.DeclaringType is not null)
        {
            current = current.DeclaringType;
        }

        return current;
    }

    /// <summary>
    ///     The name the type carries as a business term. Null when it has no <c>BusinessTerm</c>, the empty text when the term
    ///     is empty.
    /// </summary>
    public static string? BusinessTerm(Type type)
    {
        var attribute = type.GetCustomAttributesData().FirstOrDefault(data => data.AttributeType.FullName == PlatformTypes.BusinessTerm);
        return attribute is null ? null : attribute.ConstructorArguments.FirstOrDefault().Value as string ?? string.Empty;
    }

    /// <summary>The generic definition's name for a constructed generic type, the plain full name for any other.</summary>
    public static string FullNameOf(Type type)
    {
        return (type.IsGenericType && !type.IsGenericTypeDefinition ? type.GetGenericTypeDefinition() : type).FullName ?? type.Name;
    }

    public static string DisplayName(Type type) => (type.FullName ?? type.Name).Replace('+', '.');
}
