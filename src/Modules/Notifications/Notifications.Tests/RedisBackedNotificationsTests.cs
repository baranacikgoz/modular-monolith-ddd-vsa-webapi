#pragma warning disable CA1515, CA1707

using System.Net.WebSockets;
using System.Text;
using Common.Application.Caching;
using Common.Application.Options;
using Common.Tests;
using Common.Tests.Helpers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Notifications.Application.Otp;
using Notifications.Infrastructure.Otp;
using NSubstitute;
using StackExchange.Redis;
using Xunit;
using CachingSetup = Common.Infrastructure.Caching.Setup;
using SignalRSetup = Notifications.Infrastructure.Hubs.Setup;

namespace Notifications.Tests;

/// <summary>The Redis OTP scripts and the SignalR backplane against a real server.</summary>
public sealed class RedisBackedNotificationsTests(RedisContainerFixture redis) : IClassFixture<RedisContainerFixture>
{
    // The SignalR JSON protocol ends every message with the record separator.
    private const char RecordSeparator = '\u001e';

    private async Task<WebApplication> StartInstanceAsync()
    {
        var settings = redis.CachingConfiguration();
        settings["SignalROptions:UseRedisBackplane"] = "true";
        settings["SignalROptions:RedisConnectionString"] = "unused: the shared multiplexer is reused";

        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Configuration.AddInMemoryCollection(settings);
        CachingSetup.AddCommonCaching(builder.Services, builder.Configuration);
        SignalRSetup.AddNotificationsSignalR(builder.Services, builder.Configuration);

        var app = builder.Build();
        app.MapHub<BackplaneProbeHub>("/probe");
        await app.StartAsync(TestContext.Current.CancellationToken);
        return app;
    }

    private static RedisOtpService OtpService(WebApplication app)
    {
        return new RedisOtpService(
            app.Services.GetRequiredService<IConnectionMultiplexer>(),
            Substitute.For<IOptions<OtpOptions>>());
    }

    [Fact]
    public async Task RedisOtpService_CorrectCode_SucceedsExactlyOnce()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var app = await StartInstanceAsync();
        var otp = OtpService(app);
        var phone = TestIds.Token();
        await otp.StoreAsync(phone, "123456", "login", TimeSpan.FromMinutes(1), contextId: null, ct);

        var wrong = await otp.VerifyThenRemoveAsync(phone, "000000", "login", contextId: null, ct);
        var right = await otp.VerifyThenRemoveAsync(phone, "123456", "login", contextId: null, ct);
        var again = await otp.VerifyThenRemoveAsync(phone, "123456", "login", contextId: null, ct);

        Assert.Equal(OtpVerificationOutcome.InvalidOtp, wrong);
        Assert.Equal(OtpVerificationOutcome.Success, right);
        Assert.Equal(OtpVerificationOutcome.InvalidOtp, again);
    }

    [Fact]
    public async Task RedisOtpService_ThirdWrongCode_RemovesTheCode()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var app = await StartInstanceAsync();
        var otp = OtpService(app);
        var phone = TestIds.Token();
        await otp.StoreAsync(phone, "123456", "login", TimeSpan.FromMinutes(1), contextId: null, ct);

        await otp.VerifyThenRemoveAsync(phone, "000000", "login", contextId: null, ct);
        await otp.VerifyThenRemoveAsync(phone, "000000", "login", contextId: null, ct);
        var third = await otp.VerifyThenRemoveAsync(phone, "000000", "login", contextId: null, ct);
        var afterwards = await otp.VerifyThenRemoveAsync(phone, "123456", "login", contextId: null, ct);

        Assert.Equal(OtpVerificationOutcome.TooManyAttempts, third);
        Assert.Equal(OtpVerificationOutcome.InvalidOtp, afterwards);
    }

    [Fact]
    public async Task RedisOtpService_StoredCode_IsKeptUnderAKeyThatStartsWithTheApplicationsName()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var app = await StartInstanceAsync();
        var phone = TestIds.Token();

        await OtpService(app).StoreAsync(phone, "123456", "login", TimeSpan.FromMinutes(1), contextId: null, ct);

        var key = CacheKeys.For.Otp(phone, "login");
        Assert.Equal(["redis-tests:" + key], await redis.KeysAsync("*" + key));
    }

    [Fact]
    public async Task SignalRBackplane_MessageSentOnOneInstance_ReachesAClientOfAnother()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(30));
        await using var sender = await StartInstanceAsync();
        await using var receiver = await StartInstanceAsync();

        var address = new UriBuilder(receiver.Urls.First()) { Scheme = "ws", Path = "/probe" }.Uri;
        using var client = new ClientWebSocket();
        await client.ConnectAsync(address, timeout.Token);
        await client.SendAsync(
            Encoding.UTF8.GetBytes($$"""{"protocol":"json","version":1}{{RecordSeparator}}"""),
            WebSocketMessageType.Text,
            endOfMessage: true,
            timeout.Token);
        // Sent from OnConnectedAsync, which runs after the connection has joined the backplane.
        await ReceiveUntilAsync(client, "connected", timeout.Token);

        await sender.Services.GetRequiredService<IHubContext<BackplaneProbeHub>>()
            .Clients.All.SendAsync("from-the-other-instance", timeout.Token);

        await ReceiveUntilAsync(client, "from-the-other-instance", timeout.Token);
    }

    private static async Task ReceiveUntilAsync(ClientWebSocket client, string target, CancellationToken ct)
    {
        var received = new StringBuilder();
        var buffer = new byte[4096];
        while (!received.ToString().Contains($"\"target\":\"{target}\"", StringComparison.Ordinal))
        {
            var result = await client.ReceiveAsync(buffer.AsMemory(), ct);
            Assert.NotEqual(WebSocketMessageType.Close, result.MessageType);
            received.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));
        }
    }
}

public sealed class BackplaneProbeHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync("connected", Context.ConnectionAborted);
        await base.OnConnectedAsync();
    }
}
