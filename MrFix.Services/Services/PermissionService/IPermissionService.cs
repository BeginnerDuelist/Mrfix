namespace MrFix.Services.Services.PermissionService;

using MrFix.Shared.Models.Dto.Permission;

public interface IPermissionService
{
    Task<List<PermissionDto>> GetAllPermissionsAsync(CancellationToken cancellationToken);
    Task<List<RolePermissionDto>> GetRolePermissionsAsync(int roleId, CancellationToken cancellationToken);
    Task<(bool success, Dictionary<string, string>? errors)> UpdateRolePermissionsAsync(int roleId, List<int> permissionIds, int? currentUserId, CancellationToken cancellationToken);
    Task<bool> HasPermissionAsync(int userId, string permissionCode, int? companyId, CancellationToken cancellationToken);
    Task<List<string>> GetUserPermissionCodesAsync(int userId, int? companyId, CancellationToken cancellationToken);
    Task<List<UserPermissionRestrictionDto>> GetUserRestrictionsAsync(int userId, CancellationToken cancellationToken);
    Task<bool> AddRestrictionAsync(int userId, int permissionId, int? companyId, string reason, DateTime? expiresAtUtc, int createdByUserId, CancellationToken cancellationToken);
    Task<bool> RemoveRestrictionAsync(int userId, int permissionId, int? companyId, CancellationToken cancellationToken);
    Task CleanupExpiredRestrictionsAsync(CancellationToken cancellationToken);
}
