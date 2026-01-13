namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> entity)
    {
        entity.HasKey(c => c.CompanyId);

        entity.Property(c => c.CompanyId)
            .ValueGeneratedOnAdd();

        entity.Property(c => c.Name)
            .HasMaxLength(200)
            .IsRequired();

        entity.Property(c => c.Rating)
            .HasPrecision(3, 2)
            .HasDefaultValue(0);

        entity.Property(c => c.Reviews)
            .HasDefaultValue(0);

        entity.Property(c => c.Region)
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(c => c.Address)
            .HasMaxLength(500);

        entity.Property(c => c.Services)
            .HasMaxLength(1000);

        entity.Property(c => c.ImageUrl)
            .HasMaxLength(500);

        entity.Property(c => c.PhoneNumber)
            .HasMaxLength(20);

        entity.Property(c => c.Email)
            .HasMaxLength(256);

        entity.Property(c => c.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(c => c.CreatedByUser)
            .WithMany()
            .HasForeignKey(c => c.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(c => c.UpdatedByUser)
            .WithMany()
            .HasForeignKey(c => c.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

