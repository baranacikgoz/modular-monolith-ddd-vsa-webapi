namespace Common.Domain.Outbound;

/// <summary>
///     What a call on a way out of the system does there. The behavior tracer and the scenario recorder read the marks of
///     this file from the code, so a way out is declared where it is defined and nowhere else.
/// </summary>
public enum OutboundKind
{
    /// <summary>A message to a person.</summary>
    Sends,

    /// <summary>An object or a piece of state kept outside the system's database.</summary>
    Stores,

    /// <summary>A call to an external service, whether it changes something there or only asks.</summary>
    Calls,

    /// <summary>A row of the table its first type argument names, written by a platform helper.</summary>
    Upserts,

    /// <summary>A message put straight on the bus, without the outbox.</summary>
    Publishes,

    /// <summary>A request to another module.</summary>
    Requests
}

/// <summary>
///     A way out of the system: every method of the marked type leaves the system, unless the method says with
///     <see cref="StaysInProcessAttribute" /> that it does not.
/// </summary>
[AttributeUsage(AttributeTargets.Interface | AttributeTargets.Class, Inherited = false)]
public sealed class OutboundAttribute(OutboundKind kind) : Attribute
{
    public OutboundKind Kind { get; } = kind;
}

/// <summary>
///     The marked interface is no way out itself: what its methods build and return is one, an object that no
///     registration names.
/// </summary>
[AttributeUsage(AttributeTargets.Interface, Inherited = false)]
public sealed class OutboundFactoryAttribute : Attribute;

/// <summary>A method of a marked type that makes no call outside the process, with the reason a reader can check.</summary>
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public sealed class StaysInProcessAttribute(string reason) : Attribute
{
    public string Reason { get; } = reason;
}

/// <summary>Marks a way out that a library declares and that therefore cannot carry <see cref="OutboundAttribute" />.</summary>
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class OutboundLibraryTypeAttribute(Type type, OutboundKind kind) : Attribute
{
    public Type Type { get; } = type;

    public OutboundKind Kind { get; } = kind;
}
