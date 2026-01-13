namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> entity)
    {
        entity.HasKey(c => c.CategoryId);

        entity.Property(c => c.CategoryId)
            .ValueGeneratedOnAdd();

        entity.Property(c => c.NameRo)
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(c => c.NameRu)
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(c => c.DescriptionRo)
            .HasMaxLength(500);

        entity.Property(c => c.DescriptionRu)
            .HasMaxLength(500);

        entity.Property(c => c.Icon)
            .HasMaxLength(100);

        entity.Property(c => c.SortOrder)
            .HasDefaultValue(0);

        entity.Property(c => c.IsActive)
            .HasDefaultValue(true);

        entity.Property(c => c.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        // Relationships to User for CreatedBy and UpdatedBy
        entity.HasOne(c => c.CreatedByUser)
            .WithMany()
            .HasForeignKey(c => c.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(c => c.UpdatedByUser)
            .WithMany()
            .HasForeignKey(c => c.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasData(Category.SeedData());
    }
}
