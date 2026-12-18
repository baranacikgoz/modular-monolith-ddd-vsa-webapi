using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Common.Application.Jobs;
using Common.IntegrationEvents;
using Common.Tests.Helpers;
using Inventory.Application.BulkAdjustments;
using Inventory.Application.Persistence;
using Inventory.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using BulkAdjustResponse = Inventory.Endpoints.StockLevels.v1.BulkAdjust.Response;

namespace Inventory.Tests.Endpoints.StockLevels;

public class BulkAdjustTests(IntegrationTestWebAppFactory factory) : BulkAdjustIntegrationTest(factory)
{
    private static readonly Uri Route = new("/v1/stock-levels/bulk-adjustments", UriKind.Relative);

    private static readonly byte[] SmallWorkbook = Workbooks.Build([DefaultIdType.Parse("018f2a00-0000-7000-8000-000000000005"), 5]);

    private static async Task<HttpResponseMessage> UploadAsync(
        HttpClient client, byte[] workbook, string clientRequestId, string reason = "Cycle count", string fileName = "adjustments.xlsx")
    {
        using var content = new MultipartFormDataContent();
        using var file = new ByteArrayContent(workbook);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        content.Add(file, "File", fileName);
        using var requestId = new StringContent(clientRequestId);
        using var reasonContent = new StringContent(reason);
        content.Add(requestId, "ClientRequestId");
        content.Add(reasonContent, "Reason");
        return await client.PostAsync(Route, content);
    }

    private async Task<BulkAdjustResponse> ReadJobAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        var job = await response.Content.ReadFromJsonAsync<BulkAdjustResponse>(JsonSerializerOptions);
        Assert.NotNull(job);
        return job;
    }

    [Fact]
    public async Task BulkAdjust_WithAWorkbook_Returns202AndQueuesTheJobWithItsUploadAndOneMessage()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(AuthorizedClient(), SmallWorkbook, "request-1");
        }

        var job = await ReadJobAsync(response);
        Assert.Equal("Queued", job.Status);
        Assert.Equal("adjustments.xlsx", job.FileName);
        Assert.Equal("Cycle count", job.Reason);

        var row = await Db.StockBulkAdjustJobs.AsNoTracking().SingleAsync(j => j.Id == job.JobId);
        Assert.Equal(DefaultUser, row.RequestedBy);
        Assert.Equal("request-1", row.ClientRequestId);
        Assert.Equal(JobStatus.Queued, row.Status);
        Assert.Equal(SmallWorkbook, PrivateStore.Read(row.ObjectKey));

        var queued = (await OutboxEventsAsync()).OfType<StockBulkAdjustRequestedIntegrationEvent>().Single();
        Assert.Equal(job.JobId.Value, queued.JobId);
    }

    [Fact]
    public async Task BulkAdjust_RepeatedClientRequestId_ReturnsTheFirstJobAndQueuesNothingNew()
    {
        var client = AuthorizedClient();

        using var first = await UploadAsync(client, SmallWorkbook, "request-1");
        HttpResponseMessage second;
        using (Act())
        {
            second = await UploadAsync(client, Workbooks.Build([TestIds.Next(), 1]), "request-1");
        }

        Assert.Equal((await ReadJobAsync(first)).JobId, (await ReadJobAsync(second)).JobId);
        Assert.Equal(1, await Db.StockBulkAdjustJobs.CountAsync());
        Assert.Single(PrivateStore.Keys);
        Assert.Single((await OutboxEventsAsync()).OfType<StockBulkAdjustRequestedIntegrationEvent>());
    }

    [Fact]
    public async Task BulkAdjust_WhileAnotherAdjustmentIsActive_ReturnsTheActiveJob()
    {
        var client = AuthorizedClient();

        using var first = await UploadAsync(client, SmallWorkbook, "request-1");
        HttpResponseMessage doubleClick;
        using (Act())
        {
            doubleClick = await UploadAsync(client, SmallWorkbook, "request-2");
        }

        Assert.Equal((await ReadJobAsync(first)).JobId, (await ReadJobAsync(doubleClick)).JobId);
        Assert.Equal(1, await Db.StockBulkAdjustJobs.CountAsync());
    }

    // The next two play a second writer of the same user while the file of this request is being stored: the save then
    // loses on the one active job per user. The other job is there already, finished, and turns active by a bulk update,
    // so the record of the request holds nothing that the endpoint did not write.
    private async Task<StockBulkAdjustJobId> SeedFinishedCompetingJobAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IInventoryDbContext>();
        var job = StockBulkAdjustJob.Queue(
            new StockBulkAdjustJobId(TestIds.Named("competing-bulk-adjust-job")), DefaultUser, TestClock.HostNow(Factory.Services),
            "competing-request", "other.xlsx", "inventory/bulk-adjustments/other.xlsx", "Cycle count");
        db.StockBulkAdjustJobs.Add(job);
        await db.SaveChangesAsync();
        await SetJobStatusAsync(job.Id, JobStatus.Succeeded);
        return job.Id;
    }

    private async Task SetJobStatusAsync(StockBulkAdjustJobId id, JobStatus status)
    {
        using var aside = Aside();
        using var scope = Factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IInventoryDbContext>().StockBulkAdjustJobs
            .Where(j => j.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(j => j.Status, status));
    }

    [Fact]
    public async Task BulkAdjust_AnotherJobQueuedWhileTheFileWasStored_DeletesTheUploadAndAnswersWithThatJob()
    {
        var competing = await SeedFinishedCompetingJobAsync();
        PrivateStore.AfterNextUpload = () => SetJobStatusAsync(competing, JobStatus.Queued);
        var client = AuthorizedClient();

        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(client, SmallWorkbook, "request-1");
        }

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.Equal(competing, (await ReadJobAsync(response)).JobId);
        Assert.Empty(PrivateStore.Keys);
        Assert.Equal([competing], await Db.StockBulkAdjustJobs.AsNoTracking().Select(j => j.Id).ToListAsync());
    }

    [Fact]
    public async Task BulkAdjust_CompetingJobFinishedBeforeItCouldBeRead_DeletesTheUploadAndRefusesAsAlreadyQueued()
    {
        var competing = await SeedFinishedCompetingJobAsync();
        PrivateStore.AfterNextUpload = () => SetJobStatusAsync(competing, JobStatus.Queued);
        PrivateStore.BeforeNextDelete = () => SetJobStatusAsync(competing, JobStatus.Succeeded);
        var client = AuthorizedClient();

        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(client, SmallWorkbook, "request-1");
        }

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("AlreadyQueued", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Empty(PrivateStore.Keys);
    }

    [Fact]
    public async Task BulkAdjust_FileOverTheSizeLimit_Returns413AndStoresNothing()
    {
        var limit = TestInventoryOptions.BulkImport().Value.MaxFileBytes;

        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(AuthorizedClient(), new byte[limit + 1], "request-1");
        }

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        Assert.Empty(PrivateStore.Keys);
        Assert.Equal(0, await Db.StockBulkAdjustJobs.CountAsync());
    }

    [Fact]
    public async Task BulkAdjust_FileThatIsNotAWorkbookByName_Returns400()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(AuthorizedClient(), SmallWorkbook, "request-1", fileName: "adjustments.txt");
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, await Db.StockBulkAdjustJobs.CountAsync());
    }

    [Fact]
    public async Task BulkAdjust_WithoutAReason_Returns400()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(AuthorizedClient(), SmallWorkbook, "request-1", reason: "");
        }

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, await Db.StockBulkAdjustJobs.CountAsync());
    }

    [Fact]
    public async Task BulkAdjust_WithoutAuthentication_Returns401()
    {
        HttpResponseMessage response;
        using (Act())
        {
            response = await UploadAsync(Factory.CreateClient(), SmallWorkbook, "request-1");
        }

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
