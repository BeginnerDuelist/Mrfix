namespace MrFix.Shared.Models.Dto.Location;

using MrFix.Shared.Enums;
using MrFix.Shared.Models.Tables;

public class LocalityDto
{
    public int LocalityId { get; set; }
    public int DistrictId { get; set; }

    public string DistrictName { get; set; }

    public string Name { get; set; }

    public LocalityType Type { get; set; }

    public string LastUpdatedBy { get; set; }
    public DateTime LastUpdateAtUtc { get; set; }

    public LocalityDto(Locality locality)
    {
        LocalityId = locality.LocalityId;
        DistrictId = locality.DistrictId;
        DistrictName = locality.District?.Name ?? string.Empty;
        Name = locality.Name;
        Type = locality.Type;
        LastUpdatedBy = locality.UpdatedByUser?.FullName ?? locality.CreatedByUser?.FullName ?? string.Empty;
        LastUpdateAtUtc = locality.UpdatedAtUtc ?? locality.CreatedAtUtc;
    }
}
