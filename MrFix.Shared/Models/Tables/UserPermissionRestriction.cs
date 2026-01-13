namespace MrFix.Shared.Models.Tables;

using MrFix.Shared.Models.Tables.Base;

public class UserPermissionRestriction : BaseTable
{
    public int UserPermissionRestrictionId { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int PermissionId { get; set; }
    public Permission Permission { get; set; } = null!;

    public int? CompanyId { get; set; }
    public Company? Company { get; set; }

    public string Reason { get; set; } = string.Empty;
    public DateTime? ExpiresAtUtc { get; set; }

    public User? CreatedByUser { get; set; }
}
