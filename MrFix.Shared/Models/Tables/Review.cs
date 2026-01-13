namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables.Base;

public class Review : BaseTable
{
    public int ReviewId { get; set; }
    public int? JobRequestId { get; set; } // Optional link to job
    public int ProfessionalProfileId { get; set; }
    public int UserId { get; set; } // Who left the review
    public int Rating { get; set; } // 1-5
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public string? ProfessionalResponse { get; set; }
    public DateTime? ProfessionalRespondedAt { get; set; }
    public bool IsVerifiedPurchase { get; set; } = false;
    public int HelpfulVotes { get; set; } = 0;
    public ReviewStatus Status { get; set; } = ReviewStatus.Pending;

    // Navigation properties
    public JobRequest? JobRequest { get; set; }
    public ProfessionalProfile ProfessionalProfile { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<ReviewAttachment> Attachments { get; set; } = new List<ReviewAttachment>();
    public ICollection<ReviewHelpfulVote> HelpfulVotesList { get; set; } = new List<ReviewHelpfulVote>();
}
