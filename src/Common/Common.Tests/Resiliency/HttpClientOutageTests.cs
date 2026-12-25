using Common.Domain.ResultMonad;
using Common.Infrastructure.Resiliency;
using Common.Tests.Helpers;
using Polly.Timeout;
using Xunit;

#pragma warning disable CA1515, CA1707 // Test types are public for xUnit; underscores in test names

namespace Common.Tests.Resiliency;

public sealed class HttpClientOutageTests
{
    private static readonly Exception[] Outages =
    [
        new HttpRequestException("connection reset"),
        new TaskCanceledException("the client's own timeout")
    ];

    [Theory]
    [InlineData(nameof(HttpRequestException))]
    [InlineData(nameof(TaskCanceledException))]
    public void IsCauseOf_TheOtherSideDidNotAnswer_IsTrue(string thrown)
    {
        var exception = Outages.Single(outage => outage.GetType().Name == thrown);

        Assert.True(HttpClientOutage.IsCauseOf(exception, CancellationToken.None));
    }

    [Theory]
    [MemberData(nameof(PipelineRejections.Names), MemberType = typeof(PipelineRejections))]
    public void IsCauseOf_ThePipelineGivesUp_IsTrue(string thrown)
    {
        Assert.True(HttpClientOutage.IsCauseOf(PipelineRejections.Named(thrown), CancellationToken.None));
    }

    [Fact]
    public void IsCauseOf_AnOutageThatWasAlreadyNamed_IsTrue()
    {
        var named = new DependencyOutageException(new Error { Key = "ProviderUnavailable" }, new TimeoutRejectedException("no answer in time"));

        Assert.True(HttpClientOutage.IsCauseOf(named, CancellationToken.None));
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
