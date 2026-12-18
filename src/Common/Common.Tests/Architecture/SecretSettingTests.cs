using System.Reflection;
using Common.Application.Options;
using Xunit;

namespace Common.Tests.Architecture;

#pragma warning disable CA1515 // Consider making public types internal

/// <summary>
/// A setting whose name says it holds a secret (<c>Password</c>, <c>ClientSecret</c>, <c>ApiKey</c>, <c>ConnectionString</c>)
/// says in the code whether it is one: <see cref="SecretSettingAttribute" />, or <see cref="PublicSettingAttribute" /> with the
/// reason it is not. The settings reference marks the secret ones and never writes a value of a file, so a credential added
/// without a mark would be listed as an ordinary setting. The rule for the name is <see cref="SecretSettingNames" />.
/// </summary>
public sealed class SecretSettingTests
{
    private static List<PropertyInfo> Settings { get; } = typeof(SecretSettingNames).Assembly.GetTypes()
        .Where(IsOptionsClass)
        .SelectMany(Flatten)
        .Distinct()
        .ToList();

    [Fact]
    public void ASettingNamedLikeASecret_SaysInTheCodeWhetherItIsOne()
    {
        var unmarked = Settings
            .Where(property => HoldsText(property.PropertyType) && SecretSettingNames.EndsInSecretWord(property.Name))
            .Where(property => property.GetCustomAttribute<SecretSettingAttribute>() is null && property.GetCustomAttribute<PublicSettingAttribute>() is null)
            .Select(property => $"{property.DeclaringType!.Name}.{property.Name}")
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.True(
            unmarked.Count == 0,
            "The name says the setting holds a secret and the code does not. Mark it [SecretSetting], or [PublicSetting(\"reason\")] when it is not one:\n"
            + string.Join("\n", unmarked));
    }

    [Fact]
    public void APublicSetting_GivesTheReason()
    {
        var withoutReason = Settings
            .Where(property => property.GetCustomAttribute<PublicSettingAttribute>() is { } mark && string.IsNullOrWhiteSpace(mark.Reason))
            .Select(property => $"{property.DeclaringType!.Name}.{property.Name}")
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.True(withoutReason.Count == 0, "[PublicSetting] needs the reason the setting is not a secret:\n" + string.Join("\n", withoutReason));
    }

    [Fact]
    public void TheOptionsAreFound()
    {
        Assert.Contains(Settings, property => property.GetCustomAttribute<SecretSettingAttribute>() is not null);
    }

    private static bool IsOptionsClass(Type type)
    {
        return type is { IsClass: true, IsAbstract: false, Namespace: "Common.Application.Options" }
               && type.Name.EndsWith("Options", StringComparison.Ordinal);
    }

    // The settings of a class and of the classes of the same folder it holds, to any depth.
    private static IEnumerable<PropertyInfo> Flatten(Type type) => Flatten(type, []);

    private static IEnumerable<PropertyInfo> Flatten(Type type, HashSet<Type> visited)
    {
        if (!visited.Add(type))
        {
            yield break;
        }

        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            yield return property;

            foreach (var nested in Underlying(property.PropertyType).Where(t => t is { IsClass: true, Namespace: "Common.Application.Options" }))
            {
                foreach (var inner in Flatten(nested, visited))
                {
                    yield return inner;
                }
            }
        }
    }

    // The type itself, or what a list, an array or a dictionary holds.
    private static Type[] Underlying(Type type)
    {
        if (type.IsArray)
        {
            return [type.GetElementType()!];
        }

        return type.IsGenericType ? type.GetGenericArguments() : [type];
    }

    private static bool HoldsText(Type type)
    {
        return type == typeof(string)
               || (type.IsArray && type.GetElementType() == typeof(string))
               || (type.IsGenericType && type.GetGenericArguments() is [var only] && only == typeof(string));
    }
}
