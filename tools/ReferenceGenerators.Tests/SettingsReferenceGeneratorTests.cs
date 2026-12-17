using ReferenceGenerators.Settings;
using ReferenceGenerators.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace ReferenceGenerators.Tests;

/// <summary>
///     The settings reference is written from the option classes. The values of the committed configuration files never
///     reach it, and a setting whose name says it holds a secret has to say so in the code.
/// </summary>
public sealed class SettingsReferenceGeneratorTests : IDisposable
{
    private const string FileValue = "value-of-the-committed-file-5f3a";

    private const string Marks = """
        namespace Sample.Options;

        [AttributeUsage(AttributeTargets.Property)]
        public sealed class SecretSettingAttribute : Attribute;

        [AttributeUsage(AttributeTargets.Property)]
        public sealed class PublicSettingAttribute(string reason) : Attribute
        {
            public string Reason { get; } = reason;
        }
        """;

    private const string Mail = """
        namespace Sample.Options;

        /// <summary>How mail leaves the system.</summary>
        public sealed class MailOptions
        {
            /// <summary>The server that takes the mail.</summary>
            public required string Host { get; init; }

            public int Port { get; init; } = 25;

            // Which way the mail goes out.
            public MailMode Mode { get; init; }

            [SecretSetting]
            public string ApiKey { get; init; } = string.Empty;

            public RetryOptions Retry { get; init; } = new();

            public List<string> Senders { get; init; } = [];

            public Dictionary<string, TemplateOptions> Templates { get; init; } = [];
        }

        public enum MailMode
        {
            Direct,
            Relay
        }

        public sealed class RetryOptions
        {
            /// <summary>How many times a failed delivery is tried again.</summary>
            public int Attempts { get; init; }
        }

        public sealed class TemplateOptions
        {
            public string Title { get; init; } = string.Empty;
        }

        public sealed class MailOptionsValidator : CustomValidator<MailOptions>
        {
            public MailOptionsValidator()
            {
                RuleFor(x => x.Port).InclusiveBetween(1, 65535).WithMessage("Port is a TCP port.");
                RuleFor(x => x.Host).NotEmpty().When(x => x.Mode == MailMode.Relay);
                RuleFor(x => x.Retry.Attempts).GreaterThanOrEqualTo(0);
            }
        }
        """;

    private const string MailFile = $$"""
        {
          "MailOptions": {
            "Host": "{{FileValue}}",
            "Port": 2525,
            "ApiKey": "{{FileValue}}",
            "Retry": { "Attempts": 3 },
            "Templates": { "Welcome": { "Title": "{{FileValue}}" } }
          }
        }
        """;

    private readonly Workspace _workspace = new();

    public void Dispose() => _workspace.Dispose();

    private GeneratedReference Generate(params (string Name, string Source)[] options) =>
        Generate(options, [("mail.json", MailFile)]);

    private GeneratedReference Generate((string Name, string Source)[] options, (string Name, string Json)[] configurations)
    {
        foreach (var (name, source) in options.Prepend(("Marks.cs", Marks)))
        {
            _workspace.Write($"src/Options/{name}", source);
        }

        foreach (var (name, json) in configurations)
        {
            _workspace.Write($"src/Configurations/{name}", json);
        }

        return new SettingsReferenceGenerator(_workspace.PathOf("src/Options"), _workspace.PathOf("src/Configurations"), _workspace.Root).Generate();
    }

    private static SectionEntry Section(GeneratedReference result, string name) =>
        Assert.Single(Assert.IsType<SettingsReference>(result.Document).Sections, s => s.Section == name);

    private static SettingEntry Setting(GeneratedReference result, string section, string path) =>
        Assert.Single(Section(result, section).Settings, s => s.Path == path);

    [Fact]
    public void ASection_NamesItsClass_ItsSummary_AndTheFileThatBindsIt()
    {
        var result = Generate(("Mail.cs", Mail));

        var section = Section(result, "MailOptions");
        Assert.Equal("How mail leaves the system.", section.Summary);
        Assert.Equal("src/Configurations/mail.json", section.File);
        Assert.Empty(result.Problems);
    }

    [Fact]
    public void ASetting_NamesItsTypeSummaryDefaultAndEnvironmentKey()
    {
        var result = Generate(("Mail.cs", Mail));

        var host = Setting(result, "MailOptions", "Host");
        Assert.Equal("string", host.Type);
        Assert.True(host.Required);
        Assert.Equal("The server that takes the mail.", host.Summary);
        Assert.Equal("MailOptions__Host", host.EnvironmentKey);

        var port = Setting(result, "MailOptions", "Port");
        Assert.Equal("25", port.Default);
        Assert.False(port.Required);
    }

    [Fact]
    public void ASettingWithNoSummary_KeepsThePlainCommentAboveIt()
    {
        var mode = Setting(Generate(("Mail.cs", Mail)), "MailOptions", "Mode");

        Assert.Null(mode.Summary);
        Assert.Equal("Which way the mail goes out.", mode.Comment);
    }

    [Fact]
    public void AnEnumSetting_ListsTheValuesItAccepts()
    {
        var mode = Setting(Generate(("Mail.cs", Mail)), "MailOptions", "Mode");

        Assert.Equal(["Direct", "Relay"], mode.AllowedValues);
    }

    [Fact]
    public void ANestedClass_IsFlattenedIntoPaths_ADictionaryIntoAStarAndAListIntoBrackets()
    {
        var result = Generate(("Mail.cs", Mail));
        var paths = Section(result, "MailOptions").Settings.Select(s => s.Path).ToList();

        Assert.Contains("Retry.Attempts", paths);
        Assert.Contains("Senders", paths);
        Assert.Contains("Templates.*.Title", paths);
        Assert.Equal("MailOptions__Templates__{key}__Title", Setting(result, "MailOptions", "Templates.*.Title").EnvironmentKey);
        Assert.DoesNotContain(Assert.IsType<SettingsReference>(result.Document).Sections, s => s.Section is "RetryOptions" or "TemplateOptions");
    }

    [Fact]
    public void ASetting_SaysWhetherTheCommittedFileCarriesItsKey()
    {
        var result = Generate(("Mail.cs", Mail));

        Assert.True(Setting(result, "MailOptions", "Port").InFile);
        Assert.True(Setting(result, "MailOptions", "Retry.Attempts").InFile);
        Assert.False(Setting(result, "MailOptions", "Mode").InFile);
        Assert.Null(Setting(result, "MailOptions", "Templates.*.Title").InFile);
    }

    [Fact]
    public void TheRulesOfTheValidator_AreWrittenOnTheSettingTheyCheck()
    {
        var result = Generate(("Mail.cs", Mail));

        var port = Assert.Single(Setting(result, "MailOptions", "Port").Rules);
        Assert.Equal("InclusiveBetween(1, 65535)", port.Check);
        Assert.Equal("Port is a TCP port.", port.Message);

        var host = Assert.Single(Setting(result, "MailOptions", "Host").Rules);
        Assert.Equal("NotEmpty()", host.Check);
        Assert.Equal("x.Mode == MailMode.Relay", host.When);

        Assert.Equal("GreaterThanOrEqualTo(0)", Assert.Single(Setting(result, "MailOptions", "Retry.Attempts").Rules).Check);
    }

    [Fact]
    public void AValueOfAConfigurationFile_IsNeverWrittenToTheDocument()
    {
        var result = Generate(("Mail.cs", Mail));

        Assert.DoesNotContain(FileValue, ReferenceJson.Write(result.Document), StringComparison.Ordinal);
        Assert.DoesNotContain("2525", ReferenceJson.Write(result.Document), StringComparison.Ordinal);
    }

    [Fact]
    public void ASecretSetting_IsMarkedSecret_AndIsNotAProblem()
    {
        var result = Generate(("Mail.cs", Mail));

        Assert.True(Setting(result, "MailOptions", "ApiKey").Secret);
        Assert.False(Setting(result, "MailOptions", "Host").Secret);
        Assert.Empty(result.Problems);
    }

    [Fact]
    public void ASettingNamedLikeASecret_WithNoMark_IsAProblem()
    {
        var unmarked = """
            namespace Sample.Options;

            public sealed class MailOptions
            {
                public string Host { get; init; } = string.Empty;

                public string ClientSecret { get; init; } = string.Empty;
            }
            """;

        var result = Generate(("Mail.cs", unmarked));

        var problem = Assert.Single(result.Problems);
        Assert.Contains("MailOptions.ClientSecret", problem, StringComparison.Ordinal);
        Assert.Contains("[SecretSetting]", problem, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Password", "string")]
    [InlineData("ApiKey", "string?")]
    [InlineData("ConnectionString", "string")]
    [InlineData("SigningKeys", "List<string>")]
    [InlineData("AccessToken", "string[]")]
    public void ANameThatEndsInASecretWord_OfATextType_IsAProblemUnlessMarked(string name, string type)
    {
        var source = $$"""
            namespace Sample.Options;

            public sealed class MailOptions
            {
                public {{type}} {{name}} { get; init; }
            }
            """;

        Assert.Single(Generate(("Mail.cs", source)).Problems);
    }

    [Theory]
    [InlineData("IdempotencyKeyDuration", "TimeSpan")]
    [InlineData("TokenLifetime", "string")]
    [InlineData("MaxKeys", "int")]
    [InlineData("UseKey", "bool")]
    public void AnotherNameOrAnotherType_IsLeftAlone(string name, string type)
    {
        var source = $$"""
            namespace Sample.Options;

            public sealed class MailOptions
            {
                public {{type}} {{name}} { get; init; }
            }
            """;

        Assert.Empty(Generate(("Mail.cs", source)).Problems);
    }

    [Fact]
    public void APublicSetting_WithAReason_IsNotAProblem_AndKeepsItsReason()
    {
        var source = """
            namespace Sample.Options;

            public sealed class MailOptions
            {
                [PublicSetting("It is the site key every browser is handed.")]
                public string ClientKey { get; init; } = string.Empty;
            }
            """;

        var result = Generate(("Mail.cs", source));

        Assert.Empty(result.Problems);
        var key = Setting(result, "MailOptions", "ClientKey");
        Assert.False(key.Secret);
        Assert.Equal("It is the site key every browser is handed.", key.PublicBecause);
    }

    [Fact]
    public void APublicSetting_WithNoReason_IsAProblem()
    {
        var source = """
            namespace Sample.Options;

            public sealed class MailOptions
            {
                [PublicSetting("")]
                public string ClientKey { get; init; } = string.Empty;
            }
            """;

        Assert.Contains("needs the reason", Assert.Single(Generate(("Mail.cs", source)).Problems), StringComparison.Ordinal);
    }

    [Fact]
    public void ASecretSetting_WithAValueWrittenInTheCode_IsAProblem()
    {
        var source = """
            namespace Sample.Options;

            public sealed class MailOptions
            {
                [SecretSetting]
                public string Password { get; init; } = "hunter2";
            }
            """;

        Assert.Contains("written in the code as its default", Assert.Single(Generate(("Mail.cs", source)).Problems), StringComparison.Ordinal);
    }

    [Fact]
    public void AClassNoFileBinds_IsAProblem_BecauseTheHostCannotBindIt()
    {
        var source = """
            namespace Sample.Options;

            public sealed class OrphanOptions
            {
                public int Size { get; init; }
            }
            """;

        var result = Generate(("Orphan.cs", source));

        Assert.Contains("OrphanOptions: no file", Assert.Single(result.Problems), StringComparison.Ordinal);
        Assert.Null(Section(result, "OrphanOptions").File);
    }

    [Fact]
    public void AFileNoClassBinds_IsListedAsUnbound()
    {
        var result = Generate(
            [("Mail.cs", Mail)],
            [("mail.json", MailFile), ("featureFlags.json", """{ "FeatureManagement": { "Beta": true } }""")]);

        var unbound = Assert.Single(Assert.IsType<SettingsReference>(result.Document).UnboundFiles);
        Assert.Equal("src/Configurations/featureFlags.json", unbound.File);
        Assert.Equal(["FeatureManagement"], unbound.TopLevelKeys);
    }

    [Fact]
    public void TheSummary_CountsSectionsSettingsAndSecrets()
    {
        Assert.Equal(
            "1 sections, 9 settings (1 secret), 0 files bound by no class.",
            Generate(("Mail.cs", Mail)).Summary);
    }
}
