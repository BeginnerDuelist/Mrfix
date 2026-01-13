namespace MrFix.Shared.Models.Dto.Permission;

using MrFix.Shared.Models.Tables;

public class PermissionDto
{
    public int PermissionId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public PermissionDto(Permission permission)
    {
        PermissionId = permission.PermissionId;
        Code = permission.Code;
        Name = permission.Name;
        Description = permission.Description;
        CreatedAtUtc = permission.CreatedAtUtc;
    }

    public PermissionDto()
    {
    }
}
