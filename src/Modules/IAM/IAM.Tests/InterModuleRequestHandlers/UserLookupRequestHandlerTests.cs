using Common.Application.Auth;
using Common.Domain.StronglyTypedIds;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.IAM;
using Common.Tests;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace IAM.Tests.InterModuleRequestHandlers;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>The user lookups other modules ask for, answered through the host from the real realm.</summary>
[Collection("IntegrationTestCollection")]
public class UserLookupRequestHandlerTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task GetActiveSessionIds_UserSignedInAndUserWithoutASession_ListsOnlyTheLiveSession()
    {
        var signedIn = await IamTestClient.LoginByPhoneAsync(
            Factory, await IamTestClient.RegisterFreshUserAsync(Factory));
        var signedInId = new ApplicationUserId(Guid.Parse(signedIn.Subject));
        var signedOutId = await UserIdAsync(await IamTestClient.RegisterFreshUserAsync(Factory));

        GetActiveSessionIdsResponse response;
        using (Act())
        {
            response = await SendAsync<GetActiveSessionIdsRequest, GetActiveSessionIdsResponse>(
                new GetActiveSessionIdsRequest([signedInId, signedOutId]));
        }

        Assert.Equal([signedInId, signedOutId], response.Users.Select(u => u.UserId));
        Assert.Equal([signedIn.SessionId], response.Users[0].SessionIds);
        Assert.Empty(response.Users[1].SessionIds);
    }

    [Fact]
    public async Task GetSeedUserIds_FewerAskedThanTheRoleHolds_ReturnsThatManyBasicUsers()
    {
        GetSeedUserIdsResponse response;
        using (Act())
        {
            response = await SendAsync<GetSeedUserIdsRequest, GetSeedUserIdsResponse>(new GetSeedUserIdsRequest(2));
        }

        var basicUsers = await AdminClient.GetUserIdsInRoleAsync(KeycloakRoles.Basic, 1000, CancellationToken.None);
        Assert.Equal(2, response.UserIds.Distinct().Count());
        Assert.All(response.UserIds, id => Assert.Contains(id, basicUsers));
    }

    [Fact]
    public async Task GetUsersInRolePage_PageSmallerThanTheRole_ReturnsThatPageAndSaysThereIsMore()
    {
        GetUsersInRolePageResponse response;
        using (Act())
        {
            response = await SendAsync<GetUsersInRolePageRequest, GetUsersInRolePageResponse>(
                new GetUsersInRolePageRequest(KeycloakRoles.Basic, 0, 1));
        }

        var basicUsers = await AdminClient.GetUserIdsInRoleAsync(KeycloakRoles.Basic, 1000, CancellationToken.None);
        Assert.Contains(Assert.Single(response.Users).Id, basicUsers);
        Assert.True(response.HasMore);
    }

    [Fact]
    public async Task GetUsers_KnownAndUnknownIds_DescribesTheKnownUserAndLeavesTheUnknownOneOut()
    {
        var phone = SeedUsers.BasicPhone;
        var knownId = await UserIdAsync(phone);
        var unknownId = new ApplicationUserId(TestIds.Next());

        GetUsersResponse response;
        using (Act())
        {
            response = await SendAsync<GetUsersRequest, GetUsersResponse>(new GetUsersRequest([knownId, unknownId]));
        }

        var user = Assert.Single(response.Users);
        Assert.Equal(knownId, user.Id);
        Assert.Equal(SeedUsers.BasicFirstName, user.FirstName);
        Assert.Equal(phone, user.PhoneNumber);
    }

    private IKeycloakAdminClient AdminClient => Scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>();

    private async Task<ApplicationUserId> UserIdAsync(string username)
    {
        return (await AdminClient.FindUserByUsernameAsync(username, CancellationToken.None))!.Id;
    }

    private Task<TResponse> SendAsync<TRequest, TResponse>(TRequest request)
        where TRequest : class, IInterModuleRequest<TResponse>
        where TResponse : class
    {
        return Scope.ServiceProvider.GetRequiredService<IInterModuleRequestClient<TRequest, TResponse>>()
            .SendAsync(request, CancellationToken.None);
    }
}

#pragma warning restore CA1707
