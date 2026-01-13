namespace MrFix.Shared.Models.Dto.Review;

public class GetReviewAttachmentDto
{
    public int ReviewAttachmentId { get; set; }
    public string StorageReference { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
}


