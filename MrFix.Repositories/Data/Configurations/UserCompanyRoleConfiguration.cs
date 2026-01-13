namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class UserCompanyRoleConfiguration : IEntityTypeConfiguration<UserCompanyRole>
{
    public void Configure(EntityTypeBuilder<UserCompanyRole> entity)
    {
        entity.HasKey(ucr => ucr.UserCompanyRoleId);

        entity.Property(ucr => ucr.UserCompanyRoleId)
            .ValueGeneratedOnAdd();

        entity.HasOne(ucr => ucr.User)
            .WithMany(u => u.UserCompanyRoles)
            .HasForeignKey(ucr => ucr.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(ucr => ucr.Company)
            .WithMany()
            .HasForeignKey(ucr => ucr.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ucr => ucr.Role)
            .WithMany(r => r.UserCompanyRoles)
            .HasForeignKey(ucr => ucr.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(ucr => new { ucr.UserId, ucr.CompanyId, ucr.RoleId })
            .IsUnique();

        entity.HasIndex(ucr => ucr.UserId);
        entity.HasIndex(ucr => ucr.CompanyId);
        entity.HasIndex(ucr => ucr.RoleId);

        entity.Property(ucr => ucr.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");
    }
}
