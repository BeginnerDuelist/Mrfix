namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class QuoteConfiguration : IEntityTypeConfiguration<Quote>
{
    public void Configure(EntityTypeBuilder<Quote> entity)
    {
        entity.HasKey(q => q.QuoteId);

        entity.Property(q => q.QuoteId)
            .ValueGeneratedOnAdd();

        entity.Property(q => q.Region)
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(q => q.District)
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(q => q.Description)
            .HasMaxLength(2000)
            .IsRequired();

        entity.Property(q => q.Name)
            .HasMaxLength(200)
            .IsRequired();

        entity.Property(q => q.Phone)
            .HasMaxLength(20)
            .IsRequired();

        entity.Property(q => q.Email)
            .HasMaxLength(256);

        entity.Property(q => q.Location)
            .HasMaxLength(500)
            .IsRequired();

        entity.Property(q => q.Status)
            .HasMaxLength(50)
            .HasDefaultValue("Pending");

        entity.Property(q => q.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(q => q.CreatedByUser)
            .WithMany()
            .HasForeignKey(q => q.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(q => q.UpdatedByUser)
            .WithMany()
            .HasForeignKey(q => q.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

