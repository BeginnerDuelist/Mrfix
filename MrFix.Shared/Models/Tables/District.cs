namespace MrFix.Shared.Models.Tables;

using System.ComponentModel.DataAnnotations;
using MrFix.Shared.Models.Dto.Location;
using MrFix.Shared.Models.Tables.Base;
using MrFix.Shared.Utils.SeedData;

public class District : BaseTable
{
    public int DistrictId { get; set; }
    public string Name { get; set; }
    public string Code { get; set; }

    // Navigation properties
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }

    public static District[] SeedData()
    {
        return DistrictSeedData.DefaultDistricts;
    }

    public District(UpsertDistrictDto dto, int? currentUserId)
    {
        Name = dto.Name;
        Code = dto.Code;
        CreatedBy = currentUserId;
    }

    public District()
    {
    }
}
