using ScenarioAudit.Input;
using Xunit;
using static ScenarioAudit.Tests.Fixture;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace ScenarioAudit.Tests;

/// <summary>The card says what can happen, the scenarios say what was seen. Both ways of differing are findings.</summary>
public class EffectAuditTests
{
    private const string Id = "Shop.Endpoints.Stores.v1.Approve.Endpoint.ApproveAsync";
    private const string Entry = "POST /v1/stores/{id}/approve";

    private static Input.RecordFile Recorded(string project, params Input.RecordedScenario[] scenarios) =>
        File(project, Entry, scenarios) with { Handler = Id };

    private static Audits.Findings Compare(Input.Card card, params Input.RecordedScenario[] scenarios) =>
        Run([card], [Recorded("Shop.Tests", scenarios)]).Findings;

    [Fact]
    public void CallThatAScenarioSawAndTheCardDoesNotList_IsATracerGap()
    {
        var findings = Compare(Route(Id, "POST", "{id}/approve"), Scenario("A.B", outboundCalls: ["ISmsGateway.SendAsync"]));

        Assert.Equal([$"{Id} | outboundCalls | ISmsGateway.SendAsync"], findings.TracerGaps);
    }

    [Fact]
    public void CallThatTheCardListsAsSendsCallsOrStores_IsNotAGap()
    {
        var card = Route(Id, "POST", "{id}/approve", Effect("sends", "ISmsGateway.SendAsync"), Effect("stores", "IOtpService.StoreAsync"));

        var findings = Compare(card, Scenario("A.B", outboundCalls: ["ISmsGateway.SendAsync", "IOtpService.StoreAsync"]));

        Assert.Empty(findings.TracerGaps);
        Assert.Empty(findings.UnprovenEffects);
    }

    [Fact]
    public void IntegrationEventThatNoCardPublishes_IsATracerGap()
    {
        var findings = Compare(Route(Id, "POST", "{id}/approve"), Scenario("A.B", integrationEvents: ["StoreApprovedIntegrationEvent"]));

        Assert.Equal([$"{Id} | integrationEvents | StoreApprovedIntegrationEvent"], findings.TracerGaps);
    }

    [Fact]
    public void DomainEventOfAnAggregate_IsComparedByTheNameOfTheEventType()
    {
        var card = Route(Id, "POST", "{id}/approve", Effect("raises", "V1StoreApprovedDomainEvent"));

        var findings = Compare(card, Scenario("A.B", domainEvents: ["Store:V1StoreApprovedDomainEvent", "Store:V1StoreSuspendedDomainEvent"]));

        Assert.Equal([$"{Id} | domainEvents | V1StoreSuspendedDomainEvent"], findings.TracerGaps);
    }

    [Fact]
    public void RaisedEventTheTracerCouldOnlyNameAsDomainEvent_CoversEveryDomainEvent()
    {
        var card = Route(Id, "POST", "{id}/approve", Effect("raises", "DomainEvent"));

        var findings = Compare(card, Scenario("A.B", domainEvents: ["Store:V1StoreApprovedDomainEvent"]));

        Assert.Empty(findings.TracerGaps);
        Assert.Empty(findings.UnprovenEffects);
    }

    [Fact]
    public void RowOfAnEntityThatTheCardInsertsOrUpserts_IsNotAGapInAnyState()
    {
        var card = Route(Id, "POST", "{id}/approve", Effect("upserts", "StoreAccess"));

        var findings = Compare(card, Scenario("A.B", rows: ["StoreAccess Added: IsActive=True", "StoreAccess Modified: IsActive=False, SourceVersion"]));

        Assert.Empty(findings.TracerGaps);
    }

    [Fact]
    public void ChangedRow_IsAGapWhereTheCardWritesNoSuchProperty()
    {
        var card = Route(Id, "POST", "{id}/approve", Effect("writes", "Store.Status"));

        var findings = Compare(card, Scenario("A.B", rows: ["Store Modified: Status=Active", "Store Modified: Name"]));

        Assert.Equal([$"{Id} | rows | Store Modified: Name"], findings.TracerGaps);
    }

    [Fact]
    public void DeletedRow_IsAGapWhereTheCardNeverDeletesTheEntity()
    {
        var findings = Compare(Route(Id, "POST", "{id}/approve"), Scenario("A.B", rows: ["ProductImage Deleted"]));

        Assert.Equal([$"{Id} | rows | ProductImage Deleted"], findings.TracerGaps);
    }

    [Fact]
    public void RefusalOfTheCard_IsProvenByTheErrorKeyOfAScenarioWithTheNameOfItsMember()
    {
        var card = Route(Id, "POST", "{id}/approve", Effect("refuses", "StoreErrors.NotPendingApproval"), Effect("refuses", "StoreErrors.Gone()"));

        var findings = Compare(card, Scenario("A.B", errorKey: "NotPendingApproval"));

        Assert.Equal([$"{Id} | refuses | StoreErrors.Gone()"], findings.UnprovenEffects);
    }

    [Fact]
    public void RefusalWhoseErrorKeyDiffersFromItsMember_IsProvenByTheKeyTheCardCarries()
    {
        var card = CardsFile.Parse(
            """
            {"entries":[{"kind":"route","id":"Shop.Endpoints.Stores.v1.Approve.Endpoint.ApproveAsync","route":{"verb":"POST","template":"{id}/approve"},
             "effects":[{"kind":"refuses","target":"StoreErrors.AlreadyExists","errorKey":"StoreAlreadyExists","via":[]},
                        {"kind":"refuses","target":"StoreErrors.Removed","errorKey":"StoreRemovedByPlatform","via":[]}]}]}
            """)[0];

        var findings = Compare(card, Scenario("A.B", errorKey: "StoreAlreadyExists"), Scenario("A.C", errorKey: "Removed"));

        Assert.Equal([$"{Id} | refuses | StoreErrors.Removed"], findings.UnprovenEffects);
    }

    [Fact]
    public void RefusalThatAScenarioRecordedOnTheWay_ProvesTheRefusalOfAnEntryPointThatAnswersNoKey()
    {
        var card = Route(Id, "POST", "{id}/approve", Effect("refuses", "StoreErrors.Gone"), Effect("refuses", "StoreErrors.Closed"));
        var scenario = Input.RecordFiles.Parse(
            "Shop.Tests", "p", """{"entry":"e","scenarios":[{"test":"t","rows":[],"domainEvents":[],"integrationEvents":[],"outboundCalls":[],"refusals":["Gone"]}]}""")
            .Scenarios[0];

        var findings = Compare(card, scenario);

        Assert.Equal([$"{Id} | refuses | StoreErrors.Closed"], findings.UnprovenEffects);
    }

    [Fact]
    public void ValueRecordedInsideAChangedProperty_IsListedByTheWriteOfThatProperty()
    {
        var card = Route(Id, "POST", "{id}/approve", Effect("writes", "Store.Profile"));

        var findings = Compare(card, Scenario("A.B", rows: ["Store Modified: Profile, Profile.IsOpen=True"]));

        Assert.Empty(findings.TracerGaps);
        Assert.Empty(findings.UnprovenEffects);
    }

    [Fact]
    public void ErrorKeyOfThePipeline_IsNoGapBecauseNoCardListsthePipeline()
    {
        var findings = Compare(Route(Id, "POST", "{id}/approve"), Scenario("A.B", errorKey: "Unauthorized"));

        Assert.Empty(findings.TracerGaps);
    }

    [Fact]
    public void EffectOfTheCardThatNoScenarioSaw_IsUnproven()
    {
        var card = Route(Id, "POST", "{id}/approve", Effect("publishes", "StoreApprovedIntegrationEvent"), Effect("raises", "V1StoreApprovedDomainEvent"));

        var findings = Compare(card, Scenario("A.B", domainEvents: ["Store:V1StoreApprovedDomainEvent"]));

        Assert.Equal([$"{Id} | publishes | StoreApprovedIntegrationEvent"], findings.UnprovenEffects);
    }

    [Fact]
    public void EffectBehindAPublishedMessage_IsTheHandlersAndNotAskedOfThePublisher()
    {
        var card = Route(
            Id,
            "POST",
            "{id}/approve",
            Effect("publishes", "StoreApprovedIntegrationEvent"),
            Effect("sends", "ISmsGateway.SendAsync", "Approve.Endpoint.ApproveAsync", "publishes StoreApprovedIntegrationEvent", "Handlers.Notify.ProcessAsync"));

        var findings = Compare(card, Scenario("A.B", integrationEvents: ["StoreApprovedIntegrationEvent"]));

        Assert.Empty(findings.UnprovenEffects);
    }

    [Fact]
    public void EffectBehindARequest_IsTheHandlersAndOnlyItsRefusalIsAskedOfTheCaller()
    {
        var behind = new[] { "Approve.Endpoint.ApproveAsync", "requests ProvisionUserRequest", "Handlers.ProvisionUser.HandleAsync" };
        var card = Route(
            Id,
            "POST",
            "{id}/approve",
            Effect("requests", "ProvisionUserRequest"),
            Effect("calls", "IIdentityProvider.CreateAsync", behind),
            Effect("writes", "User.Name", behind),
            Effect("raises", "V1UserRegisteredDomainEvent", behind),
            Effect("refuses", "UserErrors.Taken", behind));

        var findings = Compare(card, Scenario("A.B"));

        Assert.Equal([$"{Id} | refuses | UserErrors.Taken"], findings.UnprovenEffects);
    }

    [Fact]
    public void EffectBehindARaisedDomainEvent_IsPartOfTheScenarioOfTheRaiser()
    {
        var card = Route(
            Id,
            "POST",
            "{id}/approve",
            Effect("publishes", "StoreAccessChangedIntegrationEvent", "Approve.Endpoint.ApproveAsync", "raises V1StoreApprovedDomainEvent", "Handlers.Access.HandleAsync"));

        var findings = Compare(card, Scenario("A.B"));

        Assert.Equal([$"{Id} | publishes | StoreAccessChangedIntegrationEvent"], findings.UnprovenEffects);
    }

    [Fact]
    public void WriteOfANewRow_IsProvenByAnyAddedRowOfTheEntityBecauseTheRowNamesNoProperty()
    {
        var card = Route(Id, "POST", "{id}/approve", Effect("writes", "Store.Name"), Effect("writes", "AuditableEntity.Id"));

        var findings = Compare(card, Scenario("A.B", rows: ["Store Added: Status=PendingApproval"]));

        Assert.Empty(findings.UnprovenEffects);
    }

    [Fact]
    public void EntryPointWithoutAScenario_HasNoUnprovenEffectsBecauseItIsListedAsWithoutARecord()
    {
        var card = Route(Id, "POST", "{id}/approve", Effect("refuses", "StoreErrors.NotPendingApproval"));

        var result = Run([card], []);

        Assert.Empty(result.Findings.UnprovenEffects);
        Assert.Equal([Id], result.Findings.UnrecordedEntryPoints);
    }

    [Fact]
    public void ScenariosOfTwoTestProjects_AreOneObservationOfTheEntryPoint()
    {
        var card = Route(Id, "POST", "{id}/approve", Effect("raises", "A"), Effect("raises", "B"));

        var result = Run(
            [card],
            [
                Recorded("One.Tests", Scenario("One.Tests.X.Y", domainEvents: ["S:A"])),
                Recorded("Two.Tests", Scenario("Two.Tests.X.Y", domainEvents: ["S:B"]))
            ]);

        Assert.Empty(result.Findings.UnprovenEffects);
    }
}
