namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> entity)
    {
        entity.HasKey(rt => rt.RefreshTokenId);

        entity.Property(rt => rt.RefreshTokenId)
            .ValueGeneratedOnAdd();

        entity.Property(rt => rt.Token)
            .HasMaxLength(500)
            .IsRequired();

        entity.HasIndex(rt => rt.Token)
            .IsUnique();

        entity.Property(rt => rt.ExpiresAt)
            .IsRequired();

        entity.Property(rt => rt.CreatedAt)
            .HasDefaultValueSql("NOW()");

        entity.Property(rt => rt.ReplacedByToken)
            .HasMaxLength(500);

        entity.Property(rt => rt.DeviceInfo)
            .HasMaxLength(500);

        entity.Property(rt => rt.IpAddress)
            .HasMaxLength(50);

        entity.HasOne(rt => rt.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Computed properties are ignored by EF
        entity.Ignore(rt => rt.IsExpired);
        entity.Ignore(rt => rt.IsRevoked);
        entity.Ignore(rt => rt.IsActive);
    }
}
