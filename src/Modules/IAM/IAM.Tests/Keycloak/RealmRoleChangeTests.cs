using System.Net;
using System.Text;
using Common.Application.Auth;
using Common.Domain.StronglyTypedIds;
using Common.Infrastructure.Resiliency;
using Common.Tests.Helpers;
using IAM.Infrastructure.Keycloak;
using Xunit;

namespace IAM.Tests.Keycloak;

/// <summary>What the change of a user's realm role tells its caller when Keycloak does not take it.</summary>
public sealed class RealmRoleChangeTests
{
    [Fact]
    public async Task Assign_TheUserIsUnknown_ReturnsNotFound()
    {
        using var keycloak = new RoleRefusingKeycloak(HttpStatusCode.NotFound);
        using var admin = new StandInAdminClient(keycloak);

        var result = await AssignAsync(admin);

        Assert.Equal(HttpStatusCode.NotFound, result.Error!.StatusCode);
    }

    [Fact]
    public async Task Assign_KeycloakRefuses_IsNotReportedAsAnOutage()
    {
        using var keycloak = new RoleRefusingKeycloak(HttpStatusCode.Forbidden);
        using var admin = new StandInAdminClient(keycloak);

        var refusal = await Assert.ThrowsAsync<HttpRequestException>(() => AssignAsync(admin));

        Assert.Equal(HttpStatusCode.Forbidden, refusal.StatusCode);
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task Assign_KeycloakCannotAnswerNow_IsAnOutage(HttpStatusCode status)
    {
        using var keycloak = new RoleRefusingKeycloak(status);
        using var admin = new StandInAdminClient(keycloak);

        await Assert.ThrowsAsync<DependencyOutageException>(() => AssignAsync(admin));
    }

    private static Task<Common.Domain.ResultMonad.Result> AssignAsync(StandInAdminClient admin) =>
        new OutageReportingKeycloakAdminClient(admin.Client).AssignRealmRoleAsync(
            new ApplicationUserId(TestIds.Next()), KeycloakRoles.Basic, TestContext.Current.CancellationToken);

    /// <summary>Knows every role and answers each change of a user's roles the same way.</summary>
    private sealed class RoleRefusingKeycloak(HttpStatusCode answer) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(request.Method == HttpMethod.Get
                ? new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("""{"id":"role","name":"basic"}""", Encoding.UTF8, "application/json")
                }
                : new HttpResponseMessage(answer));
    }
}
