using Common.Domain;
using Common.InterModuleRequests.Contracts;

namespace Common.InterModuleRequests.Inventory;

[BusinessTerm("Ürünün eldeki ve satılabilir stok miktarı sorulsun")]
public sealed record GetStockLevelRequest(DefaultIdType ProductId) : IInterModuleRequest<GetStockLevelResponse>;

public sealed record GetStockLevelResponse(int QuantityOnHand, int AvailableQuantity);
