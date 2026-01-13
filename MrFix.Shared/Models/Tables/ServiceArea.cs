namespace MrFix.Shared.Models.Tables;

public class ServiceArea
{
    public int ServiceAreaId { get; set; }
    public int ProfessionalProfileId { get; set; }
    public int DistrictId { get; set; }
    public int? LocalityId { get; set; } // Optional - if null, serves entire district
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ProfessionalProfile ProfessionalProfile { get; set; } = null!;
    public District District { get; set; } = null!;
    public Locality? Locality { get; set; }
}





