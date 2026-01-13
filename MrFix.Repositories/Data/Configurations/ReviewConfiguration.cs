namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> entity)
    {
        entity.HasKey(r => r.ReviewId);

        entity.Property(r => r.ReviewId)
            .ValueGeneratedOnAdd();

        entity.Property(r => r.Rating)
            .IsRequired();

        entity.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "\"Rating\" >= 1 AND \"Rating\" <= 5"));

        entity.Property(r => r.Title)
            .HasMaxLength(200);

        entity.Property(r => r.Comment)
            .HasMaxLength(2000);

        entity.Property(r => r.ProfessionalResponse)
            .HasMaxLength(1000);

        entity.Property(r => r.IsVerifiedPurchase)
            .HasDefaultValue(false);

        entity.Property(r => r.HelpfulVotes)
            .HasDefaultValue(0);

        entity.Property(r => r.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(ReviewStatus.Pending);

        entity.Property(r => r.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(r => r.JobRequest)
            .WithMany(jr => jr.Reviews)
            .HasForeignKey(r => r.JobRequestId)
            .OnDelete(DeleteBehavior.SetNull);

        entity.HasOne(r => r.ProfessionalProfile)
            .WithMany(p => p.Reviews)
            .HasForeignKey(r => r.ProfessionalProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
