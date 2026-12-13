namespace Common.Domain.DataProtection;

// Markers on a domain event's text members. The event keeps the real value for handlers and consumers; only the text
// written to AuditLog changes. On a positional record write [property: PiiData].

/// <summary>Personal data: a name, a phone number, an email address, a free note. Stored masked.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class PiiDataAttribute : Attribute;

/// <summary>A secret, payment or card data. Never stored.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class SensitiveDataAttribute : Attribute;
