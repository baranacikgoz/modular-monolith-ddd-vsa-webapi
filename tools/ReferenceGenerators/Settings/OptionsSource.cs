using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ReferenceGenerators.Settings;

/// <summary>A property of an options class, as the source says it.</summary>
/// <param name="Marks">Attributes on the property, by name without the <c>Attribute</c> suffix, with the text of the first string argument.</param>
internal sealed record SettingMember(
    string Name,
    TypeSyntax Type,
    bool Required,
    string? Default,
    string? Summary,
    string? Comment,
    IReadOnlyDictionary<string, string?> Marks)
{
    public string TypeText => Type.ToString();
}

/// <summary>
///     The declarations of the options folder, parsed and not compiled: a class, its properties with their documentation and
///     initializers, the enums they name and the validators that check them. Only the shape of the declarations is read, so
///     the folder is read the same way whether or not the project builds.
/// </summary>
internal sealed class OptionsSource
{
    private const string OptionsSuffix = "Options";
    private static readonly string[] _validatorBases = ["CustomValidator", "AbstractValidator"];

    private static readonly CSharpParseOptions _parseOptions = new(LanguageVersion.Preview, DocumentationMode.Parse);

    private readonly Dictionary<string, TypeDeclarationSyntax> _types = new(StringComparer.Ordinal);
    private readonly Dictionary<string, EnumDeclarationSyntax> _enums = new(StringComparer.Ordinal);
    private readonly Dictionary<string, TypeDeclarationSyntax> _validators = new(StringComparer.Ordinal);

    private OptionsSource()
    {
    }

    public static OptionsSource Read(string directory)
    {
        var source = new OptionsSource();
        foreach (var file in Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            var root = CSharpSyntaxTree.ParseText(File.ReadAllText(file), _parseOptions).GetRoot();
            foreach (var node in root.DescendantNodes())
            {
                switch (node)
                {
                    case EnumDeclarationSyntax declaration:
                        source._enums.TryAdd(declaration.Identifier.Text, declaration);
                        break;
                    case TypeDeclarationSyntax declaration:
                        source.Add(declaration);
                        break;
                }
            }
        }

        return source;
    }

    /// <summary>The classes that become a section of the configuration: named like <c>XOptions</c>, concrete, and not a validator.</summary>
    public IEnumerable<TypeDeclarationSyntax> OptionsClasses()
    {
        return _types.Values
            .OfType<ClassDeclarationSyntax>()
            .Where(declaration => declaration.Identifier.Text.EndsWith(OptionsSuffix, StringComparison.Ordinal)
                                  && !declaration.Modifiers.Any(m => m.IsKind(SyntaxKind.AbstractKeyword) || m.IsKind(SyntaxKind.StaticKeyword))
                                  && !_validators.ContainsValue(declaration))
            .OrderBy(declaration => declaration.Identifier.Text, StringComparer.Ordinal);
    }

    public TypeDeclarationSyntax? TypeNamed(string name) => _types.GetValueOrDefault(name);

    public EnumDeclarationSyntax? EnumNamed(string name) => _enums.GetValueOrDefault(name);

    /// <summary>The validator class of a type, by the type it validates.</summary>
    public TypeDeclarationSyntax? ValidatorOf(string typeName) => _validators.GetValueOrDefault(typeName);

    public TypeDeclarationSyntax? ValidatorNamed(string validatorName)
    {
        return _validators.Values.FirstOrDefault(validator => validator.Identifier.Text == validatorName);
    }

    public static IReadOnlyList<SettingMember> Members(TypeDeclarationSyntax declaration)
    {
        var members = new List<SettingMember>();

        if (declaration.ParameterList is { } parameters)
        {
            members.AddRange(parameters.Parameters.Select(parameter => new SettingMember(
                parameter.Identifier.Text,
                parameter.Type!,
                false,
                parameter.Default?.Value.ToString(),
                null,
                null,
                MarksOf(parameter.AttributeLists))));
        }

        members.AddRange(declaration.Members
            .OfType<PropertyDeclarationSyntax>()
            .Where(IsBindable)
            .Select(property => new SettingMember(
                property.Identifier.Text,
                property.Type,
                property.Modifiers.Any(m => m.IsKind(SyntaxKind.RequiredKeyword)),
                property.Initializer is { } initializer ? Compact(initializer.Value.ToString()) : null,
                SourceComments.Summary(property),
                SourceComments.Comment(property),
                MarksOf(property.AttributeLists))));

        return members;
    }

    private void Add(TypeDeclarationSyntax declaration)
    {
        _types.TryAdd(declaration.Identifier.Text, declaration);

        var validated = declaration.BaseList?.Types
            .Select(baseType => baseType.Type)
            .OfType<GenericNameSyntax>()
            .FirstOrDefault(name => _validatorBases.Contains(name.Identifier.Text) && name.TypeArgumentList.Arguments.Count == 1);
        if (validated is not null)
        {
            _validators.TryAdd(validated.TypeArgumentList.Arguments[0].ToString(), declaration);
        }
    }

    private static bool IsBindable(PropertyDeclarationSyntax property)
    {
        return property.Modifiers.Any(m => m.IsKind(SyntaxKind.PublicKeyword))
               && !property.Modifiers.Any(m => m.IsKind(SyntaxKind.StaticKeyword))
               && property.AccessorList?.Accessors.Any(a => a.IsKind(SyntaxKind.GetAccessorDeclaration)) == true;
    }

    private static Dictionary<string, string?> MarksOf(SyntaxList<AttributeListSyntax> lists)
    {
        var marks = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var attribute in lists.SelectMany(list => list.Attributes))
        {
            var name = attribute.Name.ToString().Split('.')[^1];
            name = name.EndsWith("Attribute", StringComparison.Ordinal) ? name[..^"Attribute".Length] : name;
            var argument = attribute.ArgumentList?.Arguments.FirstOrDefault()?.Expression;
            marks[name] = argument is LiteralExpressionSyntax literal ? literal.Token.ValueText : argument?.ToString();
        }

        return marks;
    }

    private static string Compact(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
