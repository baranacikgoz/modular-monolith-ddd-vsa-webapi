using System.Text.RegularExpressions;

namespace Common.Application.Options;

/// <summary>
///     The one rule that tells a setting name that probably holds a secret from one that does not. It looks at the last word
///     of the name (<c>ClientSecret</c>, <c>ApiKey</c>, <c>Password</c>, <c>ConnectionString</c>), so
///     <c>IdempotencyKeyDuration</c> and <c>TokenCreate</c> are left alone. A setting it picks says which it is in the code:
///     <see cref="SecretSettingAttribute" />, or <see cref="PublicSettingAttribute" /> with the reason it is not one. The
///     architecture tests and the settings reference generator both apply it; the generator compiles this file as it stands,
///     so it has no dependency but the base library.
/// </summary>
public static partial class SecretSettingNames
{
    private static readonly HashSet<string> _secretWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "password", "passphrase", "secret", "secrets", "key", "keys", "token", "tokens", "credential", "credentials"
    };

    public static bool EndsInSecretWord(string name)
    {
        var words = WordPattern().Matches(name).Select(match => match.Value).ToList();
        return words.Count > 0
               && (_secretWords.Contains(words[^1])
                   || (words.Count > 1
                       && string.Equals(words[^2], "connection", StringComparison.OrdinalIgnoreCase)
                       && string.Equals(words[^1], "string", StringComparison.OrdinalIgnoreCase)));
    }

    [GeneratedRegex("[A-Z]+(?![a-z])|[A-Z][a-z0-9]*|[a-z0-9]+")]
    private static partial Regex WordPattern();
}
