namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class UserPermissionRestrictionConfiguration : IEntityTypeConfiguration<UserPermissionRestriction>
{
    public void Configure(EntityTypeBuilder<UserPermissionRestriction> entity)
    {
        entity.HasKey(upr => upr.UserPermissionRestrictionId);

        entity.Property(upr => upr.UserPermissionRestrictionId)
            .ValueGeneratedOnAdd();

        entity.HasOne(upr => upr.User)
            .WithMany()
            .HasForeignKey(upr => upr.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(upr => upr.Permission)
            .WithMany(p => p.UserPermissionRestrictions)
            .HasForeignKey(upr => upr.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(upr => upr.Company)
            .WithMany()
            .HasForeignKey(upr => upr.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(upr => upr.CreatedByUser)
            .WithMany()
            .HasForeignKey(upr => upr.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        entity.Property(upr => upr.Reason)
            .HasMaxLength(500)
            .IsRequired();

        entity.HasIndex(upr => new { upr.UserId, upr.PermissionId, upr.CompanyId })
            .IsUnique();

        entity.HasIndex(upr => upr.UserId);
        entity.HasIndex(upr => upr.PermissionId);
        entity.HasIndex(upr => upr.CompanyId);
        entity.HasIndex(upr => upr.ExpiresAtUtc);
        entity.HasIndex(upr => new { upr.UserId, upr.ExpiresAtUtc });

        entity.Property(upr => upr.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");
    }
}
