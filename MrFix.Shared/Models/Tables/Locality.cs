namespace MrFix.Shared.Models.Tables;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MrFix.Shared.Enums;
using MrFix.Shared.Models.Dto.Location;
using MrFix.Shared.Models.Tables.Base;
using MrFix.Shared.Utils.SeedData;

public class Locality : BaseTable
{
    public int LocalityId { get; set; }
    public int DistrictId { get; set; }

    [ForeignKey(nameof(DistrictId))]
    public District District { get; set; }

    public string Name { get; set; }
    public LocalityType Type { get; set; }

    // Navigation properties
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }

    public static Locality[] SeedData()
    {
        return LocalitySeedData.DefaultLocalities;
    }

    public Locality(UpsertLocalityDto dto, int? currentUserId)
    {
        DistrictId = dto.DistrictId;
        Name = dto.Name;
        Type = dto.Type;
        CreatedBy = currentUserId;
    }

    public Locality()
    {
    }
}
