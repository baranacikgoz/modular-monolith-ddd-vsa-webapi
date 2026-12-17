using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ReferenceGenerators.Settings;

/// <summary>
///     What can be set and how: the option classes of the options folder with the type, documentation, default written in
///     the code and validator rules of each setting, and the file of the configurations folder that binds each class. A value
///     of a file is never written. A setting whose name says it holds a secret and that does not say so in the code is a
///     problem, so a new credential cannot reach the reference unmarked.
/// </summary>
internal sealed class SettingsReferenceGenerator(string optionsDirectory, string configurationsDirectory, string root) : IReferenceGenerator
{
    public const string SecretMark = "SecretSetting";
    public const string PublicMark = "PublicSetting";

    private const int MaxDepth = 8;

    private static readonly HashSet<string> _listTypes = new(StringComparer.Ordinal)
    {
        "List", "IList", "IReadOnlyList", "IEnumerable", "IReadOnlyCollection", "ICollection", "HashSet", "ISet", "IReadOnlySet"
    };

    private static readonly HashSet<string> _dictionaryTypes = new(StringComparer.Ordinal)
    {
        "Dictionary", "IDictionary", "IReadOnlyDictionary"
    };

    public string Name => "settings-reference";

    public GeneratedReference Generate()
    {
        var source = OptionsSource.Read(optionsDirectory);
        var files = ConfigurationFiles.Read(configurationsDirectory, root);
        var problems = new List<string>();

        var sections = TopLevelClasses(source, files)
            .Select(declaration => SectionOf(declaration, source, files, problems))
            .ToList();

        var reference = new SettingsReference(
            1,
            sections,
            files.Unbound(sections.Select(s => s.Section).ToHashSet(StringComparer.OrdinalIgnoreCase)));

        var secrets = sections.Sum(s => s.Settings.Count(setting => setting.Secret));
        var summary =
            $"{sections.Count} sections, {sections.Sum(s => s.Settings.Count)} settings ({secrets} secret), {reference.UnboundFiles.Count} files bound by no class.";

        return new GeneratedReference(reference, problems, summary);
    }

    // A class that a file binds is a section. One that no file binds and another type of the folder holds as a property
    // (FirebaseServiceAccountOptions inside PushOptions) is part of that type. One that is neither is a section with no file.
    private static List<TypeDeclarationSyntax> TopLevelClasses(OptionsSource source, ConfigurationFiles files)
    {
        var classes = source.OptionsClasses().ToList();
        var held = classes
            .SelectMany(declaration => OptionsSource.Members(declaration).Select(member => CoreOf(member.Type).Name))
            .ToHashSet(StringComparer.Ordinal);

        return classes
            .Where(declaration => files.FileOf(declaration.Identifier.Text) is not null || !held.Contains(declaration.Identifier.Text))
            .ToList();
    }

    private static SectionEntry SectionOf(TypeDeclarationSyntax declaration, OptionsSource source, ConfigurationFiles files, List<string> problems)
    {
        var section = declaration.Identifier.Text;
        var file = files.FileOf(section);
        if (file is null)
        {
            problems.Add($"{section}: no file of the configurations folder has the key {section}, the host cannot bind it.");
        }

        var rules = source.ValidatorOf(section) is { } validator
            ? ValidatorRules.Of(validator, source).ToLookup(r => r.Path, r => r.Rule, StringComparer.Ordinal)
            : Enumerable.Empty<PathRule>().ToLookup(r => r.Path, r => r.Rule, StringComparer.Ordinal);

        var settings = new List<SettingEntry>();
        Flatten(declaration, [], section, source, files, rules, settings, problems, []);

        var known = settings.Select(s => s.Path).ToHashSet(StringComparer.Ordinal);
        var other = rules.Where(group => !known.Contains(group.Key)).SelectMany(group => group).ToList();

        return new SectionEntry(section, file, SourceComments.Summary(declaration), settings, other);
    }

    private static void Flatten(
        TypeDeclarationSyntax declaration,
        List<string> prefix,
        string section,
        OptionsSource source,
        ConfigurationFiles files,
        ILookup<string, RuleEntry> rules,
        List<SettingEntry> into,
        List<string> problems,
        HashSet<string> visiting)
    {
        if (prefix.Count > MaxDepth || !visiting.Add(declaration.Identifier.Text))
        {
            return;
        }

        foreach (var member in OptionsSource.Members(declaration))
        {
            var segments = prefix.Append(member.Name).ToList();
            var core = CoreOf(member.Type);

            into.Add(EntryOf(member, segments, PathText(segments), core, section, source, files, rules, problems));

            if (source.TypeNamed(core.Name) is { } nested && source.EnumNamed(core.Name) is null)
            {
                var childPrefix = core.Marker is null ? segments : [.. segments, core.Marker];
                Flatten(nested, childPrefix, section, source, files, rules, into, problems, visiting);
            }
        }

        visiting.Remove(declaration.Identifier.Text);
    }

    private static SettingEntry EntryOf(
        SettingMember member,
        IReadOnlyList<string> segments,
        string path,
        CoreType core,
        string section,
        OptionsSource source,
        ConfigurationFiles files,
        ILookup<string, RuleEntry> rules,
        List<string> problems)
    {
        var secret = member.Marks.ContainsKey(SecretMark);
        member.Marks.TryGetValue(PublicMark, out var publicBecause);
        var publicMarked = member.Marks.ContainsKey(PublicMark);

        if (!secret && !publicMarked && SecretNames.LooksSecret(member.Name, member.TypeText))
        {
            problems.Add($"{section}.{path}: the name says it holds a secret and the code does not. Mark it [{SecretMark}], or [{PublicMark}(\"reason\")] when it is not one.");
        }

        if (publicMarked && string.IsNullOrWhiteSpace(publicBecause))
        {
            problems.Add($"{section}.{path}: [{PublicMark}] needs the reason the setting is not a secret.");
        }

        if (secret && member.Default is { } written && written.StartsWith('"') && written != "\"\"")
        {
            problems.Add($"{section}.{path}: a secret setting has the value {written} written in the code as its default.");
        }

        return new SettingEntry(
            path,
            member.TypeText,
            member.Required,
            member.Type is NullableTypeSyntax,
            member.Summary,
            member.Summary is null ? member.Comment : null,
            member.Default,
            source.EnumNamed(core.Name)?.Members.Select(m => m.Identifier.Text).ToList(),
            secret,
            publicMarked ? publicBecause : null,
            files.Carries(section, segments),
            EnvironmentKey(section, segments),
            [.. rules[path]]);
    }

    private static CoreType CoreOf(TypeSyntax type)
    {
        switch (type)
        {
            case NullableTypeSyntax nullable:
                return CoreOf(nullable.ElementType);
            case ArrayTypeSyntax array:
                return new CoreType(CoreOf(array.ElementType).Name, "[]");
            case GenericNameSyntax generic when _listTypes.Contains(generic.Identifier.Text) && generic.TypeArgumentList.Arguments.Count == 1:
                return new CoreType(CoreOf(generic.TypeArgumentList.Arguments[0]).Name, "[]");
            case GenericNameSyntax generic when _dictionaryTypes.Contains(generic.Identifier.Text) && generic.TypeArgumentList.Arguments.Count == 2:
                return new CoreType(CoreOf(generic.TypeArgumentList.Arguments[1]).Name, "*");
            case QualifiedNameSyntax qualified:
                return new CoreType(qualified.Right.Identifier.Text, null);
            default:
                return new CoreType(type.ToString(), null);
        }
    }

    // Names joined by dots, a list marker stuck to the name it follows: Items[].Name, Keyed.*.Timeout.
    private static string PathText(IReadOnlyList<string> segments)
    {
        var text = new StringBuilder();
        foreach (var segment in segments)
        {
            if (text.Length > 0 && segment != "[]")
            {
                text.Append('.');
            }

            text.Append(segment);
        }

        return text.ToString();
    }

    private static string EnvironmentKey(string section, IEnumerable<string> segments)
    {
        var parts = segments.Select(segment => segment switch { "[]" => "{index}", "*" => "{key}", _ => segment });
        return string.Join("__", parts.Prepend(section));
    }

    private sealed record CoreType(string Name, string? Marker);
}
