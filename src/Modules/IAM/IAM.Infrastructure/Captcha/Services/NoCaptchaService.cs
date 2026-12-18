using Common.Application.Options;
using Common.Domain.ResultMonad;
using IAM.Application.Captcha.Services;
using IAM.Domain.Captcha;
using Microsoft.Extensions.Logging;

namespace IAM.Infrastructure.Captcha.Services;

/// <summary>
///     For a deployment that has no captcha provider (<see cref="CaptchaProvider.None" />). Refuses every token, so
///     a route that the captcha feature flag guards stays closed.
/// </summary>
internal sealed partial class NoCaptchaService(ILogger<NoCaptchaService> logger) : ICaptchaService
{
    public string GetClientKey()
    {
        return string.Empty;
    }

    public Task<Result> ValidateAsync(string captchaToken, CancellationToken cancellationToken)
    {
        LogCaptchaRefused(logger);
        return Task.FromResult(Result.Failure(CaptchaErrors.CaptchaServiceUnavailable));
    }

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "A captcha token was refused: CaptchaOptions:Provider is None while the captcha is switched on.")]
    private static partial void LogCaptchaRefused(ILogger logger);
}
