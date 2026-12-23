using System.Net;
using Common.Application.Options;
using Common.Domain.ResultMonad;
using Common.Tests.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Notifications.Application.Email;
using Notifications.Application.Sms;
using Notifications.Infrastructure.Email;
using Notifications.Infrastructure.Email.Brevo;
using Notifications.Infrastructure.Quotas;
using Notifications.Infrastructure.Sms;
using Notifications.Infrastructure.Sms.NetGsm;
using Xunit;

namespace Notifications.Tests;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     A provider that fails or does not answer may have taken the message, so a send leaves the registered client once. The
///     configuration still holds the retry count that deployments had, and it changes nothing.
/// </summary>
public sealed class SendOnceTests
{
    private const string ServerError = "server error";
    private const string BrokenConnection = "broken connection";

    [Theory]
    [InlineData(ServerError)]
    [InlineData(BrokenConnection)]
    public async Task Sms_TheProviderFails_IsNotSentAgain(string failure)
    {
        using var provider = new FailingProvider(failure);
        var configuration = Configuration(new Dictionary<string, string?>
        {
            ["SmsOptions:Provider"] = "NetGsm",
            ["SmsOptions:BaseUrl"] = "https://sms.invalid",
            ["SmsOptions:UserCode"] = "userCode",
            ["SmsOptions:Password"] = "password",
            ["SmsOptions:MsgHeader"] = "HEADER",
            ["SmsOptions:AttemptTimeoutSeconds"] = "4",
            ["SmsOptions:TotalRequestTimeoutSeconds"] = "8",
            ["SmsOptions:MaxRetryAttempts"] = "1",
            ["SmsOptions:MaxPerPhoneNumberPerDay"] = "10",
            ["SmsOptions:MaxPerDay"] = "10",
            ["SmsOptions:ThrottleCounterTtlHours"] = "25",
        });
        await using var services = Build(configuration, provider, nameof(NetGsmSmsGateway), s => s
            .Configure<SmsOptions>(configuration.GetSection(nameof(SmsOptions)))
            .AddNotificationServices(configuration));

        var result = await services.GetRequiredService<ISmsGateway>().SendAsync(
            new SmsMessage("905550000001", "text", SmsCategory.Transactional), TestContext.Current.CancellationToken);

        AssertSentOnceAndFailed(result, provider);
    }

    [Theory]
    [InlineData(ServerError)]
    [InlineData(BrokenConnection)]
    public async Task Email_TheProviderFails_IsNotSentAgain(string failure)
    {
        using var provider = new FailingProvider(failure);
        var configuration = Configuration(new Dictionary<string, string?>
        {
            ["EmailOptions:Provider"] = "Brevo",
            ["EmailOptions:BaseUrl"] = "https://email.invalid",
            ["EmailOptions:ApiKey"] = "key",
            ["EmailOptions:SenderEmail"] = "no-reply@example.com",
            ["EmailOptions:SenderName"] = "Sender",
            ["EmailOptions:AttemptTimeoutSeconds"] = "4",
            ["EmailOptions:TotalRequestTimeoutSeconds"] = "8",
            ["EmailOptions:MaxRetryAttempts"] = "1",
            ["EmailOptions:MaxPerAddressPerDay"] = "10",
            ["EmailOptions:MaxPerDay"] = "10",
            ["EmailOptions:ThrottleCounterTtlHours"] = "25",
        });
        await using var services = Build(configuration, provider, nameof(BrevoEmailGateway), s => s
            .Configure<EmailOptions>(configuration.GetSection(nameof(EmailOptions)))
            .AddEmailServices(configuration));

        var result = await services.GetRequiredService<IEmailGateway>().SendAsync(
            new EmailMessage("one@example.com", "subject", "<p>body</p>", "body"), TestContext.Current.CancellationToken);

        AssertSentOnceAndFailed(result, provider);
    }

    private static void AssertSentOnceAndFailed(Result result, FailingProvider provider)
    {
        Assert.True(result.IsFailure);
        Assert.Equal(1, provider.Calls);
    }

    private static IConfiguration Configuration(Dictionary<string, string?> values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values).Build();

    private static ServiceProvider Build(
        IConfiguration configuration, HttpMessageHandler provider, string clientName, Action<IServiceCollection> addGateway)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddFusionCache();
        services.AddSingleton<TimeProvider>(new TestClock());
        services.AddSendQuotas(configuration);
        services.AddSingleton(configuration);
        services.AddSingleton(Options.Create(new ResiliencyOptions
        {
            PooledConnectionLifetimeMinutes = 15,
            TotalRequestTimeoutSeconds = 20,
            MaxRetryAttempts = 3,
            RetryDelaySeconds = 0,
            CircuitBreakerSamplingDurationSeconds = 30,
            CircuitBreakerFailureRatio = 0.5,
            CircuitBreakerMinimumThroughput = 100,
            CircuitBreakerBreakDurationSeconds = 60,
            AttemptTimeoutSeconds = 4,
            Keyed = []
        }));
        addGateway(services);
        services.AddHttpClient(clientName).ConfigurePrimaryHttpMessageHandler(() => provider);
        return services.BuildServiceProvider();
    }

    private sealed class FailingProvider(string failure) : HttpMessageHandler
    {
        private int _calls;

        public int Calls => Volatile.Read(ref _calls);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _calls);
            return failure == BrokenConnection
                ? throw new HttpRequestException("The connection was closed before an answer came.")
                : Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        }
    }
}

#pragma warning restore CA1707
