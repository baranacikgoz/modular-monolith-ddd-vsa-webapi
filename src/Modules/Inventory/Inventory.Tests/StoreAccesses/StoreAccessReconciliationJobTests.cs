using Common.Application.Options;
using Common.Domain.StronglyTypedIds;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.Products;
using Common.Tests;
using Common.Tests.Helpers;
using Common.Tests.Scenarios;
using Inventory.Application.Persistence;
using Inventory.Application.StoreAccesses;
using Inventory.Infrastructure.StoreAccesses;
using Inventory.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;

namespace Inventory.Tests.StoreAccesses;

/// <summary>
///     Nightly heal of the store access copy from Products; Hangfire only fires it. The paging and versioning cases run the
///     job with a substituted Products pager, the runs through the host page the real Products module.
/// </summary>
[Collection("IntegrationTestCollection")]
public class StoreAccessReconciliationJobTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    private static readonly ApplicationUserId Owner = new(DefaultIdType.Parse("018f2a00-0000-7000-8000-000000000008"));

    private IInventoryDbContext Db => Scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();

    private StoreAccessReconciliationJob Job(IInterModuleRequestClient<GetStoresPageRequest, GetStoresPageResponse> pager)
    {
        return new StoreAccessReconciliationJob(
            Db,
            pager,
            Options.Create(new ProjectionReconciliationOptions { PageSize = 2, MaxPages = 10 }),
            NullLogger<StoreAccessReconciliationJob>.Instance);
    }

    private static StorePageItem Source(bool isActive, long version)
    {
        return new StorePageItem(TestIds.Next(), Owner, isActive, version);
    }

    /// <summary>A pager that answers the given pages one after the other, whatever cursor it is sent.</summary>
    private static IInterModuleRequestClient<GetStoresPageRequest, GetStoresPageResponse> PagerReturning(
        params GetStoresPageResponse[] pages)
    {
        var pager = Substitute.For<IInterModuleRequestClient<GetStoresPageRequest, GetStoresPageResponse>>();
        pager.SendAsync(Arg.Any<GetStoresPageRequest>(), Arg.Any<CancellationToken>()).Returns(pages[0], pages[1..]);
        return pager;
    }

    private async Task SeedRowAsync(StorePageItem source, bool isActive, long version)
    {
        var row = StoreAccess.Create(source.StoreId);
        row.ApplyIfNewer(source.OwnerId, isActive, version);
        Db.StoreAccess.Add(row);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
    }

    private async Task<StoreAccess> RowAsync(DefaultIdType storeId)
    {
        return await Db.StoreAccess.AsNoTracking().SingleAsync(a => a.StoreId == storeId);
    }

    [Fact]
    public async Task RunAsync_StoreWithoutRow_CreatesIt()
    {
        var source = Source(isActive: true, version: 4);
        var pager = PagerReturning(new GetStoresPageResponse([source], null));

        await Job(pager).RunAsync();

        var row = await RowAsync(source.StoreId);
        Assert.Equal(Owner, row.OwnerId);
        Assert.True(row.IsActive);
        Assert.Equal(4, row.SourceVersion);
    }

    /// <summary>The event that closed the store was lost: the nightly run closes it.</summary>
    [Fact]
    public async Task RunAsync_SourceNewerThanRow_CorrectsIsActive()
    {
        var source = Source(isActive: false, version: 5);
        await SeedRowAsync(source, isActive: true, version: 3);
        var pager = PagerReturning(new GetStoresPageResponse([source], null));

        await Job(pager).RunAsync();

        var row = await RowAsync(source.StoreId);
        Assert.False(row.IsActive);
        Assert.Equal(5, row.SourceVersion);
    }

    [Fact]
    public async Task RunAsync_SourceNewerThanRow_CorrectsTheOwner()
    {
        var source = Source(isActive: true, version: 5);
        await SeedRowAsync(source with { OwnerId = new ApplicationUserId(TestIds.Next()) }, isActive: true, version: 3);
        var pager = PagerReturning(new GetStoresPageResponse([source], null));

        await Job(pager).RunAsync();

        var row = await RowAsync(source.StoreId);
        Assert.Equal(Owner, row.OwnerId);
        Assert.Equal(5, row.SourceVersion);
    }

    // The second entry finds the row the first one added and has not saved yet.
    [Fact]
    public async Task RunAsync_SameStoreTwiceInOnePage_UpdatesTheRowTheFirstEntryAdded()
    {
        var first = Source(isActive: true, version: 1);
        var pager = PagerReturning(new GetStoresPageResponse([first, first with { IsActive = false, Version = 2 }], null));

        await Job(pager).RunAsync();

        var row = await RowAsync(first.StoreId);
        Assert.False(row.IsActive);
        Assert.Equal(2, row.SourceVersion);
    }

    /// <summary>
    ///     The run reads Products over several requests; an event that landed in between is newer than the page it read, and
    ///     must survive the run.
    /// </summary>
    [Fact]
    public async Task RunAsync_SourceOlderThanRow_LeavesTheRowUntouched()
    {
        var source = Source(isActive: true, version: 2);
        await SeedRowAsync(source, isActive: false, version: 6);
        var pager = PagerReturning(new GetStoresPageResponse([source], null));

        await Job(pager).RunAsync();

        var row = await RowAsync(source.StoreId);
        Assert.False(row.IsActive);
        Assert.Equal(6, row.SourceVersion);
    }

    [Fact]
    public async Task RunAsync_TwoPages_SendsTheFirstPagesLastIdAsTheNextCursor()
    {
        var first = Source(isActive: true, version: 1);
        var second = Source(isActive: true, version: 1);
        var third = Source(isActive: false, version: 1);
        var pager = PagerReturning(
            new GetStoresPageResponse([first, second], second.StoreId),
            new GetStoresPageResponse([third], null));

        await Job(pager).RunAsync();

        await pager.Received(1).SendAsync(
            Arg.Is<GetStoresPageRequest>(r => r.AfterStoreId == second.StoreId), Arg.Any<CancellationToken>());
        Assert.False((await RowAsync(third.StoreId)).IsActive);
        Assert.True((await RowAsync(first.StoreId)).IsActive);
    }

    // As the host builds it, paging the real Products module.

    private async Task<SeededProductsStore> SeedStoreInProductsAsync()
    {
        return await ProductsModuleData.CreateStoreAsync(StockLevelTestData.AuthedClient(Factory), JsonSerializerOptions);
    }

    private Task RunInHostAsync()
    {
        return ScenarioActs.SweepAsync<StoreAccessReconciliationJob>(Factory.Services, j => j.RunAsync(CancellationToken.None));
    }

    private async Task<StoreAccess> RowOfAsync(DefaultIdType storeId)
    {
        return await Db.StoreAccess.AsNoTracking().SingleAsync(a => a.StoreId == storeId);
    }

    [Fact]
    public async Task RunAsync_StoreInventoryNeverHeardOf_AsksProductsAndGivesItsOwnerAccess()
    {
        var store = await SeedStoreInProductsAsync();

        using (Act())
        {
            await RunInHostAsync();
        }

        var row = await RowOfAsync(store.Id);
        Assert.Equal(new ApplicationUserId(TestAuthHandler.DefaultUserId), row.OwnerId);
        Assert.True(row.IsActive);
    }

    [Fact]
    public async Task RunAsync_AccessAlreadyUpToDate_AsksProductsAndWritesNothing()
    {
        var store = await SeedStoreInProductsAsync();
        await RunInHostAsync();
        var before = await RowOfAsync(store.Id);

        using (Act())
        {
            await RunInHostAsync();
        }

        var row = await RowOfAsync(store.Id);
        Assert.Equal(before.SourceVersion, row.SourceVersion);
        Assert.Equal(before.IsActive, row.IsActive);
    }
}
