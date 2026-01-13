namespace MrFix.Shared.Models.Tables;

public class ReviewHelpfulVote
{
    public int ReviewHelpfulVoteId { get; set; }
    public int ReviewId { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Review Review { get; set; } = null!;
    public User User { get; set; } = null!;
}





