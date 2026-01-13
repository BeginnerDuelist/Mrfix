namespace MrFix.Shared.Models.Dto.Permission;

using MrFix.Shared.Models.Tables;

public class UserPermissionRestrictionDto
{
    public int UserPermissionRestrictionId { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public int PermissionId { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
    public string PermissionName { get; set; } = string.Empty;
    public int? CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime? ExpiresAtUtc { get; set; }
    public string CreatedByUserFullName { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }

    public UserPermissionRestrictionDto(UserPermissionRestriction restriction)
    {
        UserPermissionRestrictionId = restriction.UserPermissionRestrictionId;
        UserId = restriction.UserId;
        UserFullName = restriction.User?.FullName;
        PermissionId = restriction.PermissionId;
        PermissionCode = restriction.Permission?.Code;
        PermissionName = restriction.Permission?.Name;
        CompanyId = restriction.CompanyId;
        CompanyName = restriction.Company?.Name;
        Reason = restriction.Reason;
        ExpiresAtUtc = restriction.ExpiresAtUtc;
        CreatedByUserFullName = restriction.CreatedByUser?.FullName;
        CreatedAtUtc = restriction.CreatedAtUtc;
    }

    public UserPermissionRestrictionDto()
    {
    }
}
