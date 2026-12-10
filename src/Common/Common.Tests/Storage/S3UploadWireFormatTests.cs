using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using Amazon.Runtime;
using Amazon.S3;
using Common.Application.Options;
using Common.Application.Storage;
using Common.Infrastructure.Storage;
using Microsoft.Extensions.Options;
using Xunit;

#pragma warning disable CA1515, CA1707

namespace Common.Tests.Storage;

/// <summary>
///     Captures the PUT the production client configuration (<c>Setup.CreateS3Client</c>) really sends over plain
///     HTTP. Self-hosted engines such as the SeaweedFS 3.x image the dev cluster runs store an <c>aws-chunked</c>
///     body as received (chunk headers and signatures included, <c>Content-Encoding: aws-chunked</c> kept as object
///     metadata), which makes every uploaded image unreadable in a browser. LocalStack
///     (<see cref="S3ObjectStoreIntegrationTests" />) decodes that framing itself, so only the wire format
///     catches it.
/// </summary>
public sealed class S3UploadWireFormatTests
{
    [Fact]
    public async Task PublicStore_UploadOverHttp_SendsTheFileBytesWithoutAwsChunkedFraming()
    {
        var port = GetFreeTcpPort();
        using var listener = new HttpListener();
        listener.Prefixes.Add($"http://127.0.0.1:{port}/");
        listener.Start();
#pragma warning disable CA2025 // awaited through Task.WhenAll below, before the listener's using scope ends
        var captured = CaptureFirstPutAsync(listener);
#pragma warning restore CA2025

        var options = CreateOptions($"http://127.0.0.1:{port}");
        using var s3Client = Common.Infrastructure.Storage.Setup.CreateS3Client(options);
        var store = new S3PublicObjectStore(s3Client, Options.Create(options));
        var content = new byte[64 * 1024 + 17];
        RandomNumberGenerator.Fill(content);

        var upload = store.UploadAsync(
            new UploadObjectRequest($"catalog/{Guid.NewGuid()}/image.jpg", new MemoryStream(content), "image/jpeg"),
            CancellationToken.None);
        await Task.WhenAll(captured, upload);

        var request = await captured;
        Assert.DoesNotContain("aws-chunked", request.ContentEncoding ?? string.Empty, StringComparison.Ordinal);
        Assert.DoesNotContain("STREAMING", request.ContentSha256 ?? string.Empty, StringComparison.Ordinal);
        Assert.Equal(content, request.Body);
    }

    /// <summary>
    ///     Cloudflare R2 answers <c>CreateMultipartUpload</c> with <c>400 UnsupportedChecksumType</c> when it carries
    ///     <c>x-amz-checksum-type: FULL_OBJECT</c>, which the SDK sends by default when the upload names no checksum
    ///     algorithm. LocalStack accepts it, so only the request itself shows the difference.
    /// </summary>
    [Fact]
    public async Task PublicStore_MultipartUpload_DoesNotAskForAFullObjectChecksum()
    {
        var port = GetFreeTcpPort();
        using var listener = new HttpListener();
        listener.Prefixes.Add($"http://127.0.0.1:{port}/");
        listener.Start();
        var requests = new ConcurrentQueue<CapturedRequest>();
#pragma warning disable CA2025 // awaited in the finally block below, before the listener's using scope ends
        var serving = ServeMultipartUploadAsync(listener, requests);
#pragma warning restore CA2025

        var options = CreateOptions($"http://127.0.0.1:{port}");
        using var s3Client = Common.Infrastructure.Storage.Setup.CreateS3Client(options);
        var store = new S3PublicObjectStore(s3Client, Options.Create(options));
        var content = new byte[(options.MultipartThresholdMB + 1) * 1024 * 1024];
        RandomNumberGenerator.Fill(content);

        try
        {
            await store.UploadAsync(
                new UploadObjectRequest($"catalog/{Guid.NewGuid()}/big.bin", new MemoryStream(content), "application/octet-stream"),
                CancellationToken.None);
        }
        finally
        {
            listener.Stop();
            await serving;
        }

        var create = Assert.Single(requests, r => r.Method == "POST" && r.Query.Contains("uploads", StringComparison.Ordinal));
        Assert.NotEqual("FULL_OBJECT", create.ChecksumType);
    }

    private static async Task ServeMultipartUploadAsync(HttpListener listener, ConcurrentQueue<CapturedRequest> requests)
    {
        var handlers = new List<Task>();
        while (listener.IsListening)
        {
            HttpListenerContext context;
            try
            {
                context = await listener.GetContextAsync();
            }
            catch (HttpListenerException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }

            handlers.Add(AnswerMultipartRequestAsync(context, requests));
        }

        await Task.WhenAll(handlers);
    }

    private static async Task AnswerMultipartRequestAsync(HttpListenerContext context, ConcurrentQueue<CapturedRequest> requests)
    {
        const string ns = "http://s3.amazonaws.com/doc/2006-03-01/";
        var request = context.Request;
        await request.InputStream.CopyToAsync(Stream.Null);
        var query = request.Url!.Query;
        requests.Enqueue(new CapturedRequest(request.HttpMethod, query, request.Headers["x-amz-checksum-type"]));

        string? answer = null;
        if (request.HttpMethod == "POST" && query.Contains("uploads", StringComparison.Ordinal))
        {
            answer = $"<InitiateMultipartUploadResult xmlns=\"{ns}\"><Bucket>b</Bucket><Key>k</Key><UploadId>u1</UploadId></InitiateMultipartUploadResult>";
        }
        else if (request.HttpMethod == "POST" && query.Contains("uploadId", StringComparison.Ordinal))
        {
            answer = $"<CompleteMultipartUploadResult xmlns=\"{ns}\"><Location>http://storage/b/k</Location><Bucket>b</Bucket><Key>k</Key><ETag>\"etag-3\"</ETag></CompleteMultipartUploadResult>";
        }

        context.Response.StatusCode = (int)HttpStatusCode.OK;
        if (request.HttpMethod == "PUT")
        {
            context.Response.Headers["ETag"] = "\"part\"";
        }

        if (answer is not null)
        {
            context.Response.ContentType = "application/xml";
            await context.Response.OutputStream.WriteAsync(Encoding.UTF8.GetBytes(answer));
        }

        context.Response.Close();
    }

    private static async Task<CapturedPut> CaptureFirstPutAsync(HttpListener listener)
    {
        var context = await listener.GetContextAsync();
        using var buffer = new MemoryStream();
        await context.Request.InputStream.CopyToAsync(buffer);

        var captured = new CapturedPut(
            context.Request.Headers["Content-Encoding"],
            context.Request.Headers["x-amz-content-sha256"],
            buffer.ToArray());

        context.Response.StatusCode = (int)HttpStatusCode.OK;
        context.Response.Headers["ETag"] = "\"d41d8cd98f00b204e9800998ecf8427e\"";
        context.Response.Close();
        return captured;
    }

    private static int GetFreeTcpPort()
    {
        using var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        return ((IPEndPoint)probe.LocalEndpoint).Port;
    }

    private static ObjectStorageOptions CreateOptions(string serviceUrl)
    {
        return new ObjectStorageOptions
        {
            ServiceUrl = serviceUrl,
            Region = "us-east-1",
            AccessKey = "test",
            SecretKey = "test",
            ForcePathStyle = true,
            PublicBucketName = "test-public-bucket",
            PublicBaseUrl = "https://cdn.example.internal",
            PrivateBucketName = "test-private-bucket",
            PresignedUploadExpirationMinutes = 15,
            PresignedDownloadExpirationMinutes = 15,
            MaxErrorRetry = 0,
            RetryMode = ObjectStorageRetryMode.Standard,
            AttemptTimeoutSeconds = 30,
            MultipartThresholdMB = 16,
            CircuitBreakerFailureRatio = 0.9,
            CircuitBreakerMinimumThroughput = 100,
            CircuitBreakerSamplingDurationSeconds = 30,
            CircuitBreakerBreakDurationSeconds = 5,
            DeleteBatchSize = 1000,
            TransientErrorStatusCodeThreshold = 500,
            AdditionalTransientStatusCodes = [429]
        };
    }

    private sealed record CapturedPut(string? ContentEncoding, string? ContentSha256, byte[] Body);

    private sealed record CapturedRequest(string Method, string Query, string? ChecksumType);
}
