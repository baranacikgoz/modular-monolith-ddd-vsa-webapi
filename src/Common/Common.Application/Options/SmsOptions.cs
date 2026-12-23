using Common.Application.Validation;
using FluentValidation;

namespace Common.Application.Options;

public enum SmsProvider
{
    /// <summary>No-op, logs instead of sending. Non-production only.</summary>
    Dummy,
    NetGsm,

    /// <summary>The deployment offers no SMS: every send is refused.</summary>
    None
}

/// <summary>The SMS provider, its credentials, timeouts, caps and templates.</summary>
public class SmsOptions
{
    /// <summary>"Dummy" (non-production only, no-op), "NetGsm" or "None" (no SMS at all).</summary>
    public required SmsProvider Provider { get; set; }

    /// <summary>NetGSM REST API base URL, e.g. https://api.netgsm.com.tr. Required when Provider is NetGsm.</summary>
    public string? BaseUrl { get; set; }

    /// <summary>NetGSM account user code. Required when Provider is NetGsm.</summary>
    [SecretSetting]
    public string? UserCode { get; set; }

    /// <summary>NetGSM account password. Required when Provider is NetGsm.</summary>
    [SecretSetting]
    public string? Password { get; set; }

    /// <summary>Approved NetGSM sender header (msgheader). Required when Provider is NetGsm.</summary>
    public string? MsgHeader { get; set; }

    /// <summary>Optional NetGSM "appname" parameter, surfaced in their delivery reports.</summary>
    public string? AppName { get; set; }

    /// <summary>Per-attempt timeout for the resilient HTTP client calling the SMS provider.</summary>
    public required int AttemptTimeoutSeconds { get; set; }

    /// <summary>Total timeout across all retry attempts for a single send call.</summary>
    public required int TotalRequestTimeoutSeconds { get; set; }

    /// <summary>
    /// Max retry attempts for the resilient HTTP client. Kept low (ideally 0-1): an SMS send is
    /// non-idempotent, so a retried request that actually delivered means a duplicate SMS.
    /// </summary>
    public required int? MaxRetryAttempts { get; set; }

    /// <summary>Max SMS sends per phone number per day, enforced by ThrottledSmsGateway.</summary>
    public required int MaxPerPhoneNumberPerDay { get; set; }

    /// <summary>Max SMS sends across all phone numbers per day, enforced by ThrottledSmsGateway.</summary>
    public required int MaxPerDay { get; set; }

    /// <summary>
    /// TTL for ThrottledSmsGateway's per-day counters. The counter key buckets by UTC day, so this must
    /// stay above 24h or a bucket could expire before its day ends.
    /// </summary>
    public required int ThrottleCounterTtlHours { get; set; }

    public required SmsTemplatesOptions Templates { get; set; }
}

/// <summary>Future templates (e.g. OrderConfirmed) get added here as sibling language-code dictionaries.</summary>
public class SmsTemplatesOptions
{
    /// <summary>Language code (e.g. "en", "tr") -> template. Must contain "{0}" as the OTP placeholder.</summary>
    public Dictionary<string, string> Otp { get; } = [];

    /// <summary>
    ///     Language code (e.g. "en", "tr") -> text of a critical alert. "{0}" is the title of the alert and must be there, "{1}"
    ///     its message: leaving the message out keeps the SMS short.
    /// </summary>
    public Dictionary<string, string> CriticalAlert { get; } = [];
}

public class SmsOptionsValidator : CustomValidator<SmsOptions>
{
    public SmsOptionsValidator()
    {
        RuleFor(o => o.Templates.Otp)
            .NotEmpty()
            .WithMessage("Templates.Otp must contain at least one entry.");

        RuleForEach(o => o.Templates.Otp)
            .Must(kv => kv.Value.Contains("{0}", StringComparison.Ordinal))
            .WithMessage("Each Templates.Otp value must contain '{0}' as the OTP placeholder.");

        RuleFor(o => o.Templates.CriticalAlert)
            .NotEmpty()
            .WithMessage("Templates.CriticalAlert must contain at least one entry.");

        RuleForEach(o => o.Templates.CriticalAlert)
            .Must(kv => kv.Value.Contains("{0}", StringComparison.Ordinal))
            .WithMessage("Each Templates.CriticalAlert value must contain '{0}' as the title placeholder.");

        RuleFor(o => o.ThrottleCounterTtlHours)
            .GreaterThanOrEqualTo(24)
            .WithMessage("ThrottleCounterTtlHours must be at least 24.");

        // DummySmsGateway is a no-op: OTPs and notifications are generated but never reach the user.
        // In Production that silently bricks every SMS flow, so fail fast until Provider is switched
        // to NetGsm (with real credentials) or None.
        RuleFor(o => o.Provider)
            .Must((_, provider, context) => !context.IsProduction() || provider != SmsProvider.Dummy)
            .WithMessage(
                $"{nameof(SmsOptions)}.{nameof(SmsOptions.Provider)} is 'Dummy' in Production. Dummy SMS gateway is a no-op" +
                ": OTPs and notifications would never reach users. " +
                $"Set {nameof(SmsOptions.Provider)} to 'NetGsm' (with real credentials), or to 'None' " +
                "if this deployment offers no SMS, before deploying.");

        When(o => o.Provider == SmsProvider.NetGsm, () =>
        {
            RuleFor(o => o.BaseUrl)
                .NotEmpty()
                .WithMessage("BaseUrl must not be empty when Provider is NetGsm.")
                .Must(x => Uri.TryCreate(x, UriKind.Absolute, out _))
                .WithMessage("BaseUrl must be a valid URL.");

            RuleFor(o => o.UserCode)
                .NotEmpty()
                .WithMessage("UserCode must not be empty when Provider is NetGsm.");

            RuleFor(o => o.Password)
                .NotEmpty()
                .WithMessage("Password must not be empty when Provider is NetGsm.");

            RuleFor(o => o.MsgHeader)
                .NotEmpty()
                .WithMessage("MsgHeader must not be empty when Provider is NetGsm.");

            RuleFor(o => o.AttemptTimeoutSeconds)
                .GreaterThan(0)
                .WithMessage("AttemptTimeoutSeconds must be greater than 0.");

            RuleFor(o => o.TotalRequestTimeoutSeconds)
                .GreaterThanOrEqualTo(o => o.AttemptTimeoutSeconds)
                .WithMessage("TotalRequestTimeoutSeconds must be greater than or equal to AttemptTimeoutSeconds.");

            RuleFor(o => o.MaxRetryAttempts)
                .NotNull()
                .WithMessage("MaxRetryAttempts is required when Provider is NetGsm.")
                .GreaterThanOrEqualTo(0)
                .WithMessage("MaxRetryAttempts must be greater than or equal to 0.");

            RuleFor(o => o.MaxPerPhoneNumberPerDay)
                .GreaterThan(0)
                .WithMessage("MaxPerPhoneNumberPerDay must be greater than 0.");

            RuleFor(o => o.MaxPerDay)
                .GreaterThan(0)
                .WithMessage("MaxPerDay must be greater than 0.");
        });
    }
}
