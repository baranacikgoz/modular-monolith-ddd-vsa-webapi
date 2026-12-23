using Common.Domain.StronglyTypedIds;
using Common.InterModuleRequests.IAM;
using Common.Tests.Helpers;
using Common.Tests.Scenarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Notifications.Application.Persistence;
using Notifications.Domain.Alerts;
using Notifications.Infrastructure.Alerts;
using Notifications.Tests.Support;
using NSubstitute;
using Xunit;

namespace Notifications.Tests.Alerts;

#pragma warning disable CA1707 // Remove the underscores from member name

/// <summary>
///     The local list of alert email addresses and phone numbers follows IAM's role members through a paged reconcile, since IAM publishes no
///     event when someone gains or loses the role. The host reads one member per page and at most two pages a run.
/// </summary>
[Collection("IntegrationTestCollection")]
public sealed class AlertRecipientsReconciliationJobTests(NotificationsTestFactory factory) : NotificationsTest(factory)
{
    private const string RoleName = "staff";

    private INotificationsDbContext Db => Scope.ServiceProvider.GetRequiredService<INotificationsDbContext>();

    private Task RunAsync() =>
        ScenarioActs.SweepAsync<AlertRecipientsReconciliationJob>(Root, job => job.ReconcileAsync(CancellationToken.None));

    private static RoleUserSummary User(string? email, string? phoneNumber = null) =>
        new(new ApplicationUserId(TestIds.Next()), email, phoneNumber);

    private void ServeRoleMembers(params RoleUserSummary[] members)
    {
        UsersClient.SendAsync(Arg.Any<GetUsersInRolePageRequest>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var request = call.Arg<GetUsersInRolePageRequest>();
                Assert.Equal(RoleName, request.RoleName);
                var page = members.Skip(request.Skip).Take(request.Take).ToList();
                return new GetUsersInRolePageResponse(page, request.Skip + request.Take < members.Length);
            });
    }

    /// <summary>A recipient an earlier run saw a day ago.</summary>
    private async Task SeedRecipientAsync(RoleUserSummary user)
    {
        var db = Db;
        db.AlertRecipients.Add(AlertRecipient.Create(user.Id, AlertContact.Of(user.Email, user.PhoneNumber)!, HostNow.AddDays(-1)));
        await db.SaveChangesAsync();
    }

    private async Task<List<string?>> EmailsAsync()
    {
        return (await Db.AlertRecipients.AsNoTracking().Select(r => r.Email).ToListAsync()).Order().ToList();
    }

    [Fact]
    public async Task Reconcile_MembersAcrossPages_AreAddedAndOnesWithNothingToSendToSkipped()
    {
        ServeRoleMembers(User("a@example.com"), User(null), User("b@example.com"));

        using (Act())
        {
            await RunAsync();
        }

        await UsersClient.Received(3).SendAsync(Arg.Any<GetUsersInRolePageRequest>(), Arg.Any<CancellationToken>());
        Assert.Equal(["a@example.com", "b@example.com"], await EmailsAsync());
    }

    [Fact]
    public async Task Reconcile_ChangedEmail_IsRefreshedAndNothingIsRemoved()
    {
        var stays = User("old@example.com");
        await SeedRecipientAsync(stays);
        ServeRoleMembers(stays with { Email = "new@example.com" });

        using (Act())
        {
            await RunAsync();
        }

        Assert.Equal(["new@example.com"], await EmailsAsync());
    }

    /// <summary>Half of the contact is enough: such a member is reached by one of the two channels.</summary>
    [Fact]
    public async Task Reconcile_MemberWithOnlyAPhoneNumber_IsKeptWithoutAnEmail()
    {
        ServeRoleMembers(User(" ", " 905550000001 "), User("both@example.com", "905550000002"));

        using (Act())
        {
            await RunAsync();
        }

        var rows = await Db.AlertRecipients.AsNoTracking().OrderBy(r => r.PhoneNumber).Select(r => new { r.Email, r.PhoneNumber }).ToListAsync();
        Assert.Equal(
            [(null, "905550000001"), ("both@example.com", "905550000002")],
            rows.Select(r => (r.Email, r.PhoneNumber)));
    }

    [Fact]
    public async Task Reconcile_ChangedAndClearedPhoneNumbers_FollowTheUser()
    {
        var changes = User("changes@example.com", "905550000001");
        var clears = User("clears@example.com", "905550000002");
        await SeedRecipientAsync(changes);
        await SeedRecipientAsync(clears);
        ServeRoleMembers(changes with { PhoneNumber = "905550000003" }, clears with { PhoneNumber = null });

        using (Act())
        {
            await RunAsync();
        }

        var rows = await Db.AlertRecipients.AsNoTracking().OrderBy(r => r.Email).Select(r => new { r.Email, r.PhoneNumber }).ToListAsync();
        Assert.Equal(
            [("changes@example.com", "905550000003"), ("clears@example.com", null)],
            rows.Select(r => (r.Email, r.PhoneNumber)));
    }

    [Fact]
    public async Task Reconcile_UserWhoLostTheRole_IsRemovedAndTheOthersStay()
    {
        var stays = User("stays@example.com");
        await SeedRecipientAsync(stays);
        await SeedRecipientAsync(User("gone@example.com"));
        ServeRoleMembers(stays);

        using (Act())
        {
            await RunAsync();
        }

        Assert.Equal(["stays@example.com"], await EmailsAsync());
    }

    /// <summary>An empty role is more likely an identity-provider fault than the truth: keep the stale addresses, the safe side for an alert.</summary>
    [Fact]
    public async Task Reconcile_RoleReadsAsEmpty_KeepsTheExistingRows()
    {
        await SeedRecipientAsync(User("keep@example.com"));
        ServeRoleMembers();

        using (Act())
        {
            await RunAsync();
        }

        Assert.Equal(["keep@example.com"], await EmailsAsync());
    }

    [Fact]
    public async Task Reconcile_RunThatCouldNotReadTheRole_ThrowsAndRemovesNothing()
    {
        await SeedRecipientAsync(User("x@example.com"));
        UsersClient.SendAsync(Arg.Any<GetUsersInRolePageRequest>(), Arg.Any<CancellationToken>())
            .Returns<GetUsersInRolePageResponse>(_ => throw new InvalidOperationException("The identity provider is down."));

        using (Act())
        {
            await Assert.ThrowsAsync<InvalidOperationException>(RunAsync);
        }

        Assert.Equal(["x@example.com"], await EmailsAsync());
    }

    /// <summary>A run stopped by the page cap has not seen the whole role, so it must not remove the members it never reached.</summary>
    [Fact]
    public async Task Reconcile_RunStoppedByThePageCap_RemovesNothing()
    {
        var members = new[] { User("first@example.com"), User("second@example.com"), User("third@example.com") };
        foreach (var member in members)
        {
            await SeedRecipientAsync(member);
        }

        ServeRoleMembers(members);

        using (Act())
        {
            await RunAsync();
        }

        await UsersClient.Received(2).SendAsync(Arg.Any<GetUsersInRolePageRequest>(), Arg.Any<CancellationToken>());
        Assert.Equal(["first@example.com", "second@example.com", "third@example.com"], await EmailsAsync());
    }
}

#pragma warning restore CA1707
