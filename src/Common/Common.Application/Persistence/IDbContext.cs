using Common.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Common.Application.Persistence;

// This is not the best way, and actually I hate it, but I don't want to move all DbContext, EntityConfigurations, and Migrations to Application layer.
public interface IDbContext : IDisposable
{
    /// <summary>Raised when a save starts, before it looks at what changed.</summary>
    event EventHandler<SavingChangesEventArgs>? SavingChanges;

    /// <summary>Raised when a save has written its rows.</summary>
    event EventHandler<SavedChangesEventArgs>? SavedChanges;

    ChangeTracker ChangeTracker { get; }

    DatabaseFacade Database { get; }

    DbSet<AuditLogEntry> AuditLog { get; }

    DbSet<TEntity> Set<TEntity>() where TEntity : class;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;
}
