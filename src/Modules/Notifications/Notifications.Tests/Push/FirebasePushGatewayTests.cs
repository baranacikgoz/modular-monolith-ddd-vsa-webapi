using System.Net;
using System.Text;
using Common.Application.Options;
using Common.Domain.StronglyTypedIds;
using Common.InterModuleRequests.Notifications;
using Common.Tests.Helpers;
using Common.Tests.Scenarios;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Notifications.Application.Persistence;
using Notifications.Application.Push;
using Notifications.Infrastructure.InterModuleRequestHandlers;
using Notifications.Infrastructure.Persistence;
using Notifications.Infrastructure.Push;
using Notifications.Infrastructure.Push.Firebase;
using Notifications.Tests.Support;
using Xunit;

namespace Notifications.Tests.Push;

/// <summary>The gateway with a stand-in for the FCM server, and the tokens it is told are dead.</summary>
[Collection("IntegrationTestCollection")]
public sealed class FirebasePushGatewayTests(NotificationsTestFactory factory) : NotificationsTest(factory)
{
    private const string Unregistered =
        """{"error":{"code":404,"message":"gone","status":"NOT_FOUND","details":[{"@type":"type.googleapis.com/google.firebase.fcm.v1.FcmError","errorCode":"UNREGISTERED"}]}}""";

    private const string InvalidArgument =
        """{"error":{"code":400,"message":"bad","status":"INVALID_ARGUMENT","details":[{"@type":"type.googleapis.com/google.firebase.fcm.v1.FcmError","errorCode":"INVALID_ARGUMENT"}]}}""";

    /// <summary>Refuses the tokens it was given an answer for and takes every other one.</summary>
    private sealed class FakeFcm(Dictionary<string, (HttpStatusCode Status, string Body)> refused) : HttpClientFactory
    {
        protected override HttpMessageHandler CreateHandler(CreateHttpClientArgs args) => new Handler(refused);

        private sealed class Handler(Dictionary<string, (HttpStatusCode Status, string Body)> refused) : HttpMessageHandler
        {
            protected override async Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var sent = await request.Content!.ReadAsStringAsync(cancellationToken);
                var (status, body) = refused.FirstOrDefault(r => sent.Contains(r.Key, StringComparison.Ordinal)) is { Key: not null } hit
                    ? hit.Value
                    : (HttpStatusCode.OK, """{"name":"projects/test/messages/1"}""");
                return new HttpResponseMessage(status)
                {
                    RequestMessage = request,
                    Content = new StringContent(body, Encoding.UTF8, "application/json"),
                };
            }
        }
    }

    private FirebasePushGateway Gateway(
        Dictionary<string, (HttpStatusCode, string)> refused, IDeadPushTokens? deadTokens = null) => new(
        new AppOptions
        {
            Credential = GoogleCredential.FromAccessToken("test"),
            ProjectId = "test",
            HttpClientFactory = new FakeFcm(refused),
        },
        Root.GetRequiredService<IOptions<PushOptions>>(),
        deadTokens ?? ActivatorUtilities.CreateInstance<DeviceDeadPushTokens>(Root),
        NullLogger<FirebasePushGateway>.Instance);

    /// <summary>A database nobody listens on: the provider wraps the refused connection in an exception that is no DbException.</summary>
    private static DeviceDeadPushTokens WithoutADatabase(IServiceProvider root)
    {
        var services = new ServiceCollection();
        services.AddScoped<INotificationsDbContext>(_ => ActivatorUtilities.CreateInstance<NotificationsDbContext>(
            root.CreateScope().ServiceProvider,
            new DbContextOptionsBuilder<NotificationsDbContext>().UseNpgsql("Host=127.0.0.1;Port=1;Timeout=1").Options));
        return new DeviceDeadPushTokens(
            services.BuildServiceProvider().GetRequiredService<IServiceScopeFactory>(),
            new TestClock(),
            NullLogger<DeviceDeadPushTokens>.Instance);
    }

    private async Task<string> RegisterAsync()
    {
        var token = $"fcm-{TestIds.Token()}";
        await ScenarioActs.RequestHandlerAsync<BindDeviceSessionRequestHandler, BindDeviceSessionRequest, BindDeviceSessionResponse>(
            Root, new BindDeviceSessionRequest(new ApplicationUserId(TestIds.Next()), TestIds.Token(), TestIds.Next(), "app", "Pixel", token));
        return token;
    }

    private async Task<bool> IsHeldAsync(string token)
    {
        await using var scope = Root.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<INotificationsDbContext>()
            .DeviceRegistrations.AsNoTracking().AnyAsync(r => r.PushToken == token && r.IsActive);
    }

    [Fact]
    public async Task Send_TokenOfARemovedApp_IsTakenOffItsDeviceAndTheOthersStay()
    {
        var (dead, alive) = (await RegisterAsync(), await RegisterAsync());
        using var gateway = Gateway(new() { [dead] = (HttpStatusCode.NotFound, Unregistered) });

        var result = await gateway.SendAsync(new PushMessage([dead, alive], "title", "body"), TestContext.Current.CancellationToken);

        Assert.False(result.IsFailure);
        Assert.False(await IsHeldAsync(dead));
        Assert.True(await IsHeldAsync(alive));
    }

    [Fact]
    public async Task Send_WhileTheDatabaseIsGone_StillReportsTheMessagesItSent()
    {
        using var gateway = Gateway(new() { ["gone"] = (HttpStatusCode.NotFound, Unregistered) }, WithoutADatabase(Root));

        var result = await gateway.SendAsync(new PushMessage(["gone", "alive"], "title", "body"), TestContext.Current.CancellationToken);

        Assert.False(result.IsFailure);
    }

    [Fact]
    public async Task Send_MessageRefusedForAnotherReason_KeepsTheToken()
    {
        var token = await RegisterAsync();
        using var gateway = Gateway(new() { [token] = (HttpStatusCode.BadRequest, InvalidArgument) });

        var result = await gateway.SendAsync(new PushMessage([token], "title", "body"), TestContext.Current.CancellationToken);

        Assert.True(result.IsFailure);
        Assert.True(await IsHeldAsync(token));
    }
}
