using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace ReferenceGenerators.Tests;

/// <summary>Every document has one shape, whichever generator wrote it.</summary>
public class ReferenceJsonTests
{
    private enum Kind
    {
        DomainEvent
    }

    private sealed record Sample(string FirstName, string? Missing, Kind Kind);

    [Fact]
    public void Names_AreCamelCase_AnEnumIsAWord_AndAMemberWithNoValueIsLeftOut()
    {
        var json = ReferenceJson.Write(new Sample("a", null, Kind.DomainEvent));

        Assert.Contains("\"firstName\": \"a\"", json, StringComparison.Ordinal);
        Assert.Contains("\"kind\": \"domainEvent\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("missing", json, StringComparison.Ordinal);
    }

    [Fact]
    public void ADocument_IsIndented_SoADiffOfTwoRunsReadsLineByLine()
    {
        Assert.Contains('\n', ReferenceJson.Write(new Sample("a", null, Kind.DomainEvent)));
    }

    [Fact]
    public void TheDocument_IsWrittenByItsRuntimeType_NotByTheTypeItIsHeldAs()
    {
        object document = new Sample("a", null, Kind.DomainEvent);

        Assert.Contains("firstName", ReferenceJson.Write(document), StringComparison.Ordinal);
    }
}
