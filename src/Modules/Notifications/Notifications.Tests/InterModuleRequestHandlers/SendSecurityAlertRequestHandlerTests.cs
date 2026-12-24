using System.Globalization;
using Common.Application.Options;
using Common.Domain.ResultMonad;
using Common.Domain.StronglyTypedIds;
using Common.InterModuleRequests.Notifications;
using Common.Tests.Helpers;
using Common.Tests.Scenarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Notifications.Application.Hubs;
using Notifications.Application.Persistence;
using Notifications.Application.Push;
using Notifications.Infrastructure.InterModuleRequestHandlers;
using Notifications.Infrastructure.Push;
using Notifications.Tests.Support;
using NSubstitute;
using Xunit;

namespace Notifications.Tests.InterModuleRequestHandlers;

#pragma warning disable CA1707 // Remove the underscores from member name

[Collection("IntegrationTestCollection")]
public sealed class SendSecurityAlertRequestHandlerTests(NotificationsTestFactory factory) : NotificationsTest(factory)
{
    private Task<SendSecurityAlertResponse> SendAlertAsync(ApplicationUserId userId) =>
        ScenarioActs.RequestHandlerAsync<SendSecurityAlertRequestHandler, SendSecurityAlertRequest, SendSecurityAlertResponse>(
            Root, new SendSecurityAlertRequest(userId, SecurityAlertType.SessionRevokedTokenReuse));

    private Task<BindDeviceSessionResponse> BindAsync(ApplicationUserId userId, string pushToken) =>
        ScenarioActs.RequestHandlerAsync<BindDeviceSessionRequestHandler, BindDeviceSessionRequest, BindDeviceSessionResponse>(
            Root, new BindDeviceSessionRequest(userId, "sid-1", TestIds.Next(), "mobile-app-1", "Pixel", pushToken));

    [Fact]
    public async Task SendSecurityAlert_UserHasAnActivePushToken_TellsTheUsersConnectionsAndSendsOneMulticastPush()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        await BindAsync(userId, "fcm-1");

        using (Act())
        {
            await SendAlertAsync(userId);
        }

        await Dispatcher.Received(1).SendToUserAsync(
            userId,
            Arg.Is<NotificationPayload>(p => p.Type == $"security.{SecurityAlertType.SessionRevokedTokenReuse}"),
            Arg.Any<CancellationToken>());
        await PushGateway.Received(1).SendAsync(
            Arg.Is<PushMessage>(m => m.Tokens.Count == 1 && m.Tokens[0] == "fcm-1"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SendSecurityAlert_UserHasAnActivePushToken_UsesTheTemplateOfTheConfiguredDefaultCulture()
    {
        var defaultCulture = Root.GetRequiredService<IOptions<ResxLocalizationOptions>>().Value.DefaultCulture;
        var expected = Root.GetRequiredService<IOptions<PushOptions>>().Value.Templates.SecurityAlert[
            new CultureInfo(defaultCulture).TwoLetterISOLanguageName];
        var userId = new ApplicationUserId(TestIds.Next());
        await BindAsync(userId, "fcm-2");

        using (Act())
        {
            await SendAlertAsync(userId);
        }

        await PushGateway.Received(1).SendAsync(
            Arg.Is<PushMessage>(m => m.Title == expected.Title && m.Body == expected.Body),
            Arg.Any<CancellationToken>());
    }

    /// <summary>
    ///     How the provider's answer is read is proven with the gateway itself, so here a stand-in finds the token dead.
    /// </summary>
    [Fact]
    public async Task SendSecurityAlert_TheAppIsGoneFromTheDevice_TakesTheTokenOffIt()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        await BindAsync(userId, "fcm-gone");
        var deadTokens = ActivatorUtilities.CreateInstance<DeviceDeadPushTokens>(Root);
        PushGateway.SendAsync(Arg.Any<PushMessage>(), Arg.Any<CancellationToken>()).Returns(async call =>
        {
            await deadTokens.ForgetAsync(call.Arg<PushMessage>().Tokens);
            return Result.Failure(PushErrors.ProviderUnavailable);
        });

        using (Act())
        {
            await SendAlertAsync(userId);
        }

        await using var scope = Root.CreateAsyncScope();
        Assert.False(await scope.ServiceProvider.GetRequiredService<INotificationsDbContext>()
            .DeviceRegistrations.AsNoTracking()
            .AnyAsync(r => r.PushToken == "fcm-gone", TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task SendSecurityAlert_UserHasNoActiveDevices_TellsTheUsersConnectionsAndSendsNoPush()
    {
        var userId = new ApplicationUserId(TestIds.Next());

        using (Act())
        {
            await SendAlertAsync(userId);
        }

        await Dispatcher.Received(1).SendToUserAsync(userId, Arg.Any<NotificationPayload>(), Arg.Any<CancellationToken>());
        await PushGateway.DidNotReceiveWithAnyArgs().SendAsync(default!, default);
    }

    /// <summary>The push is best effort: the live connections were told, and the caller has nothing to undo.</summary>
    [Fact]
    public async Task SendSecurityAlert_PushProviderUnavailable_StillAnswersAndDoesNotThrow()
    {
        var userId = new ApplicationUserId(TestIds.Next());
        await BindAsync(userId, "fcm-3");
        PushGateway.SendAsync(Arg.Any<PushMessage>(), Arg.Any<CancellationToken>()).Returns(PushErrors.ProviderUnavailable);

        SendSecurityAlertResponse response;
        using (Act())
        {
            response = await SendAlertAsync(userId);
        }

        Assert.NotNull(response);
        await PushGateway.Received(1).SendAsync(Arg.Any<PushMessage>(), Arg.Any<CancellationToken>());
    }
}

#pragma warning restore CA1707
