namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class VerificationDocumentConfiguration : IEntityTypeConfiguration<VerificationDocument>
{
    public void Configure(EntityTypeBuilder<VerificationDocument> entity)
    {
        entity.HasKey(vd => vd.VerificationDocumentId);

        entity.Property(vd => vd.VerificationDocumentId)
            .ValueGeneratedOnAdd();

        entity.Property(vd => vd.DocumentType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        entity.Property(vd => vd.StorageReference)
            .HasMaxLength(500)
            .IsRequired();

        entity.Property(vd => vd.FileName)
            .HasMaxLength(255)
            .IsRequired();

        entity.Property(vd => vd.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(DocumentStatus.Pending);

        entity.Property(vd => vd.RejectionReason)
            .HasMaxLength(500);

        entity.Property(vd => vd.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(vd => vd.ProfessionalProfile)
            .WithMany(p => p.VerificationDocuments)
            .HasForeignKey(vd => vd.ProfessionalProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(vd => vd.ReviewedByUser)
            .WithMany()
            .HasForeignKey(vd => vd.ReviewedBy)
            .OnDelete(DeleteBehavior.SetNull);
    }
}




