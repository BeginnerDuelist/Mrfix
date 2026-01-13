namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class UsageLimitConfiguration : IEntityTypeConfiguration<UsageLimit>
{
    public void Configure(EntityTypeBuilder<UsageLimit> entity)
    {
        entity.HasKey(ul => ul.UsageLimitId);

        entity.Property(ul => ul.UsageLimitId)
            .ValueGeneratedOnAdd();

        entity.Property(ul => ul.LimitType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        entity.Property(ul => ul.CurrentUsage)
            .HasDefaultValue(0);

        entity.Property(ul => ul.LimitValue)
            .IsRequired();

        entity.Property(ul => ul.ResetDate)
            .IsRequired();

        entity.Property(ul => ul.ResetPeriodDays)
            .HasDefaultValue(30);

        entity.Property(ul => ul.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasIndex(ul => new { ul.UserId, ul.LimitType })
            .IsUnique();

        entity.HasIndex(ul => ul.ResetDate);
        entity.HasIndex(ul => ul.CreatedAtUtc);

        // Relationships
        entity.HasOne(ul => ul.User)
            .WithMany(u => u.UsageLimits)
            .HasForeignKey(ul => ul.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(ul => ul.CreatedByUser)
            .WithMany()
            .HasForeignKey(ul => ul.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ul => ul.UpdatedByUser)
            .WithMany()
            .HasForeignKey(ul => ul.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
