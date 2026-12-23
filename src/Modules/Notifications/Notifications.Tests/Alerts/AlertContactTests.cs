using Notifications.Domain.Alerts;
using Xunit;

namespace Notifications.Tests.Alerts;

#pragma warning disable CA1707 // Remove the underscores from member name

public sealed class AlertContactTests
{
    [Theory]
    [InlineData(null, null)]
    [InlineData("", " ")]
    public void Of_NothingToSendTo_IsNoContact(string? email, string? phoneNumber)
    {
        Assert.Null(AlertContact.Of(email, phoneNumber));
    }

    [Theory]
    [InlineData(" one@example.com ", null, "one@example.com", null)]
    [InlineData("", " 905550000001 ", null, "905550000001")]
    [InlineData("one@example.com", "905550000001", "one@example.com", "905550000001")]
    public void Of_OneOfTheTwo_IsAContactWithTheOtherLeftOut(string? email, string? phoneNumber, string? keptEmail, string? keptPhoneNumber)
    {
        var contact = AlertContact.Of(email, phoneNumber);

        Assert.NotNull(contact);
        Assert.Equal(keptEmail, contact.Email);
        Assert.Equal(keptPhoneNumber, contact.PhoneNumber);
    }
}

#pragma warning restore CA1707
