using System.Security.Claims;
using Common.Application.Auth;
using Common.Domain.StronglyTypedIds;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.Notifications;
using Common.Tests;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Notifications.Application.Persistence;
using Notifications.Infrastructure.Devices;
using Notifications.Infrastructure.Migrations;
using Xunit;

namespace Notifications.Tests.Devices;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>When a device was last seen: at a sign-in, and when its connection to the hub opens or closes.</summary>
[Collection("IntegrationTestCollection")]
public sealed class DeviceSightingsTests(NotificationsTestFactory factory) : BaseIntegrationTest(factory)
{
    private const string HubRoute = "/hubs/notifications";

    private readonly ApplicationUserId _userId = new(TestIds.Next());

    [Fact]
    public async Task Connect_DeviceOfTheSession_IsSeenNowAndNoOtherDeviceIs()
    {
        await BindAsync("sid-phone");
        await BindAsync("sid-tablet");
        var longAgo = await SetLastSeenAsync(HostNow.AddDays(-20));
        var before = HostNow;

        HubClient client;
        using (Act())
        {
            client = await HubClient.ConnectAsync(Factory, HubRoute, Headers("sid-phone"));
        }

        await using (client)
        {
            Assert.True(await LastSeenOfAsync("sid-phone") >= before.AddMilliseconds(-1));
            Assert.Equal(longAgo, await LastSeenOfAsync("sid-tablet"));
        }
    }

    [Fact]
    public async Task Disconnect_DeviceOfTheSession_IsSeenNow()
    {
        await BindAsync("sid-phone");
        await using var client = await HubClient.ConnectAsync(Factory, HubRoute, Headers("sid-phone"));
        await SetLastSeenAsync(HostNow.AddHours(-2));
        var before = HostNow;

        using (Act())
        {
            await client.DisconnectAsync();
        }

        Assert.True(await LastSeenOfAsync("sid-phone") >= before.AddMilliseconds(-1));
    }

    [Fact]
    public async Task Bind_LaterSignInOnTheSameDevice_IsSeenNow()
    {
        var deviceId = TestIds.Next();
        await BindAsync("sid-old", deviceId);
        await SetLastSeenAsync(HostNow.AddDays(-20));
        var before = HostNow;

        await BindAsync("sid-new", deviceId);

        Assert.True(await LastSeenOfAsync("sid-new") >= before.AddMilliseconds(-1));
    }

    [Fact]
    public async Task RecordAsync_DatabaseDoesNotAnswer_DoesNotThrow()
    {
        INotificationsDbContext closed;
        using (var scope = Factory.Services.CreateScope())
        {
            closed = scope.ServiceProvider.GetRequiredService<INotificationsDbContext>();
        }

        var user = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(JwtClaimNames.Subject, _userId.ToString()),
            new Claim(JwtClaimNames.SessionId, "sid-phone")
        ]));

        Assert.Null(await Record.ExceptionAsync(() =>
            new DeviceSightings(closed, HostClock, NullLogger<DeviceSightings>.Instance).RecordAsync(user)));
    }

    [Fact]
    public async Task BackfillSql_OlderRows_TakeTheTimeOfTheTokenTheyHoldOtherwiseOfTheFirstSignIn()
    {
        await BindAsync("sid-with-token");
        await BindAsync("sid-without-token");
        var tokenOn = HostNow.AddDays(3);
        var db = Scope.ServiceProvider.GetRequiredService<INotificationsDbContext>();
        await db.DeviceRegistrations
            .Where(r => r.UserId == _userId)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.PushTokenUpdatedOn, tokenOn));
        await db.DeviceRegistrations
            .Where(r => r.UserId == _userId && r.SessionId == "sid-with-token")
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.PushToken, "fcm"));

        await db.Database.ExecuteSqlRawAsync(AddDeviceRegistrationLastSeen.BackfillSql);

        var rows = await db.DeviceRegistrations.AsNoTracking()
            .Where(r => r.UserId == _userId)
            .ToDictionaryAsync(r => r.SessionId);
        Assert.Equal(rows["sid-with-token"].PushTokenUpdatedOn, rows["sid-with-token"].LastSeenOn);
        Assert.Equal(rows["sid-without-token"].CreatedOn, rows["sid-without-token"].LastSeenOn);
    }

    private Dictionary<string, string> Headers(string sessionId) => new()
    {
        ["Authorization"] = "Bearer test",
        ["X-Test-User-Id"] = _userId.ToString(),
        ["X-Test-Session-Id"] = sessionId
    };

    private Task<BindDeviceSessionResponse> BindAsync(string sessionId, Guid? deviceId = null) =>
        Scope.ServiceProvider
            .GetRequiredService<IInterModuleRequestClient<BindDeviceSessionRequest, BindDeviceSessionResponse>>()
            .SendAsync(
                new BindDeviceSessionRequest(_userId, sessionId, deviceId ?? TestIds.Next(), "mobile-app-1", null, null),
                CancellationToken.None);

    /// <summary>Puts every device of the user back in time and returns that time as the database holds it.</summary>
    private async Task<DateTimeOffset> SetLastSeenAsync(DateTimeOffset on)
    {
        var db = Scope.ServiceProvider.GetRequiredService<INotificationsDbContext>();
        await db.DeviceRegistrations
            .Where(r => r.UserId == _userId)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.LastSeenOn, on));
        return await db.DeviceRegistrations.AsNoTracking()
            .Where(r => r.UserId == _userId)
            .Select(r => r.LastSeenOn)
            .FirstAsync();
    }

    private Task<DateTimeOffset> LastSeenOfAsync(string sessionId) =>
        Scope.ServiceProvider.GetRequiredService<INotificationsDbContext>()
            .DeviceRegistrations.AsNoTracking()
            .Where(r => r.UserId == _userId && r.SessionId == sessionId)
            .Select(r => r.LastSeenOn)
            .SingleAsync();
}
