using Common.Domain.StronglyTypedIds;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.IAM;
using Common.InterModuleRequests.Notifications;
using Common.Tests.Helpers;
using Common.Tests.Scenarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application.Persistence;
using Notifications.Domain.Devices;
using Notifications.Infrastructure.Devices;
using Notifications.Tests.Support;
using NSubstitute;
using Xunit;

namespace Notifications.Tests.Devices;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>A run checks the users of one batch (one user in this host) against the sessions IAM says are live.</summary>
[Collection("IntegrationTestCollection")]
public sealed class DeviceRegistryReconciliationServiceTests(NotificationsTestFactory factory) : NotificationsTest(factory)
{
    private Task RunAsync() =>
        ScenarioActs.SweepAsync<DeviceRegistryReconciliationService>(
            Root, reconciler => reconciler.ReconcileAsync(CancellationToken.None));

    private Task<BindDeviceSessionResponse> BindAsync(
        ApplicationUserId userId, string sessionId, string clientId = "mobile-app-1") =>
        Scope.ServiceProvider
            .GetRequiredService<IInterModuleRequestClient<BindDeviceSessionRequest, BindDeviceSessionResponse>>()
            .SendAsync(new BindDeviceSessionRequest(userId, sessionId, TestIds.Next(), clientId, null, null), CancellationToken.None);

    private void ServeLiveSessions(params string[] sessionIds) =>
        SessionsClient.SendAsync(Arg.Any<GetActiveSessionIdsRequest>(), Arg.Any<CancellationToken>())
            .Returns(call => new GetActiveSessionIdsResponse(
                call.Arg<GetActiveSessionIdsRequest>().UserIds.Select(id => new UserSessionIds(id, sessionIds)).ToList()));

    private Task<List<DeviceRegistration>> RegistrationsOfAsync(ApplicationUserId userId) =>
        Scope.ServiceProvider.GetRequiredService<INotificationsDbContext>()
            .DeviceRegistrations.AsNoTracking().Where(r => r.UserId == userId).ToListAsync();

    private Task<GetActiveSessionIdsResponse> AssertAskedOnlyAboutAsync(ApplicationUserId userId) =>
        SessionsClient.Received(1).SendAsync(
            Arg.Is<GetActiveSessionIdsRequest>(r => r.UserIds.Single() == userId), Arg.Any<CancellationToken>());

    [Fact]
    public async Task ReconcileAsync_SessionMissingFromKeycloak_DeactivatesOnlyThatRegistration()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        await BindAsync(userId, "sid-live");
        await BindAsync(userId, "sid-stale", "mobile-app-2");
        ServeLiveSessions("sid-live");

        using (Act())
        {
            await RunAsync();
        }

        var registrations = (await RegistrationsOfAsync(userId)).ToDictionary(r => r.SessionId, r => r.IsActive);
        Assert.True(registrations["sid-live"]);
        Assert.False(registrations["sid-stale"]);
    }

    [Fact]
    public async Task ReconcileAsync_EverySessionStillLive_StampsTheCheckAndKeepsTheRegistrationActive()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        await BindAsync(userId, "sid-live");
        ServeLiveSessions("sid-live");

        using (Act())
        {
            await RunAsync();
        }

        var registration = Assert.Single(await RegistrationsOfAsync(userId));
        Assert.True(registration.IsActive);
        Assert.NotNull(registration.LastReconciledOn);
    }

    [Fact]
    public async Task ReconcileAsync_UserNeverCheckedAndUserAlreadyChecked_ChecksTheNeverCheckedOne()
    {
        var first = new ApplicationUserId(TestIds.Next());
        var second = new ApplicationUserId(TestIds.Next());
        ServeLiveSessions("sid-first", "sid-second");
        await BindAsync(first, "sid-first");
        await RunAsync();
        await BindAsync(second, "sid-second");
        SessionsClient.ClearReceivedCalls();

        using (Act())
        {
            await RunAsync();
        }

        await AssertAskedOnlyAboutAsync(second);
    }

    [Fact]
    public async Task ReconcileAsync_EveryUserChecked_ChecksTheOneCheckedLongestAgo()
    {
        var first = new ApplicationUserId(TestIds.Next());
        var second = new ApplicationUserId(TestIds.Next());
        ServeLiveSessions("sid-first", "sid-second");
        await BindAsync(first, "sid-first");
        await RunAsync();
        await BindAsync(second, "sid-second");
        await RunAsync();
        SessionsClient.ClearReceivedCalls();

        using (Act())
        {
            await RunAsync();
        }

        await AssertAskedOnlyAboutAsync(first);
    }

    [Fact]
    public async Task ReconcileAsync_NoActiveRegistration_AsksIamNothing()
    {
        using (Act())
        {
            await RunAsync();
        }

        await SessionsClient.DidNotReceiveWithAnyArgs().SendAsync(default!, default);
    }
}

#pragma warning restore CA1707
