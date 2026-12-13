using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Common.Tests;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>Pins how <see cref="IntegrationTestFactory" /> starts and stops a host; the reasons are written there.</summary>
public class TestHostTests(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public void Start_WithTheSharedTestFactory_RunsNoJobServer()
    {
        var hostedServices = Factory.Services.GetServices<IHostedService>();

        Assert.DoesNotContain(hostedServices,
            s => s.GetType().FullName!.StartsWith("Hangfire.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task DisposeAsync_WithAServiceThatIsSlowToStop_DisposesItOnlyAfterItStopped()
    {
        using var service = new SlowToStopService();

        await using (var slowFactory = new SlowToStopFactory(service))
        {
            await slowFactory.InitializeAsync();
            _ = slowFactory.Services;
        }

        Assert.False(service.DisposedWhileStopping);
    }

    private sealed class SlowToStopFactory(SlowToStopService service) : IntegrationTestFactory
    {
        protected override string[] GetActiveModules()
        {
            return ["Outbox"];
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.ConfigureTestServices(services => services.AddHostedService(_ => service));
        }
    }

    /// <summary>
    ///     Behaves like a message bus: the first caller of <see cref="StopAsync" /> waits for the work in flight, a
    ///     second caller returns at once.
    /// </summary>
    private sealed class SlowToStopService : IHostedService, IDisposable
    {
        private volatile bool _stopping;
        private int _stopRequested;

        public bool DisposedWhileStopping { get; private set; }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            if (Interlocked.Exchange(ref _stopRequested, 1) == 1)
            {
                return;
            }

            _stopping = true;
            await Task.Delay(TimeSpan.FromSeconds(2), CancellationToken.None);
            _stopping = false;
        }

        public void Dispose()
        {
            DisposedWhileStopping |= _stopping;
        }
    }
}
