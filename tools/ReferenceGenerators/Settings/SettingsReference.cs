namespace ReferenceGenerators.Settings;

/// <summary>
///     What the settings document holds: every option class that a file of the configurations folder binds, with its
///     settings. The values of those files are never read into it: the committed files are local defaults, the values that
///     count live in the secret store of each environment.
/// </summary>
internal sealed record SettingsReference(int Version, IReadOnlyList<SectionEntry> Sections, IReadOnlyList<UnboundFile> UnboundFiles);

/// <param name="Section">The top-level key of the configuration file, which is the class name.</param>
/// <param name="File">The file that binds the class, relative to the repository root. Null when no file does.</param>
/// <param name="OtherRules">Rules of the validator that name no setting of the class.</param>
internal sealed record SectionEntry(
    string Section,
    string? File,
    string? Summary,
    IReadOnlyList<SettingEntry> Settings,
    IReadOnlyList<RuleEntry> OtherRules);

/// <param name="Path">The setting inside the section. A list adds <c>[]</c>, a dictionary adds <c>*</c> for what it holds.</param>
/// <param name="Type">The type as it is written in the code.</param>
/// <param name="Default">The initializer written in the code. Null when there is none: the options rule says a missing key is never tolerated.</param>
/// <param name="Comment">A plain comment above the setting, for a setting with no summary.</param>
/// <param name="AllowedValues">The members of an enum type.</param>
/// <param name="Secret">Marked <c>SecretSetting</c>: delivered by the secret store, never logged.</param>
/// <param name="PublicBecause">Marked <c>PublicSetting</c>: looks secret by its name and is not, for this reason.</param>
/// <param name="InFile">Whether the committed file carries the key. Null under a list or a dictionary.</param>
/// <param name="EnvironmentKey">The name of the environment variable that overrides the setting.</param>
internal sealed record SettingEntry(
    string Path,
    string Type,
    bool Required,
    bool Nullable,
    string? Summary,
    string? Comment,
    string? Default,
    IReadOnlyList<string>? AllowedValues,
    bool Secret,
    string? PublicBecause,
    bool? InFile,
    string EnvironmentKey,
    IReadOnlyList<RuleEntry> Rules);

/// <param name="Check">The validator call as written (<c>GreaterThanOrEqualTo(100)</c>).</param>
/// <param name="Message">The message of the call, which says the rule in words.</param>
/// <param name="When">The condition the rule holds under.</param>
/// <param name="Each">The rule is applied to every item of a list.</param>
internal sealed record RuleEntry(string Check, string? Message, string? When, bool Each);

/// <summary>A file of the configurations folder that no option class binds (the feature flags, which bind a library's section).</summary>
internal sealed record UnboundFile(string File, IReadOnlyList<string> TopLevelKeys);
