namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> entity)
    {
        entity.HasKey(r => r.RoleId);

        entity.Property(r => r.RoleId)
            .ValueGeneratedOnAdd();

        entity.Property(r => r.Name)
            .HasMaxLength(50)
            .IsRequired();

        entity.HasIndex(r => r.Name)
            .IsUnique();

        entity.Property(r => r.Description)
            .HasMaxLength(255);

        entity.Property(r => r.IsActive)
            .HasDefaultValue(true);

        entity.Property(r => r.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(r => r.CreatedByUser)
            .WithMany()
            .HasForeignKey(r => r.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(r => r.UpdatedByUser)
            .WithMany()
            .HasForeignKey(r => r.UpdatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        // Seed data
        entity.HasData(Role.SeedData());
    }
}
