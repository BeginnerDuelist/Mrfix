namespace MrFix.Shared.Models.Tables;

public class JobRequestAttachment
{
    public int JobRequestAttachmentId { get; set; }
    public int JobRequestId { get; set; }
    public string StorageReference { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string? FileType { get; set; }
    public long? FileSize { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public int? CreatedBy { get; set; }

    // Navigation properties
    public JobRequest JobRequest { get; set; } = null!;
}





