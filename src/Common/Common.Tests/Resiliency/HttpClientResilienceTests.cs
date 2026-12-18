using System.Net;
using Common.Application.Options;
using Common.Infrastructure.Resiliency;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly.CircuitBreaker;
using Polly.Timeout;
using Xunit;

#pragma warning disable CA1515, CA1707 // Test types are public for xUnit; underscores in test names

namespace Common.Tests.Resiliency;

/// <summary>What a typed client registered by <c>AddResilientHttpClient</c> does with a partner that fails.</summary>
public sealed class HttpClientResilienceTests
{
    [Fact]
    public async Task TypedClient_AnAttemptThatOutlastsTheAttemptTimeout_IsCancelledAndRetriedThenFails()
    {
        using var partner = new StubPartner(async cancellationToken =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK);
        });
        await using var services = Build(partner, maxRetryAttempts: 1, minimumThroughput: 100);
        var client = services.GetRequiredService<IPartnerClient>();

        await Assert.ThrowsAsync<TimeoutRejectedException>(() => client.CallAsync(TestContext.Current.CancellationToken));

        Assert.Equal(2, partner.Calls);
    }

    [Fact]
    public async Task TypedClient_ATransientFailure_IsRetriedUpToMaxRetryAttempts()
    {
        using var partner = new StubPartner(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
        await using var services = Build(partner, maxRetryAttempts: 2, minimumThroughput: 100);
        var client = services.GetRequiredService<IPartnerClient>();

        using var response = await client.CallAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(3, partner.Calls);
    }

    [Fact]
    public async Task TypedClient_WithNoRetryAttempts_SendsTheCallOnce()
    {
        using var partner = new StubPartner(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
        await using var services = Build(partner, maxRetryAttempts: 0, minimumThroughput: 100);
        var client = services.GetRequiredService<IPartnerClient>();

        using var response = await client.CallAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal(1, partner.Calls);
    }

    [Fact]
    public async Task TypedClient_RepeatedFailures_OpenTheCircuitAndStopCallingThePartner()
    {
        using var partner = new StubPartner(_ => Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)));
        await using var services = Build(partner, maxRetryAttempts: 1, minimumThroughput: 2);
        var client = services.GetRequiredService<IPartnerClient>();
        using var first = await client.CallAsync(TestContext.Current.CancellationToken);
        var callsBeforeTheCircuitOpened = partner.Calls;

        await Assert.ThrowsAsync<BrokenCircuitException>(() => client.CallAsync(TestContext.Current.CancellationToken));

        Assert.Equal(2, callsBeforeTheCircuitOpened);
        Assert.Equal(callsBeforeTheCircuitOpened, partner.Calls);
    }

    private static ServiceProvider Build(HttpMessageHandler partner, int maxRetryAttempts, int minimumThroughput)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(Options.Create(new ResiliencyOptions
        {
            PooledConnectionLifetimeMinutes = 15,
            TotalRequestTimeoutSeconds = 20,
            MaxRetryAttempts = maxRetryAttempts,
            RetryDelaySeconds = 0,
            CircuitBreakerSamplingDurationSeconds = 30,
            CircuitBreakerFailureRatio = 0.5,
            CircuitBreakerMinimumThroughput = minimumThroughput,
            CircuitBreakerBreakDurationSeconds = 60,
            AttemptTimeoutSeconds = 1,
            Keyed = []
        }));
        services
            .AddResilientHttpClient<IPartnerClient, PartnerClient>(client => client.BaseAddress = new Uri("https://partner.invalid"))
            .ConfigurePrimaryHttpMessageHandler(() => partner);
        return services.BuildServiceProvider();
    }

    private interface IPartnerClient
    {
        Task<HttpResponseMessage> CallAsync(CancellationToken cancellationToken);
    }

    private sealed class PartnerClient(HttpClient http) : IPartnerClient
    {
        public Task<HttpResponseMessage> CallAsync(CancellationToken cancellationToken)
        {
            return http.GetAsync(new Uri("/orders", UriKind.Relative), cancellationToken);
        }
    }

    private sealed class StubPartner(Func<CancellationToken, Task<HttpResponseMessage>> answer) : HttpMessageHandler
    {
        private int _calls;

        public int Calls => Volatile.Read(ref _calls);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _calls);
            return answer(cancellationToken);
        }
    }
}
