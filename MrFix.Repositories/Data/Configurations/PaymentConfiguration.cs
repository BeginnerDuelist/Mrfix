namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> entity)
    {
        entity.HasKey(p => p.PaymentId);

        entity.Property(p => p.PaymentId)
            .ValueGeneratedOnAdd();

        entity.Property(p => p.Amount)
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        entity.Property(p => p.Currency)
            .HasMaxLength(3)
            .HasDefaultValue("MDL")
            .IsRequired();

        entity.Property(p => p.PaymentType)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        entity.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(PaymentStatus.Pending)
            .IsRequired();

        entity.Property(p => p.TransactionId)
            .HasMaxLength(255)
            .IsRequired(false);

        entity.HasIndex(p => p.TransactionId);

        entity.Property(p => p.PaymentGateway)
            .HasMaxLength(50)
            .IsRequired(false);

        entity.Property(p => p.Description)
            .HasMaxLength(500)
            .IsRequired(false);

        entity.Property(p => p.MetadataJson)
            .HasColumnType("text")
            .IsRequired(false);

        entity.Property(p => p.CompletedAt)
            .IsRequired(false);

        entity.Property(p => p.ErrorMessage)
            .HasMaxLength(1000)
            .IsRequired(false);

        entity.Property(p => p.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasIndex(p => p.UserId);
        entity.HasIndex(p => p.Status);
        entity.HasIndex(p => p.CreatedAtUtc);

        // Relationships
        entity.HasOne(p => p.User)
            .WithMany(u => u.Payments)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(p => p.Subscription)
            .WithMany()
            .HasForeignKey(p => p.SubscriptionId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(p => p.CreatedByUser)
            .WithMany()
            .HasForeignKey(p => p.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(p => p.UpdatedByUser)
            .WithMany()
            .HasForeignKey(p => p.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
