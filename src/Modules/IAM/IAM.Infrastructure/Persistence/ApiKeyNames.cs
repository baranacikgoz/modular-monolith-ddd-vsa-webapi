using Common.Domain.StronglyTypedIds;
using IAM.Application.ApiKeys;
using IAM.Application.Persistence;
using IAM.Domain.ApiKeys;
using Microsoft.EntityFrameworkCore;

namespace IAM.Infrastructure.Persistence;

internal sealed class ApiKeyNames(IIamDbContext dbContext) : IApiKeyNames
{
    public async Task<IReadOnlyDictionary<ApplicationUserId, string>> FindAsync(
        IReadOnlyCollection<ApplicationUserId> ids, CancellationToken cancellationToken)
    {
        var keyIds = ids.Select(id => new ApiKeyId(id.Value)).ToList();

        var keys = await dbContext
            .ApiKeys
            .AsNoTracking()
            .TagWith(nameof(ApiKeyNames))
            .Where(k => keyIds.Contains(k.Id))
            .Select(k => new { k.Id, k.Name })
            .ToListAsync(cancellationToken);

        return keys.ToDictionary(k => new ApplicationUserId(k.Id.Value), k => k.Name);
    }
}
