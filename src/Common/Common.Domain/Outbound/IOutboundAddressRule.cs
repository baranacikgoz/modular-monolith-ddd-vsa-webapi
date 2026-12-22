using System.Net;

namespace Common.Domain.Outbound;

/// <summary>
///     Which addresses this server may call when a caller typed the address in. Two places ask the same rule: the validator
///     of the request that takes the address (<see cref="AllowsHost" />), and the outbound connection, for every address the
///     host name resolves to (<see cref="AllowsAddress" />), because a name can point anywhere by the time it is called.
///     The module that owns the address picks its rule once. Pure rules, no lookup.
/// </summary>
public interface IOutboundAddressRule
{
    /// <summary>The host as it was typed. A name passes when nothing in it is refused: where it resolves to is asked on connect.</summary>
    bool AllowsHost(Uri url);

    bool AllowsAddress(IPAddress address);
}
