using Xunit;

namespace Host.Tests;

// The coverage tests are only as good as what PersonalDataMembers finds.
public class PersonalDataMembersTests
{
    public sealed record SingleMemberRequest(string Otp);

    public sealed record SingleMemberWrapper(SingleMemberRequest Body);

    public sealed record PhoneValue(string Value);

    public sealed record Contact(PhoneValue Phone);

    [Theory]
    [InlineData(typeof(SingleMemberRequest), "Otp")]
    [InlineData(typeof(SingleMemberWrapper), "Otp")]
    [InlineData(typeof(Contact), "Phone")]
    public void In_FindsTheMember(Type type, string expected)
    {
        Assert.Equal(expected, Assert.Single(PersonalDataMembers.In(type)).Name);
    }

    [Fact]
    public void IsText_DoesNotTakeARecordWithOneNamedMemberForAWrappedText()
    {
        Assert.False(PersonalDataMembers.IsText(typeof(SingleMemberRequest)));
        Assert.True(PersonalDataMembers.IsText(typeof(PhoneValue)));
    }
}
