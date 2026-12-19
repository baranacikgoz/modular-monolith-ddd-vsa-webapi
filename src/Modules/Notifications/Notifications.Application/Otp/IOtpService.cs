using Common.Domain.Outbound;

namespace Notifications.Application.Otp;

public enum OtpVerificationOutcome
{
    Success,
    InvalidOtp,
    TooManyAttempts
}

[Outbound(OutboundKind.Stores)]
public interface IOtpService
{
    [StaysInProcess("Draws a random code in the process, nothing is kept.")]
    string Generate();

    Task StoreAsync(string phoneNumber, string otp, string purpose, TimeSpan duration, string? contextId,
        CancellationToken cancellationToken);

    Task<OtpVerificationOutcome> VerifyThenRemoveAsync(string phoneNumber, string otp, string purpose,
        string? contextId, CancellationToken cancellationToken);
}
