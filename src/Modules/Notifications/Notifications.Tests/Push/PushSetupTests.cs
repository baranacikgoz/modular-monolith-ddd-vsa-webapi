using Common.Application.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application.Push;
using Notifications.Infrastructure.Push;
using Notifications.Infrastructure.Push.Firebase;
using Xunit;

namespace Notifications.Tests.Push;

public sealed class PushSetupTests
{
    private static IConfiguration BuildConfiguration(PushProvider provider) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{nameof(PushOptions)}:{nameof(PushOptions.Provider)}"] = provider.ToString(),
                [$"{nameof(PushOptions)}:{nameof(PushOptions.SendTimeoutSeconds)}"] = "8",
            })
            .Build();

    [Fact]
    public void AddPushServices_DummyProvider_RegistersDummyGateway()
    {
        var services = new ServiceCollection();
        var configuration = BuildConfiguration(PushProvider.Dummy);

        services.AddPushServices(configuration);

        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(IPushGateway) && descriptor.ImplementationType == typeof(DummyPushGateway));
    }

    [Fact]
    public void AddPushServices_FirebaseProvider_RegistersFirebaseGateway()
    {
        var services = new ServiceCollection();
        var configuration = BuildConfiguration(PushProvider.Firebase);

        services.AddPushServices(configuration);

        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(IPushGateway) && descriptor.ImplementationType == typeof(FirebasePushGateway));
    }

    [Fact]
    public async Task AddPushServices_NoProvider_RefusesEveryMessage()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddPushServices(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{nameof(PushOptions)}:{nameof(PushOptions.Provider)}"] = "None",
            })
            .Build());
        await using var provider = services.BuildServiceProvider();

        var result = await provider.GetRequiredService<IPushGateway>().SendAsync(
            new PushMessage(["token"], "title", "body"),
            TestContext.Current.CancellationToken);

        Assert.Equal(PushErrors.ProviderUnavailable, result.Error);
    }
}
