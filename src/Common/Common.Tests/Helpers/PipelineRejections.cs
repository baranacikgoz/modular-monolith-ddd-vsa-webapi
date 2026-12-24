using Polly.CircuitBreaker;
using Polly.RateLimiting;
using Polly.Timeout;
using Xunit;

namespace Common.Tests.Helpers;

/// <summary>Every way the resilience pipeline of an HTTP client gives up: out of time, an open circuit, too many calls at once.</summary>
public static class PipelineRejections
{
    public static TheoryData<string> Names =>
        [nameof(TimeoutRejectedException), nameof(BrokenCircuitException), nameof(RateLimiterRejectedException)];

    public static Exception Named(string name)
    {
        Exception[] kinds =
        [
            new TimeoutRejectedException("no answer in time"),
            new BrokenCircuitException("open"),
            new RateLimiterRejectedException("too many at once")
        ];
        return kinds.Single(kind => kind.GetType().Name == name);
    }
}
