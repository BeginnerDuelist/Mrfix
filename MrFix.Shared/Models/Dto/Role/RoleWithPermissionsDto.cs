namespace MrFix.Shared.Models.Dto.Role;

using MrFix.Shared.Models.Dto.Permission;
using MrFix.Shared.Models.Tables;
using System.Linq.Expressions;

public class RoleWithPermissionsDto
{
    public int RoleId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
    public string? UpdatedByFullName { get; set; }
    public List<PermissionDto> Permissions { get; set; } = new List<PermissionDto>();

    public static Expression<Func<Role, RoleWithPermissionsDto>> Projection => r => new RoleWithPermissionsDto
    {
        RoleId = r.RoleId,
        Name = r.Name,
        Description = r.Description,
        IsActive = r.IsActive,
        CreatedAtUtc = r.CreatedAtUtc,
        UpdatedAtUtc = r.UpdatedAtUtc,
        UpdatedByFullName = r.UpdatedByUser != null
            ? r.UpdatedByUser.FullName
            : r.CreatedByUser!.FullName,
        Permissions = r.RolePermissions
            .Select(rp => new PermissionDto
            {
                PermissionId = rp.Permission.PermissionId,
                Name = rp.Permission.Name,
                Description = rp.Permission.Description,
                Code = rp.Permission.Code,
                CreatedAtUtc = rp.Permission.CreatedAtUtc
            })
            .OrderBy(p => p.Name)
            .ToList()
    };

    public RoleWithPermissionsDto(Role role)
    {
        RoleId = role.RoleId;
        Name = role.Name;
        Description = role.Description;
        IsActive = role.IsActive;
        CreatedAtUtc = role.CreatedAtUtc;
        UpdatedAtUtc = role.UpdatedAtUtc;
        UpdatedByFullName = role.UpdatedByUser?.FullName ?? role.CreatedByUser?.FullName;
        Permissions = role.RolePermissions?
            .Select(rp => new PermissionDto(rp.Permission))
            .OrderBy(p => p.Name)
            .ToList() ?? new List<PermissionDto>();
    } 

    public RoleWithPermissionsDto()
    {
    }
}
