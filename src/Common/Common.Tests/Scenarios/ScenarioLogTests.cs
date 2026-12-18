using System.Text.Json;
using Common.Domain.ResultMonad;
using Xunit;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1707 // Remove the underscores from member name

public sealed class ScenarioLogTests : IDisposable
{
    private const string Entry = "POST /v1/bookings/{bookingItemId}/cancel";

    private readonly string _root = Path.Combine(Path.GetTempPath(), "scenario-log-" + Guid.NewGuid().ToString("N"), "scenarios");

    public void Dispose()
    {
        var parent = Path.GetDirectoryName(_root)!;
        if (Directory.Exists(parent))
        {
            Directory.Delete(parent, recursive: true);
        }
    }

    private ScenarioLog Log(bool update = true) => new(connectionString: null, new ScenarioStore(_root, update));

    [Fact]
    public void Act_OneRequest_IsWrittenAsTheScenarioOfItsEntryPoint()
    {
        var log = Log();

        using (log.Begin("Shop.Tests", "CancelTests.Cancel_Returns204"))
        {
            log.NoteRequest(Entry, 204, null);
            log.Current!.Rows.Add("Booking Modified: Status=Cancelled");
        }

        Assert.Empty(log.Drain());
        Assert.Contains("Status=Cancelled",
            File.ReadAllText(Path.Combine(_root, "Shop.Tests", ScenarioStore.FileName(Entry))), StringComparison.Ordinal);
    }

    [Fact]
    public void Act_ThatReachedNoEntryPoint_IsReported()
    {
        var log = Log();

        log.Begin("Shop.Tests", "T").Dispose();

        Assert.Contains("reached no entry point", Assert.Single(log.Drain()), StringComparison.Ordinal);
    }

    [Fact]
    public void Act_ThatMadeAFailedResult_RecordsItsKeyAsARefusal()
    {
        var log = Log();

        using (log.Begin("Shop.Tests", "T"))
        using (log.EnterEntry("sweep Shop"))
        {
            _ = Result.Failure(new Error { Key = "ShopClosed" });
            _ = Result<int>.Failure(new Error { Key = "ShopClosed" });
            _ = Result<int>.Failure(new Error { Key = "ShopGone" });
        }

        _ = Result.Failure(new Error { Key = "AfterTheAct" });

        Assert.Empty(log.Drain());
        using var file = JsonDocument.Parse(File.ReadAllText(Path.Combine(_root, "Shop.Tests", ScenarioStore.FileName("sweep Shop"))));
        var refusals = file.RootElement.GetProperty("scenarios")[0].GetProperty("refusals");
        Assert.Equal(["ShopClosed", "ShopGone"], refusals.EnumerateArray().Select(r => r.GetString()));
    }

    [Fact]
    public void Act_OneRefusedRequest_DoesNotRepeatItsErrorKeyAsARefusal()
    {
        var log = Log();

        using (log.Begin("Shop.Tests", "T"))
        using (log.EnterRequest())
        {
            _ = Result.Failure(new Error { Key = "ShopClosed" });
            log.NoteRequest(Entry, 409, "ShopClosed");
        }

        Assert.Empty(log.Drain());
        Assert.DoesNotContain(
            "refusals", File.ReadAllText(Path.Combine(_root, "Shop.Tests", ScenarioStore.FileName(Entry))), StringComparison.Ordinal);
    }

    [Fact]
    public void Act_WithTwoRequests_IsReportedAndWritesNothing()
    {
        var log = Log();

        using (log.Begin("Shop.Tests", "T"))
        {
            log.NoteRequest(Entry, 204, null);
            log.NoteRequest("GET /v1/bookings/{bookingId}", 200, null);
        }

        Assert.Contains("2 entry points", Assert.Single(log.Drain()), StringComparison.Ordinal);
        Assert.False(Directory.Exists(_root));
    }

    [Fact]
    public void Act_RequestAndDeliveryTogether_IsReported()
    {
        var log = Log();

        using (log.Begin("Shop.Tests", "T"))
        {
            log.NoteRequest(Entry, 204, null);
            log.NoteEntry("consume Shop.Handler");
        }

        Assert.Single(log.Drain());
    }

    [Fact]
    public void Act_OfTheSameTestOnTheSameEntryPointTwice_IsReported()
    {
        var log = Log();

        for (var i = 0; i < 2; i++)
        {
            using (log.Begin("Shop.Tests", "T"))
            {
                log.NoteRequest(Entry, 204, null);
            }
        }

        Assert.Contains("twice", Assert.Single(log.Drain()), StringComparison.Ordinal);
    }

    [Fact]
    public void Act_OpenedInsideAnotherAct_IsReportedAndTheOuterActStillRecords()
    {
        var log = Log();

        using (log.Begin("Shop.Tests", "Outer"))
        {
            log.Begin("Shop.Tests", "Inner").Dispose();

            log.NoteRequest(Entry, 204, null);
        }

        Assert.Contains("inside another act", Assert.Single(log.Drain()), StringComparison.Ordinal);
        Assert.True(File.Exists(Path.Combine(_root, "Shop.Tests", ScenarioStore.FileName(Entry))));
    }

    [Fact]
    public void Request_WhileNoActIsOpen_IsIgnored()
    {
        var log = Log();

        log.NoteRequest(Entry, 204, null);
        log.NoteEntry("consume Shop.Handler");

        Assert.Null(log.Current);
        Assert.Empty(log.Drain());
    }

    [Fact]
    public void Act_WithOutboundCalls_WritesThemSortedAndOncePerCall()
    {
        var log = Log();

        using (log.Begin("Shop.Tests", "T"))
        {
            log.NoteRequest(Entry, 204, null);
            log.NoteOutbound("IStaffPushSender.SendAsync");
            log.NoteOutbound("ICustomerSmsSender.SendAsync");
            log.NoteOutbound("ICustomerSmsSender.SendAsync");
        }

        Assert.Empty(log.Drain());
        var text = File.ReadAllText(Path.Combine(_root, "Shop.Tests", ScenarioStore.FileName(Entry)));
        var first = text.IndexOf("ICustomerSmsSender.SendAsync", StringComparison.Ordinal);
        var second = text.IndexOf("ICustomerSmsSender.SendAsync", first + 1, StringComparison.Ordinal);
        var push = text.IndexOf("IStaffPushSender.SendAsync", StringComparison.Ordinal);
        Assert.True(first >= 0 && second > first && push > second, text);
    }

    [Fact]
    public void Act_WithoutOutboundCalls_WritesAnEmptyList()
    {
        var log = Log();

        using (log.Begin("Shop.Tests", "T"))
        {
            log.NoteRequest(Entry, 204, null);
        }

        Assert.Contains("\"outboundCalls\": []",
            File.ReadAllText(Path.Combine(_root, "Shop.Tests", ScenarioStore.FileName(Entry))), StringComparison.Ordinal);
    }

    [Fact]
    public void Outbound_WhileNoActIsOpen_IsIgnored()
    {
        var log = Log();

        log.NoteOutbound("ICustomerSmsSender.SendAsync");

        Assert.Empty(log.Drain());
        Assert.False(Directory.Exists(_root));
    }

    [Fact]
    public void Act_WhoseCommittedScenarioHasNoOutboundCalls_IsReportedAsDifferent()
    {
        var update = Log();
        using (update.Begin("Shop.Tests", "T"))
        {
            update.NoteRequest(Entry, 204, null);
        }

        var compare = Log(update: false);
        using (compare.Begin("Shop.Tests", "T"))
        {
            compare.NoteRequest(Entry, 204, null);
            compare.NoteOutbound("ICustomerSmsSender.SendAsync");
        }

        var problem = Assert.Single(compare.Drain());
        Assert.Contains("differs", problem, StringComparison.Ordinal);
        Assert.Contains("ICustomerSmsSender.SendAsync", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void Act_WhoseScenarioIsNotCommitted_IsReportedWithTheCommandThatCommitsIt()
    {
        var log = Log(update: false);

        using (log.Begin("Shop.Tests", "T"))
        {
            log.NoteRequest(Entry, 204, null);
        }

        Assert.Contains("make scenarios", Assert.Single(log.Drain()), StringComparison.Ordinal);
    }
}
