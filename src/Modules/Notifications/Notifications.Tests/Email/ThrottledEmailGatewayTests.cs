using Common.Application.Options;
using Common.Domain.ResultMonad;
using Common.Tests.Helpers;
using Microsoft.Extensions.Options;
using Notifications.Application.Email;
using Notifications.Infrastructure.Email;
using Notifications.Infrastructure.Quotas;
using Xunit;

namespace Notifications.Tests.Email;

public sealed class ThrottledEmailGatewayTests
{
    private readonly InProcessSendQuota _quota = new(new TestClock());

    private static IOptions<EmailOptions> BuildOptions(int maxPerAddressPerDay, int maxPerDay) =>
        Options.Create(new EmailOptions
        {
            Provider = EmailProvider.Brevo,
            AttemptTimeoutSeconds = 0,
            TotalRequestTimeoutSeconds = 0,
            MaxPerAddressPerDay = maxPerAddressPerDay,
            MaxPerDay = maxPerDay,
            ThrottleCounterTtlHours = 25,
            Templates = new EmailTemplatesOptions
            {
                Otp = { ["en"] = new EmailTemplate { Subject = "code {0}", HtmlBody = "<p>{0}</p>" } },
            },
        });

    private static EmailMessage Message(string to) => new(to, "subject", "<p>body</p>");

    private sealed class RecordingGateway : IEmailGateway
    {
        public int CallCount { get; private set; }
        public Result NextResult { get; set; } = Result.Success;

        public Task<Result> SendAsync(EmailMessage message, CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(NextResult);
        }
    }

    [Fact]
    public async Task SendAsync_UnderCap_DelegatesToInnerGateway()
    {
        var inner = new RecordingGateway();
        var sut = new ThrottledEmailGateway(inner, _quota, BuildOptions(maxPerAddressPerDay: 10, maxPerDay: 100));

        var result = await sut.SendAsync(Message("a@example.com"), CancellationToken.None);

        Assert.False(result.IsFailure);
        Assert.Equal(1, inner.CallCount);
    }

    [Fact]
    public async Task SendAsync_OverPerAddressCap_ReturnsThrottledWithoutCallingInnerGateway()
    {
        var inner = new RecordingGateway();
        var sut = new ThrottledEmailGateway(inner, _quota, BuildOptions(maxPerAddressPerDay: 1, maxPerDay: 100));

        await sut.SendAsync(Message("a@example.com"), CancellationToken.None);
        var result = await sut.SendAsync(Message("a@example.com"), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(EmailErrors.Throttled.Key, result.Error!.Key);
        Assert.Equal(1, inner.CallCount);
    }

    [Fact]
    public async Task SendAsync_SameMailboxDifferentCasing_SharesOneBucket()
    {
        var inner = new RecordingGateway();
        var sut = new ThrottledEmailGateway(inner, _quota, BuildOptions(maxPerAddressPerDay: 1, maxPerDay: 100));

        await sut.SendAsync(Message("a@example.com"), CancellationToken.None);
        var result = await sut.SendAsync(Message("  A@Example.COM "), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(1, inner.CallCount);
    }

    [Fact]
    public async Task SendAsync_OverGlobalCap_ReturnsThrottledWithoutCallingInnerGateway()
    {
        var inner = new RecordingGateway();
        var sut = new ThrottledEmailGateway(inner, _quota, BuildOptions(maxPerAddressPerDay: 100, maxPerDay: 1));

        await sut.SendAsync(Message("a@example.com"), CancellationToken.None);
        var result = await sut.SendAsync(Message("b@example.com"), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(EmailErrors.Throttled.Key, result.Error!.Key);
        Assert.Equal(1, inner.CallCount);
    }

    [Fact]
    public async Task SendAsync_InnerGatewayFails_DoesNotCountTowardCap()
    {
        var inner = new RecordingGateway { NextResult = EmailErrors.ProviderUnavailable };
        var sut = new ThrottledEmailGateway(inner, _quota, BuildOptions(maxPerAddressPerDay: 1, maxPerDay: 100));

        await sut.SendAsync(Message("a@example.com"), CancellationToken.None);
        inner.NextResult = Result.Success;
        var result = await sut.SendAsync(Message("a@example.com"), CancellationToken.None);

        Assert.False(result.IsFailure);
        Assert.Equal(2, inner.CallCount);
    }

    [Fact]
    public async Task SendAsync_PerAddressCapHitForOneAddress_DoesNotThrottleAnother()
    {
        var inner = new RecordingGateway();
        var sut = new ThrottledEmailGateway(inner, _quota, BuildOptions(maxPerAddressPerDay: 1, maxPerDay: 100));

        var firstA = await sut.SendAsync(Message("a@example.com"), CancellationToken.None);
        var secondA = await sut.SendAsync(Message("a@example.com"), CancellationToken.None);
        var firstB = await sut.SendAsync(Message("b@example.com"), CancellationToken.None);

        Assert.False(firstA.IsFailure);
        Assert.True(secondA.IsFailure);
        Assert.False(firstB.IsFailure);
        Assert.Equal(2, inner.CallCount);
    }

    /// <summary>Answers only once every send that got through has reached it, so the sends really overlap.</summary>
    private sealed class SlowGateway : IEmailGateway
    {
        private int _callCount;

        public int CallCount => _callCount;

        public async Task<Result> SendAsync(EmailMessage message, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref _callCount);
            await Task.Delay(TimeSpan.FromMilliseconds(50), cancellationToken);
            return Result.Success;
        }
    }

    [Fact]
    public async Task SendAsync_ManySendsAtOnce_NeverPassTheCap()
    {
        var inner = new SlowGateway();
        var sut = new ThrottledEmailGateway(inner, _quota, BuildOptions(maxPerAddressPerDay: 3, maxPerDay: 100));

        var results = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => sut.SendAsync(
            Message("a@example.com"), TestContext.Current.CancellationToken)));

        Assert.Equal(3, inner.CallCount);
        Assert.Equal(17, results.Count(r => r.IsFailure));
    }

    [Fact]
    public async Task SendAsync_RefusedByTheGlobalCap_LeavesTheRecipientsOwnCapUnused()
    {
        var ct = TestContext.Current.CancellationToken;
        var inner = new RecordingGateway();
        await new ThrottledEmailGateway(inner, _quota, BuildOptions(maxPerAddressPerDay: 1, maxPerDay: 1)).SendAsync(Message("b@example.com"), ct);

        var refused = await new ThrottledEmailGateway(inner, _quota, BuildOptions(maxPerAddressPerDay: 1, maxPerDay: 1)).SendAsync(Message("a@example.com"), ct);
        var allowed = await new ThrottledEmailGateway(inner, _quota, BuildOptions(maxPerAddressPerDay: 1, maxPerDay: 2)).SendAsync(Message("a@example.com"), ct);

        Assert.True(refused.IsFailure);
        Assert.False(allowed.IsFailure);
    }

    /// <summary>The caller leaves while the provider holds the message.</summary>
    private sealed class CancelledGateway : IEmailGateway
    {
        public Task<Result> SendAsync(EmailMessage message, CancellationToken cancellationToken) =>
            throw new OperationCanceledException(cancellationToken);
    }

    [Fact]
    public async Task SendAsync_CancelledWhileTheProviderHadTheMessage_CountsTowardTheCap()
    {
        var ct = TestContext.Current.CancellationToken;
        var inner = new RecordingGateway();
        var message = Message("a@example.com");
        var options = BuildOptions(maxPerAddressPerDay: 1, maxPerDay: 100);

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => new ThrottledEmailGateway(new CancelledGateway(), _quota, options).SendAsync(message, ct));
        var next = await new ThrottledEmailGateway(inner, _quota, options).SendAsync(message, ct);

        Assert.True(next.IsFailure);
        Assert.Equal(0, inner.CallCount);
    }
}
