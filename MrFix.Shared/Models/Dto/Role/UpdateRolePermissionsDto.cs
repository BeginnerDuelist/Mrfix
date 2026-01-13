namespace MrFix.Shared.Models.Dto.Role;

public class UpdateRolePermissionsDto
{
    public List<int> PermissionIds { get; set; } = new List<int>();
}
