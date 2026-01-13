namespace MrFix.Shared.Models.Dto.JobRequest;

using MrFix.Shared.Enums;

public class JobRequestDto
{
    public int CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DistrictId { get; set; }
    public int? LocalityId { get; set; }
    public string? Address { get; set; }
    public BudgetRange? Budget { get; set; }
    public JobUrgency Urgency { get; set; } = JobUrgency.Flexible;
    public DateTime? PreferredDate { get; set; }
}





