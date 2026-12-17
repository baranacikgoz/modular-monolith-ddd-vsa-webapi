using BehaviorTracer.Analysis;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>The list of types that look like a way out of the system and are not one, each with the reason.</summary>
public class NonEffectListTests
{
    [Fact]
    public void Parse_EntryWithAReason_IsListed()
    {
        var list = NonEffectList.Parse("""
            { "nonEffects": [ { "type": "IInboxStore", "reason": "A replay guard inside the platform." } ] }
            """);

        Assert.True(list.Contains("IInboxStore"));
        Assert.False(list.Contains("IOutboxStore"));
        var entry = Assert.Single(list.Entries);
        Assert.Equal("A replay guard inside the platform.", entry.Reason);
    }

    [Theory]
    [InlineData("""{ "type": "IInboxStore" }""")]
    [InlineData("""{ "type": "IInboxStore", "reason": "" }""")]
    [InlineData("""{ "type": "IInboxStore", "reason": "   " }""")]
    public void Parse_EntryWithoutAReason_Throws(string entry)
    {
        var error = Assert.Throws<InvalidDataException>(() => NonEffectList.Parse($$"""{ "nonEffects": [ {{entry}} ] }"""));

        Assert.Contains("IInboxStore", error.Message, StringComparison.Ordinal);
        Assert.Contains("reason", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_EntryWithoutAType_Throws()
    {
        Assert.Throws<InvalidDataException>(() => NonEffectList.Parse("""{ "nonEffects": [ { "reason": "Because." } ] }"""));
    }

    [Fact]
    public void Parse_SameTypeListedTwice_Throws()
    {
        var error = Assert.Throws<InvalidDataException>(() => NonEffectList.Parse("""
            { "nonEffects": [
                { "type": "IInboxStore", "reason": "One." },
                { "type": "IInboxStore", "reason": "Another." } ] }
            """));

        Assert.Contains("IInboxStore", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_DocumentWithoutTheList_Throws()
    {
        Assert.Throws<InvalidDataException>(() => NonEffectList.Parse("{}"));
    }

    [Fact]
    public void Load_SeveralFiles_JoinsTheirEntries()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var template = Path.Combine(directory.FullName, "template.json");
            var product = Path.Combine(directory.FullName, "product.json");
            File.WriteAllText(template, """{ "nonEffects": [ { "type": "IA", "reason": "One." } ] }""");
            File.WriteAllText(product, """{ "nonEffects": [ { "type": "IB", "reason": "Two." } ] }""");

            var list = NonEffectList.Load([template, product]);

            Assert.True(list.Contains("IA"));
            Assert.True(list.Contains("IB"));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void Load_TheTemplatesOwnNonEffectList_HoldsTheRequestClientTheTracerReadsItself()
    {
        var list = NonEffectList.Load([Path.Combine(AppContext.BaseDirectory, Options.TemplateNonEffectFile)]);

        Assert.True(list.Contains(Conventions.RequestClientType));
    }
}
