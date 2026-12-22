using Common.Application.Options;
using Common.Domain.Outbound;

namespace Inventory.Application.Gateway;

/// <summary>
///     The one place that decides which addresses a warehouse connection may point at: public ones, unless
///     <see cref="InventoryOptions.AllowPrivateWarehouseAddresses" /> is on for a developer's local stub. The create request
///     and the outbound client of the gateway both ask it.
/// </summary>
public static class WarehouseAddressRule
{
    public static IOutboundAddressRule Of(InventoryOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        return options.AllowPrivateWarehouseAddresses ? AnyAddress.Instance : PublicAddressesOnly.Instance;
    }
}
