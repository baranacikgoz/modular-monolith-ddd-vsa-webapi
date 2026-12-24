using System.Net;
using System.Text;
using Common.Application.Options;
using Common.Tests.Helpers;
using IAM.Domain.Captcha;
using IAM.Infrastructure.Captcha.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace IAM.Tests.Captcha;

public sealed class ReCaptchaServiceTests
{
    [Theory]
    [MemberData(nameof(PipelineRejections.Names), MemberType = typeof(PipelineRejections))]
    public async Task ValidateAsync_ThePipelineGivesUp_ReturnsServiceUnavailable(string thrown)
    {
        using var google = new StubGoogle(_ => Task.FromException<HttpResponseMessage>(PipelineRejections.Named(thrown)));

        var result = await google.Service.ValidateAsync("token", TestContext.Current.CancellationToken);

        Assert.Equal(CaptchaErrors.CaptchaServiceUnavailable, result.Error);
    }

    [Fact]
    public async Task ValidateAsync_TheConnectionFails_ReturnsServiceUnavailable()
    {
        using var google = new StubGoogle(_ => Task.FromException<HttpResponseMessage>(new HttpRequestException("connection reset")));

        var result = await google.Service.ValidateAsync("token", TestContext.Current.CancellationToken);

        Assert.Equal(CaptchaErrors.CaptchaServiceUnavailable, result.Error);
    }

    [Fact]
    public async Task ValidateAsync_TheClientItselfTimesOut_ReturnsServiceUnavailable()
    {
        using var google = new StubGoogle(_ => Task.FromException<HttpResponseMessage>(new TaskCanceledException("timed out")));

        var result = await google.Service.ValidateAsync("token", TestContext.Current.CancellationToken);

        Assert.Equal(CaptchaErrors.CaptchaServiceUnavailable, result.Error);
    }

    [Fact]
    public async Task ValidateAsync_TheCallerCancels_IsNotReportedAsServiceUnavailable()
    {
        using var caller = new CancellationTokenSource();
        using var google = new StubGoogle(async cancellationToken =>
        {
            await caller.CancelAsync();
            cancellationToken.ThrowIfCancellationRequested();
            return Answer("""{ "success": true, "score": 0.9 }""");
        });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => google.Service.ValidateAsync("token", caller.Token));
    }

    [Fact]
    public async Task ValidateAsync_GoogleAcceptsTheToken_Succeeds()
    {
        using var google = new StubGoogle(_ => Task.FromResult(Answer("""{ "success": true, "score": 0.9 }""")));

        var result = await google.Service.ValidateAsync("token", TestContext.Current.CancellationToken);

        Assert.False(result.IsFailure);
    }

    private static HttpResponseMessage Answer(string body) =>
        new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private sealed class StubGoogle : HttpMessageHandler
    {
        private readonly Func<CancellationToken, Task<HttpResponseMessage>> _answer;
        private readonly HttpClient _client;

        public StubGoogle(Func<CancellationToken, Task<HttpResponseMessage>> answer)
        {
            _answer = answer;
            _client = new HttpClient(this, disposeHandler: false) { BaseAddress = new Uri("https://captcha.test/") };
            Service = new ReCaptchaService(
                _client,
                Options.Create(new CaptchaOptions
                {
                    Provider = CaptchaProvider.ReCaptcha,
                    BaseUrl = "https://captcha.test",
                    CaptchaEndpoint = "siteverify",
                    ClientKey = "clientKey",
                    SecretKey = "secretKey",
                    ScoreThreshold = 0.5,
                    AttemptTimeoutSeconds = 5,
                    TotalRequestTimeoutSeconds = 15
                }),
                NullLogger<ReCaptchaService>.Instance);
        }

        public ReCaptchaService Service { get; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            _answer(cancellationToken);

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _client.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
