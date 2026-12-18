using Common.Domain;
using Common.InterModuleRequests.Contracts;

namespace Common.InterModuleRequests.Products;

[BusinessTerm("Ürünün adı ve mağazasının açık olup olmadığı sorulsun")]
public sealed record GetProductRequest(DefaultIdType ProductId) : IInterModuleRequest<GetProductResponse>;

public sealed record GetProductResponse(string Name, bool StoreIsActive);
