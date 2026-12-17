using ReferenceGenerators.Glossary;
using ReferenceGenerators.Reflection;
using ReferenceGenerators.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace ReferenceGenerators.Tests;

/// <summary>The glossary says what the business calls every event and request, and which ones have no name yet.</summary>
public class BusinessGlossaryGeneratorTests
{
    private static BusinessGlossary Glossary()
    {
        var generator = new BusinessGlossaryGenerator(new Lazy<HostModel>(() => HostModel.FromDirectory(ShopHost.Directory)));
        return Assert.IsType<BusinessGlossary>(generator.Generate().Document);
    }

    [Fact]
    public void EveryDomainEvent_IntegrationEvent_AndRequest_IsListedWithItsKind()
    {
        var entries = Glossary().Terms;

        Assert.Equal(
            ["Shop.Domain.Orders.DomainEvents.v1.V1OrderLegacyDomainEvent", "Shop.Domain.Orders.DomainEvents.v1.V1OrderPlacedDomainEvent", "Shop.Domain.Orders.DomainEvents.v1.V1OrderUnnamedDomainEvent", "Shop.Domain.Orders.DomainEvents.v2.V2OrderAddressChangedDomainEvent"],
            entries.Where(e => e.Kind == SymbolKind.DomainEvent).Select(e => e.Symbol));
        Assert.Equal(
            ["Common.IntegrationEvents.OrderArchivedIntegrationEvent", "Common.IntegrationEvents.OrderConfirmedIntegrationEvent", "Common.IntegrationEvents.StockPushDueIntegrationEvent"],
            entries.Where(e => e.Kind == SymbolKind.IntegrationEvent).Select(e => e.Symbol));
        Assert.Equal(
            ["Common.InterModuleRequests.Shop.BlankTermRequest", "Common.InterModuleRequests.Shop.GetPriceRequest"],
            entries.Where(e => e.Kind == SymbolKind.InterModuleRequest).Select(e => e.Symbol));
    }

    [Fact]
    public void ATerm_IsTheTurkishLineOfTheType()
    {
        var placed = Assert.Single(Glossary().Terms, e => e.Name == "V1OrderPlacedDomainEvent");

        Assert.Equal("Sipariş verildi", placed.Term);
    }

    [Fact]
    public void ATypeOfAModule_NamesTheModule_AndAContractOfTheSharedKernel_NamesNone()
    {
        var terms = Glossary().Terms;

        Assert.Equal("Shop", Assert.Single(terms, e => e.Name == "V1OrderPlacedDomainEvent").Module);
        Assert.Null(Assert.Single(terms, e => e.Name == "OrderConfirmedIntegrationEvent").Module);
    }

    [Fact]
    public void ATypeWithNoTerm_AndATypeWithABlankOne_AreMissing()
    {
        // In the order of the entries: domain events, integration events, requests.
        Assert.Equal(
            [
                "Shop.Domain.Orders.DomainEvents.v1.V1OrderUnnamedDomainEvent",
                "Common.IntegrationEvents.OrderArchivedIntegrationEvent",
                "Common.InterModuleRequests.Shop.BlankTermRequest"
            ],
            Glossary().Missing);
    }

    [Fact]
    public void WhatIsMissing_IsCountedInTheSummary_AndIsNotAProblem()
    {
        var generator = new BusinessGlossaryGenerator(new Lazy<HostModel>(() => HostModel.FromDirectory(ShopHost.Directory)));

        var result = generator.Generate();

        Assert.Empty(result.Problems);
        Assert.Contains("3 without a term", result.Summary, StringComparison.Ordinal);
    }
}
