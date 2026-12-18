using System.Collections.Concurrent;
using System.Net;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.IAM;
using IAM.Infrastructure.InterModuleRequestHandlers;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.RabbitMq;

namespace Host.Tests;

/// <summary>
///     The same application runs as separate processes that load different modules and share only the broker: each one
///     serves and handles what its own modules bring, and a request for another module is answered over the broker.
/// </summary>
[Collection("Host")]
public class SplitDeploymentTests
{
    [Fact]
    public async Task HostsWithDifferentModules_ServeOnlyTheirOwnRoutesAndAnswerEachOtherOverTheBroker()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var broker = new RabbitMqBuilder("rabbitmq:3.13-management-alpine").Build();
        await broker.StartAsync(cancellationToken);
        await using var identity = new HostTestFactory().WithModules("IAM").WithBroker(broker);
        await identity.InitializeAsync();
        await using var catalog = new HostTestFactory().WithModules("Products").WithBroker(broker);
        await catalog.InitializeAsync();
        using var identityClient = identity.CreateClient();
        using var catalogClient = catalog.CreateClient();

        using var ownLogin = await identityClient.PostAsync(new Uri("/otp/login", UriKind.Relative), null, cancellationToken);
        using var foreignStores = await identityClient.GetAsync(new Uri("/v1/stores/search", UriKind.Relative), cancellationToken);
        using var ownApplication = await catalogClient.PostAsync(new Uri("/v1/stores/applications", UriKind.Relative), null, cancellationToken);
        using var foreignLogin = await catalogClient.PostAsync(new Uri("/otp/login", UriKind.Relative), null, cancellationToken);

        Assert.NotEqual(HttpStatusCode.NotFound, ownLogin.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignStores.StatusCode);
        Assert.NotEqual(HttpStatusCode.NotFound, ownApplication.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignLogin.StatusCode);

        await using var scope = catalog.Services.CreateAsyncScope();
        Assert.Null(scope.ServiceProvider.GetService<GetSeedUserIdsRequestHandler>());
        var client = scope.ServiceProvider
            .GetRequiredService<IInterModuleRequestClient<GetSeedUserIdsRequest, GetSeedUserIdsResponse>>();

        var answer = await client.SendAsync(new GetSeedUserIdsRequest(1), cancellationToken);

        Assert.NotNull(answer.UserIds);
    }

    [Fact]
    public async Task RequestHandledByTheSameProcess_IsStillDeliveredOverTheBroker()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var broker = new RabbitMqBuilder("rabbitmq:3.13-management-alpine").Build();
        await broker.StartAsync(cancellationToken);
        await using var identity = new HostTestFactory().WithModules("IAM").WithBroker(broker);
        await identity.InitializeAsync();
        await using var scope = identity.Services.CreateAsyncScope();
        var deliveries = new DeliveryObserver();
        using var observing = scope.ServiceProvider.GetRequiredService<IBus>().ConnectConsumeObserver(deliveries);
        var client = scope.ServiceProvider
            .GetRequiredService<IInterModuleRequestClient<GetSeedUserIdsRequest, GetSeedUserIdsResponse>>();

        await client.SendAsync(new GetSeedUserIdsRequest(1), cancellationToken);

        var delivery = Assert.Single(deliveries.Consumed, c => c.Message == typeof(GetSeedUserIdsRequest));
        Assert.Equal("rabbitmq", delivery.ReceivedAt.Scheme);
    }

    /// <summary>Where the consumers of this process took their messages from.</summary>
    private sealed class DeliveryObserver : IConsumeObserver
    {
        public ConcurrentQueue<(Type Message, Uri ReceivedAt)> Consumed { get; } = new();

        public Task PreConsume<T>(ConsumeContext<T> context)
            where T : class
        {
            Consumed.Enqueue((typeof(T), context.ReceiveContext.InputAddress));
            return Task.CompletedTask;
        }

        public Task PostConsume<T>(ConsumeContext<T> context)
            where T : class
        {
            return Task.CompletedTask;
        }

        public Task ConsumeFault<T>(ConsumeContext<T> context, Exception exception)
            where T : class
        {
            return Task.CompletedTask;
        }
    }
}
