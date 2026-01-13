namespace MrFix.Services.Services.RoleService;

using MrFix.Shared.Models.Dto.Role;
using MrFix.Shared.Models.Tables;

public interface IRoleService
{
    Task<bool> UserHasRoleAsync(int userId, string roleName, CancellationToken cancellationToken = default);
    Task<List<Role>> GetUserRolesAsync(int userId, CancellationToken cancellationToken = default);
    Task<List<Role>> GetAllRolesAsync(CancellationToken cancellationToken = default);
    Task AssignRoleAsync(int userId, string roleName, CancellationToken cancellationToken = default);
    Task RemoveRoleAsync(int userId, string roleName, CancellationToken cancellationToken = default);
    Task<List<RoleWithPermissionsDto>> GetAllRolesWithPermissionsAsync(CancellationToken cancellationToken);
    
    Task<(bool success, Dictionary<string, string>? errors)> UpdateRoleStatusAsync(
        int roleId, bool isActive, int? currentUserId, CancellationToken cancellationToken);
    
    Task<(bool success, RoleWithPermissionsDto? data, Dictionary<string, string>? errors)> UpsertRoleAsync(
        int? roleId, UpsertRoleDto dto, int? currentUserId, CancellationToken cancellationToken);
    
    Task<(bool success, Dictionary<string, string>? errors)> DeleteRoleAsync(
        int roleId, CancellationToken cancellationToken);
}








