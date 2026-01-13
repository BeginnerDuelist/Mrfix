namespace MrFix.Shared.Models.Dto.Location;

using MrFix.Shared.Enums;

public class UpsertLocalityDto
{
    public int DistrictId { get; set; }
    public string Name { get; set; }
    public LocalityType Type { get; set; }
}
