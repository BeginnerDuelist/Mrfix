namespace MrFix.Repositories_.Repositories.PermissionRepository;

using MrFix.Shared.Models.Tables;

public interface IPermissionRepository
{
    #region Permission Queries

    Task<Permission?> GetByIdAsync(int permissionId, CancellationToken cancellationToken);
    Task<Permission?> GetByCodeAsync(string code, CancellationToken cancellationToken);
    Task<List<Permission>> GetAllAsync(CancellationToken cancellationToken);
    Task<List<Permission>> GetByIdsAsync(List<int> permissionIds, CancellationToken cancellationToken);

    #endregion

    #region Role Permissions

    Task<List<Permission>> GetRolePermissionsAsync(int roleId, CancellationToken cancellationToken);
    Task<List<RolePermission>> GetRolePermissionEntitiesAsync(int roleId, CancellationToken cancellationToken);
    Task<bool> RolePermissionExistsAsync(int roleId, int permissionId, CancellationToken cancellationToken);
    Task AddRolePermissionAsync(int roleId, int permissionId, CancellationToken cancellationToken);
    Task<RolePermission?> GetRolePermissionAsync(int roleId, int permissionId, CancellationToken cancellationToken);
    void RemoveRolePermission(RolePermission rolePermission);
    Task<List<RolePermission>> GetAllRolePermissionsAsync(int roleId, CancellationToken cancellationToken);
    void RemoveRolePermissions(List<RolePermission> rolePermissions);
    Task AddRolePermissionsAsync(List<RolePermission> rolePermissions, CancellationToken cancellationToken);

    #endregion
}
