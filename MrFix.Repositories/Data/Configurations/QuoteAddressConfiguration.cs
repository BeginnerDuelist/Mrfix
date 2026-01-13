namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class QuoteAddressConfiguration : IEntityTypeConfiguration<QuoteAddress>
{
    public void Configure(EntityTypeBuilder<QuoteAddress> entity)
    {
        entity.HasKey(qa => qa.QuoteAddressId);

        entity.Property(qa => qa.QuoteAddressId)
            .ValueGeneratedOnAdd();

        entity.Property(qa => qa.Street)
            .HasMaxLength(200)
            .IsRequired();

        entity.Property(qa => qa.StreetNumber)
            .HasMaxLength(20)
            .IsRequired();

        entity.Property(qa => qa.Building)
            .HasMaxLength(20)
            .IsRequired(false);

        entity.Property(qa => qa.Entrance)
            .HasMaxLength(20)
            .IsRequired(false);

        entity.Property(qa => qa.Apartment)
            .HasMaxLength(20)
            .IsRequired(false);

        entity.HasOne(qa => qa.Quote)
            .WithMany()
            .HasForeignKey(qa => qa.QuoteId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(qa => qa.Locality)
            .WithMany()
            .HasForeignKey(qa => qa.LocalityId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(qa => qa.QuoteId)
            .IsUnique();

        entity.Property(qa => qa.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(qa => qa.CreatedByUser)
            .WithMany()
            .HasForeignKey(qa => qa.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(qa => qa.UpdatedByUser)
            .WithMany()
            .HasForeignKey(qa => qa.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

