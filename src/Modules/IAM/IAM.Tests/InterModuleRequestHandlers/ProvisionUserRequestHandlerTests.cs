using Common.Application.Auth;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.IAM;
using Common.Tests;
using Common.Tests.Helpers;
using IAM.Application.Keycloak;
using IAM.Tests.Keycloak;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace IAM.Tests.InterModuleRequestHandlers;

#pragma warning disable CA1707 // Remove the underscores from member name

[Collection("IntegrationTestCollection")]
public class ProvisionUserRequestHandlerTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private const string ValidPassword = "A-Valid-Password-1";

    [Fact]
    public async Task ProvisionUser_ValidRequest_CreatesUserWithOnlyTheBasicRole()
    {
        var phone = IamTestClient.NewPhoneNumber();
        var email = $"{TestIds.Token()}@example.com";

        var request = Request(email, phone, ValidPassword);

        ProvisionUserResponse response;
        using (Act())
        {
            response = await SendAsync(request);
        }

        Assert.Equal(ProvisionUserFailureReason.None, response.FailureReason);
        Assert.NotNull(response.UserId);
        var adminClient = Scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>();
        var user = await adminClient.FindUserByUsernameAsync(phone, CancellationToken.None);
        Assert.NotNull(user);
        Assert.Equal(response.UserId, user.Id);
        Assert.Equal(email, user.Email);
        Assert.Contains(user.Id, await adminClient.GetUserIdsInRoleAsync(KeycloakRoles.Basic, 1000, CancellationToken.None));
        Assert.DoesNotContain(user.Id, await adminClient.GetUserIdsInRoleAsync(KeycloakRoles.Staff, 1000, CancellationToken.None));
    }

    [Fact]
    public async Task ProvisionUser_ValidRequest_LeavesThePhoneNumberUnverified()
    {
        var phone = IamTestClient.NewPhoneNumber();

        var response = await SendAsync(Request($"{TestIds.Token()}@example.com", phone, ValidPassword));

        Assert.Equal(ProvisionUserFailureReason.None, response.FailureReason);
        var adminClient = Scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>();
        var user = await adminClient.FindUserByUsernameAsync(phone, CancellationToken.None);
        Assert.Equal(phone, user!.PhoneNumber);
        Assert.Equal("false", await KeycloakUserAttributeReader.PhoneNumberVerifiedAsync(factory, Scope.ServiceProvider, user.Id));
    }

    [Fact]
    public async Task ProvisionUser_ValidRequest_MarksTheEmailVerifiedBecauseTheCallerVerifiedIt()
    {
        var response = await SendAsync(Request($"{TestIds.Token()}@example.com", IamTestClient.NewPhoneNumber(), ValidPassword));

        Assert.Equal(ProvisionUserFailureReason.None, response.FailureReason);
        Assert.True(await KeycloakUserAttributeReader.EmailVerifiedAsync(factory, Scope.ServiceProvider, response.UserId!.Value));
    }

    [Fact]
    public async Task ProvisionUser_ValidRequest_CreatesAUserWhoCanLogInWithTheDecryptedPassword()
    {
        var phone = IamTestClient.NewPhoneNumber();
        var email = $"{TestIds.Token()}@example.com";

        var response = await SendAsync(Request(email, phone, ValidPassword));

        Assert.Equal(ProvisionUserFailureReason.None, response.FailureReason);
        var tokens = await IamTestClient.LoginByEmailAsync(Factory, email, ValidPassword);
        Assert.Equal(response.UserId!.Value.ToString(), tokens.Subject);
    }

    [Fact]
    public async Task ProvisionUser_PhoneNumberAlreadyRegistered_ReportsThePhoneNumber()
    {
        var request = Request($"{TestIds.Token()}@example.com", SeedUsers.BasicPhone, ValidPassword);

        ProvisionUserResponse response;
        using (Act())
        {
            response = await SendAsync(request);
        }

        Assert.Equal(ProvisionUserFailureReason.PhoneNumberAlreadyRegistered, response.FailureReason);
        Assert.Null(response.UserId);
    }

    [Fact]
    public async Task ProvisionUser_EmailAlreadyRegistered_ReportsTheEmail()
    {
        var email = $"{TestIds.Token()}@example.com";
        await SendAsync(Request(email, IamTestClient.NewPhoneNumber(), ValidPassword));

        var request = Request(email, IamTestClient.NewPhoneNumber(), ValidPassword, "Grace", "Hopper");

        ProvisionUserResponse response;
        using (Act())
        {
            response = await SendAsync(request);
        }

        Assert.Equal(ProvisionUserFailureReason.EmailAlreadyRegistered, response.FailureReason);
        Assert.Null(response.UserId);
    }

    [Fact]
    public async Task ProvisionUser_PasswordViolatesPolicy_ReportsRejectedWithTheIdentityProviderMessage()
    {
        var request = Request($"{TestIds.Token()}@example.com", IamTestClient.NewPhoneNumber(), "short");

        ProvisionUserResponse response;
        using (Act())
        {
            response = await SendAsync(request);
        }

        Assert.Equal(ProvisionUserFailureReason.Rejected, response.FailureReason);
        Assert.Null(response.UserId);
        Assert.False(string.IsNullOrWhiteSpace(response.RejectionMessage));
    }

    [Fact]
    public async Task ProvisionUser_RoleAssignmentFails_ReportsUnavailableAndLeavesNoUserBehind()
    {
        var phone = IamTestClient.NewPhoneNumber();
        FaultInjectingKeycloakAdminClient.FailNextRoleAssignmentFor(phone);

        var request = Request($"{TestIds.Token()}@example.com", phone, ValidPassword);

        ProvisionUserResponse response;
        using (Act())
        {
            response = await SendAsync(request);
        }

        Assert.Equal(ProvisionUserFailureReason.IdentityProviderUnavailable, response.FailureReason);
        Assert.Null(response.UserId);
        var adminClient = Scope.ServiceProvider.GetRequiredService<IKeycloakAdminClient>();
        Assert.Null(await adminClient.FindUserByUsernameAsync(phone, CancellationToken.None));
    }

    [Fact]
    public async Task ProvisionUser_IdentityProviderDown_ReportsUnavailableAndAssignsNoRole()
    {
        var request = Request($"{TestIds.Token()}@example.com", IamTestClient.NewPhoneNumber(), ValidPassword);

        ProvisionUserResponse response;
        using (SilentKeycloak.For(Factory, nameof(IKeycloakAdminClient)))
        using (Act())
        {
            response = await SendAsync(request);
        }

        Assert.Equal(ProvisionUserFailureReason.IdentityProviderUnavailable, response.FailureReason);
        Assert.Null(response.UserId);
    }

    /// <summary>The realm or a setting is wrong: the asking module is not told to try again later.</summary>
    [Fact]
    public async Task ProvisionUser_KeycloakRefusesTheCall_Faults()
    {
        var request = Request($"{TestIds.Token()}@example.com", IamTestClient.NewPhoneNumber(), ValidPassword);

        using (SilentKeycloak.Refusing(Factory, nameof(IKeycloakAdminClient)))
        using (Act())
        {
            await Assert.ThrowsAsync<RequestFaultException>(() => SendAsync(request));
        }
    }

    private ProvisionUserRequest Request(
        string email, string phone, string password, string firstName = "Ada", string lastName = "Lovelace")
    {
        return ProvisionUserTestRequests.Create(Scope.ServiceProvider, email, phone, password, firstName, lastName);
    }

    private Task<ProvisionUserResponse> SendAsync(ProvisionUserRequest request)
    {
        var client = Scope.ServiceProvider
            .GetRequiredService<IInterModuleRequestClient<ProvisionUserRequest, ProvisionUserResponse>>();
        return client.SendAsync(request, CancellationToken.None);
    }
}

#pragma warning restore CA1707
