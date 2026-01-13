namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class ProfessionalProfileConfiguration : IEntityTypeConfiguration<ProfessionalProfile>
{
    public void Configure(EntityTypeBuilder<ProfessionalProfile> entity)
    {
        entity.HasKey(p => p.ProfessionalProfileId);

        entity.Property(p => p.ProfessionalProfileId)
            .ValueGeneratedOnAdd();

        entity.HasIndex(p => p.UserId)
            .IsUnique();

        entity.Property(p => p.Bio)
            .HasMaxLength(1000);

        entity.Property(p => p.HourlyRate)
            .HasPrecision(10, 2);

        entity.Property(p => p.IsVerified)
            .HasDefaultValue(false);

        entity.Property(p => p.TotalJobsCompleted)
            .HasDefaultValue(0);

        entity.Property(p => p.AverageRating)
            .HasPrecision(3, 2)
            .HasDefaultValue(0);

        entity.Property(p => p.TotalReviews)
            .HasDefaultValue(0);

        entity.Property(p => p.ResponseTime)
            .HasMaxLength(50);

        entity.Property(p => p.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(p => p.User)
            .WithOne()
            .HasForeignKey<ProfessionalProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(p => p.VerifiedByUser)
            .WithMany()
            .HasForeignKey(p => p.VerifiedBy)
            .OnDelete(DeleteBehavior.SetNull);
    }
}




