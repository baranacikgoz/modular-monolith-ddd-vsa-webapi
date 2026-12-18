using Common.Application.Validation;
using FluentValidation;

namespace Common.Application.Options;

/// <summary>The outbox processor: on or off, batch size, polling, lease, backoff, publish concurrency and cleanup.</summary>
public class OutboxOptions
{
    public required int PollIntervalMs { get; set; }
    public required int BatchSize { get; set; }
    /// <summary>
    /// Failed publishes after which a message is marked permanently failed and never retried. Every failed
    /// attempt costs up to <see cref="PublishTimeoutMs"/> plus a full-jitter exponential backoff (uniform in
    /// [0, min(<see cref="MaxBackoffSeconds"/>, 2^failures * <see cref="BaseBackoffSeconds"/>))), so the budget
    /// is a time window, not a fixed delay. With the shipped defaults 10 attempts outlast a broker outage of
    /// about 6 minutes with 99 percent probability (median about 16 minutes), while 5 attempts give up after
    /// about 1 minute. Lowering it turns a broker restart into permanently failed messages.
    /// </summary>
    public required int MaxRetryCount { get; set; }
    public required bool IsProcessor { get; set; }

    public required int BaseBackoffSeconds { get; set; }
    public required int MaxBackoffSeconds { get; set; }

    // Per-publish cancellation budget and claim-lease duration for the lease-claim pattern:
    // see the comment above OutboxProcessor.ProcessBatchAsync's claim query for the full rationale.
    public required int PublishTimeoutMs { get; set; }
    public required int ClaimLeaseSeconds { get; set; }
    public required int MaxConsecutiveFailures { get; set; }

    // Publishes of one claimed batch run in parallel up to this many at once.
    public required int PublishConcurrency { get; set; }

    public required int LagThresholdMinutes { get; set; }
    public required string MetricsCronSchedule { get; set; }

    public required OutboxCleanupSettings Cleanup { get; set; }
}

public class OutboxCleanupSettings
{
    public required bool? Enabled { get; set; }
    public required int RetentionDays { get; set; }
    public required int BatchSize { get; set; }
    public required string CronSchedule { get; set; }
}

public class OutboxCleanupSettingsValidator : CustomValidator<OutboxCleanupSettings>
{
    public OutboxCleanupSettingsValidator()
    {
        RuleFor(x => x.Enabled)
            .NotNull()
            .WithMessage("Enabled is required.");

        RuleFor(x => x.RetentionDays)
            .GreaterThanOrEqualTo(1)
            .WithMessage("RetentionDays must be at least 1.");

        RuleFor(x => x.BatchSize)
            .GreaterThanOrEqualTo(100)
            .WithMessage("BatchSize must be at least 100.");

        RuleFor(x => x.CronSchedule)
            .NotEmpty()
            .WithMessage("CronSchedule is required.");
    }
}

public class OutboxOptionsValidator : CustomValidator<OutboxOptions>
{
    public OutboxOptionsValidator()
    {
        RuleFor(o => o.PollIntervalMs)
            .GreaterThanOrEqualTo(100)
            .WithMessage("PollIntervalMs must be at least 100.");

        RuleFor(o => o.BatchSize)
            .InclusiveBetween(1, 1000)
            .WithMessage("BatchSize must be between 1 and 1000.");

        RuleFor(o => o.MaxRetryCount)
            .GreaterThanOrEqualTo(1)
            .WithMessage("MaxRetryCount must be at least 1.");

        RuleFor(o => o.BaseBackoffSeconds)
            .GreaterThanOrEqualTo(1)
            .WithMessage("BaseBackoffSeconds must be at least 1.");

        RuleFor(o => o.MaxBackoffSeconds)
            .GreaterThanOrEqualTo(1)
            .WithMessage("MaxBackoffSeconds must be at least 1.")
            .GreaterThanOrEqualTo(o => o.BaseBackoffSeconds)
            .WithMessage("MaxBackoffSeconds must be >= BaseBackoffSeconds.");

        RuleFor(o => o.PublishTimeoutMs)
            .GreaterThanOrEqualTo(1000)
            .WithMessage("PublishTimeoutMs must be at least 1000.");

        RuleFor(o => o.ClaimLeaseSeconds)
            .GreaterThanOrEqualTo(60)
            .WithMessage("ClaimLeaseSeconds must be at least 60.");

        RuleFor(o => o.MaxConsecutiveFailures)
            .GreaterThanOrEqualTo(1)
            .WithMessage("MaxConsecutiveFailures must be at least 1.");

        RuleFor(o => o.PublishConcurrency)
            .GreaterThan(0)
            .WithMessage("PublishConcurrency must be greater than 0.");

        RuleFor(o => o.LagThresholdMinutes)
            .GreaterThanOrEqualTo(1)
            .WithMessage("LagThresholdMinutes must be at least 1.");

        RuleFor(o => o.MetricsCronSchedule)
            .NotEmpty()
            .WithMessage("MetricsCronSchedule is required.");

        RuleFor(o => o.Cleanup)
            .NotNull()
            .WithMessage("Cleanup is required.")
            .SetValidator(new OutboxCleanupSettingsValidator());
    }
}
