using System.Net;
using Common.Application.Options;
using Common.Infrastructure.RateLimiting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using Xunit;

namespace Common.Tests.RateLimiting;

public class RateLimitPartitionsTests
{
    private static readonly FixedWindow Window = new() { Limit = 5, PeriodInMs = 60_000, QueueLimit = 0, FailOpen = true };

    [Fact]
    public void FixedWindowByRouteValue_RouteValuePresent_PartitionsByIt()
    {
        var httpContext = CreateHttpContext();
        httpContext.Request.RouteValues["accountId"] = "acct-42";

        var partition = RateLimitPartitions.FixedWindowByRouteValue(httpContext, "Webhook", "accountId", Window);

        Assert.Equal("accountId:acct-42", partition.PartitionKey);
    }

    [Fact]
    public void FixedWindowByRouteValue_RouteValueMissing_FallsBackToClientIp()
    {
        var httpContext = CreateHttpContext();
        httpContext.Connection.RemoteIpAddress = IPAddress.Parse("203.0.113.9");

        var partition = RateLimitPartitions.FixedWindowByRouteValue(httpContext, "Webhook", "accountId", Window);

        Assert.Equal("ip:203.0.113.9", partition.PartitionKey);
    }

    [Fact]
    public void FixedWindowByRouteValue_NoRouteValueAndNoIp_UsesUnknownBucket()
    {
        var httpContext = CreateHttpContext();

        var partition = RateLimitPartitions.FixedWindowByRouteValue(httpContext, "Webhook", "accountId", Window);

        Assert.Equal("ip:unknown", partition.PartitionKey);
    }

    [Fact]
    public void FixedWindowByRouteValue_WithoutRedis_BuildsInProcessLimiterHonoringTheLimit()
    {
        var httpContext = CreateHttpContext();
        httpContext.Request.RouteValues["accountId"] = "acct-1";

        var partition = RateLimitPartitions.FixedWindowByRouteValue(httpContext, "Webhook", "accountId",
            new FixedWindow { Limit = 1, PeriodInMs = 60_000, QueueLimit = 0, FailOpen = true });
        using var limiter = partition.Factory(partition.PartitionKey);

        using var first = limiter.AttemptAcquire();
        using var second = limiter.AttemptAcquire();
        Assert.True(first.IsAcquired);
        Assert.False(second.IsAcquired);
    }

    [Theory]
    [InlineData("Sms")]
    [InlineData("Register")]
    [InlineData("WarehouseWebhook")]
    [InlineData("StoreApplication")]
    public async Task FixedWindow_CommittedSmsRegistrationWebhookAndStoreApplicationPolicies_FailOpenWithoutRedis(string policy)
    {
        Assert.True(await AdmitsWithoutRedisAsync(policy));
    }

    [Theory]
    [InlineData("Email")]
    [InlineData("OtpVerify")]
    public async Task FixedWindow_CommittedEmailAndOtpVerificationPolicies_FailClosedWithoutRedis(string policy)
    {
        Assert.False(await AdmitsWithoutRedisAsync(policy));
    }

    /// <summary>One request under the committed settings of a policy, with a Redis that no one serves.</summary>
    private static async Task<bool> AdmitsWithoutRedisAsync(string policy)
    {
        var committed = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(TestPaths.RepositoryRoot, "src", "Host", "Host", "Configurations", "rateLimiting.json"))
            .Build()
            .GetSection($"{nameof(CustomRateLimitingOptions)}:{policy}")
            .Get<FixedWindow>()!;
        await using var redis = await ConnectionMultiplexer.ConnectAsync(
            "127.0.0.1:1,abortConnect=false,connectTimeout=100,syncTimeout=200,asyncTimeout=200");
        var httpContext = new DefaultHttpContext
        {
            RequestServices = new ServiceCollection()
                .AddLogging()
                .AddSingleton<IConnectionMultiplexer>(redis)
                .BuildServiceProvider()
        };
        var partition = RateLimitPartitions.FixedWindow(httpContext, policy, "203.0.113.9", committed);
        await using var limiter = partition.Factory(partition.PartitionKey);

        using var lease = await limiter.AcquireAsync(1, TestContext.Current.CancellationToken);

        return lease.IsAcquired;
    }

    /// <summary>No IConnectionMultiplexer registered: the in-process limiter path (Redis off, as in dev/test).</summary>
    private static DefaultHttpContext CreateHttpContext()
    {
        return new DefaultHttpContext { RequestServices = new ServiceCollection().BuildServiceProvider() };
    }
}
