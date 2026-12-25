using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net.Http.Headers;
using Host.Infrastructure;

namespace Host.Tests;

/// <summary>What a trace calls a database command.</summary>
[Collection("Host")]
public class DatabaseSpanTests(HostTestFactory factory)
{
    private const string TraceId = "4bf92f3577b34da6a3ce929d0e0e4736";

    [Fact]
    public async Task TaggedQuery_IsNamedAfterItsStatementAndNotAfterTheCommentOfItsTag()
    {
        var spans = new ConcurrentQueue<Activity>();
        using var listener = new ActivityListener
        {
            ShouldListenTo = source => source.Name == "OpenTelemetry.Instrumentation.EntityFrameworkCore",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
            ActivityStopped = spans.Enqueue
        };
        ActivitySource.AddActivityListener(listener);

        await ReadUnknownStoreAsync();

        // Every other host of this process instruments the command as well, and only the innermost span is named.
        var named = spans.Where(span => span.TraceId.ToHexString() == TraceId && span.GetTagItem("db.command_type") is not null).ToList();
        Assert.NotEmpty(named);
        Assert.All(named, span =>
        {
            Assert.Equal("SELECT", span.GetTagItem("db.command_type"));
            Assert.StartsWith("SELECT ", span.DisplayName, StringComparison.Ordinal);
        });
    }

    [Theory]
    [InlineData("SELECT 1", "SELECT")]
    [InlineData("-- File: Store.cs:12\n\nSELECT 1", "SELECT")]
    [InlineData("-- the first tag\n-- the second tag\n\nUPDATE \"Stores\" SET \"Name\" = @p0", "UPDATE")]
    [InlineData("INSERT INTO \"Stores\" (\"Id\")\nVALUES (@p0);", "INSERT")]
    [InlineData("COMMIT;", "COMMIT")]
    public void Command_IsNamedAfterTheFirstWordOfItsStatement(string sql, string verb)
    {
        using var span = new Activity("shop_db");

        DatabaseSpans.NameAfterStatement(span, sql);

        Assert.Equal($"{verb} shop_db", span.DisplayName);
        Assert.Equal(verb, span.GetTagItem("db.command_type"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("-- only a comment")]
    public void CommandWithoutAStatement_KeepsTheNameOfItsSpan(string sql)
    {
        using var span = new Activity("shop_db");

        DatabaseSpans.NameAfterStatement(span, sql);

        Assert.Equal("shop_db", span.DisplayName);
        Assert.Null(span.GetTagItem("db.command_type"));
    }

    private async Task ReadUnknownStoreAsync()
    {
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri($"/v1/stores/{Guid.NewGuid()}", UriKind.Relative));
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", "test");
        request.Headers.Add("traceparent", $"00-{TraceId}-00f067aa0ba902b7-01");

        using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);
    }
}
