namespace MrFix.Shared.Models.Dto.Permission;

using MrFix.Shared.Models.Tables;

public class RolePermissionDto
{
    public int RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public int PermissionId { get; set; }
    public string PermissionCode { get; set; } = string.Empty;
    public string PermissionName { get; set; } = string.Empty;

    public RolePermissionDto(RolePermission rolePermission)
    {
        RoleId = rolePermission.RoleId;
        RoleName = rolePermission.Role?.Name ?? string.Empty;
        PermissionId = rolePermission.PermissionId;
        PermissionCode = rolePermission.Permission?.Code ?? string.Empty;
        PermissionName = rolePermission.Permission?.Name ?? string.Empty;
    }

    public RolePermissionDto()
    {
    }
}
