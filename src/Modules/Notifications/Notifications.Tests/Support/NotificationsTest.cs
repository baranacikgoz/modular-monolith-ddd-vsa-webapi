using Common.Application.Storage;
using Common.Domain.ResultMonad;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.IAM;
using Common.Tests;
using Common.Tests.Scenarios;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application.Email;
using Notifications.Application.Hubs;
using Notifications.Application.Push;
using Notifications.Application.Sms;
using NSubstitute;
using NSubstitute.ClearExtensions;

namespace Notifications.Tests.Support;

/// <summary>
///     A test of Notifications that runs against the host of <see cref="NotificationsTestFactory" />. The ways out of the module
///     are substitutes shared by every test of the collection, so each test starts with them cleared and the gateways
///     answering success.
/// </summary>
public abstract class NotificationsTest(NotificationsTestFactory factory) : BaseIntegrationTest(factory)
{
    protected IServiceProvider Root => Factory.Services;

    protected IEmailGateway EmailGateway => Fake<IEmailGateway>();

    protected IPrivateObjectStore PrivateStore => Fake<IPrivateObjectStore>();

    protected ISmsGateway SmsGateway => Fake<ISmsGateway>();

    protected IPushGateway PushGateway => Fake<IPushGateway>();

    protected INotificationDispatcher Dispatcher => Fake<INotificationDispatcher>();

    protected IInterModuleRequestClient<GetActiveSessionIdsRequest, GetActiveSessionIdsResponse> SessionsClient =>
        Fake<IInterModuleRequestClient<GetActiveSessionIdsRequest, GetActiveSessionIdsResponse>>();

    protected IInterModuleRequestClient<GetUsersInRolePageRequest, GetUsersInRolePageResponse> UsersClient =>
        Fake<IInterModuleRequestClient<GetUsersInRolePageRequest, GetUsersInRolePageResponse>>();

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        EmailGateway.ClearSubstitute();
        EmailGateway.SendAsync(Arg.Any<EmailMessage>(), Arg.Any<CancellationToken>()).Returns(Result.Success);
        PrivateStore.ClearSubstitute();
        SmsGateway.ClearSubstitute();
        SmsGateway.SendAsync(Arg.Any<SmsMessage>(), Arg.Any<CancellationToken>()).Returns(Result.Success);
        PushGateway.ClearSubstitute();
        PushGateway.SendAsync(Arg.Any<PushMessage>(), Arg.Any<CancellationToken>()).Returns(Result.Success);
        Dispatcher.ClearSubstitute();
        SessionsClient.ClearSubstitute();
        UsersClient.ClearSubstitute();
    }

    private T Fake<T>() where T : class
    {
        return ScenarioActs.Unwrap(Factory.Services.GetRequiredService<T>());
    }
}
