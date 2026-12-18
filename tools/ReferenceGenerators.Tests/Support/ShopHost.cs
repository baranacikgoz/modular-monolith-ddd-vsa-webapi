namespace ReferenceGenerators.Tests.Support;

/// <summary>
///     The host most of the reflection tests read: a core module, an optional one, shared contracts, and the code that
///     creates, handles, consumes and schedules them. It is compiled once and shared, since the compiler is the slow part.
/// </summary>
internal static class ShopHost
{
    private const string Contracts = """
        using Common.Domain;
        using Common.IntegrationEvents;
        using Common.InterModuleRequests.Contracts;

        namespace Common.IntegrationEvents
        {
            [BusinessTerm("Sipariş onaylandı")]
            public sealed record OrderConfirmedIntegrationEvent(Guid OrderId) : IntegrationEvent;

            [BusinessTerm("Depoya stok gönderilecek")]
            public sealed record StockPushDueIntegrationEvent(Guid ConnectionId) : IntegrationEvent, ICoalescableIntegrationEvent
            {
                string ICoalescableIntegrationEvent.CoalesceKey => ConnectionId.ToString();
            }

            public sealed record OrderArchivedIntegrationEvent(Guid OrderId) : IntegrationEvent;
        }

        namespace Common.InterModuleRequests.Shop
        {
            [BusinessTerm("Siparişin fiyatı sorulsun")]
            public sealed record GetPriceRequest(Guid OrderId) : IInterModuleRequest<GetPriceResponse>;

            public sealed record GetPriceResponse(decimal Price);

            [BusinessTerm("   ")]
            public sealed record BlankTermRequest : IInterModuleRequest<BlankTermResponse>;

            public sealed record BlankTermResponse;
        }
        """;

    private const string ShopDomain = """
        using Common.Domain;
        using Common.Domain.Events;

        namespace Shop.Domain.Orders.DomainEvents.v1
        {
            [BusinessTerm("Sipariş verildi")]
            public sealed record V1OrderPlacedDomainEvent(Guid OrderId) : DomainEvent;

            [BusinessTerm("Sipariş eski biçimde verildi")]
            public sealed record V1OrderLegacyDomainEvent(Guid OrderId) : DomainEvent;

            public sealed record V1OrderUnnamedDomainEvent(Guid OrderId) : DomainEvent;
        }

        namespace Shop.Domain.Orders.DomainEvents.v2
        {
            [BusinessTerm("Sipariş adresi değişti")]
            public sealed record V2OrderAddressChangedDomainEvent(Guid OrderId, string Address) : DomainEvent;
        }

        namespace Shop.Domain.Orders
        {
            public sealed class Order
            {
                public DomainEvent Place(Guid id) => new DomainEvents.v1.V1OrderPlacedDomainEvent(id);

                public DomainEvent Unnamed(Guid id) => new DomainEvents.v1.V1OrderUnnamedDomainEvent(id);

                public DomainEvent Move(Guid id, string address) => new DomainEvents.v2.V2OrderAddressChangedDomainEvent(id, address);
            }
        }
        """;

    private const string ShopApplication = """
        using System.Linq.Expressions;
        using Common.Application.BackgroundJobs;
        using Common.Application.EventBus;
        using Common.IntegrationEvents;
        using Common.InterModuleRequests.Contracts;
        using Common.InterModuleRequests.Shop;
        using Shop.Domain.Orders.DomainEvents.v1;

        namespace Shop.Application
        {
            public sealed class OrderPlacedHandler : IEventHandler<V1OrderPlacedDomainEvent>
            {
                public Task HandleAsync(V1OrderPlacedDomainEvent @event, CancellationToken cancellationToken) => Task.CompletedTask;
            }

            public sealed class OrderConfirmer
            {
                public object Confirm(Guid id) => new OrderConfirmedIntegrationEvent(id);

                public object Push(Guid id) => new StockPushDueIntegrationEvent(id);
            }

            public sealed class GetPriceHandler : IInterModuleRequestHandler<GetPriceRequest, GetPriceResponse>
            {
                public Task<GetPriceResponse> HandleAsync(GetPriceRequest request, CancellationToken cancellationToken) =>
                    Task.FromResult(new GetPriceResponse(1m));
            }

            public sealed class NightlySweep
            {
                public Task RunAsync() => Task.CompletedTask;

                public Task CleanAsync() => Task.CompletedTask;
            }

            public sealed class NightlyRegistrar(IRecurringBackgroundJobs jobs)
            {
                public void Start()
                {
                    jobs.AddOrUpdate<NightlySweep>("shop-nightly-sweep", x => x.RunAsync(), () => "0 3 * * *");
                    jobs.AddOrUpdate<NightlySweep>("shop-nightly-clean", x => x.CleanAsync(), () => "0 4 * * *");
                }
            }

            public sealed class PassThrough(IRecurringBackgroundJobs jobs)
            {
                public void Register<T>(string id, Expression<Func<T, Task>> call) => jobs.AddOrUpdate<T>(id, call, () => "* * * * *");
            }
        }
        """;

    private const string Shop = """
        using Common.Infrastructure.Modules;

        namespace Shop
        {
            public sealed class ShopModule : IModule
            {
                public string Name => "Shop";

                public int StartupPriority => 5;
            }
        }
        """;

    private const string Billing = """
        using Common.Infrastructure.Modules;
        using Common.IntegrationEvents;
        using Common.InterModuleRequests.Shop;
        using MassTransit;

        namespace Billing
        {
            public sealed class BillingModule : ICoreModule
            {
                public string Name => "Billing";

                public int StartupPriority => 1;
            }

            public sealed class ChargeOnOrderConfirmed : IConsumer<OrderConfirmedIntegrationEvent>
            {
                public Task Consume(OrderConfirmedIntegrationEvent message) => Task.CompletedTask;
            }

            public sealed class PriceAsker
            {
                public object Ask(Guid id) => new GetPriceRequest(id);
            }
        }
        """;

    private static readonly Lazy<StandInHost> _host = new(Build);

    /// <summary>The folder the compiled host is in.</summary>
    public static string Directory => _host.Value.Directory;

    private static StandInHost Build()
    {
        var host = StandInHost.Compile(
            ("Common.Contracts", Contracts),
            ("Shop.Domain", ShopDomain),
            ("Shop.Application", ShopApplication),
            ("Shop", Shop),
            ("Billing", Billing));
        AppDomain.CurrentDomain.ProcessExit += (_, _) => host.Dispose();
        return host;
    }
}
