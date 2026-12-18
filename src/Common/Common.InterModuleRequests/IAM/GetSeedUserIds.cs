using Common.Domain;
using Common.Domain.StronglyTypedIds;
using Common.InterModuleRequests.Contracts;

namespace Common.InterModuleRequests.IAM;

[BusinessTerm("Örnek veri için temel role sahip kullanıcıların numaraları sorulsun")]
public sealed record GetSeedUserIdsRequest(int Count) : IInterModuleRequest<GetSeedUserIdsResponse>;

public sealed record GetSeedUserIdsResponse(ICollection<ApplicationUserId> UserIds);
