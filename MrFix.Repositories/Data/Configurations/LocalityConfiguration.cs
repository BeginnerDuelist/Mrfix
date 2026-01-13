namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class LocalityConfiguration : IEntityTypeConfiguration<Locality>
{
    public void Configure(EntityTypeBuilder<Locality> entity)
    {
        entity.HasKey(l => l.LocalityId);

        entity.Property(l => l.LocalityId)
            .ValueGeneratedOnAdd();

        entity.Property(l => l.Name)
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(l => l.Type)
            .HasConversion<int>()
            .IsRequired()
            .HasDefaultValue(LocalityType.Sat);

        entity.HasOne(l => l.District)
            .WithMany()
            .HasForeignKey(l => l.DistrictId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(l => new { l.DistrictId, l.Name })
            .IsUnique();

        entity.Property(l => l.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(l => l.CreatedByUser)
            .WithMany()
            .HasForeignKey(l => l.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(l => l.UpdatedByUser)
            .WithMany()
            .HasForeignKey(l => l.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasData(Locality.SeedData());
    }
}

