using Common.Application.Jobs;
using Common.Application.Storage;
using Common.Domain.StronglyTypedIds;
using Common.Tests.Helpers;
using Common.Tests.Scenarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Products.Application.Exports;
using Products.Application.Imports;
using Products.Application.Persistence;
using Products.Domain.ProductTemplates;
using Products.Domain.Stores;
using Products.Infrastructure.Jobs;
using Products.Tests.Support;
using Xunit;

namespace Products.Tests.Jobs;

public class ProductJobsHousekeepingTests(IntegrationTestWebAppFactory factory) : ProductsIntegrationTest(factory)
{
    // The host's housekeeping options keep finished rows for 168 hours and fail Running rows after 60 minutes.
    private DateTimeOffset Expired => HostNow.AddDays(-30);

    private async Task PutAsync(string key)
    {
        using var content = new MemoryStream([1, 2, 3]);
        await PrivateStore.UploadAsync(new UploadObjectRequest(key, content, "application/octet-stream"), CancellationToken.None);
    }

    private Task SweepAsync()
    {
        return ScenarioActs.SweepAsync<ProductJobsHousekeeping>(Factory.Services, jobs => jobs.RunAsync(CancellationToken.None));
    }

    private ProductImportJob NewImportJob(string objectKey)
    {
        return ProductImportJob.Queue(
            new ProductImportJobId(TestIds.Next()), DefaultUser, Expired.AddMinutes(-5), new StoreId(TestIds.Next()), new ProductTemplateId(TestIds.Next()),
            TestIds.Token(), "products.xlsx", objectKey, string.Empty);
    }

    [Fact]
    public async Task RunAsync_ExpiredFinishedJobs_DeletesTheirFilesAndRowsAndKeepsRecentOnes()
    {
        var expiredImport = NewImportJob("products/imports/expired.xlsx");
        expiredImport.MarkFailed(Expired, "UnexpectedError");
        var recentImport = NewImportJob("products/imports/recent.xlsx");
        recentImport.MarkSucceeded(HostNow.AddHours(-1));
        var expiredExport = ProductExportJob.Queue(DefaultUser, Expired.AddMinutes(-5), null);
        expiredExport.MarkSucceeded(Expired);
        var recentExport = ProductExportJob.Queue(DefaultUser, HostNow.AddHours(-2), null);
        recentExport.MarkSucceeded(HostNow.AddHours(-1));
        Db.ImportJobs.AddRange(expiredImport, recentImport);
        Db.ExportJobs.AddRange(expiredExport, recentExport);
        await Db.SaveChangesAsync();
        await Db.ExportJobs.Where(j => j.Id == expiredExport.Id).ExecuteUpdateAsync(s => s.SetProperty(j => j.ObjectKey, "products/exports/expired.csv"));
        await Db.ExportJobs.Where(j => j.Id == recentExport.Id).ExecuteUpdateAsync(s => s.SetProperty(j => j.ObjectKey, "products/exports/recent.csv"));
        foreach (var key in new[] { "products/imports/expired.xlsx", "products/imports/recent.xlsx", "products/exports/expired.csv", "products/exports/recent.csv" })
        {
            await PutAsync(key);
        }

        using (Act())
        {
            await SweepAsync();
        }

        Assert.Equal(["products/exports/recent.csv", "products/imports/recent.xlsx"], PrivateStore.Keys.Order());
        using var checkScope = Factory.Services.CreateScope();
        var db = checkScope.ServiceProvider.GetRequiredService<IProductsDbContext>();
        Assert.Equal([recentImport.Id], await db.ImportJobs.AsNoTracking().Select(j => j.Id).ToListAsync());
        Assert.Equal([recentExport.Id], await db.ExportJobs.AsNoTracking().Select(j => j.Id).ToListAsync());
    }

    [Fact]
    public async Task RunAsync_NothingExpired_DeletesNoFileAndNoRow()
    {
        var recent = NewImportJob("products/imports/recent.xlsx");
        recent.MarkSucceeded(HostNow.AddHours(-1));
        Db.ImportJobs.Add(recent);
        await Db.SaveChangesAsync();
        await PutAsync("products/imports/recent.xlsx");

        using (Act())
        {
            await SweepAsync();
        }

        Assert.Single(PrivateStore.Keys);
        Assert.Equal(1, await Db.ImportJobs.CountAsync());
    }

    [Fact]
    public async Task RunAsync_ImportWhoseWorkerDied_IsFailedAsStaleAndItsUploadIsKeptForTheRetentionWindow()
    {
        var stale = NewImportJob("products/imports/stale.xlsx");
        stale.MarkRunning(HostNow.AddHours(-3));
        Db.ImportJobs.Add(stale);
        await Db.SaveChangesAsync();
        await PutAsync("products/imports/stale.xlsx");

        using (Act())
        {
            await SweepAsync();
        }

        using var checkScope = Factory.Services.CreateScope();
        var job = await checkScope.ServiceProvider.GetRequiredService<IProductsDbContext>().ImportJobs
            .AsNoTracking().SingleAsync(j => j.Id == stale.Id);
        Assert.Equal(JobStatus.Failed, job.Status);
        Assert.Equal(JobClaimExtensions.StaleFailureKey, job.FailureKey);
        Assert.Single(PrivateStore.Keys);
    }
}
