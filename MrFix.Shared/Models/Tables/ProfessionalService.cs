namespace MrFix.Shared.Models.Tables;

public class ProfessionalService
{
    public int ProfessionalServiceId { get; set; }
    public int ProfessionalProfileId { get; set; }
    public int CategoryId { get; set; }
    public string? CustomDescription { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ProfessionalProfile ProfessionalProfile { get; set; } = null!;
    public Category Category { get; set; } = null!;
}





