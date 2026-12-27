using Common.Application.Caching;
using Common.Application.Options;
using Common.Domain.ResultMonad;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.Notifications;
using Microsoft.Extensions.Options;
using Notifications.Application.Email;
using Notifications.Application.Otp;
using Notifications.Application.Quotas;
using Notifications.Infrastructure.Telemetry;

namespace Notifications.Infrastructure.InterModuleRequestHandlers;

public sealed class SendEmailOtpRequestHandler(
    IOtpService otpService,
    IEmailGateway emailGateway,
    ISendQuota quota,
    IOptions<OtpOptions> otpOptionsProvider,
    IOptions<EmailOptions> emailOptionsProvider,
    IOptions<ResxLocalizationOptions> localizationOptionsProvider
) : InterModuleRequestHandler<SendEmailOtpRequest, SendEmailOtpResponse>
{
    public override async Task<SendEmailOtpResponse> HandleAsync(
        SendEmailOtpRequest request,
        CancellationToken cancellationToken)
    {
        var opts = otpOptionsProvider.Value;

        var templates = emailOptionsProvider.Value.Templates.Otp;
        // The application's configured default, not RequestLocalizationOptions: nothing configures that
        // DI-registered instance, so its default culture is the process culture (invariant in a container).
        var fallback = DefaultCultureTemplate.LanguageOf(localizationOptionsProvider.Value.DefaultCulture);
        var language = request.Language ?? fallback;

        if (!templates.TryGetValue(language, out var template)
            && !templates.TryGetValue(fallback, out template))
        {
            throw new InvalidOperationException(
                $"No EmailTemplate configured for language '{language}' or default language '{fallback}'. Add an entry to EmailOptions:Templates:Otp.");
        }

        // Taken before the send, so two requests at once cannot both pass.
        var resendKey = CacheKeys.For.OtpResend(request.Email, request.Purpose, request.ContextId);
        await using var resendPlace = await quota.TryTakeAsync(
            resendKey, limit: 1, TimeSpan.FromSeconds(opts.ResendIntervalSeconds), cancellationToken);
        if (resendPlace is null)
        {
            return new SendEmailOtpResponse(EmailOtpDispatchOutcome.Throttled);
        }

        // Email-only quota, deliberately independent of Purpose/ContextId: the resend guard above is
        // per-context and the IP rate limiter is per-caller, so rotating either gives unlimited real emails
        // to one address. This is the backstop that still holds when that happens.
        var emailQuotaKey = CacheKeys.For.OtpEmailQuota(request.Email);
        await using var emailPlace = await quota.TryTakeAsync(
            emailQuotaKey, opts.MaxSendsPerEmailPerWindow, TimeSpan.FromMinutes(opts.EmailQuotaWindowMinutes), cancellationToken);
        if (emailPlace is null)
        {
            return new SendEmailOtpResponse(EmailOtpDispatchOutcome.Throttled);
        }

        var otp = otpService.Generate();
        await otpService.StoreAsync(
            request.Email,
            otp,
            request.Purpose,
            TimeSpan.FromMinutes(opts.ExpirationInMinutes),
            request.ContextId,
            cancellationToken);

        // Plain Replace, not string.Format: an HTML body legitimately contains braces (inline CSS,
        // JSON-LD) that string.Format would choke on with a FormatException.
        var message = new EmailMessage(
            request.Email,
            template.Subject.Replace("{0}", otp, StringComparison.Ordinal),
            template.HtmlBody.Replace("{0}", otp, StringComparison.Ordinal),
            template.TextBody?.Replace("{0}", otp, StringComparison.Ordinal));
        resendPlace.Keep();
        emailPlace.Keep();
        var sent = await emailGateway.SendAsync(message, cancellationToken).TapFailureAsync(async _ =>
        {
            // A failed send must not lock the user out: the stored-but-undelivered OTP simply expires on its own.
            await resendPlace.GiveBackAsync();
            await emailPlace.GiveBackAsync();
        });

        return new SendEmailOtpResponse(sent
            .Tap(() => NotificationsTelemetry.RecordOtpSent(request.Purpose))
            .Match(
                onSuccess: () => EmailOtpDispatchOutcome.Sent,
                onFailure: error => error.Key == EmailErrors.Throttled.Key
                    ? EmailOtpDispatchOutcome.Throttled
                    : EmailOtpDispatchOutcome.ProviderUnavailable));
    }
}
