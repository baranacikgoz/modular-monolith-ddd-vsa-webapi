using Common.Domain.Outbound;
using Common.Domain.ResultMonad;

namespace IAM.Application.Captcha.Services;

[Outbound(OutboundKind.Calls)]
public interface ICaptchaService
{
    [StaysInProcess("Reads the site key from the configuration.")]
#pragma warning disable CA1024 // The mark above makes the analyzer ask for a property; the method stays as its callers know it.
    string GetClientKey();
#pragma warning restore CA1024
    Task<Result> ValidateAsync(string captchaToken, CancellationToken cancellationToken);
}
