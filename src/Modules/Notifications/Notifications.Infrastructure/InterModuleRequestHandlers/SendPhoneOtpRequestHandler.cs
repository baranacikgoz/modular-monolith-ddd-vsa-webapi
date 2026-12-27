using Common.Application.Caching;
using Common.Application.Options;
using Common.Domain.ResultMonad;
using Common.InterModuleRequests.Contracts;
using Common.InterModuleRequests.Notifications;
using Microsoft.Extensions.Options;
using Notifications.Application.Otp;
using Notifications.Application.Quotas;
using Notifications.Application.Sms;
using Notifications.Infrastructure.Telemetry;
using System.Globalization;

namespace Notifications.Infrastructure.InterModuleRequestHandlers;

public sealed class SendPhoneOtpRequestHandler(
    IOtpService otpService,
    ISmsGateway smsGateway,
    ISendQuota quota,
    IOptions<OtpOptions> otpOptionsProvider,
    IOptions<SmsOptions> smsOptionsProvider,
    IOptions<ResxLocalizationOptions> localizationOptionsProvider
) : InterModuleRequestHandler<SendPhoneOtpRequest, SendPhoneOtpResponse>
{
    public override async Task<SendPhoneOtpResponse> HandleAsync(
        SendPhoneOtpRequest request,
        CancellationToken cancellationToken)
    {
        var opts = otpOptionsProvider.Value;

        var templates = smsOptionsProvider.Value.Templates.Otp;
        // The application's configured default, not RequestLocalizationOptions: nothing configures that
        // DI-registered instance, so its default culture is the process culture (invariant in a container).
        var fallback = DefaultCultureTemplate.LanguageOf(localizationOptionsProvider.Value.DefaultCulture);
        var language = request.Language ?? fallback;

        if (!templates.TryGetValue(language, out var template)
            && !templates.TryGetValue(fallback, out template))
        {
            throw new InvalidOperationException(
                $"No SmsTemplate configured for language '{language}' or default language '{fallback}'. Add an entry to SmsOptions:Templates:Otp.");
        }

        // Taken before the send, so two requests at once cannot both pass.
        var resendKey = CacheKeys.For.OtpResend(request.PhoneNumber, request.Purpose, request.ContextId);
        await using var resendPlace = await quota.TryTakeAsync(
            resendKey, limit: 1, TimeSpan.FromSeconds(opts.ResendIntervalSeconds), cancellationToken);
        if (resendPlace is null)
        {
            return new SendPhoneOtpResponse(SmsOtpDispatchOutcome.Throttled);
        }

        // Phone-only quota, deliberately independent of Purpose/ContextId: the resend guard above is
        // per-context and the IP rate limiter is per-caller, so rotating either gives unlimited real SMS
        // to one phone number. This is the backstop that still holds when that happens.
        var phoneQuotaKey = CacheKeys.For.OtpPhoneQuota(request.PhoneNumber);
        await using var phonePlace = await quota.TryTakeAsync(
            phoneQuotaKey, opts.MaxSendsPerPhonePerWindow, TimeSpan.FromMinutes(opts.PhoneQuotaWindowMinutes), cancellationToken);
        if (phonePlace is null)
        {
            return new SendPhoneOtpResponse(SmsOtpDispatchOutcome.Throttled);
        }

        var otp = otpService.Generate();
        await otpService.StoreAsync(
            request.PhoneNumber,
            otp,
            request.Purpose,
            TimeSpan.FromMinutes(opts.ExpirationInMinutes),
            request.ContextId,
            cancellationToken);
        var message = string.Format(CultureInfo.InvariantCulture, template, otp);
        resendPlace.Keep();
        phonePlace.Keep();
        var sent = await smsGateway
            .SendAsync(new SmsMessage(request.PhoneNumber, message, SmsCategory.Transactional), cancellationToken)
            .TapFailureAsync(async _ =>
            {
                // A failed send must not lock the user out: the stored-but-undelivered OTP simply expires on its own.
                await resendPlace.GiveBackAsync();
                await phonePlace.GiveBackAsync();
            });

        return new SendPhoneOtpResponse(sent
            .Tap(() => NotificationsTelemetry.RecordOtpSent(request.Purpose))
            .Match(
                onSuccess: () => SmsOtpDispatchOutcome.Sent,
                onFailure: error => error.Key == SmsErrors.Throttled.Key
                    ? SmsOtpDispatchOutcome.Throttled
                    : SmsOtpDispatchOutcome.ProviderUnavailable));
    }
}
