namespace Notifications.Domain.Alerts;

/// <summary>Where an alert reaches one person: an email address, a phone number, or both. A person with neither has no contact.</summary>
public sealed record AlertContact
{
    private AlertContact(string? email, string? phoneNumber)
    {
        Email = email;
        PhoneNumber = phoneNumber;
    }

    public string? Email { get; }

    public string? PhoneNumber { get; }

    /// <summary>Null when there is nothing to send to.</summary>
    public static AlertContact? Of(string? email, string? phoneNumber)
    {
        var contact = new AlertContact(Filled(email), Filled(phoneNumber));
        return contact is { Email: null, PhoneNumber: null } ? null : contact;
    }

    private static string? Filled(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
