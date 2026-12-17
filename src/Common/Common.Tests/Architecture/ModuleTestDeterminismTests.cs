using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Common.Tests.Architecture;

#pragma warning disable CA1515 // Consider making public types internal

/// <summary>
///     The tests of a module hold no random data and read no system clock, because a scenario that is committed is compared with
///     what the test does on every run (<c>.claude/rules/08-testing.md</c>, "Scenarios"). Common.Tests and Host.Tests are not
///     in this rule: they test the platform and write no scenario.
/// </summary>
public sealed class ModuleTestDeterminismTests
{
    [Fact]
    public void TheScan_ReadsTheTestProjectsOfTheModules()
    {
        var names = ModuleTestSources.All.Select(file => file.Name).ToList();

        Assert.Contains(names, name => name.Contains(".Tests/", StringComparison.Ordinal));
        Assert.DoesNotContain(names, name => name.StartsWith("src/Common/", StringComparison.Ordinal) || name.StartsWith("src/Host/", StringComparison.Ordinal));
        Assert.DoesNotContain(names, name => !name.Contains(".Tests/", StringComparison.Ordinal));
    }

    [Fact]
    public void TestsOfTheModules_MakeNothingUpAndReadNoSystemClock()
    {
        var offenders = ModuleTestSources.All
            .SelectMany(file => RandomSources.In(file.Root).Select(place => $"{file.Name}:{place}"))
            .ToList();

        Assert.True(
            offenders.Count == 0,
            $"{offenders.Count} place(s) make up a value or read the system clock. Take an identifier from TestIds, a token from TestIds.Token(), "
            + "the time of a service built by hand from a TestClock and the time of the host from TestClock.HostNow, and write any other value as a literal:\n"
            + string.Join('\n', offenders));
    }

    [Theory]
    [InlineData("var id = Guid.NewGuid();", "Guid.NewGuid")]
    [InlineData("var id = DefaultIdType.CreateVersion7();", "DefaultIdType.CreateVersion7")]
    [InlineData("var id = Guid.CreateVersion7();", "Guid.CreateVersion7")]
    [InlineData("var id = StoreId.New();", "StoreId.New")]
    [InlineData("var id = new StoreId();", "new StoreId()")]
    [InlineData("var bytes = RandomNumberGenerator.GetBytes(32);", "RandomNumberGenerator.GetBytes")]
    [InlineData("var random = new Random(1);", "new Random")]
    [InlineData("var random = Random.Shared;", "Random.Shared")]
    [InlineData("var faker = new Faker();", "new Faker")]
    [InlineData("var faker = new Faker<Request>();", "new Faker<Request>")]
    [InlineData("var now = DateTimeOffset.UtcNow;", "DateTimeOffset.UtcNow")]
    [InlineData("var now = DateTimeOffset.Now;", "DateTimeOffset.Now")]
    [InlineData("var now = DateTime.UtcNow;", "DateTime.UtcNow")]
    [InlineData("var now = DateTime.Today;", "DateTime.Today")]
    [InlineData("var clock = TimeProvider.System;", "TimeProvider.System")]
    [InlineData("var ticks = Environment.TickCount64;", "Environment.TickCount64")]
    [InlineData("var file = Path.GetRandomFileName();", "Path.GetRandomFileName")]
    [InlineData("var bytes = System.Security.Cryptography.RandomNumberGenerator.GetBytes(32);", "RandomNumberGenerator.GetBytes")]
    [InlineData("var id = global::System.Guid.NewGuid();", "Guid.NewGuid")]
    [InlineData("var random = new System.Random(1);", "new Random")]
    public void Detector_FindsEverySourceByTheWayTheSourceNamesIt(string statement, string expected)
    {
        var tree = CSharpSyntaxTree.ParseText($"class C {{ void M() {{ {statement} }} }}");

        var found = RandomSources.In(tree.GetRoot()).ToList();

        Assert.Single(found);
        Assert.EndsWith(expected, found[0], StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("using Bogus;", "using Bogus")]
    [InlineData("using AutoFixture.Xunit3;", "using AutoFixture.Xunit3")]
    public void Detector_FindsALibraryThatMakesValuesUp(string directive, string expected)
    {
        var tree = CSharpSyntaxTree.ParseText($"{directive}\nclass C {{ }}");

        var found = RandomSources.In(tree.GetRoot()).ToList();

        Assert.Single(found);
        Assert.EndsWith(expected, found[0], StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("var id = new StoreId(TestIds.Next());")]
    [InlineData("var token = TestIds.Token();")]
    [InlineData("var now = TestClock.Start;")]
    [InlineData("var id = Guid.Empty;")]
    [InlineData("var id = Guid.Parse(\"00000000-0000-0000-0000-000000000001\");")]
    [InlineData("var clock = new TestClock();")]
    public void Detector_LeavesAValueThatIsTheSameOnEveryRun(string statement)
    {
        var tree = CSharpSyntaxTree.ParseText($"class C {{ void M() {{ {statement} }} }}");

        Assert.Empty(RandomSources.In(tree.GetRoot()));
    }
}
