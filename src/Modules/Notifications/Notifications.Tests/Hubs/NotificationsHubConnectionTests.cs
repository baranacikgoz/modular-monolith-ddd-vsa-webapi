using Common.Application.Auth;
using Common.Tests;
using Microsoft.AspNetCore.SignalR.Client;
using Xunit;

namespace Notifications.Tests.Hubs;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     A real SignalR connection to the notifications hub, through the web socket of the test host: the connect and the
///     disconnect each run as the hub's entry point, and the groups the hub joins are the calls its scenario records.
/// </summary>
[Collection("IntegrationTestCollection")]
public sealed class NotificationsHubConnectionTests(NotificationsTestFactory factory) : BaseIntegrationTest(factory)
{
    private const string Route = "/hubs/notifications";

    private static Dictionary<string, string> Headers(string? roles = null)
    {
        var headers = new Dictionary<string, string> { ["Authorization"] = "Bearer test" };
        if (roles is not null)
        {
            headers["X-Test-Roles"] = roles;
        }

        return headers;
    }

    [Fact]
    public async Task Connect_MemberOfAnAddressableRole_JoinsTheGroupOfTheUserAndTheGroupOfTheRole()
    {
        HubClient client;
        using (Act())
        {
            client = await HubClient.ConnectAsync(Factory, Route, Headers(KeycloakRoles.Staff));
        }

        await using (client)
        {
            Assert.Equal(HubConnectionState.Connected, client.Connection.State);
        }
    }

    [Fact]
    public async Task Connect_UserWithoutAnAddressableRole_JoinsOnlyTheGroupOfTheUser()
    {
        HubClient client;
        using (Act())
        {
            client = await HubClient.ConnectAsync(Factory, Route, Headers());
        }

        await using (client)
        {
            Assert.Equal(HubConnectionState.Connected, client.Connection.State);
        }
    }

    [Fact]
    public async Task Disconnect_ConnectedUser_EndsTheConnectionOfTheHub()
    {
        await using var client = await HubClient.ConnectAsync(Factory, Route, Headers(KeycloakRoles.Staff));

        using (Act())
        {
            await client.DisconnectAsync();
        }

        Assert.Equal(HubConnectionState.Disconnected, client.Connection.State);
    }
}
