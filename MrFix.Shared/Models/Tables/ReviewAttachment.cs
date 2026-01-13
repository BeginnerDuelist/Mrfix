namespace MrFix.Shared.Models.Tables;

public class ReviewAttachment
{
    public int ReviewAttachmentId { get; set; }
    public int ReviewId { get; set; }
    public string StorageReference { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public int? CreatedBy { get; set; }

    // Navigation properties
    public Review Review { get; set; } = null!;
}





