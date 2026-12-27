using System.Net;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Common.Infrastructure.Outbound;
using Common.Tests;
using Common.Tests.Helpers;
using Inventory.Application.Persistence;
using Inventory.Domain.StockReservations;
using Inventory.Domain.WarehouseConnections;
using Inventory.Infrastructure.Gateway;
using Inventory.Infrastructure.Persistence;
using Inventory.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Inventory.Tests.Endpoints.StockReservations;

/// <summary>
///     Release goes through the warehouse connection of the product's store. The real gateways, pipelines and encryption
///     run; only the network is the factory's fake warehouse.
/// </summary>
[Collection("IntegrationTestCollection")]
public class ReleaseTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        factory.Warehouse.Reset();
    }

    private static Uri RouteOf(StockReservationId id) => new($"/v1/stock-reservations/{id}/release", UriKind.Relative);

    private async Task<StockReservation> SeedConnectedReservationAsync(
        WarehouseProvider provider = WarehouseProvider.JsonApi, bool deactivated = false, bool committed = false)
    {
        var storeId = TestIds.Next();
        await WarehouseConnectionTestData.SeedAsync(Factory.Services, storeId, provider, deactivated);
        var productId = await WarehouseConnectionTestData.SeedProductOfStoreAsync(Factory.Services, storeId);
        return await WarehouseConnectionTestData.SeedReservationAsync(Factory.Services, productId, committed);
    }

    private async Task<HttpResponseMessage> ReleaseAsync(StockReservation reservation)
    {
        return await StockLevelTestData.AuthedClient(Factory).PostAsync(RouteOf(reservation.Id), null);
    }

    [Fact]
    public async Task Release_ActiveReservation_ReleasesThroughTheJsonProviderOfTheProductsStore()
    {
        factory.Warehouse.Responder = _ => FakeWarehouseHandler.Json(HttpStatusCode.OK, new { confirmationReference = "wh-ref-1" });
        var reservation = await SeedConnectedReservationAsync();

        HttpResponseMessage response;
        using (Act())
        {
            response = await ReleaseAsync(reservation);
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var reloaded = await WarehouseConnectionTestData.ReloadReservationAsync(Factory.Services, reservation.Id);
        Assert.Equal(ReservationStatus.Released, reloaded.Status);
        Assert.Null(reloaded.LastReleaseAttemptReference);
        Assert.Null(reloaded.LastReleaseAttemptOn);
        var sent = Assert.Single(factory.Warehouse.Requests);
        Assert.Equal(new Uri("https://warehouse.example-partner.local/api/releases"), sent.Uri);
        Assert.Equal($"Bearer {WarehouseConnectionTestData.ApiCredential}", sent.Authorization);
        using var body = JsonDocument.Parse(sent.Body);
        Assert.Equal(reservation.ProductId.ToString(), body.RootElement.GetProperty("productReference").GetString());
        Assert.Equal(reservation.Id.Value.ToString(), body.RootElement.GetProperty("reservationId").GetString());
    }

    [Fact]
    public async Task Release_ProductOfAStoreOnTheOtherProvider_UsesThatProvidersWire()
    {
        factory.Warehouse.Responder = _ => FakeWarehouseHandler.Json(HttpStatusCode.OK, new { result = new { reference = "wh-ref-2" } });
        var reservation = await SeedConnectedReservationAsync(WarehouseProvider.FormApi);

        HttpResponseMessage response;
        using (Act())
        {
            response = await ReleaseAsync(reservation);
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var sent = Assert.Single(factory.Warehouse.Requests);
        Assert.Equal("application/x-www-form-urlencoded", sent.ContentType);
        Assert.Equal(WarehouseConnectionTestData.ApiCredential, sent.ApiKey);
        Assert.Null(sent.Authorization);
        Assert.Contains($"ref={reservation.Id.Value}", sent.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Release_AlreadyReleased_IsAnIdempotentNoOpWithoutASecondWarehouseCall()
    {
        factory.Warehouse.Responder = _ => FakeWarehouseHandler.Json(HttpStatusCode.OK, new { confirmationReference = "wh-ref-1" });
        var reservation = await SeedConnectedReservationAsync();

        var first = await ReleaseAsync(reservation);
        HttpResponseMessage second;
        using (Act())
        {
            second = await ReleaseAsync(reservation);
        }

        Assert.Equal(HttpStatusCode.NoContent, first.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, second.StatusCode);
        Assert.Single(factory.Warehouse.Requests);
    }

    [Fact]
    public async Task Release_CommittedReservation_ReturnsBadRequestWithoutAWarehouseCall()
    {
        var reservation = await SeedConnectedReservationAsync(committed: true);

        HttpResponseMessage response;
        using (Act())
        {
            response = await ReleaseAsync(reservation);
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(factory.Warehouse.Requests);
    }

    [Fact]
    public async Task Release_StoreWithoutAnActiveConnection_ReturnsNotFoundAndLeavesNoAttemptMarker()
    {
        var reservation = await SeedConnectedReservationAsync(deactivated: true);

        HttpResponseMessage response;
        using (Act())
        {
            response = await ReleaseAsync(reservation);
        }

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var reloaded = await WarehouseConnectionTestData.ReloadReservationAsync(Factory.Services, reservation.Id);
        Assert.Equal(ReservationStatus.Active, reloaded.Status);
        Assert.Null(reloaded.LastReleaseAttemptReference);
        Assert.Empty(factory.Warehouse.Requests);
    }

    [Fact]
    public async Task Release_WarehouseRefuses_ReturnsBadGatewayAndAbandonsTheMarkerSoARetryCanProceed()
    {
        factory.Warehouse.Responder = _ => new HttpResponseMessage(HttpStatusCode.InternalServerError);
        var reservation = await SeedConnectedReservationAsync();

        HttpResponseMessage response;
        using (Act())
        {
            response = await ReleaseAsync(reservation);
        }

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        var reloaded = await WarehouseConnectionTestData.ReloadReservationAsync(Factory.Services, reservation.Id);
        Assert.Equal(ReservationStatus.Active, reloaded.Status);
        Assert.Null(reloaded.LastReleaseAttemptReference);
        Assert.Single(factory.Warehouse.Requests);
    }

    [Fact]
    public async Task Release_WarehouseThrottles_ReturnsTooManyRequestsAndAbandonsTheMarker()
    {
        factory.Warehouse.Responder = _ =>
        {
            var throttled = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
            throttled.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(30));
            return throttled;
        };
        var reservation = await SeedConnectedReservationAsync();

        HttpResponseMessage response;
        using (Act())
        {
            response = await ReleaseAsync(reservation);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        var reloaded = await WarehouseConnectionTestData.ReloadReservationAsync(Factory.Services, reservation.Id);
        Assert.Null(reloaded.LastReleaseAttemptReference);
    }

    [Fact]
    public async Task Release_NoAnswerFromTheWarehouse_ReturnsGatewayTimeoutKeepsTheMarkerAndIsNeverSentAgain()
    {
        factory.Warehouse.Responder = _ => throw new HttpRequestException("Connection reset by peer.");
        var reservation = await SeedConnectedReservationAsync();

        HttpResponseMessage response;
        using (Act())
        {
            response = await ReleaseAsync(reservation);
        }
        var again = await ReleaseAsync(reservation);

        Assert.Equal(HttpStatusCode.GatewayTimeout, response.StatusCode);
        var reloaded = await WarehouseConnectionTestData.ReloadReservationAsync(Factory.Services, reservation.Id);
        Assert.Equal(ReservationStatus.Active, reloaded.Status);
        Assert.NotNull(reloaded.LastReleaseAttemptReference);
        // The marker refuses a second blind release; the warehouse saw exactly one request.
        Assert.Equal(HttpStatusCode.BadRequest, again.StatusCode);
        Assert.Single(factory.Warehouse.Requests);
    }

    /// <summary>Plays the warehouse webhook that lands while the release call is in flight and turns the reservation read-only.</summary>
    private Task TurnReadOnlyWhileTheProviderIsCalledAsync(StockReservationId id)
    {
        return WriteAsAnotherProcessAsync(
            $"""
             UPDATE "Inventory"."StockReservations"
             SET "IsReadOnly" = TRUE, "ProviderStatus" = {(int)ReservationStatus.Unknown}, "Version" = "Version" + 1
             WHERE "Id" = {id.Value}
             """);
    }

    [Fact]
    public async Task Release_WebhookTurnsTheReservationReadOnlyWhileTheProviderReleases_MirrorsTheReleaseAndSucceeds()
    {
        var reservation = await SeedConnectedReservationAsync();
        factory.Warehouse.Responder = _ =>
        {
            TurnReadOnlyWhileTheProviderIsCalledAsync(reservation.Id).GetAwaiter().GetResult();
            return FakeWarehouseHandler.Json(HttpStatusCode.OK, new { confirmationReference = "wh-ref-1" });
        };

        HttpResponseMessage response;
        using (Act())
        {
            response = await ReleaseAsync(reservation);
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var reloaded = await WarehouseConnectionTestData.ReloadReservationAsync(Factory.Services, reservation.Id);
        Assert.True(reloaded.IsReadOnly);
        Assert.Equal(ReservationStatus.Active, reloaded.Status);
        Assert.Equal(ReservationStatus.Released, reloaded.ProviderStatus);
        Assert.Null(reloaded.LastReleaseAttemptReference);
        Assert.Single(factory.Warehouse.Requests);
    }

    [Fact]
    public async Task Release_WebhookAlreadyReleasedTheReservationWhileTheProviderReleases_SucceedsWithoutReleasingTwice()
    {
        var reservation = await SeedConnectedReservationAsync();
        factory.Warehouse.Responder = _ =>
        {
            ReleaseWhileTheProviderIsCalledAsync(reservation.Id).GetAwaiter().GetResult();
            return FakeWarehouseHandler.Json(HttpStatusCode.OK, new { confirmationReference = "wh-ref-1" });
        };

        HttpResponseMessage response;
        using (Act())
        {
            response = await ReleaseAsync(reservation);
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var reloaded = await WarehouseConnectionTestData.ReloadReservationAsync(Factory.Services, reservation.Id);
        Assert.Equal(ReservationStatus.Released, reloaded.Status);
        Assert.False(reloaded.IsReadOnly);
    }

    /// <summary>Plays the warehouse webhook that reports the same release while the release call is in flight.</summary>
    private Task ReleaseWhileTheProviderIsCalledAsync(StockReservationId id)
    {
        return WriteAsAnotherProcessAsync(
            $"""
             UPDATE "Inventory"."StockReservations"
             SET "Status" = {(int)ReservationStatus.Released}, "Version" = "Version" + 1
             WHERE "Id" = {id.Value}
             """);
    }

    /// <summary>What another process writes while an act runs is no part of its scenario. Raw SQL stays out of the record.</summary>
    private async Task WriteAsAnotherProcessAsync(FormattableString sql)
    {
        await using var scope = Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();

        Assert.Equal(1, await context.Database.ExecuteSqlAsync(
            FormattableStringFactory.Create("-- another process\n" + sql.Format, sql.GetArguments()!)));
    }

    // The warehouse's answers and the connection's own refusals that leave the reservation as it was.

    private async Task<HttpResponseMessage> ReleaseActedAsync(StockReservation reservation)
    {
        using (Act())
        {
            return await ReleaseAsync(reservation);
        }
    }

    private async Task AssertStillActiveWithoutAMarkerAsync(StockReservation reservation)
    {
        var reloaded = await WarehouseConnectionTestData.ReloadReservationAsync(Factory.Services, reservation.Id);
        Assert.Equal(ReservationStatus.Active, reloaded.Status);
        Assert.Null(reloaded.LastReleaseAttemptReference);
    }

    private static async Task AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string errorKey)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Contains(errorKey, await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Release_AgainWhileTheFirstAttemptIsUnanswered_IsRefusedAsAmbiguousWithoutASecondCall()
    {
        var reservation = await SeedConnectedReservationAsync();
        factory.Warehouse.Responder = _ => throw new HttpRequestException("Connection reset by peer.");
        await ReleaseAsync(reservation);
        factory.Warehouse.Reset();

        var response = await ReleaseActedAsync(reservation);

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "AmbiguousPriorAttempt");
        Assert.Empty(factory.Warehouse.Requests);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, "WarehouseGatewayEndpointNotFound")]
    [InlineData(HttpStatusCode.OK, "WarehouseGatewayMalformedResponse")] // an answer without a reference
    public async Task Release_AnswerThatCannotBeUsed_ReturnsBadGatewayAndAbandonsTheMarker(HttpStatusCode answer, string errorKey)
    {
        var reservation = await SeedConnectedReservationAsync();
        factory.Warehouse.Responder = _ => new HttpResponseMessage(answer);

        var response = await ReleaseActedAsync(reservation);

        await AssertProblemAsync(response, HttpStatusCode.BadGateway, errorKey);
        await AssertStillActiveWithoutAMarkerAsync(reservation);
    }

    [Fact]
    public async Task Release_WarehouseAddressRefusedAtConnect_ReturnsBadGatewayAndAbandonsTheMarker()
    {
        var reservation = await SeedConnectedReservationAsync();
        factory.Warehouse.Responder = _ => throw new HttpRequestException(
            "Refused.", OutboundAddressRefusedException.ForHost("warehouse.internal"));

        var response = await ReleaseActedAsync(reservation);

        await AssertProblemAsync(response, HttpStatusCode.BadGateway, "WarehouseGatewayAddressNotAllowed");
        await AssertStillActiveWithoutAMarkerAsync(reservation);
    }

    [Fact]
    public async Task Release_OpenCircuitOfTheConnection_ReturnsServiceUnavailableWithoutACallAndAbandonsTheMarker()
    {
        var (connection, reservation) = await WarehouseConnectionTestData.SeedConnectedReservationAsync(Factory.Services);
        factory.Warehouse.Responder = _ => new HttpResponseMessage(HttpStatusCode.InternalServerError);
        await WarehouseConnectionTestData.TripCircuitAsync(Factory.Services, connection);
        factory.Warehouse.Reset();

        var response = await ReleaseActedAsync(reservation);

        await AssertProblemAsync(response, HttpStatusCode.ServiceUnavailable, "WarehouseGatewayCircuitOpen");
        Assert.Empty(factory.Warehouse.Requests);
        await AssertStillActiveWithoutAMarkerAsync(reservation);
    }

    [Fact]
    public async Task Release_CredentialSealedUnderAnUnknownKey_ReturnsConflictAndLeavesNoMarker()
    {
        var (connection, reservation) = await WarehouseConnectionTestData.SeedConnectedReservationAsync(Factory.Services);
        await WarehouseConnectionTestData.SealCredentialUnderAsync(Factory.Services, connection.Id, WarehouseSecretKeys.Stranger);

        var response = await ReleaseActedAsync(reservation);

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "WarehouseCredentialUnreadable");
        Assert.Empty(factory.Warehouse.Requests);
        await AssertStillActiveWithoutAMarkerAsync(reservation);
    }

    [Fact]
    public async Task Release_DummyConnectionOnAProductionHost_ReturnsConflictAndLeavesNoMarker()
    {
        var reservation = await SeedConnectedReservationAsync(WarehouseProvider.Dummy);
        factory.ActsAsProduction = true;

        HttpResponseMessage response;
        try
        {
            response = await ReleaseActedAsync(reservation);
        }
        finally
        {
            factory.ActsAsProduction = false;
        }

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "WarehouseDummyProviderNotAllowedInProduction");
        await AssertStillActiveWithoutAMarkerAsync(reservation);
    }
}
