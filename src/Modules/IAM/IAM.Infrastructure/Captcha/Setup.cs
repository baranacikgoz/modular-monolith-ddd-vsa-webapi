using Common.Application.Options;
using Common.Infrastructure.Resiliency;
using IAM.Application.Captcha.Services;
using IAM.Infrastructure.Captcha.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IAM.Infrastructure.Captcha;

public static class Setup
{
    public static IServiceCollection AddCaptchaInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        var captchaOptions = configuration.GetSection(nameof(CaptchaOptions)).Get<CaptchaOptions>()
            ?? throw new InvalidOperationException($"Configuration for {nameof(CaptchaOptions)} is null.");

        return captchaOptions.Provider switch
        {
            CaptchaProvider.Dummy => services.AddSingleton<ICaptchaService, DummyCaptchaService>(),
            CaptchaProvider.None => services.AddSingleton<ICaptchaService, NoCaptchaService>(),
            CaptchaProvider.ReCaptcha => services.AddReCaptcha(captchaOptions),
            _ => throw new ArgumentOutOfRangeException(nameof(configuration), captchaOptions.Provider, "Unknown CaptchaProvider.")
        };
    }

    private static IServiceCollection AddReCaptcha(this IServiceCollection services, CaptchaOptions captchaOptions)
    {
        services.AddResilientHttpClient<ICaptchaService, ReCaptchaService>(
            httpClient =>
            {
                // Trailing slash is REQUIRED: HttpClient drops the last BaseAddress segment
                // when combining with a relative URI otherwise.
#pragma warning disable S1075
                httpClient.BaseAddress = new Uri(captchaOptions.BaseUrl.TrimEnd('/') + '/');
#pragma warning restore S1075
            },
            resilience =>
            {
                // reCAPTCHA is a fast API: tighten timeouts.
                resilience.AttemptTimeout.Timeout = TimeSpan.FromSeconds(captchaOptions.AttemptTimeoutSeconds);
                resilience.TotalRequestTimeout.Timeout =
                    TimeSpan.FromSeconds(captchaOptions.TotalRequestTimeoutSeconds);
            });

        return services;
    }
}
