using Common.Application.Persistence;
using Common.Application.Persistence.Inbox;
using Common.Domain.ResultMonad;
using EntityFramework.Exceptions.Common;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Products.Infrastructure.Persistence;

public static class ConstraintViolationExtensions
{
    /// <summary>
    ///     Saves and turns the two constraint violations a product write can cause into results: a unique violation (a SKU
    ///     another writer took first) and a foreign key violation (the store or product template removed after it was read).
    ///     A check before the save answers the usual case; the database constraint is what is race-safe when two requests
    ///     pass that check together. Any other failure still throws.
    /// </summary>
    public static async Task<Result> SaveChangesDetectingConflictAsync(
        this IDbContext dbContext,
        Error uniqueViolationError,
        Error foreignKeyViolationError,
        CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return Result.Success;
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            return uniqueViolationError;
        }
        catch (DbUpdateException ex) when (ex.IsForeignKeyViolation())
        {
            return foreignKeyViolationError;
        }
    }

    /// <summary>
    ///     A unique violation of the module's own data. The inbox key is not one: it says that the message was handled
    ///     before, and that is for the consumer to answer.
    /// </summary>
    public static bool IsUniqueViolation(this DbUpdateException exception)
    {
        return exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation }
               && !(exception is UniqueConstraintException unique && ProcessedMessage.IsDuplicateKey(unique));
    }

    public static bool IsForeignKeyViolation(this DbUpdateException exception)
    {
        return exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation };
    }
}
