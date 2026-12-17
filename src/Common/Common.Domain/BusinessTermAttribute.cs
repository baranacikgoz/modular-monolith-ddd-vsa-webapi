namespace Common.Domain;

/// <summary>
///     What the business calls the thing a type records or asks, in one Turkish line a person who has never seen the code
///     understands ("Randevu iptal edildi"). It names the type and nothing else: never an endpoint, never how it is
///     delivered. Every domain event, every integration event and every inter-module request carries one, and the
///     architecture tests fail on a new one that does not. The glossary and the module catalog are written from it.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false, Inherited = false)]
public sealed class BusinessTermAttribute(string name) : Attribute
{
    public string Name { get; } = name;
}
