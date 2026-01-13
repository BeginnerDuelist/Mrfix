namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables.Base;

public class QuoteResponse : BaseTable
{
    public int QuoteResponseId { get; set; }
    public int JobRequestId { get; set; }
    public int ProfessionalProfileId { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "MDL";
    public string? Description { get; set; }
    public string? EstimatedDuration { get; set; } // "2-3 ore", "1 zi", "1 săptămână"
    public bool IncludedMaterials { get; set; } = false;
    public QuoteStatus Status { get; set; } = QuoteStatus.Pending;
    public DateTime? ValidUntil { get; set; }

    // Navigation properties
    public JobRequest JobRequest { get; set; } = null!;
    public ProfessionalProfile ProfessionalProfile { get; set; } = null!;
}
