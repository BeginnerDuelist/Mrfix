namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class PremiumFeatureConfiguration : IEntityTypeConfiguration<PremiumFeature>
{
    public void Configure(EntityTypeBuilder<PremiumFeature> entity)
    {
        entity.HasKey(pf => pf.PremiumFeatureId);

        entity.Property(pf => pf.PremiumFeatureId)
            .ValueGeneratedOnAdd();

        entity.Property(pf => pf.FeatureType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        entity.Property(pf => pf.ActivatedAt)
            .IsRequired();

        entity.Property(pf => pf.ExpiresAt)
            .IsRequired(false);

        entity.Property(pf => pf.IsActive)
            .HasDefaultValue(true);

        entity.Property(pf => pf.RelatedEntityId)
            .IsRequired(false);

        entity.Property(pf => pf.RelatedEntityType)
            .HasMaxLength(50)
            .IsRequired(false);

        entity.Property(pf => pf.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasIndex(pf => pf.UserId);
        entity.HasIndex(pf => pf.FeatureType);
        entity.HasIndex(pf => pf.IsActive);
        entity.HasIndex(pf => pf.ExpiresAt);
        entity.HasIndex(pf => pf.CreatedAtUtc);

        // Relationships
        entity.HasOne(pf => pf.User)
            .WithMany(u => u.PremiumFeatures)
            .HasForeignKey(pf => pf.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(pf => pf.Payment)
            .WithMany()
            .HasForeignKey(pf => pf.PaymentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(pf => pf.CreatedByUser)
            .WithMany()
            .HasForeignKey(pf => pf.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(pf => pf.UpdatedByUser)
            .WithMany()
            .HasForeignKey(pf => pf.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
