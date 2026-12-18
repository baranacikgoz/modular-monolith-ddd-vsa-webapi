using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Xunit;

namespace Common.Tests.Scenarios;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     Authenticating a request is the work of the pipeline, not of the entry point the request reaches, so a call it makes
///     (a token exchange for an API key) is no part of the scenario.
/// </summary>
public sealed class ScenarioAuthenticationTests : IDisposable
{
    private const string Scheme = "Key";

    private readonly string _root = Path.Combine(Path.GetTempPath(), "scenario-authentication-" + Guid.NewGuid().ToString("N"), "scenarios");

    public void Dispose()
    {
        var parent = Path.GetDirectoryName(_root)!;
        if (Directory.Exists(parent))
        {
            Directory.Delete(parent, recursive: true);
        }
    }

    [Fact]
    public async Task CallMadeToAuthenticateARequest_IsNotACallOfItsEntryPoint()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var log = new ScenarioLog(null, new ScenarioStore(_root, update: true));
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(log);
        builder.Services.AddSingleton<IStartupFilter>(new ScenarioStartupFilter(log));
        builder.Services.AddAuthentication(Scheme).AddScheme<AuthenticationSchemeOptions, ExchangingHandler>(Scheme, null);
        builder.Services.AddAuthorization();
        ScenarioAuthentication.Wrap(builder.Services);
        await using var app = builder.Build();
        app.MapGet("/shops", () => log.NoteOutbound("IShops.ReadAsync")).RequireAuthorization();
        await app.StartAsync(cancellationToken);
        using var client = app.GetTestClient();

        using (log.Begin("Common.Tests", "T"))
        {
            using var response = await client.GetAsync(new Uri("/shops", UriKind.Relative), cancellationToken);
            response.EnsureSuccessStatusCode();
        }

        Assert.Empty(log.Drain());
        using var file = JsonDocument.Parse(await File.ReadAllTextAsync(
            Path.Combine(_root, "Common.Tests", ScenarioStore.FileName("GET /shops")), cancellationToken));
        Assert.Equal(
            ["IShops.ReadAsync"],
            file.RootElement.GetProperty("scenarios")[0].GetProperty("outboundCalls").EnumerateArray().Select(c => c.GetString()));
    }

    private sealed class ExchangingHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ScenarioLog log)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            await Task.Yield();
            log.NoteOutbound("ITokens.ExchangeAsync");
            var identity = new ClaimsIdentity(Scheme.Name);
            return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name));
        }
    }
}
