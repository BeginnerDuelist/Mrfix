namespace MrFix.Repositories_.Data.Configurations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MrFix.Shared.Models.Tables;

public class ReviewHelpfulVoteConfiguration : IEntityTypeConfiguration<ReviewHelpfulVote>
{
    public void Configure(EntityTypeBuilder<ReviewHelpfulVote> entity)
    {
        entity.HasKey(rhv => rhv.ReviewHelpfulVoteId);

        entity.Property(rhv => rhv.ReviewHelpfulVoteId)
            .ValueGeneratedOnAdd();

        entity.HasIndex(rhv => new { rhv.ReviewId, rhv.UserId })
            .IsUnique();

        entity.Property(rhv => rhv.CreatedAtUtc)
            .HasDefaultValueSql("NOW()");

        entity.HasOne(rhv => rhv.Review)
            .WithMany(r => r.HelpfulVotesList)
            .HasForeignKey(rhv => rhv.ReviewId)
            .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(rhv => rhv.User)
            .WithMany()
            .HasForeignKey(rhv => rhv.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}




