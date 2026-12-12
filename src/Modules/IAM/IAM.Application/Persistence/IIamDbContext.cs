using Common.Application.Persistence;
using IAM.Domain.ApiKeys;
using Microsoft.EntityFrameworkCore;

namespace IAM.Application.Persistence;

public interface IIamDbContext : IDbContext
{
    public DbSet<ApiKey> ApiKeys { get; }
}
