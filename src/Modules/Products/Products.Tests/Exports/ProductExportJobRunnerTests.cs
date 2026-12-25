using System.Text;
using Common.Application.Auth;
using Common.Application.Jobs;
using Common.Application.Options;
using Common.Domain.StronglyTypedIds;
using Common.IntegrationEvents;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Products.Application.Exports;
using Products.Application.Persistence;
using Products.Domain.Products;
using Products.Domain.ProductTemplates;
using Products.Domain.Stores;
using Products.Infrastructure.Exports;
using Products.Tests.Support;
using Xunit;

namespace Products.Tests.Exports;

/// <summary>The acts deliver the queue message to the consumer the host builds. A test that bends an option runs a runner of its
/// own instead and is no act.</summary>
public class ProductExportJobRunnerTests(IntegrationTestWebAppFactory factory) : ProductsIntegrationTest(factory)
{
    private static readonly string[] Header = ["Name", "Description", "Quantity", "Price", "Sku", "Id", "StoreId", "CreatedOn"];

    private async Task<ProductExportJob> QueueJobAsync(StoreId? storeId = null, DateTimeOffset? queuedOn = null)
    {
        var job = ProductExportJob.Queue(DefaultUser, queuedOn ?? HostNow.AddMinutes(1), storeId);
        Db.ExportJobs.Add(job);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        return job;
    }

    private Task DeliverAsync(ProductExportJobId jobId)
    {
        return ConsumerHarness.DeliverAsync<RunProductExportJobHandler, ProductExportRequestedIntegrationEvent>(
            Factory.Services, new ProductExportRequestedIntegrationEvent(jobId.Value));
    }

    private async Task RunMessageAsync(ProductExportJobId jobId, IOptions<ProductsOptions> options)
    {
        using var scope = Factory.Services.CreateScope();
        var runner = new ProductExportJobRunner(
            scope.ServiceProvider.GetRequiredService<IProductsDbContext>(),
            PrivateStore,
            options,
            scope.ServiceProvider.GetRequiredService<IBackgroundUserContext>(),
            HostClock,
            NullLogger<ProductExportJobRunner>.Instance);

        await runner.RunAsync(jobId, CancellationToken.None);
    }

    private async Task<ProductExportJob> ReadJobAsync(ProductExportJobId jobId)
    {
        using var scope = Factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IProductsDbContext>().ExportJobs.AsNoTracking().SingleAsync(j => j.Id == jobId);
    }

    private string ReadCsv(ProductExportJob job)
    {
        var bytes = PrivateStore.Read(job.ObjectKey!);
        Assert.Equal(Encoding.UTF8.GetPreamble(), bytes[..3]);
        return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
    }

    [Fact]
    public async Task Run_StoreFilter_WritesOnlyThatStoresProductsWithCorrectEscaping()
    {
        var wanted = await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser, "Lamp, desk", "Say \"hi\"", "=SUM(A1)");
        await ProductsSeed.StoreWithProductsAsync(Db, new ApplicationUserId(TestIds.Next()), "Other store product");
        var queued = await QueueJobAsync(wanted.Store.Id);

        using (Act())
        {
            await DeliverAsync(queued.Id);
        }

        var job = await ReadJobAsync(queued.Id);
        Assert.Equal(JobStatus.Succeeded, job.Status);
        Assert.Equal(3, job.Progress);
        Assert.Equal($"products/exports/{job.Id}.csv", job.ObjectKey);
        Assert.StartsWith("products-", job.FileName, StringComparison.Ordinal);
        Assert.EndsWith(".csv", job.FileName, StringComparison.Ordinal);
        Assert.Equal("text/csv", PrivateStore.ContentTypeOf(job.ObjectKey!));

        var lines = ReadCsv(job).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("Name,Description,Quantity,Price,Sku,Id,StoreId,CreatedOn", lines[0]);
        Assert.Equal(4, lines.Length);
        Assert.Contains(lines, l => l.Contains("\"Lamp, desk\"", StringComparison.Ordinal));
        Assert.Contains(lines, l => l.Contains("\"Say \"\"hi\"\"\"", StringComparison.Ordinal));
        Assert.Contains(lines, l => l.Contains("'=SUM(A1)", StringComparison.Ordinal));
        Assert.DoesNotContain(lines, l => l.Contains("Other store product", StringComparison.Ordinal));
        Assert.All(lines.Skip(1), l => Assert.Contains(wanted.Store.Id.ToString(), l, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Run_ProductWithASku_WritesItInTheSkuColumn()
    {
        var store = Store.Create(DefaultUser, $"Store {TestIds.Token()}", "Description", "Address");
        var template = ProductTemplate.Create("Brand", "Model", "Color");
        Db.Stores.Add(store);
        Db.ProductTemplates.Add(template);
        store.AddProduct(Product.Create(store.Id, template.Id, "With sku", "d", 1, 10m, "SKU-1"));
        store.AddProduct(Product.Create(store.Id, template.Id, "Without sku", "d", 1, 10m));
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        var queued = await QueueJobAsync(store.Id);

        using (Act())
        {
            await DeliverAsync(queued.Id);
        }

        var lines = ReadCsv(await ReadJobAsync(queued.Id)).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        var skuColumn = lines[0].Split(',').ToList().IndexOf("Sku");
        Assert.Equal("SKU-1", lines.Single(l => l.Contains("With sku", StringComparison.Ordinal)).Split(',')[skuColumn]);
        Assert.Equal(string.Empty, lines.Single(l => l.Contains("Without sku", StringComparison.Ordinal)).Split(',')[skuColumn]);
    }

    [Fact]
    public async Task Run_Header_StartsWithTheColumnsTheImportReadsInTheImportsOrder()
    {
        var queued = await QueueJobAsync();

        using (Act())
        {
            await DeliverAsync(queued.Id);
        }

        var header = ReadCsv(await ReadJobAsync(queued.Id)).Split("\r\n", StringSplitOptions.RemoveEmptyEntries)[0].Split(',');
        Assert.Equal(Workbooks.ImportColumns, header.Take(Workbooks.ImportColumns.Count));
        Assert.Equal(["Id", "StoreId", "CreatedOn"], header.Skip(Workbooks.ImportColumns.Count));
    }

    [Fact]
    public async Task Run_PagesThroughEveryProductExactlyOnce()
    {
        var seeded = await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser, "P1", "P2", "P3", "P4", "P5");
        var queued = await QueueJobAsync();

        await RunMessageAsync(queued.Id, TestOptions.Products(o => o.ExportPageSize = 2));

        var job = await ReadJobAsync(queued.Id);
        var dataLines = ReadCsv(job).Split("\r\n", StringSplitOptions.RemoveEmptyEntries).Skip(1).ToList();
        Assert.Equal(5, dataLines.Count);
        var ids = dataLines.Select(l => l.Split(',')[Array.IndexOf(Header, "Id")]).ToList();
        Assert.Equal(seeded.Products.Select(p => p.Id.ToString()).Order(), ids.Order());
    }

    // The one count is the row limit's, taken before the first page.
    [Fact]
    public async Task Run_ReadingItsKeysetPages_CountsOnceForTheRowLimitAndNeverPerPage()
    {
        await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser, "P1", "P2", "P3", "P4", "P5");
        var queued = await QueueJobAsync();
        CommandLog.Clear();

        await RunMessageAsync(queued.Id, TestOptions.Products(o => o.ExportPageSize = 2));

        var reads = CommandLog.Queries.Where(sql => sql.Contains("FROM \"Products\".\"Products\"", StringComparison.Ordinal)).ToList();
        Assert.Equal(1, reads.Count(sql => sql.Contains("count(*)", StringComparison.OrdinalIgnoreCase)));
        Assert.Equal(3, reads.Count(sql => !sql.Contains("count(*)", StringComparison.OrdinalIgnoreCase)));
    }

    [Fact]
    public async Task Run_ProductsAddedAfterTheJobWasQueued_AreNotInTheFile()
    {
        await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser, "Added later");
        var queued = await QueueJobAsync(queuedOn: HostNow.AddHours(-1));

        using (Act())
        {
            await DeliverAsync(queued.Id);
        }

        var job = await ReadJobAsync(queued.Id);
        Assert.Equal(JobStatus.Succeeded, job.Status);
        Assert.Equal(0, job.Progress);
        Assert.Single(ReadCsv(job).Split("\r\n", StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public async Task Run_MoreProductsThanTheRowLimit_FailsWithRowLimitExceededAndWritesNoFile()
    {
        var names = Enumerable.Range(1, IntegrationTestWebAppFactory.ExportMaxRows + 1).Select(i => $"P{i}").ToArray();
        await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser, names);
        var queued = await QueueJobAsync();

        using (Act())
        {
            await DeliverAsync(queued.Id);
        }

        var job = await ReadJobAsync(queued.Id);
        Assert.Equal(JobStatus.Failed, job.Status);
        Assert.Equal(ProductExportErrors.RowLimitExceeded.Key, job.FailureKey);
        Assert.Null(job.ObjectKey);
        Assert.Empty(PrivateStore.Keys);
    }

    [Fact]
    public async Task Run_StoreThatFailsToUpload_FailsTheJobInsteadOfThrowing()
    {
        await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser, "P1");
        var queued = await QueueJobAsync();
        PrivateStore.OnNextUpload(() => throw new InvalidOperationException("storage down"));

        using (Act())
        {
            await DeliverAsync(queued.Id);
        }

        var job = await ReadJobAsync(queued.Id);
        Assert.Equal(JobStatus.Failed, job.Status);
        Assert.Equal(ProductExportErrors.UnexpectedError, job.FailureKey);
    }

    [Fact]
    public async Task Run_CancelledMidExport_HandsTheJobBackToTheQueueAndRethrows()
    {
        await ProductsSeed.StoreWithProductsAsync(Db, DefaultUser, "P1");
        var queued = await QueueJobAsync();
        PrivateStore.OnNextUpload(() => throw new OperationCanceledException());

        using (Act())
        {
            await Assert.ThrowsAsync<OperationCanceledException>(() => DeliverAsync(queued.Id));
        }

        Assert.Equal(JobStatus.Queued, (await ReadJobAsync(queued.Id)).Status);
    }

    [Fact]
    public async Task Run_JobThatIsNotQueued_DoesNothing()
    {
        var queued = await QueueJobAsync();
        await Db.ExportJobs.Where(j => j.Id == queued.Id).ExecuteUpdateAsync(s => s.SetProperty(j => j.Status, JobStatus.Running));

        using (Act())
        {
            await DeliverAsync(queued.Id);
        }

        Assert.Equal(JobStatus.Running, (await ReadJobAsync(queued.Id)).Status);
        Assert.Empty(PrivateStore.Keys);
    }
}
