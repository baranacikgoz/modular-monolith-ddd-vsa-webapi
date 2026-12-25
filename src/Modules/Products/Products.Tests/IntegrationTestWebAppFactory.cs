using System.Globalization;
using Common.Application.Storage;
using Common.Domain.StronglyTypedIds;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.IAM;
using Common.InterModuleRequests.Inventory;
using Common.InterModuleRequests.Notifications;
using Common.Tests;
using Common.Tests.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using NSubstitute.ClearExtensions;
using Products.Infrastructure.Persistence;
using Products.Tests.Support;

namespace Products.Tests;

public class IntegrationTestWebAppFactory : IntegrationTestFactory
{
    // IAM is not activated: store seeding falls back gracefully when GetSeedUserIds has no handler
    // (Seeder.Stores.cs), and activating IAM here would require a Keycloak container per test run.
    protected override string[] GetActiveModules() => ["Products", "Outbox"];

    /// <summary>The export row limit of this host: small, so the export consumer can be driven over it with a few products.</summary>
    public const int ExportMaxRows = 50;

    /// <summary>Plays the request that commits between another one's read and its save.</summary>
    public ConcurrentWriter ConcurrentWriter { get; } = new();

    public CommandLog CommandLog { get; } = new();

    public CompilationLog CompilationLog { get; } = new();

    /// <summary>Stands in for IAM's account provisioning, which the store application calls. IAM's own tests cover the
    /// handler; a test sets what the substitute answers after <see cref="ResetIamClients" />.</summary>
    public IInterModuleRequestClient<ProvisionUserRequest, ProvisionUserResponse> ProvisionUserClient { get; } =
        Substitute.For<IInterModuleRequestClient<ProvisionUserRequest, ProvisionUserResponse>>();

    public IInterModuleRequestClient<DeprovisionUserRequest, DeprovisionUserResponse> DeprovisionUserClient { get; } =
        Substitute.For<IInterModuleRequestClient<DeprovisionUserRequest, DeprovisionUserResponse>>();

    /// <summary>Stands in for Notifications' check of the email verification token the store application carries; the
    /// OTP store behind it is covered by Notifications' and IAM's own tests.</summary>
    public IInterModuleRequestClient<VerifyEmailOtpRequest, VerifyEmailOtpResponse> VerifyEmailOtpClient { get; } =
        Substitute.For<IInterModuleRequestClient<VerifyEmailOtpRequest, VerifyEmailOtpResponse>>();

    /// <summary>Stands in for Inventory, which this host does not load. It answers that nothing is available until a test
    /// says otherwise for one product.</summary>
    public IInterModuleRequestClient<GetStockLevelRequest, GetStockLevelResponse> StockLevelClient { get; } = StockLevelClientWithNothing();

    private static IInterModuleRequestClient<GetStockLevelRequest, GetStockLevelResponse> StockLevelClientWithNothing()
    {
        var client = Substitute.For<IInterModuleRequestClient<GetStockLevelRequest, GetStockLevelResponse>>();
        client.SendAsync(Arg.Any<GetStockLevelRequest>(), Arg.Any<CancellationToken>())
            .Returns(new GetStockLevelResponse(0, 0));
        return client;
    }

    /// <summary>Forgets earlier calls, accepts every email verification token and answers every provisioning request
    /// with the user id its email names.</summary>
    public void ResetIamClients()
    {
        ProvisionUserClient.ClearSubstitute(ClearOptions.All);
        DeprovisionUserClient.ClearSubstitute(ClearOptions.All);
        VerifyEmailOtpClient.ClearSubstitute(ClearOptions.All);

        VerifyEmailOtpClient.SendAsync(Arg.Any<VerifyEmailOtpRequest>(), Arg.Any<CancellationToken>())
            .Returns(new VerifyEmailOtpResponse(OtpVerificationFailureReason.None));
        ProvisionUserClient.SendAsync(Arg.Any<ProvisionUserRequest>(), Arg.Any<CancellationToken>())
            .Returns(call => new ProvisionUserResponse(
                new ApplicationUserId(TestIds.Named(call.Arg<ProvisionUserRequest>().Email)), ProvisionUserFailureReason.None));
        DeprovisionUserClient.SendAsync(Arg.Any<DeprovisionUserRequest>(), Arg.Any<CancellationToken>())
            .Returns(new DeprovisionUserResponse());
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
        {
            { "ProductsOptions:ExportMaxRows", ExportMaxRows.ToString(CultureInfo.InvariantCulture) }
        }));

        // The S3 stores are replaced by in-memory ones: no storage engine runs in the tests.
        builder.ConfigureTestServices(services =>
        {
            services.ConfigureDbContext<ProductsDbContext>(options => options.AddInterceptors(ConcurrentWriter, CommandLog, CompilationLog));
            services.RemoveAll<IPublicObjectStore>();
            services.RemoveAll<IPrivateObjectStore>();
            services.AddSingleton<IPublicObjectStore>(new InMemoryObjectStore());
            services.AddSingleton<IPrivateObjectStore>(new InMemoryObjectStore());
            services.AddSingleton(ProvisionUserClient);
            services.AddSingleton(DeprovisionUserClient);
            services.AddSingleton(VerifyEmailOtpClient);
            services.AddSingleton(StockLevelClient);
        });
    }
}
