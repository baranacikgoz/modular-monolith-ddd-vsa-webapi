namespace ReferenceGenerators.Settings;

/// <summary>
///     What the code says about whether a setting is a secret, and the rules that say it has to. The rule for the name is the
///     template's own (<see cref="SecretNames" />); this holds what to do with a setting it picks and what a mark is allowed
///     to say, so the generator that builds the entry of a setting has no say in it.
/// </summary>
internal sealed record SecretMarks(bool Secret, bool Public, string? PublicBecause)
{
    public const string SecretMark = "SecretSetting";
    public const string PublicMark = "PublicSetting";

    public static SecretMarks Of(SettingMember member)
    {
        member.Marks.TryGetValue(PublicMark, out var publicBecause);
        return new SecretMarks(member.Marks.ContainsKey(SecretMark), member.Marks.ContainsKey(PublicMark), publicBecause);
    }

    /// <summary>What is wrong with the marks of a setting, each as one sentence. Empty when nothing is.</summary>
    public IEnumerable<string> Problems(string where, SettingMember member)
    {
        if (!Secret && !Public && SecretNames.LooksSecret(member.Name, member.TypeText))
        {
            yield return $"{where}: the name says it holds a secret and the code does not. Mark it [{SecretMark}], or [{PublicMark}(\"reason\")] when it is not one.";
        }

        if (Public && string.IsNullOrWhiteSpace(PublicBecause))
        {
            yield return $"{where}: [{PublicMark}] needs the reason the setting is not a secret.";
        }

        if (Secret && member.Default is { } written && written.StartsWith('"') && written != "\"\"")
        {
            yield return $"{where}: a secret setting has the value {written} written in the code as its default.";
        }
    }
}
