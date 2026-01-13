namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables.Base;

public class JobRequest : BaseTable
{
    public int JobRequestId { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DistrictId { get; set; }
    public int? LocalityId { get; set; }
    public string? Address { get; set; }
    public BudgetRange? Budget { get; set; }
    public JobUrgency Urgency { get; set; } = JobUrgency.Flexible;
    public DateTime? PreferredDate { get; set; }
    public JobRequestStatus Status { get; set; } = JobRequestStatus.Open;

    // Navigation properties
    public User User { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public District District { get; set; } = null!;
    public Locality? Locality { get; set; }
    public ICollection<JobRequestAttachment> Attachments { get; set; } = new List<JobRequestAttachment>();
    public ICollection<QuoteResponse> QuoteResponses { get; set; } = new List<QuoteResponse>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}





