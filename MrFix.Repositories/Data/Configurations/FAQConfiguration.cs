namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class FAQConfiguration : IEntityTypeConfiguration<FAQ>
{
    public void Configure(EntityTypeBuilder<FAQ> entity)
    {
        entity.HasKey(f => f.FaqId);

        entity.Property(f => f.FaqId)
            .HasColumnName("FaqId")
            .ValueGeneratedOnAdd();

        entity.Property(f => f.Question)
            .HasMaxLength(500)
            .IsRequired();

        entity.Property(f => f.Answer)
            .HasMaxLength(2000)
            .IsRequired();

        entity.Property(f => f.DisplayOrder)
            .HasDefaultValue(0);

        entity.Property(f => f.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(f => f.CreatedByUser)
            .WithMany()
            .HasForeignKey(f => f.CreatedBy)
            .OnDelete(DeleteBehavior.SetNull);

        entity.HasOne(f => f.UpdatedByUser)
            .WithMany()
            .HasForeignKey(f => f.UpdatedBy)
            .OnDelete(DeleteBehavior.SetNull);

        entity.HasData(FAQ.SeedData());
    }
}

