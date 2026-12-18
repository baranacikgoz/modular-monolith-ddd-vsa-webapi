using Common.Application.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;

namespace Common.Infrastructure.Resiliency;

/// <summary>
/// Centralized resilience infrastructure for 3rd-party HTTP service integrations.
/// Provides production-grade retry, circuit breaker, and timeout policies via
/// Microsoft.Extensions.Http.Resilience (Polly v8 underneath).
/// </summary>
public static class Setup
{
    /// <summary>
    /// Registers a typed HttpClient with production-grade resilience policies.
    /// Uses Microsoft.Extensions.Http.Resilience (Polly v8 underneath) to provide a 5-layer pipeline:
    /// Bulkhead → Total Request Timeout → Retry → Circuit Breaker → Attempt Timeout (outermost to innermost).
    /// The bulkhead (the options property is named <c>RateLimiter</c>) caps <b>concurrent</b> requests only: it is
    /// not a requests-per-minute throttle. A third party with a published per-minute quota needs its own limiter.
    /// </summary>
    /// <typeparam name="TClient">The service interface (e.g., ICaptchaService).</typeparam>
    /// <typeparam name="TImplementation">The concrete implementation (e.g., ReCaptchaService).</typeparam>
    /// <param name="services">The service collection.</param>
    /// <param name="configureClient">Action to configure the HttpClient (e.g., BaseAddress).</param>
    /// <param name="configureResilience">Optional action to override default resilience options.</param>
    /// <param name="useStandardPipeline">
    /// False registers only the primary handler and connection lifetime, no standard resilience handler: for clients
    /// that apply a per-key pipeline per request instead (<see cref="KeyedResiliencePipelines" />,
    /// <see cref="HttpClientKeyedExtensions.SendWithPipelineAsync" />).
    /// </param>
    /// <returns>The IHttpClientBuilder for further chaining.</returns>
    public static IHttpClientBuilder AddResilientHttpClient<TClient, TImplementation>(
        this IServiceCollection services,
        Action<HttpClient> configureClient,
        Action<HttpStandardResilienceOptions>? configureResilience = null,
        bool useStandardPipeline = true)
        where TClient : class
        where TImplementation : class, TClient
    {
        return services.AddResilientHttpClient<TClient, TImplementation>(
            (_, httpClient) => configureClient(httpClient),
            configureResilience is null ? null : (options, _) => configureResilience(options),
            useStandardPipeline);
    }

    /// <summary>
    /// Same pipeline as the other overload, but both the client and the resilience options are configured with
    /// access to the service provider, so settings such as the base address and timeouts can come from runtime
    /// <c>IOptions</c> instead of registration-time configuration reads.
    /// </summary>
    public static IHttpClientBuilder AddResilientHttpClient<TClient, TImplementation>(
        this IServiceCollection services,
        Action<IServiceProvider, HttpClient> configureClient,
        Action<HttpStandardResilienceOptions, IServiceProvider>? configureResilience = null,
        bool useStandardPipeline = true)
        where TClient : class
        where TImplementation : class, TClient
    {
        var builder = services
            .AddHttpClient<TClient, TImplementation>(configureClient)
            .ConfigurePrimaryHttpMessageHandler(sp => new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(
                    sp.GetRequiredService<IOptions<ResiliencyOptions>>().Value.PooledConnectionLifetimeMinutes),
            })
            .SetHandlerLifetime(Timeout.InfiniteTimeSpan);

        if (!useStandardPipeline)
        {
            return builder;
        }

        builder.AddStandardResilienceHandler().Configure((options, serviceProvider) =>
        {
            var resiliency = serviceProvider.GetRequiredService<IOptions<ResiliencyOptions>>().Value;

            // Total request timeout (outer): hard ceiling including all retries
            options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(resiliency.TotalRequestTimeoutSeconds);

            // Retry: exponential backoff with jitter
            options.Retry.SetAttempts(resiliency.MaxRetryAttempts);
            options.Retry.Delay = TimeSpan.FromSeconds(resiliency.RetryDelaySeconds);
            options.Retry.BackoffType = DelayBackoffType.Exponential;
            options.Retry.UseJitter = true;

            // Circuit breaker: failure ratio over a sampling window, then break
            options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(resiliency.CircuitBreakerSamplingDurationSeconds);
            options.CircuitBreaker.FailureRatio = resiliency.CircuitBreakerFailureRatio;
            options.CircuitBreaker.MinimumThroughput = resiliency.CircuitBreakerMinimumThroughput;
            options.CircuitBreaker.BreakDuration = TimeSpan.FromSeconds(resiliency.CircuitBreakerBreakDurationSeconds);

            // Per-attempt timeout (inner)
            options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(resiliency.AttemptTimeoutSeconds);

            // Allow caller to override any/all of the above
            configureResilience?.Invoke(options, serviceProvider);
        });

        return builder;
    }

    /// <summary>
    ///     Retries a failed call <paramref name="attempts" /> times. Zero sends it once: the retry strategy refuses a count
    ///     below one, so it is told to treat no outcome as worth another attempt.
    /// </summary>
    public static void SetAttempts(this HttpRetryStrategyOptions retry, int attempts)
    {
        ArgumentNullException.ThrowIfNull(retry);

        retry.ShouldHandle = attempts > 0 ? new HttpRetryStrategyOptions().ShouldHandle : static _ => ValueTask.FromResult(false);
        retry.MaxRetryAttempts = Math.Max(attempts, 1);
    }

    /// <summary>Registers <see cref="KeyedResiliencePipelines" /> (one singleton registry of per-key pipelines).</summary>
    public static IServiceCollection AddKeyedResiliencePipelines(this IServiceCollection services)
    {
        services.AddSingleton<KeyedResiliencePipelines>();
        return services;
    }
}
