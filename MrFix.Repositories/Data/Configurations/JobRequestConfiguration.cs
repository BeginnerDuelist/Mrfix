namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class JobRequestConfiguration : IEntityTypeConfiguration<JobRequest>
{
    public void Configure(EntityTypeBuilder<JobRequest> entity)
    {
        entity.HasKey(jr => jr.JobRequestId);

        entity.Property(jr => jr.JobRequestId)
            .ValueGeneratedOnAdd();

        entity.Property(jr => jr.Title)
            .HasMaxLength(200)
            .IsRequired();

        entity.Property(jr => jr.Description)
            .HasMaxLength(2000)
            .IsRequired();

        entity.Property(jr => jr.Address)
            .HasMaxLength(500);

        entity.Property(jr => jr.Budget)
            .HasConversion<string>()
            .HasMaxLength(50);

        entity.Property(jr => jr.Urgency)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(JobUrgency.Flexible);

        entity.Property(jr => jr.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(JobRequestStatus.Open);

        entity.Property(jr => jr.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(jr => jr.User)
            .WithMany()
            .HasForeignKey(jr => jr.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(jr => jr.Category)
            .WithMany()
            .HasForeignKey(jr => jr.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(jr => jr.District)
            .WithMany()
            .HasForeignKey(jr => jr.DistrictId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(jr => jr.Locality)
            .WithMany()
            .HasForeignKey(jr => jr.LocalityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}




