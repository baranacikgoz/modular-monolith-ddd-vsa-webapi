using System.Net;
using System.Text.Json;
using Common.Application.Localization.Resources;
using Common.Application.Options;
using Common.Domain.ResultMonad;
using Common.Infrastructure.Resiliency;
using EntityFramework.Exceptions.Common;
using Host.Middlewares;
using MassTransit;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace Host.Tests;

// Most tests are pure unit tests for GlobalExceptionHandlingMiddleware: no host, no DB. A capturing logger records
// the level of every entry, so a client mistake (4xx) can be told apart from a server fault (5xx). The shape of the
// body comes from the host's problem details setup, so that test boots a host and the class is in the "Host" collection.
[Collection("Host")]
public class GlobalExceptionHandlingMiddlewareTests
{
    private const string ThrowingPath = "/unhandled-exception-probe";
    private const string ExceptionMessage = "A detail no client may see.";

    /// <summary>Adds, behind the application's own pipeline, a path that throws.</summary>
    private sealed class ThrowingPathStartupFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
        {
            return app =>
            {
                next(app);
                app.Use((context, rest) => context.Request.Path == ThrowingPath
                    ? throw new InvalidOperationException(ExceptionMessage)
                    : rest(context));
            };
        }
    }

    private sealed class ThrowingHostFactory : HostTestFactory
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);
            builder.ConfigureTestServices(services => services.AddSingleton<IStartupFilter, ThrowingPathStartupFilter>());
        }
    }

    [Fact]
    public async Task Request_ThatEndsInAnUnhandledException_IsAnsweredWithTheEnvelopeOfAFailedResult()
    {
        await using var factory = new ThrowingHostFactory();
        factory.WithModules("Products");
        await factory.InitializeAsync();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync(new Uri(ThrowingPath, UriKind.Relative), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.DoesNotContain(ExceptionMessage, content, StringComparison.Ordinal);
        using var document = JsonDocument.Parse(content);
        var problem = document.RootElement;
        var traceId = problem.GetProperty("traceId").GetString();
        // The id of the trace, under which the logs and spans of the request are found.
        Assert.Matches("^[0-9a-f]{32}$", traceId);
        Assert.Equal(500, problem.GetProperty("status").GetInt32());
        Assert.StartsWith("Beklenmeyen bir hata oluştu.", problem.GetProperty("title").GetString(), StringComparison.Ordinal);
        Assert.Contains(traceId!, problem.GetProperty("title").GetString(), StringComparison.Ordinal);
        Assert.Equal("InternalServerError", problem.GetProperty("errorKey").GetString());
        Assert.Equal(JsonValueKind.Object, problem.GetProperty("errors").ValueKind);
        Assert.Equal(factory.Services.GetRequiredService<IHostEnvironment>().EnvironmentName,
            problem.GetProperty("environment").GetString());
        Assert.Equal($"GET {ThrowingPath}", problem.GetProperty("instance").GetString());
    }

    private sealed class CapturingLogger : ILogger<GlobalExceptionHandlingMiddleware>
    {
        public List<LogLevel> Levels { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
        {
            return null;
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Levels.Add(logLevel);
        }
    }

    private const int RetryAfterSeconds = 2;

    private static async Task<(CapturingLogger Logger, int StatusCode, HttpResponse Response)> InvokeAsync(Exception thrown)
    {
        var logger = new CapturingLogger();
        var middleware = new GlobalExceptionHandlingMiddleware(
            Substitute.For<IProblemDetailsService>(),
            logger,
            Substitute.For<IResxLocalizer>(),
            Options.Create(new InterModuleRequestOptions
            {
                TimeoutSeconds = 10,
                Timeouts = [],
                HandlerPrefetchCount = 32,
                HandlerConcurrentMessageLimit = 32,
                DependencyUnavailableRetryAfterSeconds = RetryAfterSeconds
            }));
        await using var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton(Substitute.For<IStringLocalizer<ResxLocalizer>>())
            .AddSingleton(Substitute.For<IWebHostEnvironment>())
            .BuildServiceProvider();
        var context = new DefaultHttpContext { RequestServices = services };

        await middleware.InvokeAsync(context, _ => throw thrown);

        return (logger, context.Response.StatusCode, context.Response);
    }

    public static TheoryData<Exception, int> ClientErrors()
    {
        return new TheoryData<Exception, int>
        {
            { new BadHttpRequestException("malformed"), StatusCodes.Status400BadRequest },
            { new UniqueConstraintException(), StatusCodes.Status409Conflict },
            { new MaxLengthExceededException(), StatusCodes.Status400BadRequest },
        };
    }

    [Theory]
    [MemberData(nameof(ClientErrors))]
    public async Task InvokeAsync_ClientError_LogsWarningNotError(Exception thrown, int expectedStatusCode)
    {
        var (logger, statusCode, _) = await InvokeAsync(thrown);

        Assert.Equal(expectedStatusCode, statusCode);
        Assert.Equal([LogLevel.Warning], logger.Levels);
    }

    // Endpoint awaiting another module's answer (IInterModuleRequestClient) and the request times out: the caller
    // did nothing wrong and the dependency may recover, so 503 with a Retry-After hint.
    [Fact]
    public async Task InvokeAsync_InterModuleRequestTimeout_Returns503WithRetryAfter()
    {
        var (logger, statusCode, response) = await InvokeAsync(new RequestTimeoutException("request-id"));

        Assert.Equal(StatusCodes.Status503ServiceUnavailable, statusCode);
        Assert.Equal(RetryAfterSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture), response.Headers.RetryAfter.ToString());
        Assert.Equal([LogLevel.Error], logger.Levels);
    }

    // The other module answered with a fault (its handler threw): the dependency is up but failed, and a retry most
    // likely fails the same way (a deterministic bug), so 502 and no Retry-After invitation.
    [Fact]
    public async Task InvokeAsync_InterModuleRequestFault_Returns502WithoutRetryAfter()
    {
        var (logger, statusCode, response) = await InvokeAsync(
            new RequestFaultException("GetProductRequest", Substitute.For<Fault>()));

        Assert.Equal(StatusCodes.Status502BadGateway, statusCode);
        Assert.False(response.Headers.ContainsKey("Retry-After"));
        Assert.Equal([LogLevel.Error], logger.Levels);
    }

    // The module that asked the third party names the error, so the status is the one of that error.
    [Fact]
    public async Task InvokeAsync_DependencyOutage_AnswersWithTheErrorOfTheOutage()
    {
        var answer = new Error { Key = "ProviderUnavailable", StatusCode = HttpStatusCode.BadGateway };

        var (logger, statusCode, response) = await InvokeAsync(
            new DependencyOutageException(answer, new TimeoutException("no answer in time")));

        Assert.Equal(StatusCodes.Status502BadGateway, statusCode);
        Assert.False(response.Headers.ContainsKey("Retry-After"));
        Assert.Equal([LogLevel.Error], logger.Levels);
    }

    [Fact]
    public async Task InvokeAsync_UnhandledException_LogsError()
    {
        var (logger, statusCode, _) = await InvokeAsync(new InvalidOperationException("boom"));

        Assert.Equal(StatusCodes.Status500InternalServerError, statusCode);
        Assert.Equal([LogLevel.Error], logger.Levels);
    }
}
