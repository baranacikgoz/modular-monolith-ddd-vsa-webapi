using Common.Infrastructure.Persistence.EntityConfigurations;
using IAM.Domain.ApiKeys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IAM.Infrastructure.Persistence.EntityConfigurations;

internal sealed class ApiKeyConfiguration : AuditableEntityConfiguration<ApiKey, ApiKeyId>
{
    public override void Configure(EntityTypeBuilder<ApiKey> builder)
    {
        base.Configure(builder);

        builder
            .Property(k => k.Name)
            .HasMaxLength(ApiKeyConstants.NameMaxLength)
            .IsRequired();

        builder
            .Property(k => k.KeyHash)
            .HasMaxLength(ApiKeyConstants.KeyHashLength)
            .IsRequired();

        builder
            .HasIndex(k => k.KeyHash)
            .IsUnique();

        builder
            .Property(k => k.Hint)
            .HasMaxLength(ApiKeyConstants.HintMaxLength)
            .IsRequired();

        builder
            .PrimitiveCollection(k => k.Scopes)
            .IsRequired();
    }
}
