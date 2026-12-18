using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.Notifications;
using Common.Tests;
using IAM.Application.Keycloak;
using Microsoft.Extensions.DependencyInjection;

namespace IAM.Tests;

/// <summary>Another sign-in of the same user from the same device: a session of its own, bound to the device.</summary>
internal static class ConcurrentSignIn
{
    public static async Task<string> OnDeviceAsync(
        IntegrationTestFactory factory, IKeycloakTokenClient tokenClient, string username, Guid deviceId)
    {
        var tokens = (await tokenClient.TrustedLoginAsync(username, CancellationToken.None)).Value!;

        using var scope = factory.Services.CreateScope();
        await scope.ServiceProvider
            .GetRequiredService<IInterModuleRequestClient<BindDeviceSessionRequest, BindDeviceSessionResponse>>()
            .SendAsync(
                new BindDeviceSessionRequest(tokens.UserId, tokens.SessionId, deviceId, IamTestClient.DefaultClientId, null, null),
                CancellationToken.None);

        return tokens.SessionId;
    }
}
