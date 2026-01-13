namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class ReviewAttachmentConfiguration : IEntityTypeConfiguration<ReviewAttachment>
{
    public void Configure(EntityTypeBuilder<ReviewAttachment> entity)
    {
        entity.HasKey(ra => ra.ReviewAttachmentId);

        entity.Property(ra => ra.ReviewAttachmentId)
            .ValueGeneratedOnAdd();

        entity.Property(ra => ra.StorageReference)
            .HasMaxLength(500)
            .IsRequired();

        entity.Property(ra => ra.FileName)
            .HasMaxLength(255)
            .IsRequired();

        entity.Property(ra => ra.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(ra => ra.Review)
            .WithMany(r => r.Attachments)
            .HasForeignKey(ra => ra.ReviewId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}




