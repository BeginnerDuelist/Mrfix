namespace MrFix.Shared.Models.Dto.Review;

public class GetReviewDto
{
    public int ReviewId { get; set; }
    public int? JobRequestId { get; set; }
    public int ProfessionalProfileId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? UserAvatarUrl { get; set; }
    public int Rating { get; set; }
    public string? Title { get; set; }
    public string? Comment { get; set; }
    public string? ProfessionalResponse { get; set; }
    public DateTime? ProfessionalRespondedAt { get; set; }
    public bool IsVerifiedPurchase { get; set; }
    public int HelpfulVotes { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public List<GetReviewAttachmentDto> Attachments { get; set; } = new();
}


