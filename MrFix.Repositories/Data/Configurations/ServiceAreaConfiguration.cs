namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class ServiceAreaConfiguration : IEntityTypeConfiguration<ServiceArea>
{
    public void Configure(EntityTypeBuilder<ServiceArea> entity)
    {
        entity.HasKey(sa => sa.ServiceAreaId);

        entity.Property(sa => sa.ServiceAreaId)
            .ValueGeneratedOnAdd();

        entity.HasIndex(sa => new { sa.ProfessionalProfileId, sa.DistrictId, sa.LocalityId })
            .IsUnique();

        entity.Property(sa => sa.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(sa => sa.ProfessionalProfile)
            .WithMany(p => p.ServiceAreas)
            .HasForeignKey(sa => sa.ProfessionalProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(sa => sa.District)
            .WithMany()
            .HasForeignKey(sa => sa.DistrictId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(sa => sa.Locality)
            .WithMany()
            .HasForeignKey(sa => sa.LocalityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

