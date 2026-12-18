using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     The scenario of a request names the method that answered it: a card names that method too, so the two are matched
///     without knowing where the host maps the route.
/// </summary>
public sealed class ScenarioHandlerTests : IDisposable
{
    private const string Entry = "GET /shops/{id}";

    private readonly string _root = Path.Combine(Path.GetTempPath(), "scenario-handler-" + Guid.NewGuid().ToString("N"), "scenarios");

    public void Dispose()
    {
        var parent = Path.GetDirectoryName(_root)!;
        if (Directory.Exists(parent))
        {
            Directory.Delete(parent, recursive: true);
        }
    }

    private static Ok Answer()
    {
        return TypedResults.Ok();
    }

    private static class Stored<TKind>
    {
        public static Ok<string> Reply<TBody>()
        {
            return TypedResults.Ok($"{typeof(TKind).Name}:{typeof(TBody).Name}");
        }
    }

    [Fact]
    public async Task Request_IsRecordedWithTheMethodThatAnsweredIt()
    {
        Assert.Equal($"{typeof(ScenarioHandlerTests).FullName}.{nameof(Answer)}", await HandlerRecordedForAsync(Answer));
    }

    [Fact]
    public async Task Request_AnsweredByAGenericMethod_IsRecordedWithoutTypeArguments()
    {
        Assert.Equal(
            $"{typeof(ScenarioHandlerTests).FullName}.Stored.Reply", await HandlerRecordedForAsync(Stored<int>.Reply<string>));
    }

    /// <summary>The handler the scenario file of one request names, on a host that serves <paramref name="handler" />.</summary>
    private async Task<string?> HandlerRecordedForAsync(Delegate handler)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var log = new ScenarioLog(null, new ScenarioStore(_root, update: true));
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton<IStartupFilter>(new ScenarioStartupFilter(log));
        await using var app = builder.Build();
        app.MapGroup("/shops").MapGet("{id}", handler);
        await app.StartAsync(cancellationToken);
        using var client = app.GetTestClient();

        using (log.Begin("Common.Tests", "T"))
        {
            using var response = await client.GetAsync(new Uri("/shops/1", UriKind.Relative), cancellationToken);
        }

        Assert.Empty(log.Drain());
        using var file = JsonDocument.Parse(await File.ReadAllTextAsync(
            Path.Combine(_root, "Common.Tests", ScenarioStore.FileName(Entry)), cancellationToken));
        Assert.Equal(Entry, file.RootElement.GetProperty("entry").GetString());
        return file.RootElement.GetProperty("handler").GetString();
    }
}
