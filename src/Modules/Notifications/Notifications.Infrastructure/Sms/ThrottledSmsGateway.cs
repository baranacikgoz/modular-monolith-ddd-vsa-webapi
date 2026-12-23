using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Common.Application.Options;
using Common.Domain.ResultMonad;
using Microsoft.Extensions.Options;
using Notifications.Application.Quotas;
using Notifications.Application.Sms;
using Notifications.Infrastructure.Telemetry;

namespace Notifications.Infrastructure.Sms;

/// <summary>
/// Decorator over the real <see cref="ISmsGateway"/> enforcing a per-phone-number and a global daily send
/// cap, so a bug or an attacker driving repeated sends cannot run up an unbounded SMS bill. Registered
/// only when <see cref="SmsOptions.Provider"/> is <see cref="SmsProvider.NetGsm"/> (see <see cref="Setup"/>),
/// so every caller of <see cref="ISmsGateway"/> is covered: the cap cannot be bypassed by adding a new caller.
/// </summary>
internal sealed class ThrottledSmsGateway(
    ISmsGateway decoree,
    ISendQuota quota,
    IOptions<SmsOptions> optionsProvider
) : ISmsGateway
{
    public async Task<Result> SendAsync(SmsMessage message, CancellationToken cancellationToken)
    {
        var options = optionsProvider.Value;
        var counterTtl = TimeSpan.FromHours(options.ThrottleCounterTtlHours);
        var today = DateTimeOffset.UtcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        var phoneKey = $"sms:count:phone:{Hash(message.PhoneNumber)}:{today}";
        var globalKey = $"sms:count:global:{today}";

        await using var phonePlace = await quota.TryTakeAsync(
            phoneKey, options.MaxPerPhoneNumberPerDay, counterTtl, cancellationToken);
        if (phonePlace is null)
        {
            NotificationsTelemetry.RecordSmsThrottled("per_phone_daily_cap");
            return SmsErrors.Throttled;
        }

        await using var globalPlace = await quota.TryTakeAsync(
            globalKey, options.MaxPerDay, counterTtl, cancellationToken);
        if (globalPlace is null)
        {
            NotificationsTelemetry.RecordSmsThrottled("global_daily_cap");
            return SmsErrors.Throttled;
        }

        phonePlace.Keep();
        globalPlace.Keep();
        var result = await decoree.SendAsync(message, cancellationToken);

        if (result.IsFailure)
        {
            await phonePlace.GiveBackAsync();
            await globalPlace.GiveBackAsync();
        }

        return result;
    }

    private static string Hash(string phoneNumber) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(phoneNumber)));
}
