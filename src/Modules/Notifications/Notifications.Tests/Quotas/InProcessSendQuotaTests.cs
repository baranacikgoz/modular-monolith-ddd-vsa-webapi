using Common.Tests.Helpers;
using Notifications.Infrastructure.Quotas;
using Xunit;

namespace Notifications.Tests.Quotas;

public sealed class InProcessSendQuotaTests
{
    private static readonly TimeSpan _window = TimeSpan.FromMinutes(1);

    private readonly MovableClock _clock = new();
    private readonly InProcessSendQuota _quota;

    public InProcessSendQuotaTests()
    {
        _quota = new InProcessSendQuota(_clock);
    }

    private sealed class MovableClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = TestClock.Start;

        public override DateTimeOffset GetUtcNow() => Now;
    }

    [Fact]
    public async Task TryTake_WithFarMoreOtherKeysThanACacheHolds_StillKnowsItsLimit()
    {
        var ct = TestContext.Current.CancellationToken;
        Assert.NotNull(await _quota.TryTakeAsync("phone", 1, _window, ct));

        for (var i = 0; i < 200_000; i++)
        {
            await _quota.TryTakeAsync($"other-{i}", 1, _window, ct);
        }

        Assert.Null(await _quota.TryTakeAsync("phone", 1, _window, ct));
    }

    [Fact]
    public async Task TryTake_AfterTheWindow_IsFreeAgain_AndAPlaceOfTheOldWindowFreesNothing()
    {
        var ct = TestContext.Current.CancellationToken;
        var old = await _quota.TryTakeAsync("phone", 1, _window, ct);
        _clock.Now += _window;

        Assert.NotNull(await _quota.TryTakeAsync("phone", 1, _window, ct));
        await old!.GiveBackAsync();

        Assert.Null(await _quota.TryTakeAsync("phone", 1, _window, ct));
    }

    [Fact]
    public async Task Place_LeftWithoutBeingKept_IsFreeAgain_AndAKeptOneIsNot()
    {
        var ct = TestContext.Current.CancellationToken;
        await using (await _quota.TryTakeAsync("phone", 1, _window, ct))
        {
            Assert.Null(await _quota.TryTakeAsync("phone", 1, _window, ct));
        }

        await using (var place = await _quota.TryTakeAsync("phone", 1, _window, ct))
        {
            Assert.NotNull(place);
            place.Keep();
        }

        Assert.Null(await _quota.TryTakeAsync("phone", 1, _window, ct));
    }
}
