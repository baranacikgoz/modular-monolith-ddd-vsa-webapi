using System.Collections.Concurrent;
using Common.InterModuleRequests.Contracts;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace Inventory.Tests.Support;

/// <summary>Sees every request between modules that reaches its handler over the bus, until it is disposed.</summary>
internal sealed class ModuleRequestWatch : IConsumeObserver, IDisposable
{
    private readonly ConcurrentQueue<Type> _seen = new();
    private ConnectHandle? _connection;

    public IReadOnlyCollection<Type> Seen => _seen;

    public static ModuleRequestWatch On(IServiceProvider services)
    {
        var watch = new ModuleRequestWatch();
        watch._connection = services.GetRequiredService<IBus>().ConnectConsumeObserver(watch);
        return watch;
    }

    public void Dispose() => _connection?.Dispose();

    public Task PreConsume<T>(ConsumeContext<T> context) where T : class
    {
        if (typeof(T).GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IInterModuleRequest<>)))
        {
            _seen.Enqueue(typeof(T));
        }

        return Task.CompletedTask;
    }

    public Task PostConsume<T>(ConsumeContext<T> context) where T : class => Task.CompletedTask;

    public Task ConsumeFault<T>(ConsumeContext<T> context, Exception exception) where T : class => Task.CompletedTask;
}
