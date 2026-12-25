using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Common.Application.Auth;
using Common.Application.Caching;
using Common.Domain.StronglyTypedIds;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.IAM;
using Common.Tests;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using IAM.Domain.Errors;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using ZiggyCreatures.Caching.Fusion;

namespace IAM.Tests.Keycloak;

/// <summary>
///     What a caller is told while Keycloak does not answer: the same error the sign-in gives, never a general 500, and never
///     that a permission is missing.
/// </summary>
[Collection("IntegrationTestCollection")]
public class SilentKeycloakTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private const string UserId = "0199a5b2-0000-7000-8000-000000000001";
    private const string KeyId = "0199a5b200007000";

    public static TheoryData<string, string, string, string?> Requests() => new()
    {
        { nameof(IKeycloakAdminClient), "GET", $"/users/check-registration?phoneNumber={SeedUsers.BasicPhone}", null },
        { nameof(IKeycloakAdminClient), "GET", "/users/search?pageNumber=1&pageSize=10", null },
        { nameof(IKeycloakAdminClient), "GET", $"/users/{UserId}", null },
        { nameof(IKeycloakAdminClient), "GET", "/users/me", null },
        { nameof(IKeycloakAdminClient), "GET", "/tokens/sessions", null },
        { nameof(IKeycloakAdminClient), "DELETE", $"/tokens/sessions/{UserId}", null },
        { nameof(IKeycloakAdminClient), "POST", "/tokens/sessions/revoke-all", null },
        { nameof(IKeycloakAdminClient), "POST", "/tokens/revoke", null },
        { nameof(IKeycloakAdminClient), "POST", "/otp/email/verify", """{ "email": "someone@modular-monolith.local", "otp": "123456" }""" },
        { nameof(IKeycloakApiKeyStore), "GET", "/v1/api-keys?pageNumber=1&pageSize=10", null },
        { nameof(IKeycloakApiKeyStore), "GET", "/v1/api-keys/scopes", null },
        { nameof(IKeycloakApiKeyStore), "GET", $"/v1/api-keys/{KeyId}", null },
        { nameof(IKeycloakApiKeyStore), "POST", "/v1/api-keys", KeyBody },
        { nameof(IKeycloakApiKeyStore), "PUT", $"/v1/api-keys/{KeyId}", KeyBody },
        { nameof(IKeycloakApiKeyStore), "POST", $"/v1/api-keys/{KeyId}/rotate", null },
        { nameof(IKeycloakApiKeyStore), "DELETE", $"/v1/api-keys/{KeyId}", null }
    };

    private static string KeyBody => $$"""{ "name": "a key", "scopes": ["{{KeycloakScopes.Users.View}}"] }""";

    [Theory]
    [MemberData(nameof(Requests))]
    public async Task Request_KeycloakDoesNotAnswer_Returns502(string silentClient, string method, string address, string? body)
    {
        var admin = await IamTestClient.LoginByPhoneAsync(Factory, SeedUsers.AdminPhone);
        using var request = new HttpRequestMessage(new HttpMethod(method), new Uri(address, UriKind.Relative));
        request.Content = body is null ? null : JsonContent.Create(JsonSerializer.Deserialize<JsonElement>(body));

        HttpResponseMessage response;
        using (SilentKeycloak.For(Factory, silentClient))
        using (Act())
        {
            response = await IamTestClient.Authorized(Factory, admin).SendAsync(request);
        }

        await AssertAnsweredAsUnavailableAsync(response);
    }

    // The user holds the permission. A 403 would tell the app that it was taken away.
    [Fact]
    public async Task Request_ThePermissionCheckIsNotAnswered_Returns502AndNot403()
    {
        var admin = await IamTestClient.LoginByPhoneAsync(Factory, SeedUsers.AdminPhone);

        HttpResponseMessage response;
        using (SilentKeycloak.For(Factory, nameof(IKeycloakPermissionClient)))
        {
            response = await IamTestClient.Authorized(Factory, admin)
                .GetAsync(new Uri("/users/search?pageNumber=1&pageSize=10", UriKind.Relative));
        }

        await AssertAnsweredAsUnavailableAsync(response);
    }

    [Fact]
    public Task DeprovisionUser_KeycloakDoesNotAnswer_Faults() =>
        AssertFaultsAsync<DeprovisionUserRequest, DeprovisionUserResponse>(new DeprovisionUserRequest(NewUserId()));

    [Fact]
    public Task GetActiveSessionIds_KeycloakDoesNotAnswer_Faults() =>
        AssertFaultsAsync<GetActiveSessionIdsRequest, GetActiveSessionIdsResponse>(new GetActiveSessionIdsRequest([NewUserId()]));

    [Fact]
    public Task GetSeedUserIds_KeycloakDoesNotAnswer_Faults() =>
        AssertFaultsAsync<GetSeedUserIdsRequest, GetSeedUserIdsResponse>(new GetSeedUserIdsRequest(1));

    [Fact]
    public async Task GetUsersInRolePage_KeycloakDoesNotAnswer_Faults()
    {
        // Another test may have read the role graph, and then the first call needs no Keycloak.
        await Scope.ServiceProvider.GetRequiredService<IFusionCache>().RemoveAsync(CacheKeys.For.KeycloakRoleGraph);

        await AssertFaultsAsync<GetUsersInRolePageRequest, GetUsersInRolePageResponse>(
            new GetUsersInRolePageRequest(TestIds.Token(), 0, 1));
    }

    [Fact]
    public Task GetUsers_KeycloakDoesNotAnswer_Faults() =>
        AssertFaultsAsync<GetUsersRequest, GetUsersResponse>(new GetUsersRequest([NewUserId()]));

    private static ApplicationUserId NewUserId() => new(TestIds.Next());

    // The asking module gets the fault, which its own request answers with a 502 (GlobalExceptionHandlingMiddlewareTests).
    private async Task AssertFaultsAsync<TRequest, TResponse>(TRequest request)
        where TRequest : class, IInterModuleRequest<TResponse>
        where TResponse : class
    {
        var client = Scope.ServiceProvider.GetRequiredService<IInterModuleRequestClient<TRequest, TResponse>>();

        using (SilentKeycloak.For(Factory, nameof(IKeycloakAdminClient)))
        using (Act())
        {
            await Assert.ThrowsAsync<RequestFaultException>(() => client.SendAsync(request, TestContext.Current.CancellationToken));
        }
    }

    private static async Task AssertAnsweredAsUnavailableAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal(nameof(IdentityErrors.IdentityProviderUnavailable), problem.RootElement.GetProperty("errorKey").GetString());
        Assert.StartsWith("Kimlik sağlayıcısına şu anda ulaşılamıyor.", problem.RootElement.GetProperty("title").GetString(),
            StringComparison.Ordinal);
    }
}
