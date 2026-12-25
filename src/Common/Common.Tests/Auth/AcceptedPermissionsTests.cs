using Common.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Xunit;

#pragma warning disable CA1515, CA1707

namespace Common.Tests.Auth;

public sealed class AcceptedPermissionsTests
{
    private static readonly string[] _both = [KeycloakScopes.Stores.ViewAll, KeycloakScopes.Stores.CreateOwn];

    [Fact]
    public void PolicyName_OfSeveralScopes_RoundTripsInTheirOrder()
    {
        var name = AcceptedPermissions.FromScopes(_both).PolicyName();

        Assert.Equal("stores#stores:view-all|stores#stores:create-own", name);
        Assert.True(AcceptedPermissions.TryParse(name, out var accepted));
        Assert.Equal(_both.Select(KeycloakPermission.FromScope), accepted.AnyOf);
        Assert.Equal(name, accepted.PolicyName());
    }

    [Fact]
    public void PolicyName_OfASingleScope_IsThatOfItsPermission()
    {
        var name = AcceptedPermissions.FromScopes(KeycloakScopes.Stores.CreateOwn).PolicyName();

        Assert.Equal(KeycloakPermission.FromScope(KeycloakScopes.Stores.CreateOwn).PolicyName(), name);
        Assert.True(AcceptedPermissions.TryParse(name, out var accepted));
        Assert.Single(accepted.AnyOf);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("stores")]
    [InlineData("|")]
    [InlineData("stores#stores:view-all|")]
    [InlineData("|stores#stores:view-all")]
    [InlineData("stores#stores:view-all|stores")]
    public void TryParse_ANameThatIsNotMadeOfPermissions_IsRejected(string? policyName)
    {
        Assert.False(AcceptedPermissions.TryParse(policyName, out var accepted));
        Assert.Null(accepted);
    }

    // A route that accepts nothing would let nobody in, and an empty policy name would let everyone in.
    [Fact]
    public void FromScopes_WithoutAScope_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => AcceptedPermissions.FromScopes());
    }

    [Fact]
    public void AskedBy_ReadsThePermissionsOfAnEndpointAndNoOtherPolicy()
    {
        object[] metadata =
        [
            new AuthorizeAttribute(),
            new AuthorizeAttribute("a policy of its own"),
            new AuthorizeAttribute(AcceptedPermissions.FromScopes(_both).PolicyName()),
            "no authorization at all"
        ];

        var asked = Assert.Single(AcceptedPermissions.AskedBy(metadata));

        Assert.Equal(_both, asked.AnyOf.Select(permission => permission.Scope));
    }
}
