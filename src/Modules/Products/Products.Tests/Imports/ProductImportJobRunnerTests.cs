using System.Globalization;
using Common.Application.Auth;
using Common.Application.EventBus;
using Common.Application.Jobs;
using Common.Application.Options;
using Common.Application.Storage;
using Common.Domain.StronglyTypedIds;
using Common.IntegrationEvents;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Products.Application.Imports;
using Products.Application.Persistence;
using Products.Domain.Stores;
using Products.Infrastructure.Imports;
using Products.Tests.Stores;
using Products.Tests.Support;
using Xunit;

namespace Products.Tests.Imports;

/// <summary>The acts deliver the queue message to the consumer the host builds, against a workbook held by the in-memory object
/// store. A test that bends an option runs a runner of its own instead and is no act.</summary>
public class ProductImportJobRunnerTests(IntegrationTestWebAppFactory factory) : ProductsIntegrationTest(factory)
{
    private static readonly ApplicationUserId Requester = new(DefaultIdType.Parse("018f2a00-0000-7000-8000-00000000000b"));

    private Task<(ProductImportJob Job, SeededStore Seeded)> QueueJobAsync(byte[] workbook, params string[] existingProductNames)
    {
        return QueueJobAsync(string.Empty, workbook, existingProductNames);
    }

    private async Task<(ProductImportJob Job, SeededStore Seeded)> QueueJobAsync(
        string uiCulture, byte[] workbook, params string[] existingProductNames)
    {
        var seeded = await ProductsSeed.StoreWithProductsAsync(Db, Requester, existingProductNames);
        var jobId = new ProductImportJobId(TestIds.Next());
        var objectKey = $"products/imports/{jobId}.xlsx";
        using var content = new MemoryStream(workbook);
        await PrivateStore.UploadAsync(new UploadObjectRequest(objectKey, content, "application/octet-stream"), CancellationToken.None);

        var job = ProductImportJob.Queue(
            jobId, Requester, HostNow, seeded.Store.Id, seeded.Template.Id, TestIds.Token(), "products.xlsx", objectKey,
            uiCulture);
        Db.ImportJobs.Add(job);
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
        return (job, seeded);
    }

    private Task DeliverAsync(ProductImportJobId jobId)
    {
        return ConsumerHarness.DeliverAsync<RunProductImportJobHandler, ProductImportRequestedIntegrationEvent>(
            Factory.Services, new ProductImportRequestedIntegrationEvent(jobId.Value));
    }

    /// <summary>One run of a runner with options of its own, in a fresh DI scope, the way a queue delivery gets one.</summary>
    private async Task RunMessageAsync(
        ProductImportJobId jobId, IOptions<ProductsOptions>? products = null, IOptions<BulkImportOptions>? bulkImport = null)
    {
        using var scope = Factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var runner = new ProductImportJobRunner(
            services.GetRequiredService<IProductsDbContext>(),
            PrivateStore,
            services.GetRequiredService<IIntegrationEventOutbox>(),
            products ?? TestOptions.Products(),
            bulkImport ?? TestOptions.BulkImport(),
            services.GetRequiredService<IBackgroundUserContext>(),
            HostClock,
            NullLogger<ProductImportJobRunner>.Instance);

        await runner.RunAsync(jobId, CancellationToken.None);
    }

    private T Option<T>() where T : class => Scope.ServiceProvider.GetRequiredService<IOptions<T>>().Value;

    private async Task<ProductImportJob> ReadJobAsync(ProductImportJobId jobId)
    {
        using var scope = Factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IProductsDbContext>().ImportJobs
            .AsNoTracking().SingleAsync(j => j.Id == jobId);
    }

    private async Task<List<Domain.Products.Product>> ProductsOfAsync(StoreId storeId)
    {
        using var scope = Factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IProductsDbContext>().Products
            .AsNoTracking().Where(p => p.StoreId == storeId).OrderBy(p => p.Name).ToListAsync();
    }

    [Fact]
    public async Task Run_NewRows_CreatesTheProductsAttributedToTheRequesterAndDeletesTheUpload()
    {
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(
            ["Desk lamp", "LED", 5, 49.9m],
            ["Office chair", "Mesh", 2, 120m],
            ["Bookshelf", "Oak", 1, 300m]));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Succeeded, finished.Status);
        Assert.Null(finished.FailureKey);
        Assert.Equal(3, finished.TotalRows);
        Assert.Equal(3, finished.Progress);
        Assert.Equal(3, finished.ProductsCreated);
        Assert.Equal(0, finished.RowsRejected);
        Assert.NotNull(finished.FinishedOn);
        Assert.Equal(string.Empty, finished.ObjectKey);
        Assert.Empty(PrivateStore.Keys);

        var products = await ProductsOfAsync(seeded.Store.Id);
        Assert.Equal(["Bookshelf", "Desk lamp", "Office chair"], products.Select(p => p.Name));
        var lamp = products.Single(p => p.Name == "Desk lamp");
        Assert.Equal("LED", lamp.Description);
        Assert.Equal(5, lamp.Quantity);
        Assert.Equal(49.9m, lamp.Price);
        Assert.Equal(seeded.Template.Id, lamp.ProductTemplateId);
        Assert.All(products, p => Assert.Equal(Requester, p.CreatedBy));

        var changed = (await OutboxEventsAsync()).OfType<ProductChangedIntegrationEvent>().Where(e => e.StoreId == seeded.Store.Id.Value);
        Assert.Equal(3, changed.Count());
    }

    [Fact]
    public async Task Run_MixedRows_UpsertsByNameAndReportsTheRejectedRowsWithoutStoppingTheFile()
    {
        var (job, seeded) = await QueueJobAsync(
            Workbooks.Build(
                ["Desk lamp", "", 7, 10m],
                ["Sofa", "", 5, 10m],
                ["", "no name", 1, 1m],
                ["Chair", "", 0, 5m],
                ["Table", "", 3, "abc"],
                ["Table", "", 3, 30m],
                ["Table", "", 4, 30m]),
            "Desk lamp", "Sofa");

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Succeeded, finished.Status);
        Assert.Equal(7, finished.Progress);
        Assert.Equal(1, finished.ProductsCreated);
        // The lamp changed; the sofa did not; the second Table row updates the Table the first one created.
        Assert.Equal(2, finished.ProductsUpdated);
        Assert.Equal(3, finished.RowsRejected);
        Assert.Equal(
            [new ProductImportRowError(4, "MissingName"), new ProductImportRowError(5, "InvalidQuantity"), new ProductImportRowError(6, "InvalidPrice")],
            finished.RowErrors);

        var products = await ProductsOfAsync(seeded.Store.Id);
        Assert.Equal(["Desk lamp", "Sofa", "Table"], products.Select(p => p.Name));
        Assert.Equal(7, products.Single(p => p.Name == "Desk lamp").Quantity);
        Assert.Equal(4, products.Single(p => p.Name == "Table").Quantity);
    }

    [Fact]
    public async Task Run_RowWithALowerQuantityAndPrice_LowersBothOnTheExistingProduct()
    {
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(["Lamp", "", 2, 5m]), "Lamp");

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(1, finished.ProductsUpdated);
        var lamp = Assert.Single(await ProductsOfAsync(seeded.Store.Id));
        Assert.Equal((2, 5m), (lamp.Quantity, lamp.Price));
    }

    [Theory]
    [InlineData("tr", "turkish_unaccent")]
    [InlineData("en", "english_unaccent")]
    [InlineData("", "simple_unaccent")]
    public async Task Run_NewProducts_CarryTheSearchLanguageOfTheUploaderNotOfTheConsumerProcess(string uiCulture, string expectedConfig)
    {
        var (job, seeded) = await QueueJobAsync(uiCulture, Workbooks.Build(["Desk lamp", "LED", 5, 49.9m], ["Office chair", "Mesh", 2, 120m]));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var products = await ProductsOfAsync(seeded.Store.Id);
        Assert.Equal(2, products.Count);
        Assert.All(products, p => Assert.Equal(expectedConfig, p.Language));
    }

    [Fact]
    public async Task Run_LeavesTheCultureOfTheCallingThreadAsItWas()
    {
        var (job, _) = await QueueJobAsync("tr", Workbooks.Build(["Desk lamp", "LED", 5, 49.9m]));
        var before = CultureInfo.CurrentUICulture;

        await RunMessageAsync(job.Id);

        Assert.Equal(before, CultureInfo.CurrentUICulture);
    }

    [Theory]
    [MemberData(nameof(StoreStatusGuardTests.NonActiveStatuses), MemberType = typeof(StoreStatusGuardTests))]
    public async Task Run_StoreNotActive_RejectsEveryNewProductRowWithTheStoreStatusKey(StoreStatus status, string expectedKey)
    {
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(["Desk lamp", "LED", 5, 49.9m], ["Chair", "", 1, 5m]));
        await Db.Stores.Where(s => s.Id == seeded.Store.Id).ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, status));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Succeeded, finished.Status);
        Assert.Equal(0, finished.ProductsCreated);
        Assert.Equal(2, finished.RowsRejected);
        Assert.All(finished.RowErrors, e => Assert.Equal(expectedKey, e.Reason));
        Assert.Empty(await ProductsOfAsync(seeded.Store.Id));
    }

    [Theory]
    [MemberData(nameof(StoreStatusGuardTests.NonActiveStatuses), MemberType = typeof(StoreStatusGuardTests))]
    public async Task Run_StoreNotActive_RejectsRowsThatWouldUpdateAnExistingProductAndChangesNothing(StoreStatus status, string expectedKey)
    {
        var (job, seeded) = await QueueJobAsync(
            Workbooks.Build(["Desk lamp", "New description", 9, 99m], ["Chair", "", 1, 5m]),
            "Desk lamp");
        await Db.Stores.Where(s => s.Id == seeded.Store.Id).ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, status));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Succeeded, finished.Status);
        Assert.Equal(0, finished.ProductsCreated);
        Assert.Equal(0, finished.ProductsUpdated);
        Assert.Equal(2, finished.RowsRejected);
        Assert.All(finished.RowErrors, e => Assert.Equal(expectedKey, e.Reason));
        var lamp = Assert.Single(await ProductsOfAsync(seeded.Store.Id));
        Assert.Equal(("Description", 5, 10m), (lamp.Description, lamp.Quantity, lamp.Price));
    }

    [Fact]
    public async Task Run_FileBiggerThanOneMessage_StoresItsCursorAndQueuesItselfUntilTheEnd()
    {
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(
            ["P1", "", 1, 5m], ["P2", "", 1, 5m], ["P3", "", 1, 5m], ["P4", "", 1, 5m], ["P5", "", 1, 5m]));
        var products = TestOptions.Products(o => o.ImportBatchesPerMessage = 1);
        var bulkImport = TestOptions.BulkImport(o => o.SaveChunkSize = 2);

        await RunMessageAsync(job.Id, products, bulkImport);

        var afterFirst = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Queued, afterFirst.Status);
        Assert.Equal(3, afterFirst.LastProcessedRow);
        Assert.Equal(5, afterFirst.TotalRows);
        Assert.Equal(2, afterFirst.Progress);
        Assert.Equal(2, (await ProductsOfAsync(seeded.Store.Id)).Count);
        var continuations = (await OutboxEventsAsync()).OfType<ProductImportRequestedIntegrationEvent>().Where(e => e.JobId == job.Id.Value);
        Assert.Single(continuations);

        await RunMessageAsync(job.Id, products, bulkImport);

        var afterSecond = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Queued, afterSecond.Status);
        Assert.Equal(5, afterSecond.LastProcessedRow);
        Assert.Equal(4, (await ProductsOfAsync(seeded.Store.Id)).Count);

        await RunMessageAsync(job.Id, products, bulkImport);

        var afterThird = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Succeeded, afterThird.Status);
        Assert.Equal(5, afterThird.ProductsCreated);
        Assert.Equal(5, afterThird.Progress);
        Assert.Equal(["P1", "P2", "P3", "P4", "P5"], (await ProductsOfAsync(seeded.Store.Id)).Select(p => p.Name));
        Assert.Equal(2, (await OutboxEventsAsync()).OfType<ProductImportRequestedIntegrationEvent>().Count(e => e.JobId == job.Id.Value));
    }

    [Fact]
    public async Task Run_FirstMessageOfAFileBiggerThanOneMessage_ImportsItsShareStoresTheCursorAndQueuesItself()
    {
        // One message takes ImportBatchesPerMessage batches of SaveChunkSize rows: the last row here is one row beyond that.
        var perMessage = Option<ProductsOptions>().ImportBatchesPerMessage * Option<BulkImportOptions>().SaveChunkSize;
        object[][] rows = [["First", "", 1, 5m], .. Enumerable.Repeat(new object[] { "", "no name", 1, 5m }, perMessage - 1), ["Last", "", 1, 5m]];
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(rows));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var stored = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Queued, stored.Status);
        Assert.Equal((perMessage + 1, perMessage + 1, perMessage), (stored.TotalRows, stored.LastProcessedRow, stored.Progress));
        Assert.Equal(["First"], (await ProductsOfAsync(seeded.Store.Id)).Select(p => p.Name));
        Assert.Single((await OutboxEventsAsync()).OfType<ProductImportRequestedIntegrationEvent>(), e => e.JobId == job.Id.Value);
        Assert.Single(PrivateStore.Keys);
    }

    [Fact]
    public async Task Run_LastMessageOfABiggerFile_ImportsOnlyTheRowsAfterTheCursorAndSucceedsTheJob()
    {
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(["P1", "", 1, 5m], ["P2", "", 1, 5m], ["P3", "", 1, 5m]));
        await Db.ImportJobs.Where(j => j.Id == job.Id).ExecuteUpdateAsync(s => s
            .SetProperty(j => j.TotalRows, 3)
            .SetProperty(j => j.LastProcessedRow, 3)
            .SetProperty(j => j.Progress, 2)
            .SetProperty(j => j.ProductsCreated, 2));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Succeeded, finished.Status);
        Assert.Equal((3, 3), (finished.Progress, finished.ProductsCreated));
        Assert.Equal(["P3"], (await ProductsOfAsync(seeded.Store.Id)).Select(p => p.Name));
        Assert.Empty((await OutboxEventsAsync()).OfType<ProductImportRequestedIntegrationEvent>());
        Assert.Empty(PrivateStore.Keys);
    }

    [Theory]
    [InlineData("MissingName")]
    [InlineData("NameTooLong")]
    [InlineData("DescriptionTooLong")]
    [InlineData("SkuTooLong")]
    [InlineData("InvalidQuantity")]
    [InlineData("InvalidPrice")]
    public async Task Run_RowThatCannotBeRead_IsRejectedWithItsReasonAndTheOtherRowsAreImported(string reason)
    {
        object[] bad = reason switch
        {
            "MissingName" => ["", "no name", 1, 5m],
            "NameTooLong" => [new string('n', Domain.Products.Constants.NameMaxLength + 1), "", 1, 5m],
            "DescriptionTooLong" => ["Lamp", new string('d', Domain.Products.Constants.DescriptionMaxLength + 1), 1, 5m],
            "SkuTooLong" => ["Lamp", "", 1, 5m, new string('s', Domain.Products.Constants.SkuMaxLength + 1)],
            "InvalidQuantity" => ["Lamp", "", 0, 5m],
            "InvalidPrice" => ["Lamp", "", 1, "12,5"],
            _ => throw new ArgumentOutOfRangeException(nameof(reason), reason, null)
        };
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(bad, ["Good", "", 1, 5m]));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Succeeded, finished.Status);
        Assert.Equal([new ProductImportRowError(2, reason)], finished.RowErrors);
        Assert.Equal(1, finished.ProductsCreated);
        Assert.Equal(["Good"], (await ProductsOfAsync(seeded.Store.Id)).Select(p => p.Name));
    }

    [Fact]
    public async Task Run_UploadThatCannotBeDownloaded_FailsTheJobWithUnexpectedErrorAndDeletesTheUpload()
    {
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(["P1", "", 1, 5m]));
        PrivateStore.OnNextDownload(() => throw new InvalidOperationException("storage down"));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Failed, finished.Status);
        Assert.Equal(ProductImportErrors.UnexpectedError, finished.FailureKey);
        Assert.Empty(await ProductsOfAsync(seeded.Store.Id));
        Assert.Empty(PrivateStore.Keys);
    }

    [Fact]
    public async Task Run_UploadThatCannotBeDeleted_SucceedsTheJobAndKeepsTheKeyForHousekeeping()
    {
        var (job, _) = await QueueJobAsync(Workbooks.Build(["P1", "", 1, 5m]));
        PrivateStore.OnNextDelete(() => throw new InvalidOperationException("storage down"));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Succeeded, finished.Status);
        Assert.Equal(job.ObjectKey, finished.ObjectKey);
        Assert.Equal([job.ObjectKey], PrivateStore.Keys);
    }

    [Fact]
    public async Task Run_MoreRejectedRowsThanTheStoredCap_KeepsTheFirstOnesAndCountsAll()
    {
        var (job, _) = await QueueJobAsync(Workbooks.Build(["", "", 1, 5m], ["", "", 1, 5m], ["", "", 1, 5m], ["", "", 1, 5m]));

        await RunMessageAsync(job.Id, TestOptions.Products(o => o.ImportMaxStoredRowErrors = 2));

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(4, finished.RowsRejected);
        Assert.Equal([2, 3], finished.RowErrors.Select(e => e.RowNumber));
    }

    [Fact]
    public async Task Run_FileOverTheRowCap_FailsWithTooManyRowsAndImportsNothing()
    {
        var overTheCap = Enumerable.Repeat(new object[] { "P" }, Option<BulkImportOptions>().MaxRows + 1).ToArray();
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(overTheCap));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Failed, finished.Status);
        Assert.Equal(ProductImportErrors.TooManyRows.Key, finished.FailureKey);
        Assert.Empty(await ProductsOfAsync(seeded.Store.Id));
        Assert.Empty(PrivateStore.Keys);
    }

    [Fact]
    public async Task Run_FileThatIsNotAWorkbook_FailsWithFileUnreadable()
    {
        var (job, _) = await QueueJobAsync("this is not a workbook"u8.ToArray());

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Failed, finished.Status);
        Assert.Equal(ProductImportErrors.FileUnreadable.Key, finished.FailureKey);
    }

    [Fact]
    public async Task Run_StoreThatNoLongerExists_FailsWithNotFound()
    {
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(["P1", "", 1, 5m]));
        await Db.Stores.Where(s => s.Id == seeded.Store.Id).ExecuteDeleteAsync();

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Failed, finished.Status);
        Assert.Equal("NotFound", finished.FailureKey);
    }

    [Fact]
    public async Task Run_ConcurrentWriterOnTheStoreDuringABatch_RejectsThatBatchsRowsAndGoesOnWithTheNext()
    {
        // The first batch is exactly SaveChunkSize rows, so the last row is the next batch.
        var chunk = Option<BulkImportOptions>().SaveChunkSize;
        object[][] rows =
            [["P1", "", 1, 5m], ["P2", "", 1, 5m], .. Enumerable.Repeat(new object[] { "", "no name", 1, 5m }, chunk - 2), ["P3", "", 1, 5m]];
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(rows));
        var storeId = seeded.Store.Id;

        // Another request edits the store between the runner's read and its first save.
        ConcurrentWriter.BeforeSaveOf<Domain.Products.Product>(
            () => WriteAsAnotherProcessAsync($"""UPDATE "Products"."Stores" SET "Version" = "Version" + 1 WHERE "Id" = {storeId.Value}"""));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Succeeded, finished.Status);
        Assert.Equal(chunk, finished.RowsRejected);
        Assert.All(finished.RowErrors, e => Assert.Equal(ProductImportErrors.ConcurrentUpdate.Key, e.Reason));
        Assert.Equal(1, finished.ProductsCreated);
        Assert.Equal(["P3"], (await ProductsOfAsync(storeId)).Select(p => p.Name));
    }

    [Fact]
    public async Task Run_JobThatIsNotQueued_DoesNothing()
    {
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(["P1", "", 1, 5m]));
        await Db.ImportJobs.Where(j => j.Id == job.Id).ExecuteUpdateAsync(s => s.SetProperty(j => j.Status, JobStatus.Running));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        Assert.Equal(JobStatus.Running, (await ReadJobAsync(job.Id)).Status);
        Assert.Empty(await ProductsOfAsync(seeded.Store.Id));
    }

    [Fact]
    public async Task Run_CancelledMidFile_HandsTheJobBackWithAMessageOfItsOwnAndRethrows()
    {
        var (job, _) = await QueueJobAsync(Workbooks.Build(["P1", "", 1, 5m]));
        PrivateStore.OnNextDownload(() => throw new OperationCanceledException());

        using (Act())
        {
            await Assert.ThrowsAsync<OperationCanceledException>(() => DeliverAsync(job.Id));
        }

        Assert.Equal(JobStatus.Queued, (await ReadJobAsync(job.Id)).Status);
        Assert.Single((await OutboxEventsAsync()).OfType<ProductImportRequestedIntegrationEvent>(), e => e.JobId == job.Id.Value);
    }

    [Fact]
    public async Task Run_DeliveredAgainAfterACancellation_LeavesTheRowsToTheMessageThatContinuesTheJob()
    {
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(["P1", "", 1, 5m]));
        var message = new ProductImportRequestedIntegrationEvent(job.Id.Value);
        PrivateStore.OnNextDownload(() => throw new OperationCanceledException());
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            ConsumerHarness.DeliverAsync<RunProductImportJobHandler, ProductImportRequestedIntegrationEvent>(Factory.Services, message));

        using (Act())
        {
            await ConsumerHarness.DeliverAsync<RunProductImportJobHandler, ProductImportRequestedIntegrationEvent>(Factory.Services, message);
        }

        Assert.Equal(JobStatus.Queued, (await ReadJobAsync(job.Id)).Status);
        await DeliverAsync(job.Id);
        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Succeeded, finished.Status);
        Assert.Equal(0, finished.RowsRejected);
        Assert.Contains(await ProductsOfAsync(seeded.Store.Id), p => p.Name == "P1");
    }

    [Fact]
    public async Task Run_SkuColumn_CreatesProductsThatCarryTheirSku()
    {
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(
            ["Desk lamp", "", 5, 49.9m, "SKU-1"],
            ["Office chair", "", 2, 120m, ""]));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var products = await ProductsOfAsync(seeded.Store.Id);
        Assert.Equal("SKU-1", products.Single(p => p.Name == "Desk lamp").Sku);
        Assert.Null(products.Single(p => p.Name == "Office chair").Sku);
    }

    [Fact]
    public async Task Run_SkuAlreadyUsedInTheStoreOrEarlierInTheFile_RejectsOnlyThoseRows()
    {
        var (job, seeded) = await QueueJobAsync(
            Workbooks.Build(
                ["Table", "", 1, 5m, "SKU-1"],
                ["Shelf", "", 1, 5m, "SKU-2"],
                ["Stool", "", 1, 5m, "SKU-2"],
                ["Rug", "", 1, 5m, "SKU-3"]),
            "Existing");
        Db.Products.Add(Domain.Products.Product.Create(seeded.Store.Id, seeded.Template.Id, "Holder of SKU-1", "d", 1, 5m, "SKU-1"));
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Succeeded, finished.Status);
        Assert.Equal(2, finished.ProductsCreated);
        Assert.Equal(
            [new ProductImportRowError(2, "SkuAlreadyExists"), new ProductImportRowError(4, "SkuAlreadyExists")],
            finished.RowErrors);
        var names = (await ProductsOfAsync(seeded.Store.Id)).Select(p => p.Name);
        Assert.Equal(["Existing", "Holder of SKU-1", "Rug", "Shelf"], names);
    }

    [Fact]
    public async Task Run_RowNamingADifferentSkuForAnExistingProduct_RejectsTheRow()
    {
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(["Desk lamp", "", 9, 5m, "SKU-9"]));
        Db.Products.Add(Domain.Products.Product.Create(seeded.Store.Id, seeded.Template.Id, "Desk lamp", "d", 1, 5m, "SKU-1"));
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal([new ProductImportRowError(2, "SkuDiffers")], finished.RowErrors);
        var lamp = Assert.Single(await ProductsOfAsync(seeded.Store.Id));
        Assert.Equal(1, lamp.Quantity);
    }

    [Fact]
    public async Task Run_NameSharedByTwoProducts_RejectsTheRowAsAmbiguousInsteadOfPickingOne()
    {
        var (job, seeded) = await QueueJobAsync(
            Workbooks.Build(["Lamp", "new description", 9, 12m], ["Chair", "", 1, 5m]),
            "Lamp", "Lamp");

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Succeeded, finished.Status);
        Assert.Equal([new ProductImportRowError(2, "AmbiguousProductName")], finished.RowErrors);
        Assert.Equal(1, finished.ProductsCreated);
        Assert.Equal(0, finished.ProductsUpdated);
        var lamps = (await ProductsOfAsync(seeded.Store.Id)).Where(p => p.Name == "Lamp").ToList();
        Assert.Equal(2, lamps.Count);
        Assert.All(lamps, lamp =>
        {
            Assert.Equal(5, lamp.Quantity);
            Assert.Equal("Description", lamp.Description);
        });
    }

    [Fact]
    public async Task Run_RowWithASkuOfOneOfTwoSameNamedProducts_UpdatesThatProduct()
    {
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(["Lamp", "LED", 9, 12m, "SKU-B"]));
        await AddProductAsync(seeded, "Lamp", "SKU-A");
        await AddProductAsync(seeded, "Lamp", "SKU-B");

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Empty(finished.RowErrors);
        Assert.Equal(1, finished.ProductsUpdated);
        var products = await ProductsOfAsync(seeded.Store.Id);
        var bySku = products.ToDictionary(p => p.Sku!);
        Assert.Equal(9, bySku["SKU-B"].Quantity);
        Assert.Equal(12m, bySku["SKU-B"].Price);
        Assert.Equal("LED", bySku["SKU-B"].Description);
        Assert.Equal(1, bySku["SKU-A"].Quantity);
        Assert.Equal("d", bySku["SKU-A"].Description);
    }

    [Fact]
    public async Task Run_RowWithAnUnknownSkuAndANameSharedByTwoProducts_RejectsTheRowAsAmbiguous()
    {
        var (job, seeded) = await QueueJobAsync(Workbooks.Build(["Lamp", "", 9, 12m, "SKU-C"]));
        await AddProductAsync(seeded, "Lamp", "SKU-A");
        await AddProductAsync(seeded, "Lamp", "SKU-B");

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal([new ProductImportRowError(2, "AmbiguousProductName")], finished.RowErrors);
        Assert.Equal(2, (await ProductsOfAsync(seeded.Store.Id)).Count);
    }

    private async Task AddProductAsync(SeededStore seeded, string name, string? sku)
    {
        Db.Products.Add(Domain.Products.Product.Create(seeded.Store.Id, seeded.Template.Id, name, "d", 1, 5m, sku));
        await Db.SaveChangesAsync();
        Db.ChangeTracker.Clear();
    }

    [Fact]
    public async Task Run_ConcurrentWriterTakesASkuDuringABatch_RejectsThatBatchInsteadOfFailingTheJob()
    {
        var (job, seeded) = await QueueJobAsync(
            Workbooks.Build(["P1", "", 1, 5m, "SKU-1"], ["P2", "", 1, 5m, "SKU-2"]), "Concurrent");
        var storeId = seeded.Store.Id;
        var otherId = seeded.Products[0].Id;

        // Another request gives a product of the store the same SKU between the runner's read and its save.
        ConcurrentWriter.BeforeSaveOf<Domain.Products.Product>(
            () => WriteAsAnotherProcessAsync($"""UPDATE "Products"."Products" SET "Sku" = 'SKU-1' WHERE "Id" = {otherId.Value}"""));

        using (Act())
        {
            await DeliverAsync(job.Id);
        }

        var finished = await ReadJobAsync(job.Id);
        Assert.Equal(JobStatus.Succeeded, finished.Status);
        Assert.Equal(2, finished.RowsRejected);
        Assert.All(finished.RowErrors, e => Assert.Equal(ProductImportErrors.ConcurrentUpdate.Key, e.Reason));
        Assert.Equal(["Concurrent"], (await ProductsOfAsync(storeId)).Select(p => p.Name));
    }
}
