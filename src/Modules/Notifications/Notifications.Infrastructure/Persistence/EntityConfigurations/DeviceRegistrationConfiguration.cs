using Common.Domain.Devices;
using Common.Domain.StronglyTypedIds;
using Common.Infrastructure.Persistence.EntityConfigurations;
using Common.Infrastructure.Persistence.ValueConverters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notifications.Domain.Devices;

namespace Notifications.Infrastructure.Persistence.EntityConfigurations;

internal sealed class DeviceRegistrationConfiguration : AuditableEntityConfiguration<DeviceRegistration, DeviceRegistrationId>
{
    public override void Configure(EntityTypeBuilder<DeviceRegistration> builder)
    {
        base.Configure(builder);

        builder
            .Property(r => r.UserId)
            .HasConversion<StronglyTypedIdValueConverter<ApplicationUserId>>()
            .IsRequired();

        builder
            .Property(r => r.ClientId)
            .HasMaxLength(DeviceSessionConstants.ClientIdMaxLength)
            .IsRequired();

        builder
            .Property(r => r.SessionId)
            .HasMaxLength(DeviceSessionConstants.SessionIdMaxLength)
            .IsRequired();

        builder
            .Property(r => r.DeviceName)
            .HasMaxLength(DeviceSessionConstants.DeviceNameMaxLength);

        builder
            .Property(r => r.PushToken)
            .HasMaxLength(DeviceSessionConstants.PushTokenMaxLength);

        // The default is for a row the previous version inserts while a release replaces it: it only inserts at a sign-in.
        builder
            .Property(r => r.LastSeenOn)
            .HasDefaultValueSql("now()")
            .IsRequired();

        // One row per (user, device, client app); a re-login rebinds it instead of inserting a sibling.
        builder
            .HasIndex(r => new { r.UserId, r.DeviceId, r.ClientId })
            .IsUnique();

        // Session-scoped lookups: push-token update for the current session, deactivation on revoke.
        builder
            .HasIndex(r => new { r.UserId, r.SessionId });

        // Forgetting a token the push provider no longer knows: the provider names the token, not its owner. A hash index,
        // because a token may be longer than an entry of a btree can be.
        builder
            .HasIndex(r => r.PushToken)
            .HasMethod("hash")
            .HasFilter("\"PushToken\" IS NOT NULL");

        // Reconcile cursor: least recently checked active rows first.
        builder
            .HasIndex(r => new { r.IsActive, r.LastReconciledOn });
    }
}
