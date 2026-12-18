using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Common.Domain.StronglyTypedIds;
using Common.IntegrationEvents;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.Notifications;
using Common.Tests;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application.Persistence;
using Notifications.Infrastructure.Devices.UpdateCurrentPushToken;
using Notifications.Tests.Support;
using Xunit;

namespace Notifications.Tests.Devices;

[Collection("IntegrationTestCollection")]
public sealed class DeviceRegistrationTests(NotificationsTestFactory factory) : BaseIntegrationTest(factory)
{
    private IInterModuleRequestClient<BindDeviceSessionRequest, BindDeviceSessionResponse> BindClient =>
        Scope.ServiceProvider.GetRequiredService<IInterModuleRequestClient<BindDeviceSessionRequest, BindDeviceSessionResponse>>();

    private IInterModuleRequestClient<DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse> DeactivateClient =>
        Scope.ServiceProvider.GetRequiredService<IInterModuleRequestClient<DeactivateDeviceSessionsRequest, DeactivateDeviceSessionsResponse>>();

    private IInterModuleRequestClient<GetDeviceSessionsRequest, GetDeviceSessionsResponse> GetClient =>
        Scope.ServiceProvider.GetRequiredService<IInterModuleRequestClient<GetDeviceSessionsRequest, GetDeviceSessionsResponse>>();

    [Fact]
    public async Task Bind_FirstLoginOnDevice_CreatesActiveRegistration()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        var deviceId = TestIds.Next();

        BindDeviceSessionResponse response;
        using (Act())
        {
            response = await BindClient.SendAsync(
                new BindDeviceSessionRequest(userId, "sid-1", deviceId, "mobile-app-1", "Pixel", "fcm-1"),
                CancellationToken.None);
        }

        Assert.Null(response.SupersededSessionId);

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<INotificationsDbContext>();
        var registration = await db.DeviceRegistrations.SingleAsync(r => r.UserId == userId);
        Assert.Equal("sid-1", registration.SessionId);
        Assert.Equal(deviceId, registration.DeviceId);
        Assert.Equal("mobile-app-1", registration.ClientId);
        Assert.Equal("Pixel", registration.DeviceName);
        Assert.Equal("fcm-1", registration.PushToken);
        Assert.True(registration.IsActive);
    }

    [Fact]
    public async Task Bind_FirstLoginOnDevice_QueuesTheSignedInEvent()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        var deviceId = TestIds.Next();

        await BindClient.SendAsync(
            new BindDeviceSessionRequest(userId, "sid-1", deviceId, "mobile-app-1", "Pixel", "fcm-1"),
            CancellationToken.None);

        var queued = Assert.Single(
            await ConsumerHarness.QueuedEventsAsync<UserSignedInIntegrationEvent>(Factory.Services),
            e => e.UserId == userId);
        Assert.Equal("sid-1", queued.SessionId);
        Assert.Equal(deviceId, queued.DeviceId);
        Assert.Equal("mobile-app-1", queued.ClientId);
    }

    [Fact]
    public async Task Bind_EveryLoginOnTheSameDevice_QueuesItsOwnSignedInEvent()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        var deviceId = TestIds.Next();

        await BindClient.SendAsync(
            new BindDeviceSessionRequest(userId, "sid-old", deviceId, "mobile-app-1", "Pixel", "fcm-1"),
            CancellationToken.None);
        await BindClient.SendAsync(
            new BindDeviceSessionRequest(userId, "sid-new", deviceId, "mobile-app-1", DeviceName: null, PushToken: null),
            CancellationToken.None);

        var queued = (await ConsumerHarness.QueuedEventsAsync<UserSignedInIntegrationEvent>(Factory.Services))
            .Where(e => e.UserId == userId)
            .Select(e => e.SessionId)
            .Order()
            .ToList();
        Assert.Equal(["sid-new", "sid-old"], queued);
    }

    [Fact]
    public async Task Bind_SameDeviceAgain_RebindsAndReportsSupersededSession()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        var deviceId = TestIds.Next();
        await BindClient.SendAsync(
            new BindDeviceSessionRequest(userId, "sid-old", deviceId, "mobile-app-1", "Pixel", "fcm-1"),
            CancellationToken.None);

        BindDeviceSessionResponse response;
        using (Act())
        {
            response = await BindClient.SendAsync(
                new BindDeviceSessionRequest(userId, "sid-new", deviceId, "mobile-app-1", DeviceName: null, PushToken: null),
                CancellationToken.None);
        }

        Assert.Equal("sid-old", response.SupersededSessionId);

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<INotificationsDbContext>();
        var registration = await db.DeviceRegistrations.SingleAsync(r => r.UserId == userId);
        Assert.Equal("sid-new", registration.SessionId);
        Assert.Equal("Pixel", registration.DeviceName); // omitted name must not wipe the stored one
        Assert.Equal("fcm-1", registration.PushToken);
        Assert.True(registration.IsActive);
    }

    [Fact]
    public async Task Bind_AfterDeactivation_DoesNotReportSupersededSession()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        var deviceId = TestIds.Next();
        await BindClient.SendAsync(
            new BindDeviceSessionRequest(userId, "sid-old", deviceId, "mobile-app-1", null, null), CancellationToken.None);
        await DeactivateClient.SendAsync(
            new DeactivateDeviceSessionsRequest(userId, ["sid-old"]), CancellationToken.None);

        BindDeviceSessionResponse response;
        using (Act())
        {
            response = await BindClient.SendAsync(
                new BindDeviceSessionRequest(userId, "sid-new", deviceId, "mobile-app-1", null, null), CancellationToken.None);
        }

        Assert.Null(response.SupersededSessionId);
        var registration = await Scope.ServiceProvider.GetRequiredService<INotificationsDbContext>()
            .DeviceRegistrations.AsNoTracking().SingleAsync(r => r.UserId == userId);
        Assert.True(registration.IsActive);
        Assert.Equal("sid-new", registration.SessionId);
    }

    [Fact]
    public async Task Bind_SameDeviceWithANewNameAndToken_ReplacesBoth()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        var deviceId = TestIds.Next();
        await BindClient.SendAsync(
            new BindDeviceSessionRequest(userId, "sid-old", deviceId, "mobile-app-1", "Pixel", "fcm-old"),
            CancellationToken.None);

        using (Act())
        {
            await BindClient.SendAsync(
                new BindDeviceSessionRequest(userId, "sid-new", deviceId, "mobile-app-1", "Pixel 9", "fcm-new"),
                CancellationToken.None);
        }

        var registration = await Scope.ServiceProvider.GetRequiredService<INotificationsDbContext>()
            .DeviceRegistrations.AsNoTracking().SingleAsync(r => r.UserId == userId);
        Assert.Equal("sid-new", registration.SessionId);
        Assert.Equal("Pixel 9", registration.DeviceName);
        Assert.Equal("fcm-new", registration.PushToken);
    }

    [Fact]
    public async Task Deactivate_NullSessionIds_DeactivatesEveryRegistrationOfUser()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        await BindClient.SendAsync(
            new BindDeviceSessionRequest(userId, "sid-a", TestIds.Next(), "mobile-app-1", null, null), CancellationToken.None);
        await BindClient.SendAsync(
            new BindDeviceSessionRequest(userId, "sid-b", TestIds.Next(), "web-app-1", null, null), CancellationToken.None);

        using (Act())
        {
            await DeactivateClient.SendAsync(
                new DeactivateDeviceSessionsRequest(userId, SessionIds: null), CancellationToken.None);
        }

        var sessions = await GetClient.SendAsync(new GetDeviceSessionsRequest(userId), CancellationToken.None);
        Assert.Empty(sessions.Sessions);
    }

    [Fact]
    public async Task Deactivate_NamedSessions_DeactivatesOnlyThose()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        await BindClient.SendAsync(
            new BindDeviceSessionRequest(userId, "sid-a", TestIds.Next(), "mobile-app-1", null, null), CancellationToken.None);
        await BindClient.SendAsync(
            new BindDeviceSessionRequest(userId, "sid-b", TestIds.Next(), "web-app-1", null, null), CancellationToken.None);

        using (Act())
        {
            await DeactivateClient.SendAsync(new DeactivateDeviceSessionsRequest(userId, ["sid-b"]), CancellationToken.None);
        }

        var sessions = await GetClient.SendAsync(new GetDeviceSessionsRequest(userId), CancellationToken.None);
        Assert.Equal("sid-a", Assert.Single(sessions.Sessions).SessionId);
    }

    [Fact]
    public async Task GetDeviceSessions_ReturnsOnlyActiveRegistrationsOfThatUser()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        var otherUserId = new ApplicationUserId(TestIds.Next());
        await BindClient.SendAsync(
            new BindDeviceSessionRequest(userId, "sid-a", TestIds.Next(), "mobile-app-1", "Phone", null), CancellationToken.None);
        await BindClient.SendAsync(
            new BindDeviceSessionRequest(userId, "sid-b", TestIds.Next(), "web-app-1", null, null), CancellationToken.None);
        await BindClient.SendAsync(
            new BindDeviceSessionRequest(otherUserId, "sid-c", TestIds.Next(), "mobile-app-1", null, null), CancellationToken.None);
        await DeactivateClient.SendAsync(new DeactivateDeviceSessionsRequest(userId, ["sid-b"]), CancellationToken.None);

        GetDeviceSessionsResponse sessions;
        using (Act())
        {
            sessions = await GetClient.SendAsync(new GetDeviceSessionsRequest(userId), CancellationToken.None);
        }

        var single = Assert.Single(sessions.Sessions);
        Assert.Equal(new DeviceSession("sid-a", "mobile-app-1", "Phone"), single);
    }

    [Fact]
    public async Task UpdatePushToken_CurrentSessionRegistered_UpdatesToken()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        await BindClient.SendAsync(
            new BindDeviceSessionRequest(userId, "sid-current", TestIds.Next(), "mobile-app-1", null, "fcm-old"),
            CancellationToken.None);

        var client = CreateClientFor(userId, "sid-current");
        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PutAsJsonAsync(
                new Uri("/notifications/devices/current/push-token", UriKind.Relative),
                new Request { PushToken = "fcm-new" });
        }

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<INotificationsDbContext>();
        var registration = await db.DeviceRegistrations.SingleAsync(r => r.UserId == userId);
        Assert.Equal("fcm-new", registration.PushToken);
        Assert.NotNull(registration.PushTokenUpdatedOn);
    }

    [Fact]
    public async Task UpdatePushToken_NoRegistrationForSession_Returns404()
    {
        var client = CreateClientFor(new ApplicationUserId(TestIds.Next()), "sid-unknown");

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PutAsJsonAsync(
                new Uri("/notifications/devices/current/push-token", UriKind.Relative),
                new Request { PushToken = "fcm" });
        }

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdatePushToken_CallerWithoutASession_Returns404RegistrationNotFound()
    {
        var client = CreateClientWithoutSessionFor(new ApplicationUserId(TestIds.Next()));

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PutAsJsonAsync(
                new Uri("/notifications/devices/current/push-token", UriKind.Relative),
                new Request { PushToken = "fcm" });
        }

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("RegistrationNotFound", body.RootElement.GetProperty("errorKey").GetString());
    }

    [Fact]
    public async Task UpdatePushToken_Anonymous_Returns401()
    {
        var client = Factory.CreateClient();

        HttpResponseMessage response;
        using (Act())
        {
            response = await client.PutAsJsonAsync(
                new Uri("/notifications/devices/current/push-token", UriKind.Relative),
                new Request { PushToken = "fcm" });
        }

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    /// <summary>A caller whose token carries no session, as a service account's does.</summary>
    private HttpClient CreateClientWithoutSessionFor(ApplicationUserId userId)
    {
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "test");
        client.DefaultRequestHeaders.Add("X-Test-User-Id", userId.ToString());
        // The test server drops a header with one empty value, and the test authentication then gives its default session.
        // Two empty values reach it and read as an empty session.
        client.DefaultRequestHeaders.TryAddWithoutValidation("X-Test-Session-Id", [string.Empty, string.Empty]);
        return client;
    }

    private HttpClient CreateClientFor(ApplicationUserId userId, string sessionId)
    {
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "test");
        client.DefaultRequestHeaders.Add("X-Test-User-Id", userId.ToString());
        client.DefaultRequestHeaders.Add("X-Test-Session-Id", sessionId);
        return client;
    }
}
