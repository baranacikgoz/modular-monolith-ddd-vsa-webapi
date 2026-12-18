using Xunit;
using static ScenarioAudit.Tests.Fixture;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace ScenarioAudit.Tests;

/// <summary>The entry points of the cards that no scenario file names are the measure of how far the recording is.</summary>
public class EntryPointTests
{
    private const string Approve = "Shop.Endpoints.Stores.v1.Approve.Endpoint.ApproveAsync";

    /// <summary>A path the folders of the endpoint do not spell: only the handler ties the file to the card.</summary>
    private const string ApprovePath = "POST /v1/businesses/my/shops/{id}/approve";

    [Fact]
    public void Route_WithAScenarioFileOfItsHandlerInAnyTestProject_IsRecordedWhateverItsPathIs()
    {
        var result = Run(
            [Route(Approve, "POST", "{id}/approve")],
            [File("Other.Tests", ApprovePath, Scenario("Other.Tests.A.B")) with { Handler = Approve }]);

        Assert.Empty(result.Findings.UnrecordedEntryPoints);
        Assert.Empty(result.UnclaimedRoutes);
    }

    [Theory]
    [InlineData("Shop.Endpoints.Stores.v1.Reject.Endpoint.RejectAsync", "POST /v1/stores/{id}/approve")]
    [InlineData(Approve, "GET /v1/stores/{id}/approve")]
    [InlineData(null, "POST /v1/stores/{id}/approve")]
    public void Route_WithAScenarioFileOfAnotherHandlerOrVerb_IsNotRecorded(string? handler, string entry)
    {
        var result = Run(
            [Route(Approve, "POST", "{id}/approve")],
            [File("Shop.Tests", entry, Scenario("Shop.Tests.A.B")) with { Handler = handler }]);

        Assert.Equal([Approve], result.Findings.UnrecordedEntryPoints);
        Assert.Equal([entry], result.UnclaimedRoutes);
    }

    [Fact]
    public void Route_MappedTwice_CountsAScenarioOfEitherMappingForBothCards()
    {
        var result = Run(
            [Route(Approve, "POST", "{id}/approve"), Route(Approve + "#2", "POST", "{id}/approve")],
            [File("Shop.Tests", ApprovePath, Scenario("Shop.Tests.A.B")) with { Handler = Approve }]);

        Assert.Empty(result.Findings.UnrecordedEntryPoints);
        Assert.Empty(result.Findings.Problems);
    }

    [Fact]
    public void Route_OfAnOverloadOnAnotherTemplate_DoesNotCountForTheFirst()
    {
        var result = Run(
            [Route(Approve, "POST", "{id}/approve"), Route(Approve + "#2", "POST", "{id}/approve-all")],
            [File("Shop.Tests", ApprovePath, Scenario("Shop.Tests.A.B")) with { Handler = Approve }]);

        Assert.Equal([Approve + "#2"], result.Findings.UnrecordedEntryPoints);
    }

    [Fact]
    public void Route_OfAGenericHandler_IsRecordedUnderTheNameWithoutItsTypeParameters()
    {
        var result = Run(
            [Route("Shop.Endpoints.Stores.v1.Approve.Endpoint<TStore>.ApproveAsync<TBody>", "POST", "{id}/approve")],
            [File("Shop.Tests", ApprovePath, Scenario("Shop.Tests.A.B")) with { Handler = Approve }]);

        Assert.Empty(result.Findings.UnrecordedEntryPoints);
    }

    [Fact]
    public void Route_WithoutAScenarioFile_IsListedByTheIdOfItsCard()
    {
        var result = Run([Route(Approve, "POST", "{id}/approve")], []);

        Assert.Equal([Approve], result.Findings.UnrecordedEntryPoints);
        Assert.Empty(result.Findings.Problems);
    }

    [Fact]
    public void RouteCard_WithoutARoute_IsAProblem()
    {
        var result = Run([Handler("route", Approve)], []);

        Assert.Single(result.Findings.Problems);
    }

    [Fact]
    public void ScenarioFileWithoutScenarios_DoesNotCountAsARecord()
    {
        var result = Run([Route(Approve, "POST", "{id}/approve")], [File("Shop.Tests", ApprovePath) with { Handler = Approve }]);

        Assert.Equal([Approve], result.Findings.UnrecordedEntryPoints);
    }

    [Theory]
    [InlineData("integrationEventHandler", "Shop.Handlers.OnApprovedHandler.ProcessAsync", "consume Shop.Handlers.OnApprovedHandler")]
    [InlineData("requestHandler", "Shop.Requests.GetThingRequestHandler.HandleAsync", "handle Shop.Requests.GetThingRequestHandler")]
    [InlineData("scheduledJob", "Shop.Jobs.ExpirySweepService.SweepAsync", "sweep Shop.Jobs.ExpirySweepService.SweepAsync")]
    [InlineData("hub", "Shop.Hubs.ShopHub.OnConnectedAsync", "hub Shop.Hubs.ShopHub.OnConnectedAsync")]
    public void Handler_IsRecordedWhereTheRecorderNamesIt(string kind, string id, string entry)
    {
        var result = Run([Handler(kind, id)], [File("Shop.Tests", entry, Scenario("Shop.Tests.A.B"))]);

        Assert.Empty(result.Findings.UnrecordedEntryPoints);
        Assert.DoesNotContain(result.Findings.StaleScenarios, line => line.Contains("no entry point", StringComparison.Ordinal));
    }

    [Fact]
    public void ScheduledJobRegisteredTwice_IsRecordedUnderTheNameWithoutTheSuffixOfItsSecondCard()
    {
        var result = Run(
            [Handler("scheduledJob", "Shop.Jobs.ExpirySweepService.SweepAsync#2")],
            [File("Shop.Tests", "sweep Shop.Jobs.ExpirySweepService.SweepAsync", Scenario("Shop.Tests.A.B"))]);

        Assert.Empty(result.Findings.UnrecordedEntryPoints);
    }

    [Fact]
    public void DomainEventHandler_IsNoEntryPointBecauseItRunsInTheSaveOfItsRaiser()
    {
        var result = Run([Handler("domainEventHandler", "Shop.Handlers.OnRaisedHandler.HandleAsync")], []);

        Assert.Empty(result.Findings.UnrecordedEntryPoints);
        Assert.Empty(result.Modules);
    }

    [Fact]
    public void KindOfEntryPointTheAuditDoesNotKnow_IsCountedAndNeverFailsTheAudit()
    {
        var result = Run([Handler("grpcMethod", "Shop.Grpc.OrderService.Place")], []);

        Assert.Equal(1, result.NotAudited["grpcMethod"]);
        Assert.Empty(result.Findings.UnrecordedEntryPoints);
        Assert.Empty(result.Findings.Problems);
    }

    [Fact]
    public void ScenarioFileOfAHandlerThatNoCardNames_IsStale()
    {
        var result = Run([], [File("Shop.Tests", "consume Shop.Handlers.GoneHandler", Scenario("Shop.Tests.A.B"))], Catalog("Shop.Tests", "class A { }"));

        Assert.Contains(result.Findings.StaleScenarios, line => line.Contains("no entry point of the cards", StringComparison.Ordinal));
    }

    [Fact]
    public void ScenarioFileOfARouteThatNoCardNames_IsListedAndNotAFailure()
    {
        var result = Run([], [File("Shop.Tests", "POST /hubs/notifications/negotiate", Scenario("Shop.Tests.A.B"))]);

        Assert.Equal(["POST /hubs/notifications/negotiate"], result.UnclaimedRoutes);
        Assert.DoesNotContain(result.Findings.StaleScenarios, line => line.Contains("no entry point", StringComparison.Ordinal));
    }

    [Fact]
    public void Modules_AreCountedByTheFirstWordOfTheIdOfTheirCards()
    {
        var result = Run(
            [Route(Approve, "POST", "{id}/approve"), Handler("integrationEventHandler", "Other.Handlers.OnXHandler.ProcessAsync")],
            [File("Shop.Tests", ApprovePath, Scenario("Shop.Tests.A.B")) with { Handler = Approve }]);

        Assert.Collection(
            result.Modules,
            module => Assert.Equal(("Other", 1, 0), (module.Module, module.EntryPoints, module.Recorded)),
            module => Assert.Equal(("Shop", 1, 1), (module.Module, module.EntryPoints, module.Recorded)));
    }
}
