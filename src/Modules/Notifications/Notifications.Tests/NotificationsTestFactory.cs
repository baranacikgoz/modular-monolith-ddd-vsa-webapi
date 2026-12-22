using Common.Application.Storage;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.IAM;
using Common.Tests;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application.Email;
using Notifications.Application.Hubs;
using Notifications.Application.Push;
using Notifications.Application.Sms;
using NSubstitute;
using Xunit;

namespace Notifications.Tests;

public class NotificationsTestFactory : IntegrationTestFactory
{
    // Outbox is required by BaseDbContext's outbox insert; Notifications owns the device registry under test.
    protected override string[] GetActiveModules() => ["Notifications", "Outbox"];

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        // The reconciliation sweeps page through what they read. One item per page and a cap of two pages make a run that
        // reads the whole source and a run that stops at the cap both small enough to arrange.
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
        {
            { "DevicesOptions:ReconcileBatchSize", "1" },
            { "ProjectionReconciliationOptions:PageSize", "1" },
            { "ProjectionReconciliationOptions:MaxPages", "2" },
            // A template with braces in its HTML (inline CSS) and without a text body: the two things the product templates do not hold.
            { "EmailOptions:Templates:Otp:de:Subject", "Dein Code: {0}" },
            { "EmailOptions:Templates:Otp:de:HtmlBody", "<style>p{font-weight:bold}</style><p>{0}</p>" }
        }));

        builder.ConfigureTestServices(services =>
        {
            // Every way out of the module is a substitute the test answers and reads: the e-mail, SMS and SignalR
            // dispatch of the real gateways are covered by their own tests.
            services.AddSingleton(Substitute.For<IEmailGateway>());
            services.AddSingleton(Substitute.For<ISmsGateway>());
            services.AddSingleton(Substitute.For<INotificationDispatcher>());

            // The files of an e-mail come from the object store, which these tests do not run.
            services.AddSingleton(Substitute.For<IPrivateObjectStore>());

            // FCM is an external API; substitute it so push-dependent tests can assert on delivery
            // without depending on the DummyPushGateway's no-op behavior.
            services.AddSingleton(Substitute.For<IPushGateway>());

            // IAM is not among the active modules, so nothing consumes this request over the in-memory
            // transport. Substitute the client so DeviceRegistryReconciliationServiceTests controls the
            // "live sessions" answer directly.
            services.AddSingleton(
                Substitute.For<IInterModuleRequestClient<GetActiveSessionIdsRequest, GetActiveSessionIdsResponse>>());

            // Same for the role-member pager behind the alert recipients projection.
            services.AddSingleton(
                Substitute.For<IInterModuleRequestClient<GetUsersInRolePageRequest, GetUsersInRolePageResponse>>());
        });
    }
}

[CollectionDefinition("IntegrationTestCollection")]
public class IntegrationTestCollection : ICollectionFixture<NotificationsTestFactory>;
