using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Common.Application.Jobs;
using Common.Domain.StronglyTypedIds;
using Common.IntegrationEvents;
using Common.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Products.Application.Imports;
using Products.Application.Persistence;
using Products.Domain.ProductTemplates;
using Products.Domain.Stores;
using Products.Tests.Stores;
using Products.Tests.Support;
using Xunit;
using ImportResponse = Products.Endpoints.Products.v1.Import.Response;

namespace Products.Tests.Endpoints.Products;

public class ImportTests(IntegrationTestWebAppFactory factory) : ProductsIntegrationTest(factory)
{
    private static readonly byte[] SmallWorkbook = Workbooks.Build(["Desk lamp", "LED", 5, 49.9m]);

    private async Task<(ProductTemplate Template, ApplicationUserId Owner)> SeedStoreAndTemplateAsync(ApplicationUserId? owner = null)
    {
        var ownerId = owner ?? DefaultUser;
        var seeded = await ProductsSeed.StoreWithProductsAsync(Db, ownerId);
        return (seeded.Template, ownerId);
    }

    private static async Task<HttpResponseMessage> UploadAsync(
        HttpClient client, byte[] workbook, string clientRequestId, Guid templateId, string fileName = "products.xlsx")
    {
        using var content = new MultipartFormDataContent();
        using var file = new ByteArrayContent(workbook);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        content.Add(file, "File", fileName);
        using var requestId = new StringContent(clientRequestId);
        using var template = new StringContent(templateId.ToString());
        content.Add(requestId, "ClientRequestId");
        content.Add(template, "ProductTemplateId");
        return await client.PostAsync(new Uri("/v1/products/imports", UriKind.Relative), content);
    }

    private async Task<ImportResponse> ReadJobAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        var job = await response.Content.ReadFromJsonAsync<ImportResponse>(JsonSerializerOptions);
        Assert.NotNull(job);
        return job;
    }

    [Fact]
    public async Task Import_WithAWorkbook_Returns202AndQueuesTheJobWithItsUploadAndOneMessage()
    {
        var (template, owner) = await SeedStoreAndTemplateAsync();

        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(AuthorizedClient(), SmallWorkbook, "request-1", template.Id.Value);
        }

        var job = await ReadJobAsync(response);
        Assert.Equal("Queued", job.Status);
        Assert.Equal("products.xlsx", job.FileName);

        var row = await Db.ImportJobs.AsNoTracking().SingleAsync(j => j.Id == job.JobId);
        Assert.Equal(owner, row.RequestedBy);
        Assert.Equal(template.Id, row.ProductTemplateId);
        Assert.Equal("request-1", row.ClientRequestId);
        Assert.Equal(JobStatus.Queued, row.Status);
        Assert.Equal(SmallWorkbook, PrivateStore.Read(row.ObjectKey));

        var queued = (await OutboxEventsAsync()).OfType<ProductImportRequestedIntegrationEvent>().Single();
        Assert.Equal(job.JobId.Value, queued.JobId);
    }

    [Theory]
    [MemberData(nameof(StoreStatusGuardTests.NonActiveStatuses), MemberType = typeof(StoreStatusGuardTests))]
    public async Task Import_StoreNotActive_ReturnsConflictWithTheStatusKeyAndStoresNothing(StoreStatus status, string expectedKey)
    {
        var store = StoreStatusGuardTests.StoreIn(status, DefaultUser);
        var template = ProductTemplate.Create("Brand", "Model", "Color");
        Db.Stores.Add(store);
        Db.ProductTemplates.Add(template);
        await Db.SaveChangesAsync();

        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(AuthorizedClient(), SmallWorkbook, "request-1", template.Id.Value);
        }

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains(expectedKey, await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Empty(PrivateStore.Keys);
        Assert.Empty(await Db.ImportJobs.AsNoTracking().ToListAsync());
        Assert.Empty((await OutboxEventsAsync()).OfType<ProductImportRequestedIntegrationEvent>());
    }

    [Fact]
    public async Task Import_WithAnAcceptLanguage_RecordsTheUploadersCultureOnTheJob()
    {
        var (template, _) = await SeedStoreAndTemplateAsync();
        var client = AuthorizedClient();
        client.DefaultRequestHeaders.AcceptLanguage.Add(new StringWithQualityHeaderValue("en"));

        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(client, SmallWorkbook, "request-1", template.Id.Value);
        }

        var job = await ReadJobAsync(response);
        var row = await Db.ImportJobs.AsNoTracking().SingleAsync(j => j.Id == job.JobId);
        Assert.Equal("en", row.UiCulture);
    }

    [Fact]
    public async Task Import_RepeatedClientRequestId_ReturnsTheFirstJobAndQueuesNothingNew()
    {
        var (template, _) = await SeedStoreAndTemplateAsync();
        var client = AuthorizedClient();

        using var first = await UploadAsync(client, SmallWorkbook, "request-1", template.Id.Value);
        HttpResponseMessage second;
        using (Act())
        {
            second = await UploadAsync(client, Workbooks.Build(["Other", "x", 1, 5m]), "request-1", template.Id.Value);
        }

        Assert.Equal((await ReadJobAsync(first)).JobId, (await ReadJobAsync(second)).JobId);
        Assert.Equal(1, await Db.ImportJobs.CountAsync());
        Assert.Single(PrivateStore.Keys);
        Assert.Single((await OutboxEventsAsync()).OfType<ProductImportRequestedIntegrationEvent>());
    }

    [Fact]
    public async Task Import_WhileAnotherImportIsActive_ReturnsTheActiveJob()
    {
        var (template, _) = await SeedStoreAndTemplateAsync();
        var client = AuthorizedClient();

        using var first = await UploadAsync(client, SmallWorkbook, "request-1", template.Id.Value);
        HttpResponseMessage doubleClick;
        using (Act())
        {
            doubleClick = await UploadAsync(client, SmallWorkbook, "request-2", template.Id.Value);
        }

        Assert.Equal((await ReadJobAsync(first)).JobId, (await ReadJobAsync(doubleClick)).JobId);
        Assert.Equal(1, await Db.ImportJobs.CountAsync());
    }

    /// <summary>A finished import of the default user, which a test turns back into the active one to play the request that
    /// wins the race.</summary>
    private async Task<ProductImportJob> SeedFinishedJobAsync(ProductTemplate template)
    {
        var job = ProductImportJob.Queue(
            new ProductImportJobId(TestIds.Next()), DefaultUser, HostNow.AddHours(-1), new StoreId(TestIds.Next()), template.Id,
            "request-of-the-winner", "products.xlsx", "key", string.Empty);
        job.MarkSucceeded(HostNow.AddMinutes(-59));
        Db.ImportJobs.Add(job);
        await Db.SaveChangesAsync();
        return job;
    }

    private Task SetStatusAsync(ProductImportJobId jobId, JobStatus status)
    {
        return WriteAsAnotherProcessAsync($"""UPDATE "Products"."ImportJobs" SET "Status" = {(int)status} WHERE "Id" = {jobId.Value}""");
    }

    [Fact]
    public async Task Import_LosingTheRaceToAnotherUpload_ReturnsThatJobDeletesItsOwnUploadAndQueuesNothing()
    {
        var (template, _) = await SeedStoreAndTemplateAsync();
        var winner = await SeedFinishedJobAsync(template);
        PrivateStore.OnNextUpload(() => SetStatusAsync(winner.Id, JobStatus.Queued));

        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(AuthorizedClient(), SmallWorkbook, "request-1", template.Id.Value);
        }

        Assert.Equal(winner.Id, (await ReadJobAsync(response)).JobId);
        Assert.Equal(1, await Db.ImportJobs.CountAsync());
        Assert.Empty(PrivateStore.Keys);
        Assert.Empty((await OutboxEventsAsync()).OfType<ProductImportRequestedIntegrationEvent>());
    }

    [Fact]
    public async Task Import_LosingTheRaceToAJobThatFinishesMeanwhile_ReturnsConflictAlreadyQueuedAndKeepsNoUpload()
    {
        var (template, _) = await SeedStoreAndTemplateAsync();
        var winner = await SeedFinishedJobAsync(template);
        PrivateStore.OnNextUpload(() => SetStatusAsync(winner.Id, JobStatus.Queued));
        PrivateStore.OnNextDelete(() => SetStatusAsync(winner.Id, JobStatus.Succeeded));

        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(AuthorizedClient(), SmallWorkbook, "request-1", template.Id.Value);
        }

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains(ProductImportErrors.AlreadyQueued.Key, await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(1, await Db.ImportJobs.CountAsync());
        Assert.Empty(PrivateStore.Keys);
        Assert.Empty((await OutboxEventsAsync()).OfType<ProductImportRequestedIntegrationEvent>());
    }

    [Fact]
    public async Task Import_WithoutAStore_Returns404()
    {
        var template = await ProductsSeed.TemplateAsync(Db);

        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(AuthorizedClient(), SmallWorkbook, "request-1", template.Id.Value);
        }

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Empty(PrivateStore.Keys);
    }

    [Fact]
    public async Task Import_FileOverTheSizeLimit_Returns413AndStoresNothing()
    {
        var (template, _) = await SeedStoreAndTemplateAsync();
        var limit = TestOptions.BulkImport().Value.MaxFileBytes;

        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(AuthorizedClient(), new byte[limit + 1], "request-1", template.Id.Value);
        }

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        Assert.Empty(PrivateStore.Keys);
        Assert.Equal(0, await Db.ImportJobs.CountAsync());
    }

    [Fact]
    public async Task Import_FileThatIsNotAWorkbookByName_Returns400()
    {
        var (template, _) = await SeedStoreAndTemplateAsync();

        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(AuthorizedClient(), SmallWorkbook, "request-1", template.Id.Value, "products.txt");
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, await Db.ImportJobs.CountAsync());
    }

    [Fact]
    public async Task Import_WithoutAuthentication_Returns401()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(Factory.CreateClient(), SmallWorkbook, "request-1", TestIds.Next());
        }

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
