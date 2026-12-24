using Common.Infrastructure.Resiliency;
using Polly.CircuitBreaker;
using Polly.RateLimiting;
using Polly.Timeout;
using Xunit;

#pragma warning disable CA1515, CA1707 // Test types are public for xUnit; underscores in test names

namespace Common.Tests.Resiliency;

public sealed class HttpClientOutageTests
{
    private static readonly Exception[] Outages =
    [
        new HttpRequestException("connection reset"),
        new TaskCanceledException("the client's own timeout"),
        new TimeoutRejectedException("no answer in time"),
        new BrokenCircuitException("open"),
        new RateLimiterRejectedException("too many at once")
    ];

    [Theory]
    [InlineData(nameof(HttpRequestException))]
    [InlineData(nameof(TaskCanceledException))]
    [InlineData(nameof(TimeoutRejectedException))]
    [InlineData(nameof(BrokenCircuitException))]
    [InlineData(nameof(RateLimiterRejectedException))]
    public void IsCauseOf_TheOtherSideDidNotAnswer_IsTrue(string thrown)
    {
        var exception = Outages.Single(outage => outage.GetType().Name == thrown);

        Assert.True(HttpClientOutage.IsCauseOf(exception, CancellationToken.None));
    }

    [Fact]
    public void IsCauseOf_TheCallerCancelled_IsFalse()
    {
        Assert.False(HttpClientOutage.IsCauseOf(new TaskCanceledException("cancelled"), new CancellationToken(canceled: true)));
    }

    [Fact]
    public void IsCauseOf_AnotherException_IsFalse()
    {
        Assert.False(HttpClientOutage.IsCauseOf(new InvalidOperationException("a bug"), CancellationToken.None));
    }
}
