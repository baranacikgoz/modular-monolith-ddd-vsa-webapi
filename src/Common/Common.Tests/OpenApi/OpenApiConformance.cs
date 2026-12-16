using System.Collections.Concurrent;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Common.Tests.OpenApi;

/// <summary>
///     The responses of one test host that do not fit the API document. <see cref="BaseIntegrationTest" /> fails the
///     test that caused them, so a change that makes the host answer differently from the document is caught by the
///     tests that already call the endpoint.
/// </summary>
public sealed class OpenApiConformanceLog
{
    private readonly ConcurrentQueue<string> _violations = new();
    private readonly ConcurrentDictionary<string, byte> _checked = new();

    /// <summary>The operations (<c>VERB /path</c>) whose responses were compared with the document so far.</summary>
    public IReadOnlyCollection<string> CheckedOperations => _checked.Keys.ToList();

    internal void Add(string violation)
    {
        _violations.Enqueue(violation);
    }

    internal void MarkChecked(string operation)
    {
        _checked[operation] = 0;
    }

    /// <summary>The violations recorded since the last call.</summary>
    public IReadOnlyList<string> Drain()
    {
        var drained = new List<string>();
        while (_violations.TryDequeue(out var violation))
        {
            drained.Add(violation);
        }

        return drained;
    }
}

/// <summary>Checks every response of the host against the API document once the endpoint has answered.</summary>
internal sealed class OpenApiConformanceStartupFilter(OpenApiConformanceLog log) : IStartupFilter
{
    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
    {
        return app =>
        {
            app.Use(async (context, pipeline) =>
            {
                var original = context.Response.Body;
                var capture = new CaptureStream(original);
                context.Response.Body = capture;

                try
                {
                    await pipeline(context);
                }
                finally
                {
                    context.Response.Body = original;
                }

                await CheckAsync(context, capture);
            });

            next(app);
        };
    }

    private async Task CheckAsync(HttpContext context, CaptureStream capture)
    {
        if (capture.Overflowed || context.GetEndpoint() is not RouteEndpoint { RoutePattern.RawText: { } template })
        {
            return;
        }

        var validator = await OpenApiResponseValidator.SharedAsync();
        var path = OpenApiResponseValidator.DocumentPath(template, context.GetRouteValue("version") as string);
        var method = context.Request.Method;
        var status = context.Response.StatusCode;

        if (!validator.Describes(method, path, status))
        {
            return;
        }

        log.MarkChecked($"{method} {path}");

        var problems = validator.Validate(method, path, status, context.Response.ContentType, capture.Text);
        if (problems.Count > 0)
        {
            log.Add($"{method} {path} answered {status}: {string.Join("; ", problems.Take(5))}");
        }
    }
}

/// <summary>Passes everything to the real response stream and keeps a copy of the first few megabytes.</summary>
internal sealed class CaptureStream(Stream inner) : Stream
{
    private const int Limit = 4 * 1024 * 1024;
    private readonly MemoryStream _copy = new();

    public bool Overflowed { get; private set; }

    public string Text => Encoding.UTF8.GetString(_copy.GetBuffer(), 0, (int)_copy.Length);

    public override bool CanRead => false;
    public override bool CanSeek => false;
    public override bool CanWrite => true;
    public override long Length => throw new NotSupportedException();

    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override void Flush()
    {
        inner.Flush();
    }

    public override Task FlushAsync(CancellationToken cancellationToken)
    {
        return inner.FlushAsync(cancellationToken);
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        Write(buffer.AsSpan(offset, count));
    }

    public override void Write(ReadOnlySpan<byte> buffer)
    {
        Keep(buffer);
        inner.Write(buffer);
    }

    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        return WriteAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();
    }

    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        Keep(buffer.Span);
        return inner.WriteAsync(buffer, cancellationToken);
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        throw new NotSupportedException();
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        throw new NotSupportedException();
    }

    public override void SetLength(long value)
    {
        throw new NotSupportedException();
    }

    private void Keep(ReadOnlySpan<byte> buffer)
    {
        if (_copy.Length + buffer.Length > Limit)
        {
            Overflowed = true;
            return;
        }

        _copy.Write(buffer);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _copy.Dispose();
        }

        base.Dispose(disposing);
    }
}
