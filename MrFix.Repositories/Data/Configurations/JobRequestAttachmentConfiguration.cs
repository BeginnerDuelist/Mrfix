namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class JobRequestAttachmentConfiguration : IEntityTypeConfiguration<JobRequestAttachment>
{
    public void Configure(EntityTypeBuilder<JobRequestAttachment> entity)
    {
        entity.HasKey(jra => jra.JobRequestAttachmentId);

        entity.Property(jra => jra.JobRequestAttachmentId)
            .ValueGeneratedOnAdd();

        entity.Property(jra => jra.StorageReference)
            .HasMaxLength(500)
            .IsRequired();

        entity.Property(jra => jra.FileName)
            .HasMaxLength(255)
            .IsRequired();

        entity.Property(jra => jra.FileType)
            .HasMaxLength(50);

        entity.Property(jra => jra.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(jra => jra.JobRequest)
            .WithMany(jr => jr.Attachments)
            .HasForeignKey(jra => jra.JobRequestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}




