using System.Text.RegularExpressions;
using Common.Application.Options;

namespace ReferenceGenerators.Settings;

/// <summary>
///     Whether a property of an option class probably holds a secret. The rule for the name is the template's own
///     (<see cref="SecretSettingNames" />, compiled into this tool from its source file); this adds the type, because the rule
///     only concerns text: a number or a flag never matches.
/// </summary>
internal static partial class SecretNames
{
    public static bool LooksSecret(string name, string typeText) => HoldsText(typeText) && SecretSettingNames.EndsInSecretWord(name);

    // string, string?, and a list or an array of them.
    private static bool HoldsText(string typeText)
    {
        var type = typeText.Replace("?", string.Empty, StringComparison.Ordinal).Trim();
        return type is "string" or "String" or "string[]"
               || ListOfStrings().IsMatch(type);
    }

    [GeneratedRegex(@"^(IReadOnlyList|IReadOnlyCollection|IEnumerable|IList|ICollection|List|HashSet)<\s*string\s*>$")]
    private static partial Regex ListOfStrings();
}
