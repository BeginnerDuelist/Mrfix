namespace MrFix.Shared.Models.Dto.Professional;

public class ProfessionalProfileDto
{
    public string? Bio { get; set; }
    public int? ExperienceYears { get; set; }
    public decimal? HourlyRate { get; set; }
    public string? ResponseTime { get; set; }
    public List<int> CategoryIds { get; set; } = new();
    public List<ServiceAreaDto> ServiceAreas { get; set; } = new();
}




