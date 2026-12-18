using Common.Application.Options;
using Common.Application.Validation;
using Common.Tests;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Notifications.Application.Push;
using Notifications.Infrastructure.Push;
using Notifications.Infrastructure.Push.Firebase;
using Notifications.Tests.Support;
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

    private static FluentValidation.Results.ValidationResult ValidateDummy(string environmentName)
    {
        var options = new PushOptions
        {
            Provider = PushProvider.Dummy,
            SendTimeoutSeconds = 8,
            Templates = new PushTemplatesOptions { SecurityAlert = { ["en"] = new PushTemplate("title", "body") } },
        };
        var context = new ValidationContext<PushOptions>(options);
        context.RootContextData[ValidationContextExtensions.HostEnvironmentKey] = new FakeHostEnvironment(environmentName);
        return new PushOptionsValidator().Validate(context);
    }

    [Fact]
    public void Validate_DummyProviderInProduction_Invalid()
    {
        var result = ValidateDummy(Environments.Production);

        // Only the provider rule is asked about: what else the options need is not this test's business.
        Assert.Single(result.Errors, e => e.PropertyName == nameof(PushOptions.Provider));
    }

    [Fact]
    public void Validate_DummyProviderInDevelopment_Valid()
    {
        Assert.DoesNotContain(ValidateDummy(Environments.Development).Errors, e => e.PropertyName == nameof(PushOptions.Provider));
    }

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
    public async Task AddPushServices_NoProvider_RefusesEveryMessageAndLogsAWarning()
    {
        var services = new ServiceCollection();
        using var log = new LogCapture();
        services.AddLogging(logging => logging.AddProvider(log));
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
        Assert.Contains("PushOptions:Provider is None", Assert.Single(log.Warnings), StringComparison.Ordinal);
    }
}
