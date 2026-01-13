namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
    public void Configure(EntityTypeBuilder<Favorite> entity)
    {
        entity.HasKey(f => f.FavoriteId);

        entity.Property(f => f.FavoriteId)
            .ValueGeneratedOnAdd();

        entity.HasIndex(f => new { f.UserId, f.ProfessionalProfileId })
            .IsUnique();

        entity.Property(f => f.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(f => f.User)
            .WithMany()
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(f => f.ProfessionalProfile)
            .WithMany(p => p.Favorites)
            .HasForeignKey(f => f.ProfessionalProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}




