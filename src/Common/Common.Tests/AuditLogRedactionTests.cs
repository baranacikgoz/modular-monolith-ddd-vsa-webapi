using Common.Domain.DataProtection;
using Common.Domain.Events;
using Common.Infrastructure.Persistence.ValueConverters;
using Xunit;

#pragma warning disable CA1515, CA1707

namespace Common.Tests;

public sealed class AuditLogRedactionTests
{
    private static readonly DomainEventConverter Converter = new();

    public sealed record ContactData(
        [property: PiiData] string ClientName,
        [property: PiiData] string ClientPhone);

    public sealed record V1RedactionProbeDomainEvent(
        [property: SensitiveData] string Iban,
        [property: PiiData] string? Note,
        [property: PiiData] IReadOnlyList<string> Phones,
        ContactData Contact,
        string ServiceName) : DomainEvent;

    private static V1RedactionProbeDomainEvent Event()
    {
        return new V1RedactionProbeDomainEvent(
            "TR330006100519786457841326",
            null,
            ["+90 555 123 45 67"],
            new ContactData("Ayşe Yılmaz", "905551234567"),
            "Saç kesimi");
    }

    [Fact]
    public void StoredRow_MasksPersonalDataAndRemovesSensitiveData()
    {
        var @event = Event();

        var row = (string)Converter.ConvertToProvider(@event)!;

        var stored = Assert.IsType<V1RedactionProbeDomainEvent>(Converter.ConvertFromProvider(row));
        Assert.Equal("[REDACTED]", stored.Iban);
        Assert.Null(stored.Note);
        Assert.Equal("***4567", Assert.Single(stored.Phones));
        Assert.Equal("A*** Y***", stored.Contact.ClientName);
        Assert.Equal("***4567", stored.Contact.ClientPhone);
        Assert.Equal("Saç kesimi", stored.ServiceName);
    }

    [Fact]
    public void Redaction_LeavesTheRaisedEventAsItIs()
    {
        var @event = Event();

        Converter.ConvertToProvider(@event);

        Assert.Equal("TR330006100519786457841326", @event.Iban);
        Assert.Equal("905551234567", @event.Contact.ClientPhone);
    }
}
