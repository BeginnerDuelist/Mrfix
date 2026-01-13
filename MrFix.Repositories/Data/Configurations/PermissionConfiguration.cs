namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> entity)
    {
        entity.HasKey(p => p.PermissionId);

        entity.Property(p => p.PermissionId)
            .ValueGeneratedOnAdd();

        entity.Property(p => p.Code)
            .HasMaxLength(100)
            .IsRequired();

        entity.HasIndex(p => p.Code)
            .IsUnique();

        entity.Property(p => p.Name)
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(p => p.Description)
            .HasMaxLength(255);

        entity.Property(p => p.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        // Seed data
        entity.HasData(Permission.SeedData());
    }
}
