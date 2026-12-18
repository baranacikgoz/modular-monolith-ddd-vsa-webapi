using Common.Infrastructure.Security;
using Common.Tests.Helpers;
using Inventory.Application.Gateway;
using Inventory.Application.Persistence;
using Inventory.Application.ProductSummaries;
using Inventory.Domain.StockReservations;
using Inventory.Domain.WarehouseConnections;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Inventory.Tests.Support;

internal static class WarehouseConnectionTestData
{
    public const string ApiCredential = "api-credential-in-clear";

    public static readonly Uri BaseUrl = new("https://warehouse.example-partner.local/api/");

    /// <summary>A connection saved through the aggregate. <c>WebhookSecret</c> is the clear text a caller would have been shown once.</summary>
    public static async Task<(WarehouseConnection Connection, string WebhookSecret)> SeedAsync(
        IServiceProvider services,
        DefaultIdType? storeId = null,
        WarehouseProvider provider = WarehouseProvider.JsonApi,
        bool deactivated = false,
        Uri? baseUrl = null)
    {
        await using var scope = services.CreateAsyncScope();
        var protector = scope.ServiceProvider.GetRequiredService<SecretProtector>();
        var db = scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();

        var webhookSecret = SecretGenerator.GenerateSecret();
        var connection = WarehouseConnection.Create(
            storeId ?? TestIds.Next(),
            provider,
            baseUrl ?? BaseUrl,
            protector.Encrypt(ApiCredential),
            protector.Encrypt(webhookSecret));
        if (deactivated)
        {
            connection.Deactivate();
        }

        db.WarehouseConnections.Add(connection);
        await db.SaveChangesAsync();

        return (connection, webhookSecret);
    }

    /// <summary>Saves the local copy of a product owned by <paramref name="storeId" />, the link from a product to the store's connection.</summary>
    public static async Task<DefaultIdType> SeedProductOfStoreAsync(IServiceProvider services, DefaultIdType storeId)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();

        var summary = ProductSummary.Create(TestIds.Next());
        summary.ApplyIfNewer(storeId, "Widget", 1);
        db.ProductSummaries.Add(summary);
        await db.SaveChangesAsync();

        return summary.ProductId;
    }

    /// <summary>Saves an active reservation of <paramref name="productId" />, optionally already committed and optionally read-only.</summary>
    public static async Task<StockReservation> SeedReservationAsync(
        IServiceProvider services, DefaultIdType productId, bool committed = false, bool readOnly = false,
        DateTimeOffset? deadline = null)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();

        var reservedUntil = deadline ?? TestClock.HostNow(services).AddDays(5);
        var reservation = StockReservation.Reserve(productId, 10, reservedUntil);
        if (committed)
        {
            reservation.Commit("seeded-provider-reference", reservedUntil.AddMinutes(-1));
        }

        if (readOnly)
        {
            reservation.RecordUnrecognizedProviderStatus("seeded_unmapped_word", reservedUntil.AddMinutes(-1));
        }

        db.StockReservations.Add(reservation);
        await db.SaveChangesAsync();

        return reservation;
    }

    public static async Task<StockReservation> ReloadReservationAsync(IServiceProvider services, StockReservationId id)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();
        return await db.StockReservations.AsNoTracking().SingleAsync(r => r.Id == id);
    }

    public static async Task<WarehouseConnection> ReloadAsync(IServiceProvider services, WarehouseConnectionId id)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();
        return await db.WarehouseConnections.AsNoTracking().SingleAsync(c => c.Id == id);
    }

    /// <summary>An active reservation of a product whose store has a connection of its own.</summary>
    public static async Task<(WarehouseConnection Connection, StockReservation Reservation)> SeedConnectedReservationAsync(
        IServiceProvider services, WarehouseProvider provider = WarehouseProvider.JsonApi)
    {
        var storeId = TestIds.Next();
        var (connection, _) = await SeedAsync(services, storeId, provider);
        var productId = await SeedProductOfStoreAsync(services, storeId);
        return (connection, await SeedReservationAsync(services, productId));
    }

    /// <summary>The marker a release leaves while the warehouse has not answered it.</summary>
    public static async Task BeginReleaseAttemptAsync(IServiceProvider services, StockReservationId id)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();
        var reservation = await db.StockReservations.SingleAsync(r => r.Id == id);
        Assert.False(reservation.BeginReleaseAttempt(TestClock.HostNow(services)).IsFailure);
        await db.SaveChangesAsync();
    }

    public static async Task DeactivateAsync(IServiceProvider services, WarehouseConnectionId id)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();
        var connection = await db.WarehouseConnections.SingleAsync(c => c.Id == id);
        connection.Deactivate();
        await db.SaveChangesAsync();
    }

    /// <summary>The stored API credential as a protector with other keys would have sealed it.</summary>
    public static async Task SealCredentialUnderAsync(IServiceProvider services, WarehouseConnectionId id, SecretProtector protector)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();
        var sealedCredential = protector.Encrypt(ApiCredential);
        await db.WarehouseConnections.Where(c => c.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.EncryptedApiCredential, sealedCredential));
    }

    /// <summary>
    ///     Makes the connection's own circuit breaker open: enough calls against a warehouse that the test has set to fail.
    /// </summary>
    public static async Task TripCircuitAsync(IServiceProvider services, WarehouseConnection connection)
    {
        await using var scope = services.CreateAsyncScope();
        var gateway = scope.ServiceProvider.GetRequiredService<IWarehouseGatewayFactory>().Create(connection).Value!;
        for (var call = 0; call < 10; call++)
        {
            await gateway.PushStockAsync([new WarehouseStockQuantity("trip", 1)], CancellationToken.None);
        }
    }

    public static string Decrypt(IServiceProvider services, byte[] encrypted)
    {
        return services.GetRequiredService<SecretProtector>().Decrypt(encrypted);
    }
}
