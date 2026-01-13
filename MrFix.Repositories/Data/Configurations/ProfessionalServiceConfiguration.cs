namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class ProfessionalServiceConfiguration : IEntityTypeConfiguration<ProfessionalService>
{
    public void Configure(EntityTypeBuilder<ProfessionalService> entity)
    {
        entity.HasKey(ps => ps.ProfessionalServiceId);

        entity.Property(ps => ps.ProfessionalServiceId)
            .ValueGeneratedOnAdd();

        entity.HasIndex(ps => new { ps.ProfessionalProfileId, ps.CategoryId })
            .IsUnique();

        entity.Property(ps => ps.CustomDescription)
            .HasMaxLength(500);

        entity.Property(ps => ps.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(ps => ps.ProfessionalProfile)
            .WithMany(p => p.ProfessionalServices)
            .HasForeignKey(ps => ps.ProfessionalProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(ps => ps.Category)
            .WithMany(c => c.ProfessionalServices)
            .HasForeignKey(ps => ps.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}




