namespace MrFix.Shared.Models.Dto.Professional;

public class GetServiceAreaDto
{
    public int ServiceAreaId { get; set; }
    public int DistrictId { get; set; }
    public string DistrictName { get; set; } = string.Empty;
    public int? LocalityId { get; set; }
    public string? LocalityName { get; set; }
}

