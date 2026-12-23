using Common.Application.Options;
using Common.Domain.ResultMonad;
using Common.Tests.Helpers;
using Microsoft.Extensions.Options;
using Notifications.Application.Sms;
using Notifications.Infrastructure.Quotas;
using Notifications.Infrastructure.Sms;
using Xunit;

namespace Notifications.Tests.Sms;

public sealed class ThrottledSmsGatewayTests
{
    private readonly InProcessSendQuota _quota = new(new TestClock());

    private static IOptions<SmsOptions> BuildOptions(int maxPerPhoneNumberPerDay, int maxPerDay) =>
        Options.Create(new SmsOptions
        {
            Provider = SmsProvider.NetGsm,
            AttemptTimeoutSeconds = 0,
            TotalRequestTimeoutSeconds = 0,
            MaxPerPhoneNumberPerDay = maxPerPhoneNumberPerDay,
            MaxPerDay = maxPerDay,
            ThrottleCounterTtlHours = 25,
            Templates = new SmsTemplatesOptions { Otp = { ["en"] = "code {0}" }, CriticalAlert = { ["en"] = "alert {0}" } },
        });

    private sealed class RecordingGateway : ISmsGateway
    {
        public int CallCount { get; private set; }
        public Result NextResult { get; set; } = Result.Success;

        public Task<Result> SendAsync(SmsMessage message, CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(NextResult);
        }
    }

    [Fact]
    public async Task SendAsync_UnderCap_DelegatesToInnerGateway()
    {
        var inner = new RecordingGateway();
        var sut = new ThrottledSmsGateway(inner, _quota, BuildOptions(maxPerPhoneNumberPerDay: 10, maxPerDay: 100));

        var result = await sut.SendAsync(new SmsMessage("905380718209", "text", SmsCategory.Transactional), CancellationToken.None);

        Assert.False(result.IsFailure);
        Assert.Equal(1, inner.CallCount);
    }

    [Fact]
    public async Task SendAsync_OverPerPhoneCap_ReturnsThrottledWithoutCallingInnerGateway()
    {
        var inner = new RecordingGateway();
        var sut = new ThrottledSmsGateway(inner, _quota, BuildOptions(maxPerPhoneNumberPerDay: 1, maxPerDay: 100));
        var message = new SmsMessage("905380718209", "text", SmsCategory.Transactional);

        await sut.SendAsync(message, CancellationToken.None);
        var result = await sut.SendAsync(message, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(SmsErrors.Throttled.Key, result.Error!.Key);
        Assert.Equal(1, inner.CallCount);
    }

    [Fact]
    public async Task SendAsync_OverGlobalCap_ReturnsThrottledWithoutCallingInnerGateway()
    {
        var inner = new RecordingGateway();
        var sut = new ThrottledSmsGateway(inner, _quota, BuildOptions(maxPerPhoneNumberPerDay: 100, maxPerDay: 1));

        await sut.SendAsync(new SmsMessage("905380718209", "text", SmsCategory.Transactional), CancellationToken.None);
        var result = await sut.SendAsync(new SmsMessage("905380718210", "text", SmsCategory.Transactional), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(SmsErrors.Throttled.Key, result.Error!.Key);
        Assert.Equal(1, inner.CallCount);
    }

    [Fact]
    public async Task SendAsync_InnerGatewayFails_DoesNotCountTowardCap()
    {
        var inner = new RecordingGateway { NextResult = SmsErrors.ProviderUnavailable };
        var sut = new ThrottledSmsGateway(inner, _quota, BuildOptions(maxPerPhoneNumberPerDay: 1, maxPerDay: 100));
        var message = new SmsMessage("905380718209", "text", SmsCategory.Transactional);

        await sut.SendAsync(message, CancellationToken.None);
        inner.NextResult = Result.Success;
        var result = await sut.SendAsync(message, CancellationToken.None);

        Assert.False(result.IsFailure);
        Assert.Equal(2, inner.CallCount);
    }

    [Fact]
    public async Task SendAsync_PerPhoneCapHitForOnePhone_DoesNotThrottleAnotherPhone()
    {
        var inner = new RecordingGateway();
        var sut = new ThrottledSmsGateway(inner, _quota, BuildOptions(maxPerPhoneNumberPerDay: 1, maxPerDay: 100));

        var firstPhoneFirstSend = await sut.SendAsync(new SmsMessage("905380718209", "text", SmsCategory.Transactional), CancellationToken.None);
        var firstPhoneSecondSend = await sut.SendAsync(new SmsMessage("905380718209", "text", SmsCategory.Transactional), CancellationToken.None);
        var secondPhoneFirstSend = await sut.SendAsync(new SmsMessage("905380718210", "text", SmsCategory.Transactional), CancellationToken.None);

        Assert.False(firstPhoneFirstSend.IsFailure);
        Assert.True(firstPhoneSecondSend.IsFailure);
        Assert.False(secondPhoneFirstSend.IsFailure);
        Assert.Equal(2, inner.CallCount);
    }

    /// <summary>Answers only once every send that got through has reached it, so the sends really overlap.</summary>
    private sealed class SlowGateway : ISmsGateway
    {
        private int _callCount;

        public int CallCount => _callCount;

        public async Task<Result> SendAsync(SmsMessage message, CancellationToken cancellationToken)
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
        var sut = new ThrottledSmsGateway(inner, _quota, BuildOptions(maxPerPhoneNumberPerDay: 3, maxPerDay: 100));

        var results = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => sut.SendAsync(
            new SmsMessage("905380718209", "text", SmsCategory.Transactional), TestContext.Current.CancellationToken)));

        Assert.Equal(3, inner.CallCount);
        Assert.Equal(17, results.Count(r => r.IsFailure));
    }

    [Fact]
    public async Task SendAsync_RefusedByTheGlobalCap_LeavesTheRecipientsOwnCapUnused()
    {
        var ct = TestContext.Current.CancellationToken;
        var inner = new RecordingGateway();
        await new ThrottledSmsGateway(inner, _quota, BuildOptions(maxPerPhoneNumberPerDay: 1, maxPerDay: 1)).SendAsync(new SmsMessage("905380718210", "text", SmsCategory.Transactional), ct);

        var refused = await new ThrottledSmsGateway(inner, _quota, BuildOptions(maxPerPhoneNumberPerDay: 1, maxPerDay: 1)).SendAsync(new SmsMessage("905380718209", "text", SmsCategory.Transactional), ct);
        var allowed = await new ThrottledSmsGateway(inner, _quota, BuildOptions(maxPerPhoneNumberPerDay: 1, maxPerDay: 2)).SendAsync(new SmsMessage("905380718209", "text", SmsCategory.Transactional), ct);

        Assert.True(refused.IsFailure);
        Assert.False(allowed.IsFailure);
    }

    /// <summary>The caller leaves while the provider holds the message.</summary>
    private sealed class CancelledGateway : ISmsGateway
    {
        public Task<Result> SendAsync(SmsMessage message, CancellationToken cancellationToken) =>
            throw new OperationCanceledException(cancellationToken);
    }

    [Fact]
    public async Task SendAsync_CancelledWhileTheProviderHadTheMessage_CountsTowardTheCap()
    {
        var ct = TestContext.Current.CancellationToken;
        var inner = new RecordingGateway();
        var message = new SmsMessage("905380718209", "text", SmsCategory.Transactional);
        var options = BuildOptions(maxPerPhoneNumberPerDay: 1, maxPerDay: 100);

        await Assert.ThrowsAsync<OperationCanceledException>(
            () => new ThrottledSmsGateway(new CancelledGateway(), _quota, options).SendAsync(message, ct));
        var next = await new ThrottledSmsGateway(inner, _quota, options).SendAsync(message, ct);

        Assert.True(next.IsFailure);
        Assert.Equal(0, inner.CallCount);
    }
}
