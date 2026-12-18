using Xunit;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1707 // Remove the underscores from member name

public sealed class ScenarioStoreTests : IDisposable
{
    private const string Entry = "POST /v1/bookings/{bookingItemId}/cancel";

    private readonly string _root = Path.Combine(Path.GetTempPath(), "scenario-store-" + Guid.NewGuid().ToString("N"), "scenarios");

    public void Dispose()
    {
        var parent = Path.GetDirectoryName(_root)!;
        if (Directory.Exists(parent))
        {
            Directory.Delete(parent, recursive: true);
        }
    }

    private static ScenarioRecord Cancelled(string test) =>
        new(test, 204, null, ["Booking Modified: Status=Cancelled"], ["Booking:V1BookingCancelledDomainEvent"], ["BookingCancelledIntegrationEvent"],
            ["ICustomerSmsSender.SendAsync"]);

    private string FileOf(string project) =>
        Path.Combine(_root, project, ScenarioStore.FileName(Entry));

    [Theory]
    [InlineData("POST /v1/businesses/my/bookings/{bookingItemId}/cancel", "POST.v1.businesses.my.bookings.bookingItemId.cancel.json")]
    [InlineData("consume Products.Application.StockHandler", "consume.Products.Application.StockHandler.json")]
    public void FileName_JoinsTheWordsOfTheEntryPoint(string entry, string expected)
    {
        Assert.Equal(expected, ScenarioStore.FileName(entry));
    }

    [Fact]
    public void Record_InUpdateMode_WritesTheFileOfTheEntryPointWithoutByteOrderMark()
    {
        var store = new ScenarioStore(_root, update: true);

        Assert.Null(store.Record("Shop.Tests", Entry, Cancelled("Shop.Tests.CancelTests.Cancel_Returns204")));

        var bytes = File.ReadAllBytes(FileOf("Shop.Tests"));
        Assert.NotEqual(0xEF, bytes[0]);
        var text = System.Text.Encoding.UTF8.GetString(bytes);
        Assert.EndsWith("}\n", text, StringComparison.Ordinal);
        Assert.Contains("\"entry\": \"POST /v1/bookings/{bookingItemId}/cancel\"", text, StringComparison.Ordinal);
        Assert.Contains("\"status\": 204", text, StringComparison.Ordinal);
        Assert.DoesNotContain("errorKey", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Record_InUpdateMode_ReplacesTheScenarioOfTheSameTestAndKeepsTheOthersSorted()
    {
        var store = new ScenarioStore(_root, update: true);
        store.Record("Shop.Tests", Entry, Cancelled("B_Second"));
        store.Record("Shop.Tests", Entry, Cancelled("A_First"));
        store.Record("Shop.Tests", Entry, Cancelled("B_Second") with { Status = 409, ErrorKey = "AlreadyCancelled" });

        var text = File.ReadAllText(FileOf("Shop.Tests"));

        Assert.True(text.IndexOf("A_First", StringComparison.Ordinal) < text.IndexOf("B_Second", StringComparison.Ordinal));
        Assert.Equal(1, text.Split("B_Second").Length - 1);
        Assert.Contains("\"errorKey\": \"AlreadyCancelled\"", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Record_Compared_RefusesAnAnswerOfAnotherHandlerThanTheCommittedOne()
    {
        new ScenarioStore(_root, update: true).Record("Shop.Tests", Entry, Cancelled("T"), "Shop.Cancel.HandleAsync");

        var problem = new ScenarioStore(_root, update: false).Record("Shop.Tests", Entry, Cancelled("T"), "Shop.Refuse.HandleAsync");

        Assert.NotNull(problem);
        Assert.Contains("Shop.Refuse.HandleAsync", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void Record_Compared_AcceptsTheCommittedScenario()
    {
        new ScenarioStore(_root, update: true).Record("Shop.Tests", Entry, Cancelled("T"));

        Assert.Null(new ScenarioStore(_root, update: false).Record("Shop.Tests", Entry, Cancelled("T")));
    }

    [Fact]
    public void Record_Compared_NamesTheCommandThatCommitsAScenarioNobodyCommitted()
    {
        var problem = new ScenarioStore(_root, update: false).Record("Shop.Tests", Entry, Cancelled("T"));

        Assert.NotNull(problem);
        Assert.Contains("make scenarios project=Shop.Tests", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void Record_Compared_ShowsBothSidesOfAScenarioThatChanged()
    {
        new ScenarioStore(_root, update: true).Record("Shop.Tests", Entry, Cancelled("T"));

        var problem = new ScenarioStore(_root, update: false)
            .Record("Shop.Tests", Entry, Cancelled("T") with { Rows = ["Booking Modified: Status=NoShow"] });

        Assert.NotNull(problem);
        Assert.Contains("Status=Cancelled", problem, StringComparison.Ordinal);
        Assert.Contains("Status=NoShow", problem, StringComparison.Ordinal);
    }

    [Fact]
    public void Record_WhenTwoEntryPointsShareAFileName_RefusesTheSecond()
    {
        var store = new ScenarioStore(_root, update: true);
        store.Record("Shop.Tests", "GET /v1/things/{id}", Cancelled("T"));

        var problem = store.Record("Shop.Tests", "GET /v1/things/id", Cancelled("T"));

        Assert.NotNull(problem);
        Assert.Contains("share a file name", problem, StringComparison.Ordinal);
    }
}
