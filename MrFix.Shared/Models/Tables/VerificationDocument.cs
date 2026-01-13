namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables.Base;

public class VerificationDocument : BaseTable
{
    public int VerificationDocumentId { get; set; }
    public int ProfessionalProfileId { get; set; }
    public DocumentType DocumentType { get; set; }
    public string StorageReference { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public DocumentStatus Status { get; set; } = DocumentStatus.Pending;
    public int? ReviewedBy { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? RejectionReason { get; set; }

    // Navigation properties
    public ProfessionalProfile ProfessionalProfile { get; set; } = null!;
    public User? ReviewedByUser { get; set; }
}





