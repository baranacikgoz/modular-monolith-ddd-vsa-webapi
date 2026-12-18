using ReferenceGenerators.Catalog;
using ReferenceGenerators.Reflection;
using ReferenceGenerators.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace ReferenceGenerators.Tests;

/// <summary>
///     The catalog is read from compiled assemblies: modules, who creates and who handles each event and request, and the
///     recurring jobs a registration names.
/// </summary>
public class ModuleCatalogGeneratorTests
{
    private static readonly Lazy<ModuleCatalog> _catalog = new(() =>
        Assert.IsType<ModuleCatalog>(
            new ModuleCatalogGenerator(new Lazy<HostModel>(() => HostModel.FromDirectory(ShopHost.Directory))).Generate().Document));

    private static ModuleCatalog Catalog => _catalog.Value;

    [Fact]
    public void Modules_AreListedByStartupPriority_WithKindAndTheAssembliesTheyOwn()
    {
        Assert.Equal(["Billing", "Shop"], Catalog.Modules.Select(m => m.Name));

        var billing = Catalog.Modules[0];
        Assert.Equal("core", billing.Kind);
        Assert.Equal(["Billing"], billing.Assemblies);

        var shop = Catalog.Modules[1];
        Assert.Equal("optional", shop.Kind);
        Assert.Equal(5, shop.StartupPriority);
        Assert.Equal(["Shop", "Shop.Application", "Shop.Domain"], shop.Assemblies);
    }

    [Fact]
    public void ADomainEvent_ShowsItsAggregate_Version_Term_AndTheTypesThatRaiseIt()
    {
        var placed = Assert.Single(Catalog.DomainEvents, e => e.Name == "V1OrderPlacedDomainEvent");

        Assert.Equal("Shop", placed.Module);
        Assert.Equal("Orders", placed.Aggregate);
        Assert.Equal(1, placed.Version);
        Assert.Equal("Sipariş verildi", placed.BusinessTerm);
        Assert.Equal([new Participant("Shop.Domain.Orders.Order", "Shop")], placed.RaisedBy);
    }

    [Fact]
    public void ADomainEventOfALaterVersion_ShowsThatVersion()
    {
        Assert.Equal(2, Assert.Single(Catalog.DomainEvents, e => e.Name == "V2OrderAddressChangedDomainEvent").Version);
    }

    [Fact]
    public void ADomainEvent_ShowsTheHandlerThatRunsInTheSave()
    {
        var placed = Assert.Single(Catalog.DomainEvents, e => e.Name == "V1OrderPlacedDomainEvent");

        Assert.Equal([new Participant("Shop.Application.OrderPlacedHandler", "Shop")], placed.Handlers);
        Assert.Empty(Assert.Single(Catalog.DomainEvents, e => e.Name == "V2OrderAddressChangedDomainEvent").Handlers);
    }

    [Fact]
    public void ADomainEventNobodyCreates_HasNoRaiser_EvenThoughItsOwnCopyMethodCreatesItself()
    {
        Assert.Empty(Assert.Single(Catalog.DomainEvents, e => e.Name == "V1OrderLegacyDomainEvent").RaisedBy);
    }

    [Fact]
    public void ADomainEventWithNoTerm_HasNullTerm()
    {
        Assert.Null(Assert.Single(Catalog.DomainEvents, e => e.Name == "V1OrderUnnamedDomainEvent").BusinessTerm);
    }

    [Fact]
    public void AnIntegrationEvent_ShowsWhoCreatesIt_AndWhoConsumesItAcrossModules()
    {
        var confirmed = Assert.Single(Catalog.IntegrationEvents, e => e.Name == "OrderConfirmedIntegrationEvent");

        Assert.Equal("Sipariş onaylandı", confirmed.BusinessTerm);
        Assert.Equal([new Participant("Shop.Application.OrderConfirmer", "Shop")], confirmed.Producers);
        Assert.Equal([new Participant("Billing.ChargeOnOrderConfirmed", "Billing")], confirmed.Consumers);
        Assert.False(confirmed.Coalescable);
    }

    [Fact]
    public void AnIntegrationEvent_ThatCollapsesRepeats_IsFlaggedCoalescable()
    {
        Assert.True(Assert.Single(Catalog.IntegrationEvents, e => e.Name == "StockPushDueIntegrationEvent").Coalescable);
    }

    [Fact]
    public void AnIntegrationEvent_NobodyConsumes_HasNoConsumer_AndTheSummaryCountsIt()
    {
        var archived = Assert.Single(Catalog.IntegrationEvents, e => e.Name == "OrderArchivedIntegrationEvent");

        Assert.Empty(archived.Consumers);
        Assert.Empty(archived.Producers);
        Assert.Equal(
            "2 modules, 4 domain events, 3 integration events (2 with no consumer), 2 inter-module requests, 2 recurring jobs.",
            new ModuleCatalogGenerator(new Lazy<HostModel>(() => HostModel.FromDirectory(ShopHost.Directory))).Generate().Summary);
    }

    [Fact]
    public void ARequest_ShowsItsResponse_ItsHandler_AndTheTypesThatAsk()
    {
        var price = Assert.Single(Catalog.InterModuleRequests, r => r.Name == "GetPriceRequest");

        Assert.Equal("GetPriceResponse", price.Response);
        Assert.Equal("Siparişin fiyatı sorulsun", price.BusinessTerm);
        Assert.Equal([new Participant("Shop.Application.GetPriceHandler", "Shop")], price.Handlers);
        Assert.Equal([new Participant("Billing.PriceAsker", "Billing")], price.Callers);
    }

    [Fact]
    public void ARecurringJob_NamesItsRegistrar_TheJobType_TheMethod_AndItsId()
    {
        var sweep = Assert.Single(Catalog.ScheduledJobs, j => j.Method == "RunAsync");

        Assert.Equal("Shop.Application.NightlyRegistrar", sweep.RegisteredBy);
        Assert.Equal("Shop", sweep.Module);
        Assert.Equal("Shop.Application.NightlySweep", sweep.Job);
        Assert.Equal("shop-nightly-sweep", sweep.JobId);
    }

    [Fact]
    public void ASecondRegistrationInTheSameMethod_NamesItsOwnJobMethod_AndItsOwnId()
    {
        var clean = Assert.Single(Catalog.ScheduledJobs, j => j.Method == "CleanAsync");

        Assert.Equal("Shop.Application.NightlySweep", clean.Job);
        Assert.Equal("shop-nightly-clean", clean.JobId);
    }

    [Fact]
    public void AMethodThatPassesTheJobTypeOn_RegistersNothingOfItsOwn()
    {
        Assert.DoesNotContain(Catalog.ScheduledJobs, j => j.RegisteredBy == "Shop.Application.PassThrough");
        Assert.Equal(2, Catalog.ScheduledJobs.Count);
    }

    [Fact]
    public void WhatReflectionCannotSee_IsSaidInTheDocument()
    {
        Assert.Contains(Catalog.Notes, note => note.Contains("An empty list says that reflection found none", StringComparison.Ordinal));
    }

    [Fact]
    public void AHostFolderThatIsMissing_IsReportedAsOne()
    {
        var generator = new ModuleCatalogGenerator(new Lazy<HostModel>(() => HostModel.FromDirectory(Path.Combine(Path.GetTempPath(), "no-such-host-folder"))));

        var thrown = Assert.Throws<DirectoryNotFoundException>(generator.Generate);

        Assert.Contains("Build the host first", thrown.Message, StringComparison.Ordinal);
    }
}
