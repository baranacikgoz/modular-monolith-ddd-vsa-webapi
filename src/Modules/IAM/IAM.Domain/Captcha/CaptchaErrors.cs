using System.Net;
using Common.Domain.ResultMonad;

namespace IAM.Domain.Captcha;

public static class CaptchaErrors
{
    /// <summary>The token could not be checked. The captcha provider failed or there is none, the caller did nothing wrong.</summary>
    public static readonly Error CaptchaServiceUnavailable =
        new() { Key = nameof(CaptchaServiceUnavailable), StatusCode = HttpStatusCode.BadGateway };

    public static readonly Error NotHuman = new() { Key = nameof(NotHuman) };
}
