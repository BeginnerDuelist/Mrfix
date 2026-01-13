namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class QuoteResponseConfiguration : IEntityTypeConfiguration<QuoteResponse>
{
    public void Configure(EntityTypeBuilder<QuoteResponse> entity)
    {
        entity.HasKey(qr => qr.QuoteResponseId);

        entity.Property(qr => qr.QuoteResponseId)
            .ValueGeneratedOnAdd();

        entity.HasIndex(qr => new { qr.JobRequestId, qr.ProfessionalProfileId })
            .IsUnique();

        entity.Property(qr => qr.Price)
            .HasPrecision(10, 2)
            .IsRequired();

        entity.Property(qr => qr.Currency)
            .HasMaxLength(3)
            .HasDefaultValue("MDL");

        entity.Property(qr => qr.Description)
            .HasMaxLength(2000);

        entity.Property(qr => qr.EstimatedDuration)
            .HasMaxLength(100);

        entity.Property(qr => qr.IncludedMaterials)
            .HasDefaultValue(false);

        entity.Property(qr => qr.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(QuoteStatus.Pending);

        entity.Property(qr => qr.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(qr => qr.JobRequest)
            .WithMany(jr => jr.QuoteResponses)
            .HasForeignKey(qr => qr.JobRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(qr => qr.ProfessionalProfile)
            .WithMany(p => p.QuoteResponses)
            .HasForeignKey(qr => qr.ProfessionalProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
