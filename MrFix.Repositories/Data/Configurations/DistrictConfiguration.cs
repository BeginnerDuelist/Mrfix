namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> entity)
    {
        entity.HasKey(d => d.DistrictId);

        entity.Property(d => d.DistrictId)
            .ValueGeneratedOnAdd();

        entity.Property(d => d.Name)
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(d => d.Code)
            .HasMaxLength(20)
            .IsRequired();

        entity.HasIndex(d => d.Name)
            .IsUnique();

        entity.HasIndex(d => d.Code)
            .IsUnique();

        entity.Property(d => d.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(d => d.CreatedByUser)
            .WithMany()
            .HasForeignKey(d => d.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(d => d.UpdatedByUser)
            .WithMany()
            .HasForeignKey(d => d.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasData(District.SeedData());
    }
}

