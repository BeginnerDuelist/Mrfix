namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.HasKey(u => u.UserId);

        entity.Property(u => u.UserId)
            .ValueGeneratedOnAdd();

        entity.Property(u => u.FullName)
            .HasMaxLength(100)
            .IsRequired();

        entity.Property(u => u.Email)
            .HasMaxLength(256)
            .IsRequired();

        entity.HasIndex(u => u.Email)
            .IsUnique();

        entity.Property(u => u.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired(false);

        entity.Property(u => u.PasswordHash)
            .HasMaxLength(60)
            .IsRequired();

        entity.Property(u => u.AvatarStorageReference)
            .HasMaxLength(255)
            .IsRequired(false);

        entity.Property(u => u.EmailVerified)
            .HasDefaultValue(false);

        entity.Property(u => u.PhoneVerified)
            .HasDefaultValue(false);

        entity.Property(u => u.IsActive)
            .HasDefaultValue(true);

        entity.Property(u => u.PreferredLanguage)
            .HasConversion<string>()
            .HasMaxLength(5)
            .HasDefaultValue(Language.Ro);

        entity.Property(u => u.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasIndex(u => u.CreatedAtUtc);
    }
}

