using Common.Application.Validation;
using FluentValidation;

namespace Common.Application.Options;

public enum PushProvider
{
    /// <summary>No-op, logs instead of sending. Non-production only.</summary>
    Dummy,
    Firebase,

    /// <summary>The deployment offers no push: every send is refused.</summary>
    None
}

/// <summary>The push provider, the Firebase service account and templates.</summary>
public class PushOptions
{
    /// <summary>"Dummy" (non-production only, no-op), "Firebase" or "None" (no push at all).</summary>
    public required PushProvider Provider { get; set; }

    /// <summary>Google service-account credentials for FCM. Required when Provider is Firebase.</summary>
    public FirebaseServiceAccountOptions? ServiceAccount { get; set; }

    /// <summary>Timeout for a single FCM multicast send call.</summary>
    public required int SendTimeoutSeconds { get; set; }

    public required PushTemplatesOptions Templates { get; set; }
}

public sealed record PushTemplate(string Title, string Body);

/// <summary>Future push kinds (e.g. OrderReady) get added here as sibling language-code dictionaries.</summary>
public class PushTemplatesOptions
{
    /// <summary>Language code (e.g. "en", "tr") -> template shown for every <see cref="Common.InterModuleRequests.Notifications.SecurityAlertType" />.</summary>
    public Dictionary<string, PushTemplate> SecurityAlert { get; } = [];
}

/// <summary>
/// Typed mirror of a Google service-account JSON key. Kept as a nested object (not an escaped JSON
/// string) so it round-trips through Vault's native-JSON config delivery without needing the
/// PrivateKey's embedded newlines escaped.
/// </summary>
public class FirebaseServiceAccountOptions
{
    public string? Type { get; set; }
    public string? ProjectId { get; set; }
    public string? PrivateKeyId { get; set; }
    [SecretSetting]
    public string? PrivateKey { get; set; }
    public string? ClientEmail { get; set; }
    public string? ClientId { get; set; }
    public string? TokenUri { get; set; }
}

public class PushOptionsValidator : CustomValidator<PushOptions>
{
    public PushOptionsValidator()
    {
        RuleFor(o => o.Templates.SecurityAlert)
            .NotEmpty()
            .WithMessage("Templates.SecurityAlert must contain at least one entry.");

        RuleForEach(o => o.Templates.SecurityAlert)
            .Must(kv => !string.IsNullOrWhiteSpace(kv.Value.Title) && !string.IsNullOrWhiteSpace(kv.Value.Body))
            .WithMessage("Each Templates.SecurityAlert entry must have a non-empty Title and Body.");

        // DummyPushGateway is a no-op: pushes are generated but never reach the device. In
        // Production that silently bricks every push flow, so fail fast until Provider is switched
        // to Firebase (with real credentials) or None.
        RuleFor(o => o.Provider)
            .Must((_, provider, context) => !context.IsProduction() || provider != PushProvider.Dummy)
            .WithMessage(
                $"{nameof(PushOptions)}.{nameof(PushOptions.Provider)} is 'Dummy' in Production. Dummy push gateway is a " +
                "no-op: notifications would never reach devices. " +
                $"Set {nameof(PushOptions.Provider)} to 'Firebase' (with real credentials), or to 'None' " +
                "if this deployment offers no push, before deploying.");

        When(o => o.Provider == PushProvider.Firebase, () =>
        {
            RuleFor(o => o.ServiceAccount)
                .NotNull()
                .WithMessage("ServiceAccount must not be null when Provider is Firebase.");

            When(o => o.ServiceAccount is not null, () =>
            {
                RuleFor(o => o.ServiceAccount!.ProjectId)
                    .NotEmpty()
                    .WithMessage("ServiceAccount.ProjectId must not be empty when Provider is Firebase.");

                RuleFor(o => o.ServiceAccount!.PrivateKey)
                    .NotEmpty()
                    .WithMessage("ServiceAccount.PrivateKey must not be empty when Provider is Firebase.");

                RuleFor(o => o.ServiceAccount!.ClientEmail)
                    .NotEmpty()
                    .WithMessage("ServiceAccount.ClientEmail must not be empty when Provider is Firebase.");
            });

            RuleFor(o => o.SendTimeoutSeconds)
                .GreaterThan(0)
                .WithMessage("SendTimeoutSeconds must be greater than 0.");
        });
    }
}
