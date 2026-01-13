namespace MrFix.Shared.Models.Dto.Location;

using MrFix.Shared.Models.Tables;

public class DistrictDto
{
    public int DistrictId { get; set; }
    public string Name { get; set; }

    public string Code { get; set; }

    public string LastUpdatedBy { get; set; }
    
    public DateTime? LastUpdateAtUtc { get; set; }

    public DistrictDto(District district)
    {
        DistrictId = district.DistrictId;
        Name = district.Name;
        Code = district.Code;
        LastUpdatedBy = district.UpdatedByUser?.FullName ?? district.CreatedByUser?.FullName ?? string.Empty;
        LastUpdateAtUtc = district.UpdatedAtUtc ?? district.CreatedAtUtc;
    }
}
