namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> entity)
    {
        entity.HasKey(s => s.SubscriptionId);

        entity.Property(s => s.SubscriptionId)
            .ValueGeneratedOnAdd();

        entity.Property(s => s.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(SubscriptionStatus.Active)
            .IsRequired();

        entity.Property(s => s.StartDate)
            .IsRequired();

        entity.Property(s => s.EndDate)
            .IsRequired(false);

        entity.Property(s => s.AutoRenew)
            .HasDefaultValue(true);

        entity.Property(s => s.NextBillingDate)
            .IsRequired(false);

        entity.Property(s => s.PricePaid)
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        entity.Property(s => s.CancelledAt)
            .IsRequired(false);

        entity.Property(s => s.CancellationReason)
            .HasMaxLength(500)
            .IsRequired(false);

        entity.Property(s => s.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasIndex(s => s.UserId);
        entity.HasIndex(s => s.Status);
        entity.HasIndex(s => s.StartDate);
        entity.HasIndex(s => s.EndDate);
        entity.HasIndex(s => s.CreatedAtUtc);

        // Relationships
        entity.HasOne(s => s.User)
            .WithMany(u => u.Subscriptions)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(s => s.SubscriptionPlan)
            .WithMany(sp => sp.Subscriptions)
            .HasForeignKey(s => s.SubscriptionPlanId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(s => s.CreatedByUser)
            .WithMany()
            .HasForeignKey(s => s.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(s => s.UpdatedByUser)
            .WithMany()
            .HasForeignKey(s => s.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
