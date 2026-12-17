using System.Text.Json;
using BehaviorTracer.Analysis;
using BehaviorTracer.Model;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>The JSON document the references are built from, the effect path list and the command line.</summary>
public class OutputTests
{
    [Fact]
    public void ToJson_FirstMemberOfEachEnum_IsStillWritten()
    {
        var card = new BehaviorCard(
            EntryKind.Route,
            "A.B",
            new RouteInfo("GET", "x"),
            null,
            [new Effect(EffectKind.Refuses, "E.X", null, [new Condition("a", false, false)], ["A.B"])],
            []);

        using var document = JsonDocument.Parse(CardWriter.ToJson(new BehaviorCardsDocument(1, [card], [])));

        var entry = document.RootElement.GetProperty("entries")[0];
        Assert.Equal("route", entry.GetProperty("kind").GetString());
        Assert.Equal("refuses", entry.GetProperty("effects")[0].GetProperty("kind").GetString());
    }

    [Fact]
    public void ToJson_ScheduledJob_CarriesItsScheduleAndTheListOfUnreadableRegistrationsIsNamedForBoth()
    {
        var card = new BehaviorCard(EntryKind.ScheduledJob, "A.Job.Run", null, new ScheduleInfo("job", "options.Cron"), [], []);

        using var document = JsonDocument.Parse(CardWriter.ToJson(new BehaviorCardsDocument(1, [card], [new UnresolvedRegistration("recurring job x in A", "why")])));

        var entry = document.RootElement.GetProperty("entries")[0];
        Assert.Equal("scheduledJob", entry.GetProperty("kind").GetString());
        Assert.Equal("options.Cron", entry.GetProperty("schedule").GetProperty("cron").GetString());
        Assert.False(entry.TryGetProperty("route", out _));
        Assert.Equal("why", document.RootElement.GetProperty("unresolvedRegistrations")[0].GetProperty("reason").GetString());
    }

    [Fact]
    public void ToJson_ConditionFlagsThatAreFalse_AreLeftOut()
    {
        var card = new BehaviorCard(
            EntryKind.Route,
            "A.B",
            null,
            null,
            [new Effect(EffectKind.Sends, "S", null, [new Condition("a", false, false), new Condition("b", true, false), new Condition("loop", false, true)], [])],
            []);

        using var document = JsonDocument.Parse(CardWriter.ToJson(new BehaviorCardsDocument(1, [card], [])));

        var when = document.RootElement.GetProperty("entries")[0].GetProperty("effects")[0].GetProperty("when");
        Assert.False(when[0].TryGetProperty("negated", out _));
        Assert.True(when[1].GetProperty("negated").GetBoolean());
        Assert.True(when[2].GetProperty("note").GetBoolean());
    }

    [Fact]
    public void Load_TheTemplatesOwnEffectPathList_ListsTheCallsThatLeaveTheSystem()
    {
        var list = EffectPathList.Load([Path.Combine(AppContext.BaseDirectory, Options.TemplateEffectPathFile)]);

        Assert.True(list.TryGet("ISmsGateway", "SendAsync", out var sms));
        Assert.Equal(EffectKind.Sends, sms.Kind);
        Assert.True(list.TryGet("ProjectionUpsertExtensions", "UpsertIfNewerAsync", out var upsert));
        Assert.True(upsert.TargetFromTypeArgument);
        Assert.False(list.TryGet("ISmsGateway", "Anything", out _));
    }

    [Fact]
    public void Parse_KindThatIsNotAnEffectPathKind_Throws()
    {
        var error = Assert.Throws<InvalidDataException>(() =>
            EffectPathList.Parse("""{ "effectPaths": [ { "type": "I", "kind": "writes", "methods": [ "M" ] } ] }"""));

        Assert.Contains("writes", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Parse_SameCallListedWithTwoMeanings_Throws()
    {
        Assert.Throws<InvalidDataException>(() => EffectPathList.Parse("""
            { "effectPaths": [
                { "type": "I", "kind": "sends", "methods": [ "M" ] },
                { "type": "I", "kind": "stores", "methods": [ "M" ] } ] }
            """));
    }

    [Fact]
    public void Parse_Options_ReadsProjectAndRepeatedEffectPathLists()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            var template = Path.Combine(directory.FullName, Options.TemplateEffectPathFile);
            var product = Path.Combine(directory.FullName, "product.json");
            var templateNonEffects = Path.Combine(directory.FullName, Options.TemplateNonEffectFile);
            var productNonEffects = Path.Combine(directory.FullName, "product-non-effects.json");
            File.WriteAllText(template, "{}");
            File.WriteAllText(product, "{}");
            File.WriteAllText(templateNonEffects, "{}");
            File.WriteAllText(productNonEffects, "{}");

            var options = Options.Parse(
                ["Host.csproj", "--effect-paths", product, "--non-effects", productNonEffects, "--out", "o.json", "--entry", "Cancel"],
                directory.FullName,
                out var error);

            Assert.Null(error);
            Assert.NotNull(options);
            Assert.Equal("Host.csproj", options.ProjectPath);
            Assert.Equal([template, product], options.EffectPathFiles);
            Assert.Equal([templateNonEffects, productNonEffects], options.NonEffectFiles);
            Assert.Equal("o.json", options.OutputFile);
            Assert.Equal("Cancel", options.EntryFilter);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("--bogus")]
    [InlineData("--out")]
    [InlineData("--non-effects")]
    public void Parse_Options_UnknownOptionOrMissingValue_IsRefused(string argument)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory.FullName, Options.TemplateEffectPathFile), "{}");
            File.WriteAllText(Path.Combine(directory.FullName, Options.TemplateNonEffectFile), "{}");

            var options = Options.Parse(["Host.csproj", argument], directory.FullName, out var error);

            Assert.Null(options);
            Assert.False(string.IsNullOrEmpty(error));
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void Parse_Options_NonEffectListThatDoesNotExist_IsRefusedByName()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory.FullName, Options.TemplateEffectPathFile), "{}");
            File.WriteAllText(Path.Combine(directory.FullName, Options.TemplateNonEffectFile), "{}");
            var missing = Path.Combine(directory.FullName, "missing.json");

            var options = Options.Parse(["Host.csproj", "--non-effects", missing], directory.FullName, out var error);

            Assert.Null(options);
            Assert.Contains(missing, error, StringComparison.Ordinal);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
