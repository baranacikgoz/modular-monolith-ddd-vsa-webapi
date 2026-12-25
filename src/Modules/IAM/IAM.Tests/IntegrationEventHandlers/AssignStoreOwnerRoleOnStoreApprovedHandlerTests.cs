using Common.Application.Auth;
using Common.Domain.StronglyTypedIds;
using Common.Infrastructure.Resiliency;
using Common.IntegrationEvents;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.IAM;
using Common.Tests;
using Common.Tests.Helpers;
using Common.Tests.Scenarios;
using IAM.Application.Keycloak;
using IAM.Infrastructure.IntegrationEventHandlers;
using IAM.Tests.InterModuleRequestHandlers;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace IAM.Tests.IntegrationEventHandlers;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     The StoreApproved consumer against the real Keycloak Testcontainer. The consumer is driven through
///     <see cref="IConsumer{T}.Consume" /> with a substituted <see cref="ConsumeContext{T}" /> so the base class's
///     per-event-id dedupe is part of what runs; the transport itself is not under test.
/// </summary>
[Collection("IntegrationTestCollection")]
public class AssignStoreOwnerRoleOnStoreApprovedHandlerTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task Consume_ApprovedStore_AssignsTheStoreOwnerRealmRole()
    {
        var ownerId = await ProvisionUserAsync();

        using (Act())
        {
            await ConsumeAsync(new StoreApprovedIntegrationEvent(TestIds.Next(), ownerId));
        }

        Assert.Contains(ownerId, await StoreOwnerIdsAsync());
    }

    /// <summary>A second event for the same owner (another store, or an outbox retry): Keycloak accepts an already-held role.</summary>
    [Fact]
    public async Task Consume_TwiceForTheSameOwner_IsHarmless()
    {
        var ownerId = await ProvisionUserAsync();

        await ConsumeAsync(new StoreApprovedIntegrationEvent(TestIds.Next(), ownerId));
        using (Act())
        {
            await ConsumeAsync(new StoreApprovedIntegrationEvent(TestIds.Next(), ownerId));
        }

        Assert.Single(await StoreOwnerIdsAsync(), id => id == ownerId);
    }

    /// <summary>The exact same message delivered twice is dropped by the base class before Keycloak is asked again.</summary>
    [Fact]
    public async Task Consume_SameEventIdTwice_IsDeduplicatedByTheBaseClass()
    {
        var ownerId = await ProvisionUserAsync();
        var @event = new StoreApprovedIntegrationEvent(TestIds.Next(), ownerId);
        await ConsumeAsync(@event);
        // Asking Keycloak again would be refused and throw.
        FaultInjectingKeycloakAdminClient.FailNextRoleAssignmentFor(ownerId);

        using (Act())
        {
            await ConsumeAsync(@event);
        }

        Assert.Contains(ownerId, await StoreOwnerIdsAsync());
    }

    /// <summary>An owner Keycloak no longer has (deleted between approval and consumption) is skipped, never retried forever.</summary>
    [Fact]
    public async Task Consume_OwnerUnknownToKeycloak_SkipsWithoutThrowing()
    {
        var unknownOwnerId = new ApplicationUserId(TestIds.Next());

        using (Act())
        {
            await ConsumeAsync(new StoreApprovedIntegrationEvent(TestIds.Next(), unknownOwnerId));
        }

        Assert.DoesNotContain(unknownOwnerId, await StoreOwnerIdsAsync());
    }

    /// <summary>The skipped event leaves a trace: who has no account and which store waits for its role.</summary>
    [Fact]
    public async Task Consume_OwnerUnknownToKeycloak_LogsAWarningThatNamesTheOwnerAndTheStore()
    {
        var unknownOwnerId = new ApplicationUserId(TestIds.Next());
        var storeId = TestIds.Next();
        var logger = new CapturingLogger();
        var handler = ActivatorUtilities.CreateInstance<AssignStoreOwnerRoleOnStoreApprovedHandler>(Scope.ServiceProvider, logger);

        await handler.Consume(ContextFor(new StoreApprovedIntegrationEvent(storeId, unknownOwnerId)));

        var warning = Assert.Single(logger.Warnings);
        Assert.Equal(unknownOwnerId.ToString(), warning["UserId"]?.ToString());
        Assert.Equal(storeId.ToString(), warning["StoreId"]?.ToString());
    }

    /// <summary>An identity-provider failure must surface as an exception so the bus retries instead of acking the message.</summary>
    [Fact]
    public async Task Consume_IdentityProviderUnavailable_ThrowsSoTheBusRetries()
    {
        var ownerId = await ProvisionUserAsync();
        FaultInjectingKeycloakAdminClient.FailNextRoleAssignmentFor(ownerId);

        using (Act())
        {
            await Assert.ThrowsAsync<DependencyOutageException>(
                () => ConsumeAsync(new StoreApprovedIntegrationEvent(TestIds.Next(), ownerId)));
        }

        Assert.DoesNotContain(ownerId, await StoreOwnerIdsAsync());
    }

    private async Task<ApplicationUserId> ProvisionUserAsync()
    {
        var provisionClient = Scope.ServiceProvider
            .GetRequiredService<IInterModuleRequestClient<ProvisionUserRequest, ProvisionUserResponse>>();
        var provisioned = await provisionClient.SendAsync(
            ProvisionUserTestRequests.Create(
                Scope.ServiceProvider, $"{TestIds.Token()}@example.com", IamTestClient.NewPhoneNumber(), "A-Valid-Password-1"),
            CancellationToken.None);

        return provisioned.UserId!.Value;
    }

    private async Task ConsumeAsync(StoreApprovedIntegrationEvent @event)
    {
        ScenarioActs.Consumer(Factory.Services, typeof(AssignStoreOwnerRoleOnStoreApprovedHandler));
        var handler = Scope.ServiceProvider.GetRequiredService<AssignStoreOwnerRoleOnStoreApprovedHandler>();
        await handler.Consume(ContextFor(@event));
    }

    private static ConsumeContext<StoreApprovedIntegrationEvent> ContextFor(StoreApprovedIntegrationEvent @event)
    {
        var context = Substitute.For<ConsumeContext<StoreApprovedIntegrationEvent>>();
        context.Message.Returns(@event);
        context.CancellationToken.Returns(CancellationToken.None);
        return context;
    }

    private async Task<IReadOnlyList<ApplicationUserId>> StoreOwnerIdsAsync()
    {
        var adminClient = Scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>();
        return await adminClient.GetUserIdsInRoleAsync(KeycloakRoles.StoreOwner, 1000, CancellationToken.None);
    }

    private sealed class CapturingLogger : ILogger<AssignStoreOwnerRoleOnStoreApprovedHandler>
    {
        public List<Dictionary<string, object?>> Warnings { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            // Copied here: a generated log method hands out a state object that it empties and uses again.
            if (logLevel == LogLevel.Warning && state is IEnumerable<KeyValuePair<string, object?>> values)
            {
                Warnings.Add(values.ToDictionary(value => value.Key, value => value.Value));
            }
        }
    }
}

#pragma warning restore CA1707
