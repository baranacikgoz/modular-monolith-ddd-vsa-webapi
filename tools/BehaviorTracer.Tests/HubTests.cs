using BehaviorTracer.Analysis;
using BehaviorTracer.Model;
using BehaviorTracer.Tests.Support;
using Xunit;

#pragma warning disable CA1515, CA1707 // Public test classes, underscores in test names

namespace BehaviorTracer.Tests;

/// <summary>The methods of a SignalR hub as entry points, and what they do to the groups of a connection.</summary>
public class HubTests
{
    private const string GroupList = """
        { "effectPaths": [ { "type": "IGroupManager", "kind": "stores", "methods": [ "AddToGroupAsync", "RemoveFromGroupAsync" ] } ] }
        """;

    private const string SignalR = """
        namespace Microsoft.AspNetCore.SignalR
        {
            public interface IGroupManager
            {
                Task AddToGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default);

                Task RemoveFromGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default);
            }

            public abstract class Hub
            {
                public IGroupManager Groups { get; set; } = null!;

                public virtual Task OnConnectedAsync() => Task.CompletedTask;

                public virtual Task OnDisconnectedAsync(Exception? exception) => Task.CompletedTask;
            }

            public abstract class Hub<T> : Hub where T : class
            {
            }
        }
        """;

    [Fact]
    public void Find_Hub_MakesAnEntryOfItsConnectItsDisconnectAndEachPublicMethodItDeclares()
    {
        var source = $$"""
            {{SignalR}}
            namespace Fixture
            {
                using Microsoft.AspNetCore.SignalR;

                public interface IChatClient { }

                public sealed class ChatHub : Hub<IChatClient>
                {
                    public override Task OnConnectedAsync() => Task.CompletedTask;

                    public override Task OnDisconnectedAsync(Exception? exception) => Task.CompletedTask;

                    public Task Say(string text) => Task.CompletedTask;

                    private Task Hidden() => Task.CompletedTask;

                    public static Task Shared() => Task.CompletedTask;
                }
            }
            """;

        var (_, found) = Fixture.Trace([("App", source)]);

        var hubEntries = found.Entries.Where(e => e.Kind == EntryKind.Hub).Select(e => e.Id).Order(StringComparer.Ordinal).ToList();
        Assert.Equal(
            ["Fixture.ChatHub.OnConnectedAsync", "Fixture.ChatHub.OnDisconnectedAsync", "Fixture.ChatHub.Say"],
            hubEntries);
    }

    [Fact]
    public void Find_HubThatOverridesNothing_HasNoEntryBecauseThereIsNothingInTheCodeToRead()
    {
        var source = $$"""
            {{SignalR}}
            namespace Fixture
            {
                using Microsoft.AspNetCore.SignalR;

                public sealed class QuietHub : Hub
                {
                }
            }
            """;

        var (_, found) = Fixture.Trace([("App", source)]);

        Assert.DoesNotContain(found.Entries, e => e.Kind == EntryKind.Hub);
    }

    [Fact]
    public void Find_PublicMethodOfAHubsOwnBaseClass_IsAnEntryOfTheConcreteHub()
    {
        var source = $$"""
            {{SignalR}}
            namespace Fixture
            {
                using Microsoft.AspNetCore.SignalR;

                public abstract class BaseHub : Hub
                {
                    public Task Ping() => Task.CompletedTask;
                }

                public sealed class LiveHub : BaseHub
                {
                }
            }
            """;

        var (_, found) = Fixture.Trace([("App", source)]);

        var entry = Assert.Single(found.Entries, e => e.Kind == EntryKind.Hub);
        Assert.Equal("Fixture.BaseHub.Ping", entry.Id);
        Assert.Equal("Fixture.LiveHub", entry.ConcreteType);
    }

    [Fact]
    public void Trace_HubConnect_ListsTheGroupsItJoinsUnderTheConditionsOfTheJoin()
    {
        var source = $$"""
            {{SignalR}}
            namespace Fixture
            {
                using Microsoft.AspNetCore.SignalR;

                public sealed class RoomHub : Hub
                {
                    public override async Task OnConnectedAsync()
                    {
                        await Groups.AddToGroupAsync("c", "everyone");
                        foreach (var role in new[] { "a" })
                        {
                            await Groups.AddToGroupAsync("c", role);
                        }
                    }
                }
            }
            """;

        var card = Fixture.CardOf(Fixture.Trace(source, GroupList), "RoomHub.OnConnectedAsync");

        Assert.Equal(EntryKind.Hub, card.Kind);
        Assert.Equal(
            ["Stores IGroupManager.AddToGroupAsync", "Stores IGroupManager.AddToGroupAsync when for each role in new[] { \"a\" }"],
            Fixture.Lines(card));
    }
}
