namespace MrFix.Shared.Models.Dto.Professional;

public class GetProfessionalProfileDto
{
    public int ProfessionalProfileId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string? Bio { get; set; }
    public int? ExperienceYears { get; set; }
    public decimal? HourlyRate { get; set; }
    public bool IsVerified { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public int TotalJobsCompleted { get; set; }
    public decimal AverageRating { get; set; }
    public int TotalReviews { get; set; }
    public string? ResponseTime { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public List<GetCategorySimpleDto> Services { get; set; } = new();
    public List<GetServiceAreaDto> ServiceAreas { get; set; } = new();
}

