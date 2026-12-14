using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Common.Tests.Architecture;

#pragma warning disable CA1515 // Consider making public types internal

/// <summary>
///     During a rolling update the previous version still runs against the new schema, so a migration that drops or
///     renames says, in a <c>// Contract:</c> comment inside <c>Up</c>, which release stopped using what it removes.
/// </summary>
public sealed partial class DestructiveMigrationTests
{
    private const string Marker = "// Contract:";

    // Migrations up to this id were applied before the rule existed.
    private const string RuleFrom = "20261214000000";

    [Fact]
    public void DropsAndRenames_NameTheReleaseThatStoppedUsingThem()
    {
        var migrations = Directory
            .EnumerateFiles(Path.Combine(TestPaths.RepositoryRoot, "src"), "2*.cs", SearchOption.AllDirectories)
            .Where(path => path.Contains($"{Path.DirectorySeparatorChar}Migrations{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                           && !path.EndsWith(".Designer.cs", StringComparison.Ordinal))
            .ToList();

        Assert.NotEmpty(migrations);
        var offenders = migrations
            .Where(path => string.CompareOrdinal(Path.GetFileName(path), RuleFrom) > 0
                           && BreaksThePreviousVersion(File.ReadAllText(path)))
            .ToList();
        Assert.Empty(offenders);
    }

    [Theory]
    [InlineData("""migrationBuilder.DropColumn(name: "Old", table: "T");""", true)]
    [InlineData("""migrationBuilder.RenameTable(name: "Old", newName: "New");""", true)]
    [InlineData("""migrationBuilder.Sql("ALTER TABLE t drop column old");""", true)]
    [InlineData("""
                // Contract: no release since 1.4.0 reads Old.
                migrationBuilder.DropColumn(name: "Old", table: "T");
                """, false)]
    [InlineData("""migrationBuilder.AddColumn<string>(name: "New", table: "T", nullable: true);""", false)]
    [InlineData("""migrationBuilder.DropIndex(name: "IX_T_Old", table: "T");""", false)]
    public void TheRule_ReadsWhatUpDoes(string statements, bool breaks)
    {
        var migration = $$"""
                          class M
                          {
                              protected override void Up(MigrationBuilder migrationBuilder)
                              {
                                  {{statements}}
                              }

                              protected override void Down(MigrationBuilder migrationBuilder)
                              {
                                  migrationBuilder.DropTable(name: "T");
                              }
                          }
                          """;

        Assert.Equal(breaks, BreaksThePreviousVersion(migration));
    }

    private static bool BreaksThePreviousVersion(string source)
    {
        var up = CSharpSyntaxTree.ParseText(source).GetRoot()
            .DescendantNodes()
            .OfType<MethodDeclarationSyntax>()
            .SingleOrDefault(method => method.Identifier.ValueText == "Up");

        return up is not null
               && !up.ToFullString().Contains(Marker, StringComparison.Ordinal)
               && DestructiveOperation().IsMatch(string.Concat(up.DescendantTokens().Select(token => token.Text + " ")));
    }

    // Builder calls, and the same operations written as raw SQL.
    [GeneratedRegex(@"\b(DropColumn|DropTable|DropSchema|RenameColumn|RenameTable)\b|\b(DROP\s+(COLUMN|TABLE|SCHEMA)|RENAME\s+(COLUMN|TO))\b",
        RegexOptions.IgnoreCase)]
    private static partial Regex DestructiveOperation();
}
