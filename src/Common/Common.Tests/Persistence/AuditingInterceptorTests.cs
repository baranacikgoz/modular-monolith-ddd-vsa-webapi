using Common.Application.Auth;
using Common.Domain.StronglyTypedIds;
using Common.Infrastructure.Persistence.Auditing;
using Common.Tests.Helpers;
using EntityFramework.Exceptions.PostgreSQL;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using Xunit;

#pragma warning disable CA1515, CA1707 // Test types are public for xUnit; underscores in test names

namespace Common.Tests.Persistence;

public sealed class AuditingInterceptorTests(IntegrationTestFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 3, 1, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task SaveChangesAsync_AnAddedThenChangedEntity_IsStampedWithWhoAndWhenForBoth()
    {
        var creator = new ApplicationUserId(Guid.NewGuid());
        var editor = new ApplicationUserId(Guid.NewGuid());
        var currentUser = Substitute.For<ICurrentUser>();
        var clock = Substitute.For<TimeProvider>();
        await using var db = await AuditedContextAsync(currentUser, clock);
        var row = new SampleProjection { SourceId = Guid.NewGuid().ToString("N") };

        currentUser.Id.Returns(creator);
        clock.GetUtcNow().Returns(CreatedAt);
        db.Projections.Add(row);
        await db.SaveChangesAsync();

        currentUser.Id.Returns(editor);
        clock.GetUtcNow().Returns(CreatedAt.AddHours(1));
        row.Name = "changed";
        await db.SaveChangesAsync();

        var saved = await db.Projections.AsNoTracking().SingleAsync(p => p.SourceId == row.SourceId);
        Assert.Equal(CreatedAt, saved.CreatedOn);
        Assert.Equal(creator, saved.CreatedBy);
        Assert.Equal(CreatedAt.AddHours(1), saved.LastModifiedOn);
        Assert.Equal(editor, saved.LastModifiedBy);
    }

    [Fact]
    public async Task SaveChangesAsync_NoSignedInUser_StampsTheTimeAndNoUser()
    {
        var currentUser = Substitute.For<ICurrentUser>();
        var clock = Substitute.For<TimeProvider>();
        clock.GetUtcNow().Returns(CreatedAt);
        await using var db = await AuditedContextAsync(currentUser, clock);
        var row = new SampleProjection { SourceId = Guid.NewGuid().ToString("N") };

        db.Projections.Add(row);
        await db.SaveChangesAsync();

        var saved = await db.Projections.AsNoTracking().SingleAsync(p => p.SourceId == row.SourceId);
        Assert.Equal(CreatedAt, saved.CreatedOn);
        Assert.Null(saved.CreatedBy);
    }

    private async Task<HelpersTestDbContext> AuditedContextAsync(ICurrentUser currentUser, TimeProvider clock)
    {
        // Creates the tables; the context under test is a second one that saves through the interceptor.
        await (await HelpersTestDbContext.CreateAsync(Factory.ConnectionString)).DisposeAsync();
        var options = new DbContextOptionsBuilder<HelpersTestDbContext>()
            .UseNpgsql(Factory.ConnectionString)
            .UseExceptionProcessor()
            .AddInterceptors(new ApplyAuditingInterceptor(currentUser, clock))
            .Options;
        return new HelpersTestDbContext(options);
    }
}
